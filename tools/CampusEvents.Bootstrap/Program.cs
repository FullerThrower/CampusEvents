using System.Data;
using System.Text;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CampusEvents.Bootstrap;

internal static class BootstrapProgram
{
    private const string ProductionServer = "tcp:campusevents-neithan-sql.database.windows.net,1433";
    private const string ProductionDatabase = "CampusEventsDb";
    private const string LocalTestServer = @"(localdb)\MSSQLLocalDB";
    private const string LocalTestDatabase = "CemsBootstrapTest";
    private const string ExpectedLatestMigration = "20261210024945_EnforceCategoryNameUniqueness";

    public static async Task<int> Main(string[] args)
    {
        // WHAT: Require an explicit operation and restrict targets to this project.
        // WHY: Prevent accidentally writing to the default development or production database.
        var apply = args.Contains("--apply", StringComparer.Ordinal);
        var check = args.Contains("--check", StringComparer.Ordinal);
        var local = args.Contains("--local-test", StringComparer.Ordinal);
        if (apply == check || args.Length != (local ? 2 : 1))
        {
            Console.WriteLine("Usage: dotnet run --project tools/CampusEvents.Bootstrap -- --check|--apply [--local-test]");
            return 2;
        }

        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Use an interactive terminal. Redirected input is not accepted.");
            return 2;
        }

        var server = local ? LocalTestServer : ProductionServer;
        var database = local ? LocalTestDatabase : ProductionDatabase;

        try
        {
            Console.WriteLine($"Target: {server} / {database}");
            Console.WriteLine(apply ? "Mode: initial Administrator creation" : "Mode: read-only check");

            var sql = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                IntegratedSecurity = local,
                TrustServerCertificate = local,
                PersistSecurityInfo = false,
                Pooling = false,
                ConnectTimeout = 30
            };
            sql["Encrypt"] = "True";

