using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace ConsumoApiIA_MVC.Models
{
    public class PeliculaDbContext : DbContext
    {  
        // La tabla en la base de datos le voy a llamar PeliculasGuardadas
        public DbSet<Pelicula> PeliculasGuardadas { get; set; }
    }
}