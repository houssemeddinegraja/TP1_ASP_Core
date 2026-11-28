using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Controllers
{
    /*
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

        [Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int? month, int year)
        {
            if (month == null)
            {
                return Content($"Films sortis en {year}");
            }
            return Content($"Films sortis en {month}/{year}");
        }

    }
    */
    [Route("Movie")]
    public class MovieController : Controller
    {
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            Movie movie = new Movie { Id = 1, Name = "Movie 1" };
            List<Movie> movies = new List<Movie>()
            {
                new Movie { Id = 2, Name = "Movie 2" },
                new Movie { Id = 3, Name = "Movie 3" },
                new Movie { Id = 4, Name = "Movie 4" },
            };
            return View(movies);
        }

        [Route("Edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            return Content("Test Id" + id);
        }

        [Route("released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int? month, int year)
        {
            if (month == null)
            {
                return Content($"Films sortis en {year}");
            }
            return Content($"Films sortis en {month}/{year}");
        }
    

        private static readonly List<Customer> customers = new()
        {
            new Customer { Id = 1, Name = "Customer 1" },
            new Customer { Id = 2, Name = "Customer 2" },
            new Customer { Id = 3, Name = "Customer 3" },
        };

        [Route("Customers")]
        public IActionResult Customers()
        {
            var viewModel = new MovieCustomerViewModel
            {
                Movie = new Movie { Id = 1, Name = "Movie 1" },
                Customers = customers
            };
            return View(viewModel);
        }
    }
}