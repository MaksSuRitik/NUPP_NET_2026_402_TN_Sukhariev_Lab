using Library.Common;
using Library.Infrastructure;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Додаємо кнопку Authorize (Bearer) у Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "Bearer",
        In = ParameterLocation.Header,
        Description = "Вставте accessToken, отриманий після POST /login"
    });
    options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

// База даних, репозиторії та CRUD-сервіси через DI
builder.Services.AddDbContext<LibraryContext>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(DbCrudServiceAsync<>));

// ASP.NET Core Identity з Bearer-токенами та ролями
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<UserModel>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LibraryContext>();

var app = builder.Build();

// Застосування міграцій та створення 3 базових ролей і тестових користувачів
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    db.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserModel>>();

    string[] roles = { "Reader", "Librarian", "Admin" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    await SeedUser(userManager, "reader@library.local", "Reader123!", "Сухарєв Максим", "402TN-01", "Reader");
    await SeedUser(userManager, "librarian@library.local", "Librarian123!", "Коваленко Олена", "LIB-01", "Librarian");
    await SeedUser(userManager, "admin@library.local", "Admin123!", "Адміністратор Бібліотеки", "ADM-01", "Admin");
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

// Вбудовані кінцеві точки Identity (/register, /login, /refresh тощо)
app.MapIdentityApi<UserModel>();
app.MapControllers();

app.Run();

static async Task SeedUser(UserManager<UserModel> userManager, string email, string password, string fullName, string cardNumber, string role)
{
    var user = await userManager.FindByEmailAsync(email);
    if (user == null)
    {
        user = new UserModel
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            CardNumber = cardNumber
        };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
    }
}
