
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Grupo12.Models;
using Grupo12.Data;
using Microsoft.AspNetCore.Authorization;

namespace apicondb.controllers
{//agrupacion de tablas con relacion a controller
    [Authorize]//estoy ay que tener en cuenta que solo se una para usuarios validos como token
    [ApiController]//indicacion de api controller aqui se maneja los empoit
    [Route("api/[controller]")]//aqui tenemos la ruta, siendo controller un valor remplazable con estudiantes en la clase

    public class EquipoController : ControllerBase
    {//aqui se utiliza una funcion de herencia de clase donde estudiatecontroller herdad a controller

        private readonly IConfiguration _configuration;//aqui accedemos a las cadenas de conexion de appsetting
        private readonly DbHelper _dbHelper;

        public EquipoController(IConfiguration configuration)//aqui se configura para el acceso de sql con una asignacion entre configuration
        {
            _configuration = configuration;
            _dbHelper = new DbHelper(configuration);//
           
        }

        [HttpGet("ping")]
            public IActionResult ping()
            {
                return Ok(new { mensaje = "API funcionando correctamente" });
            }

        [HttpGet]//para consultar los datos
        public IActionResult get()//devuelve una respuesta 
        {
            string query = "select * from Equipo";// obtenemos una consulta

            List<Equipo> equipo = new();
            DataTable table = new DataTable();//damos una tabla para guardar datos 

            string sqlDataSource = _configuration.GetConnectionString("DefaultConnection")!;//obtenemos una la cadena para la conexion del appsettings

            using (SqlConnection conn = new(sqlDataSource))//creamos la conexion  con la cadena de ocnexion y el using es para cerrar la conexion automaticamente
            {
                conn.Open();
                using (SqlCommand cmd = new(query, conn))//aqui obtenermos una creaccion de consulta y conexion
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        equipo.Add(new Equipo
                        {
                            id = reader.GetInt32(reader.GetOrdinal("Id")),
                            nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            apellido = reader.GetString(reader.GetOrdinal("Apellido")),
                            FechaCreacion = DateOnly.FromDateTime(reader.GetDateTime("FechaCreacion")),
                            cantidad_jugadores = reader.GetInt32(reader.GetOrdinal("cantidad_jugadores"))
                        });

                    }
                }

            }
             return Ok(equipo);//aqui ya se devuelve los datos  como un json  con la eticion get
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Equipo>> GetById(int id)
        {
            var equipo = await _dbHelper.GetEquipoAsync(id);
            if (equipo == null) return NotFound();
            return Ok(equipo);
        }


        [HttpPost]
        public async Task<ActionResult> Create(Equipo equipo)
        {
            var id = await  _dbHelper.CreateEquipoAsync(equipo);
            return CreatedAtAction(nameof(get), new { id }, equipo);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, Equipo equipo)
        {
            var ok = await   _dbHelper.UpdateEquipoAsync(id, equipo);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var ok = await   _dbHelper.DeleteEquipoAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }   
}