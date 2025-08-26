
1) Crear el proyecto Web API

        dotnet new webapi -n CRUD.Api
        cd CRUD.Api

2) Instalar el conector MySQL
        
        dotnet add package MySql.Data

3) Agregar el modelo

Crea Models/Usuario.cs:

        namespace CRUD.Api.Models
        {
            public class Usuario
            {
                public int Id { get; set; }
                public string Nombre { get; set; } = string.Empty;
                public int Edad { get; set; }
            }
        }

4) Configurar la cadena de conexión

Edita appsettings.json y agrega la sección ConnectionStrings:

        {
        "Logging": { "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" } },
        "AllowedHosts": "*",
        "ConnectionStrings": {
            "MySql": "Server=localhost;Database=mi_base;User ID=mi_usuario;Password=mi_password;SslMode=Preferred;"
        }
        }

Ajusta Server, Database, User ID, Password. Si en local te da error de SSL, prueba SslMode=None;.

5) Asegurar Program.cs (controladores y Swagger)

Program.cs (plantilla mínima típica en .NET 7/8):

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();


6) Crear el controlador GET

Crea Controllers/UsuariosController.cs:

        using Microsoft.AspNetCore.Mvc;
        using MySql.Data.MySqlClient;
        using CRUD.Api.Models;

        namespace CRUD.Api.Controllers
        {
            [ApiController]
            [Route("api/[controller]")]
            public class UsuariosController : ControllerBase
            {
                private readonly string _cs;

                public UsuariosController(IConfiguration config)
                {
                    _cs = config.GetConnectionString("MySql")!;
                }

                [HttpGet]
                public ActionResult<List<Usuario>> GetUsuarios()
                {
                    var usuarios = new List<Usuario>();

                    using var conn = new MySqlConnection(_cs);
                    conn.Open();

                    const string sql = "SELECT Id, Nombre, Edad FROM Usuarios";
                    using var cmd = new MySqlCommand(sql, conn);
                    using var rd = cmd.ExecuteReader();

                    while (rd.Read())
                    {
                        usuarios.Add(new Usuario
                        {
                            Id = rd.GetInt32("Id"),
                            Nombre = rd.GetString("Nombre"),
                            Edad = rd.GetInt32("Edad")
                        });
                    }

                    return Ok(usuarios);
                }
            }
        }


7) (Opcional) Script de tabla para pruebas

Ejecuta esto en MySQL para tener datos:

        CREATE TABLE IF NOT EXISTS Usuarios (
        Id INT AUTO_INCREMENT PRIMARY KEY,
        Nombre VARCHAR(100) NOT NULL,
        Edad INT NOT NULL
        );

        INSERT INTO Usuarios (Nombre, Edad) VALUES
        ('Diego', 25), ('Ana', 30), ('Luis', 27);


8) Ejecutar y probar en Postman

        dotnet run

La consola mostrará algo como:

Now listening on: http://localhost:5087
Now listening on: https://localhost:7123


En Postman:

Método: GET

URL: http://localhost:5087/api/usuarios (usa el puerto que te muestre tu consola)

Deberías ver un JSON con la lista de usuarios.

También puedes probar en Swagger: abre la URL http://localhost:5087/swagger y ejecuta el endpoint desde ahí.

