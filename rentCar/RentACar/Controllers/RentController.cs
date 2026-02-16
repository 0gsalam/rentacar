using RentACar.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace RentACar.Controllers
{
    public class RentController : Controller
    {
        rentacarDBEntities rentacarDB = new rentacarDBEntities();

        // GET: Rent
        public ActionResult Rent(string brand, string color, string coupe, string engine)
        {
            var carExist = rentacarDB.cars
            .Where(car => car.taken == false)
            .Select(car => car.license)
            .ToList();

            var carsQuery = rentacarDB.register
                .Where(item => carExist.Contains(item.license))
                .AsQueryable();

            if (!string.IsNullOrEmpty(brand))
                carsQuery = carsQuery.Where(c => c.brand == brand);

            if (!string.IsNullOrEmpty(color))
                carsQuery = carsQuery.Where(c => c.color == color);

            if (!string.IsNullOrEmpty(coupe))
                carsQuery = carsQuery.Where(c => c.coupe == coupe);

            if (!string.IsNullOrEmpty(engine))
                carsQuery = carsQuery.Where(c => c.engine == engine);

            var cars = carsQuery
                .OrderByDescending(item => item.createdDate)
                .ToList();

            var unrentedCars = cars.Select(car => new UnrentedView
            {
                license = car.license,
                brand = car.brand,
                imageName = car.imageName,
                model = car.model
            }).ToList();

            ViewBag.Brands = rentacarDB.register.Select(c => c.brand).Distinct().ToList();
            ViewBag.Colors = rentacarDB.register.Select(c => c.color).Distinct().ToList();
            ViewBag.Coupes = rentacarDB.register.Select(c => c.coupe).Distinct().ToList();
            ViewBag.Engines = rentacarDB.register.Select(c => c.engine).Distinct().ToList();

            return View(unrentedCars);
        }

        // GET: CarForRent
        public ActionResult CarForRent(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Rent");

            var car = rentacarDB.register.FirstOrDefault(c => c.license == id);
            if (car == null)
                return HttpNotFound();

            var carView = new RentView
            {
                license = car.license,
                brand = car.brand,
                model = car.model,
                color = car.color,
                engine = car.engine,
                coupe = car.coupe,
                price = car.price,
                imageName = car.imageName
            };

            return View(carView);
        }

        // POST: CarForRent
        [HttpPost]
        public ActionResult CarForRent(string License, string FirstName, string LastName, string EGN, DateTime DateFrom, DateTime DateTo)
        {
            // Check if client exists
            var client = rentacarDB.clients.FirstOrDefault(c => c.EGN == EGN);
            if (client == null)
            {
                // Create new client
                client = new clients
                {
                    EGN = EGN,
                    first_name = FirstName,
                    last_name = LastName
                };
                rentacarDB.clients.Add(client);
            }

            // Create new rent entry
            var rentEntry = new rent
            {
                license = License,
                date_rent = DateFrom,
                date_end = DateTo,
                EGN = EGN
            };
            rentacarDB.rent.Add(rentEntry);

            // Update car to taken = true
            var car = rentacarDB.cars.FirstOrDefault(c => c.license == License);
            if (car != null)
            {
                car.taken = true;
            }

            rentacarDB.SaveChanges();

            var car1 = rentacarDB.register
                .OrderByDescending(item => item.createdDate)
                .ToList();

            // Use TempData to show alert on redirect
            TempData["Success"] = "Успешно наехте този автомобил..";

            return RedirectToAction("Rent");
        }


        // GET: Index
        public ActionResult Index()
        {
            return View();
        }
    }
}