            if (!local)
            {
                // WHAT: Obtain the approved SQL login privately, without configuration files.
                // WHY: Avoid exposing secrets in source control, command arguments or logs.
                sql.UserID = ReadRequired("Approved SQL login: ");
                sql.Password = ReadSecret("SQL password (hidden): ");
                if (string.IsNullOrEmpty(sql.Password))
                    throw new BootstrapStopped("SQL password must not be empty.");
            }

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(sql.ConnectionString));

            // WHAT: Match the website's Identity options and use the same EF stores.
            // WHY: Create compatible password hashes, normalized fields, stamps and role memberships.
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // WHAT: Verify the actual connection and migration history before proceeding.
            // WHY: This tool must never create, migrate or reset a database.
            await db.Database.OpenConnectionAsync();
            if (!string.Equals(db.Database.GetDbConnection().Database, database, StringComparison.OrdinalIgnoreCase))
                throw new BootstrapStopped("Connected database does not match the expected target.");

            var known = db.Database.GetMigrations().ToArray();
            var applied = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
            if (known.LastOrDefault() != ExpectedLatestMigration ||
                !known.SequenceEqual(applied, StringComparer.Ordinal))
                throw new BootstrapStopped("Migration history does not match the reviewed release. Do not apply migrations using this tool.");

            Console.WriteLine($"Database and migration history verified ({applied.Length} migrations).");
            var administratorExists = await roles.RoleExistsAsync(RoleNames.Administrator);
            var organizerExists = await roles.RoleExistsAsync(RoleNames.Organizer);
            var adminCount = administratorExists ? (await users.GetUsersInRoleAsync(RoleNames.Administrator)).Count : 0;
            var organizerCount = organizerExists ? (await users.GetUsersInRoleAsync(RoleNames.Organizer)).Count : 0;

            Console.WriteLine($"Administrator role: {administratorExists}; assigned users: {adminCount}");
            Console.WriteLine($"Organizer role: {organizerExists}; assigned users: {organizerCount}");

            if (check)
            {
                Console.WriteLine("Read-only check completed. No database changes made.");
                return 0;
            }

            if (adminCount != 0)
                throw new BootstrapStopped("An Administrator already exists. Use the existing authorized Administrator or the approved recovery procedure.");

            if (!local)
            {
                Console.WriteLine("Proceed only with the recorded course-approved production bootstrap procedure.");
                if (ReadRequired("Type APPROVED to confirm authorization: ") != "APPROVED")
                    throw new BootstrapStopped("Authorization not confirmed.");
            }

            if (ReadRequired($"Type {database} to confirm the database: ") != database)
                throw new BootstrapStopped("Target confirmation did not match.");

            // WHAT: Require a NEW email and a private, unique password.
            // WHY: Never elevate an existing self-registered account or reuse classroom seed credentials.
            var email = ReadRequired("New Administrator email (an address you control): ");
            var displayName = ReadRequired("Administrator display name: ");
            if (await users.FindByEmailAsync(email) is not null ||
                await users.FindByNameAsync(email) is not null)
                throw new BootstrapStopped("Account already exists; use a new, controlled email.");

            var password = ReadSecret("New Administrator password (hidden, at least 16 characters): ");
            var confirmation = ReadSecret("Confirm new password (hidden): ");
            if (password.Length < 16 || password != confirmation)
                throw new BootstrapStopped("Password too short or confirmation did not match.");

            // WHAT: Perform role and user creation atomically, with a fresh collision check.
            // WHY: Prevent partial initialization or accidental promotion if concurrent activity occurs.
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            if (await roles.RoleExistsAsync(RoleNames.Administrator) &&
                (await users.GetUsersInRoleAsync(RoleNames.Administrator)).Count > 0)
                throw new BootstrapStopped("An Administrator now exists. Nothing created.");

            if (await users.FindByEmailAsync(email) is not null ||
                await users.FindByNameAsync(email) is not null)
                throw new BootstrapStopped("Account already exists. Nothing created.");

            await EnsureRoleAsync(roles, RoleNames.Administrator);
            await EnsureRoleAsync(roles, RoleNames.Organizer);

            var administrator = new ApplicationUser
            {
                UserName = email,
                Email = email,
                DisplayName = displayName
            };

            RequireSuccess(await users.CreateAsync(administrator, password), "creating Administrator");
            RequireSuccess(await users.AddToRoleAsync(administrator, RoleNames.Administrator), "assigning Administrator role");
            if (!await users.IsInRoleAsync(administrator, RoleNames.Administrator))
                throw new BootstrapStopped("Administrator membership could not be verified.");

            await transaction.CommitAsync();
            Console.WriteLine("SUCCESS: initial Administrator created and both roles available.");
            Console.WriteLine("No existing accounts, passwords, events or registrations were changed.");
            return 0;
        }
        catch (BootstrapStopped ex)
        {
            Console.Error.WriteLine($"STOP: {ex.Message}");
            return 1;
        }
        catch (SqlException ex)
        {
            Console.Error.WriteLine($"STOP: SQL operation failed (SQL error {ex.Number}). Check the target, firewall, permissions and migration state privately.");
            return 1;
        }
        catch (OperationCanceledException)
        {
            Console.Error.WriteLine("STOP: canceled.");
            return 1;
        }
        catch (Exception ex)
        {
            // WHAT: Report only the exception type, never the raw exception or connection string.
            // WHY: Database errors may contain sensitive operational information.
            Console.Error.WriteLine($"STOP: {ex.GetType().Name}. Inspect privately; run --check before retrying.");
            return 1;
        }
    }

    private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roles, string name)
    {
        if (!await roles.RoleExistsAsync(name))
            RequireSuccess(await roles.CreateAsync(new IdentityRole(name)), $"creating {name} role");
    }

    private static void RequireSuccess(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
            throw new BootstrapStopped($"Identity failed while {operation}: {string.Join(", ", result.Errors.Select(error => error.Code))}.");
    }

    private static string ReadRequired(string prompt)
    {
        Console.Write(prompt);
        var value = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(value))
            throw new BootstrapStopped("Required input was empty.");
        return value;
    }

    private static string ReadSecret(string prompt)
    {
        Console.Write(prompt);
        var buffer = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                var value = buffer.ToString();
                buffer.Clear();
                return value;
            }
            if (key.Key == ConsoleKey.Escape)
                throw new OperationCanceledException();
            if (key.Key == ConsoleKey.Backspace)
            {
                if (buffer.Length > 0) buffer.Length--;
            }
            else if (!char.IsControl(key.KeyChar))
            {
                buffer.Append(key.KeyChar);
            }
        }
    }

    private sealed class BootstrapStopped(string message) : Exception(message) { }
}
