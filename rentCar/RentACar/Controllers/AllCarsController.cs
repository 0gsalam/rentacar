using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RentACar.Models;
namespace RentACar.Controllers
{
    public class AllCarsController : Controller
    {
        rentacarDBEntities rentacarDB = new rentacarDBEntities();

        public ActionResult AllCars()
        {
            var cars = rentacarDB.register
                .OrderByDescending(c => c.createdDate)
                .Select(c => new CarView
                {
                    License = c.license,
                    Name=c.brand + " " + c.model,
                    Image=c.imageName
                })
                .ToList();

            return View(cars);
        }
    }
}