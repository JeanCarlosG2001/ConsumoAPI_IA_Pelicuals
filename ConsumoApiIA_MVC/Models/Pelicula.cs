using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace ConsumoApiIA_MVC.Models
{
    public class Pelicula
    {
        [Key]
        [JsonProperty("imdbID")]
        public string imdbID { get; set; } 


    
        [JsonProperty("Title")]
        public string Titulo { get; set; } 



        [JsonProperty("Year")]
        public string Anio { get; set; } 


 
        [JsonProperty("Poster")]
        public string Poster { get; set; }
    }
}