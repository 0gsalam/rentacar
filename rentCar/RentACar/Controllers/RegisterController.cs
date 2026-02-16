using RentACar.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RentACar.Controllers
{
    public class RegisterController : Controller
    {
        // GET: Register

        rentacarDBEntities rentacarDB = new rentacarDBEntities();

        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(RegisterCarView registerCar)
        {
            var carExist = rentacarDB.register.Any(car => car.license == registerCar.License);

            if (carExist)
            {
                ViewBag.Error = "Тази кола вече е в системата..";
                return View();
            }

            try
            {
                ViewBag.Success = "";

                var carReg = new register
                {
                    license = registerCar.License,
                    brand = registerCar.Brand,
                    imageName = registerCar.ImageName,
                    model = registerCar.Model,
                    price = registerCar.Price,
                    color = registerCar.Color,
                    coupe = registerCar.Coupe,
                    engine = registerCar.Engine,
                    createdDate = DateTime.UtcNow
                };

                rentacarDB.register.Add(carReg);

                var car = new cars
                {
                    license = registerCar.License,
                    taken = false
                };

                rentacarDB.cars.Add(car);

                rentacarDB.SaveChanges();

                ViewBag.Success = "Колата е успешно добавена в системата..";
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    System.Diagnostics.Debug.WriteLine("Entity: " + eve.Entry.Entity.GetType().Name);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine("- Property: " + ve.PropertyName + " Error: " + ve.ErrorMessage);
                    }
                }
                throw;
            }

            return View();
        }
    }
}