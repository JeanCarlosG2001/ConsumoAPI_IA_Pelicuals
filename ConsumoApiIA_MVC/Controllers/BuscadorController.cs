using ConsumoApiIA_MVC.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ConsumoApiIA_MVC.Controllers
{
    public class BuscadorController : Controller
    {
        // 2. CONEXIÓN AL "ÁLBUM" (BASE DE DATOS)
        private PeliculaDbContext db = new PeliculaDbContext();

        // RECETA 1: "Index" (Muestra el formulario de búsqueda)
        public ActionResult Index()
        {
            return View();
        }

        // RECETA 2: "Buscar" (Llama a la API externa)
        public async Task<ActionResult> Buscar(string titulo)
        {
            // Llave
            string miLlave = "b3ad41d5";

            HttpClient cliente = new HttpClient();
            string url = $"https://www.omdbapi.com/?t={titulo}&apikey={miLlave}";

            var respuestaHttp = await cliente.GetAsync(url);
            string respuestaJson = await respuestaHttp.Content.ReadAsStringAsync();

            // 4. Traducimos el JSON a nuestra clase "Pelicula"
            Pelicula peliculaEncontrada = JsonConvert.DeserializeObject<Pelicula>(respuestaJson);

            // 5. Enviamos la película encontrada a la vista "MostrarPelicula"
            return View("MostrarPelicula", peliculaEncontrada);
        }

        // RECETA 3: "Guardar" (Guarda en la base de datos)
        [HttpPost]
        public ActionResult Guardar(Pelicula pelicula)
        {
            // 6. Añade la película al "Álbum"
            db.PeliculasGuardadas.Add(pelicula);

            // 7. Guarda los cambios en la base de datos
            db.SaveChanges();

            // 8. ¡TE MANDA A VER TU ÁLBUM!
            // Te redirige al "Index" de tu "PeliculasController"
            return RedirectToAction("Index", "Peliculas");
        }
    }
}