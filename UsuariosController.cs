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

            const string sql = "SELECT Id, Nombre, Edad FROM usuario";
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
