using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;

// Services registration

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// Supply the system clock to time-dependent application code.
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

var app = builder.Build();

// Middleware configuration

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Routes/endpoints mapping

app.MapStaticAssets();
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}")
	.WithStaticAssets();

if (app.Environment.IsDevelopment())
{
	using var scope = app.Services.CreateScope();
	var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
	var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();
	await DbInitializer.SeedAsync(context, timeProvider);

	// TEMPORARY practice data (remove after manual verification)
	var academicId = await context.Categories
		.Where(category => category.Name == "Academic")
		.Select(category => category.Id)
		.SingleAsync();

	if (!await context.Events.AnyAsync(eventItem => eventItem.Title == "Pagination Practice Workshop 01"))
	{
		var createdAt = timeProvider.GetLocalNow().DateTime;
		var practiceEvents = new List<Event>();

		for (var number = 1; number <= 52; number++)
		{
			var start = createdAt.Date.AddDays(20 + (number - 1) / 2).AddHours(14);

			practiceEvents.Add(new Event
			{
				Title = $"Pagination Practice Workshop {number:00}",
				Description = "A Development Event for testing paginated results.",
				Location = "Learning Commons", StartDateTime = start, EndDateTime = start.AddHours(2), Capacity = 30,
				Status = EventStatus.Published, CreatedAt = createdAt, CategoryId = academicId, OrganizerId = "seed-organizer-001"
			});
		}

		context.Events.AddRange(practiceEvents);
		await context.SaveChangesAsync();
	}
}

app.Run();

public partial class Program { }