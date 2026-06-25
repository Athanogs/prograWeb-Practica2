using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using System.Net;
using WEB.Models;

namespace WEB.Controllers
{
    public class HomeController(IHttpClientFactory _http,
                                IConfiguration _config) : Controller
    {
        [HttpGet]
        public IActionResult Principal()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RegistrarCliente()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegistrarCliente(ClienteModel model)
        {
            //Creo el cliente http
            using var client = _http.CreateClient();
            //Obtengo la url del api
            var url = _config["Valores:UrlApi"] + "Home/RegistrarClienteAPI";
            //Envio el modelo al api
            var response = client.PostAsJsonAsync(url, model).Result;

            //Manejo la respeuesta recibida del api
            if (response.StatusCode == HttpStatusCode.OK)
            {
                ViewBag.Mensaje = "Cliente ingresado correctamente";
                return RedirectToAction("Principal", "Home");
            }else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;
                return View();
            }
            throw new Exception("Error al registrar cliente");
        }

        [HttpGet]
        public IActionResult RegistrarMascota()
        {
            CargarClientes();

            return View();
        }

        [HttpPost]
        public IActionResult RegistrarMascota(MascotaModel model)
        {
            using var client = _http.CreateClient();

            var url = _config["Valores:UrlApi"] + "Home/RegistrarMascotaAPI";

            var response = client.PostAsJsonAsync(url, model).Result;

            if (response.StatusCode == HttpStatusCode.OK)
            {
                return RedirectToAction("Principal", "Home");
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;

                CargarClientes();

                return View(model);
            }

            throw new Exception("Error al registrar mascota");
        }

        [HttpGet]
        public IActionResult ConsultarMascotas()
        {
            //Creo el cliente http
            using var client = _http.CreateClient();
            //Obtengo la url del api
            var url = _config["Valores:UrlApi"] + "Home/ConsultarMascotasAPI";
            //Envio el modelo al api
            var response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                var mascotas = response.Content.ReadFromJsonAsync<List<ConsultaMascotasModel>>().Result;

                return View(mascotas);
            }
            else
            {
                return View(new List<MascotaModel>());
            }
        }


        private void CargarClientes()
        {
            using var client = _http.CreateClient();

            var url = _config["Valores:UrlApi"] + "Home/ConsultarClientesAPI";

            var response = client.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Clientes = response.Content
                    .ReadFromJsonAsync<List<ClienteModel>>()
                    .Result;
            }
            else
            {
                ViewBag.Clientes = new List<ClienteModel>();
            }
        }

    }
}
