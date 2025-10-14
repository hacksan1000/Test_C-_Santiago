using Microsoft.EntityFrameworkCore;
using test_C_.Data;

var builder = WebApplication.CreateBuilder(args);

// Config the AppDbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    // ❌ No uses autodetect
    // var serverVersion = ServerVersion.AutoDetect(connectionString);

    // ✅ manually version of the mysql
    var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

    options.UseMySql(connectionString, serverVersion);
});

// Add controllers and views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Verific connnection
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        context.Database.OpenConnection();
        Console.WriteLine("✅ Connection OK");
        context.Database.CloseConnection();
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ Error connecting to DB");
        Console.WriteLine(ex.Message);
        if (ex.InnerException != null)
            Console.WriteLine($"Detail: {ex.InnerException.Message}");
    }
}

// Config pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

//⚙️ 1️⃣ Primero: eliminar cualquier versión vieja
// 
// Ejecuta esto para quitar la versión rota de dotnet-ef:
// 
// dotnet tool uninstall --global dotnet-ef
// 
// 
// Solo mostrará un mensaje si estaba instalada. Si dice que no está, no pasa nada 👍.
// 
// 🧩 2️⃣ Verifica que tu SDK es .NET 9.0
// 
// Ejecuta:
// 
// dotnet --version
// 
// 
// Debe mostrar algo como:
// 
// 9.0.203
// 
// 
// Perfecto, eso confirma que estás en .NET 9 (EF Core 9 también).
// 
// 🔧 3️⃣ Asegúrate de que tu PATH incluya las herramientas globales
// 
// Temporalmente agrega la ruta a tus herramientas de .NET (para evitar el error “.NET not found”):
// 
// export PATH="$PATH:$HOME/.dotnet/tools"
// 
// 
// Si luego te funciona, puedes hacerlo permanente agregando esa línea al final de tu archivo ~/.bashrc o ~/.zshrc.
// 
// 🚀 4️⃣ Instala la versión correcta de dotnet-ef (para .NET 9)
// 
// Ahora sí, ejecuta:
// 
// dotnet tool install --global dotnet-ef --version 9.0.0
// 
// 
// 💡 Si ya salió una actualización menor (por ejemplo 9.0.1 o 9.0.2), puedes usarla también:
// 
// dotnet tool install --global dotnet-ef --version 9.*
// 
// 
// Esto descargará la versión compatible con EF Core 9 y .NET 9.0.
// 
// 🧠 5️⃣ Verifica que se haya instalado correctamente
// dotnet ef --version
// 
// 
// Debería mostrar algo como:
// 
// Entity Framework Core .NET Command-line Tools 9.0.0


//IMPORTANT
//dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.0
// dotnet add package Microsoft.EntityFrameworkCore.Tools --version 9.0.0
// dotnet add package Pomelo.EntityFrameworkCore.MySql --version 9.0.0

// CREATE USER 'root'@'localhost' IDENTIFIED BY '5423';
// GRANT ALL PRIVILEGES ON test_C_local.* TO 'root'@'localhost';
// FLUSH PRIVILEGES;
