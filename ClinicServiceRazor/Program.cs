using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Users.Middleware;
using ClinicServiceRazor.Features.Users.Models;
using ClinicServiceRazor.Features.Users.Services;
using ClinicServiceRazor.Features.Doctors.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.RootDirectory = "/";
    options.Conventions.AddFolderRouteModelConvention("/", model =>
    {
        foreach (var selector in model.Selectors)
        {
            selector.AttributeRouteModel.Template =
                selector.AttributeRouteModel.Template
                    .Replace("Features/", "")
                    .Replace("Pages/", "")
                    .Replace("Pages", "");
        }
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<UserService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Statuses.Any())
    {
        db.Statuses.AddRange(
            new Status { Name = "active" },
            new Status { Name = "inactive" },
            new Status { Name = "blocked" }
        );
        db.SaveChanges();
    }

    if (!db.Roles.Any())
    {
        db.Roles.AddRange(
            new Role { Name = "admin" },
            new Role { Name = "user" },
            new Role { Name = "guest" }
        );
        db.SaveChanges();
    }

    if (!db.Departments.Any())
    {
        db.Departments.AddRange(
            new Department { Name = "Терапія", Description = "Загальна терапія та діагностика", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Department { Name = "Хірургія", Description = "Хірургічні операції", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Department { Name = "Кардіологія", Description = "Серцево-судинні захворювання", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Department { Name = "Неврологія", Description = "Захворювання нервової системи", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Department { Name = "Педіатрія", Description = "Лікування дітей", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        );
        db.SaveChanges();
    }

    if (!db.Diagnoses.Any())
    {
        db.Diagnoses.AddRange(
            new Diagnosis { Name = "Гіпертонічна хвороба", IcdCode = "I10", Description = "Первинна гіпертензія", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Diagnosis { Name = "Цукровий діабет 2 типу", IcdCode = "E11", Description = "Без ускладнень", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Diagnosis { Name = "Гостра респіраторна інфекція", IcdCode = "J00", Description = "Гострий назофарингіт", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Diagnosis { Name = "Бронхіальна астма", IcdCode = "J45", Description = "Алергічна астма", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Diagnosis { Name = "Хронічний гастрит", IcdCode = "K29", Description = "Неуточнений", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        );
        db.SaveChanges();
    }

    if (!db.Users.Any())
    {
        var adminRole = db.Roles.First(r => r.Name == "admin");
        var userRole = db.Roles.First(r => r.Name == "user");
        var activeStatus = db.Statuses.First(s => s.Name == "active");

        db.Users.AddRange(
            new User
            {
                Login = "admin",
                Password = PasswordHelper.ComputeHash("admin123"),
                Email = "admin@clinic.com",
                RoleId = adminRole.Id,
                StatusId = activeStatus.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new User
            {
                Login = "user",
                Password = PasswordHelper.ComputeHash("user123"),
                Email = "user@clinic.com",
                RoleId = userRole.Id,
                StatusId = activeStatus.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();       
app.UseAuth();
app.UseLoginRequired();
app.UseRoleAccess();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.MapGet("/", context =>
{
    context.Response.Redirect("/Index");
    return Task.CompletedTask;
});

app.Run();