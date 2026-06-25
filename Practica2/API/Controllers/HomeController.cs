using API.Models;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController(IConfiguration _config) : ControllerBase
    {
        [HttpPost("RegistrarClienteAPI")]
        public IActionResult RegistrarClienteAPI(ClienteModel model)
        {

            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var parameters = new DynamicParameters();
            parameters.Add("@Cedula", model.Cedula);
            parameters.Add("@Nombre", model.Nombre);
            parameters.Add("@CorreoElectronico", model.CorreoElectronico);

            var response = context.Execute("SP_RegistrarCliente", parameters);

            if (response >= 0)
                return Ok(response);

            return BadRequest("No se ha registrado su información correctamente, valide el que ya tenga esa identificacion registrada");

        }

        [HttpGet("ConsultarClientesAPI")]
        public IActionResult ConsultarClientesAPI()
        {

            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var response = context.Query<ClienteModel>("SP_ConsultarClientes", commandType: System.Data.CommandType.StoredProcedure).ToList();

            if (response.Any())
                return Ok(response);

            return BadRequest("No se ha registrado su información correctamente, valide el que ya tenga esa identificacion registrada");
        }

        [HttpPost("RegistrarMascotaAPI")]
        public IActionResult RegistrarMascotaAPI(MascotaModel model)
        {

            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var parameters = new DynamicParameters();
            parameters.Add("@Nombre", model.Nombre);
            parameters.Add("@Especie", model.Especie);
            parameters.Add("@Raza", model.Raza);
            parameters.Add("@Peso", model.Peso);
            parameters.Add("@IdCliente", model.IdCliente);

            var response = context.Execute("SP_RegistrarMascota", parameters);

            if (response >= 0)
                return Ok(response);

            return BadRequest("No se ha podido registrar la mascota, valide que no sea la tercera a agregar de la misma especie");

        }

        [HttpGet("ConsultarMascotasAPI")]
        public IActionResult ConsultarMascotasAPI()
        {

            using var context = new SqlConnection(_config["ConnectionStrings:DefaultConnection"]);

            var response = context.Query<ConsultaMascotasModel>("SP_ConsultarMascotas",
                                                                commandType: System.Data.CommandType.StoredProcedure
                                                                ).ToList();

            if (response.Any())
                return Ok(response);

            return BadRequest("No hay mascotas registradas");
        }

    }
}
