using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TP1_ASP_Core.Models;

namespace TP1_ASP_Core.Controllers
{
    public class MovieController : Controller
    {
        // GET: /<controller>/
        public IActionResult Index()
        {
            Movie movie = new Movie {Id = 1, Name = "Movie 1"};
            List<Movie> movies = new List<Movie>()
            { new Movie { Id=2, Name="Movie 2" },
              new Movie { Id=3, Name="Movie 3" },
              new Movie { Id=4, Name="Movie 4" }, 
            };
            return View(movies);
        }

        public IActionResult Edit(int id)
        {
            return Content("Test Id" + id);
        }

        [Route("Movie/released/{year}/{month}")]
        public IActionResult ByRelease(int month, int year)
        {
            return Content($"Movies released in {month}/{year}");
        }
    }
}
