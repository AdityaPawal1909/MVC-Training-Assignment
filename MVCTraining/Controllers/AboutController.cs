using Microsoft.AspNetCore.Mvc;
using MVCTraining.Models;
using System.Collections.Generic;

namespace MVCTraining.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult History()
        {
            return View();
        }

        public IActionResult Service()
        {
            List<ServiceModel> services = new List<ServiceModel>
            {
                new ServiceModel { Id = 1, Title = "Web Development", Description = "Building modern, responsive websites using ASP.NET Core." },
                new ServiceModel { Id = 2, Title = "Mobile App Development", Description = "Creating cross-platform mobile applications." },
                new ServiceModel { Id = 3, Title = "Cloud Solutions", Description = "Deploying and managing applications on cloud platforms like Azure." },
                new ServiceModel { Id = 4, Title = "UI/UX Design", Description = "Designing intuitive and user-friendly interfaces." },
                new ServiceModel { Id = 5, Title = "Technical Support", Description = "Providing 24/7 support and maintenance for applications." }
            };

            return View(services);
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}
