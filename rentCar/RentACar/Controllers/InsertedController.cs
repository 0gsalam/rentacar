using RentACar.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Mvc;

namespace RentACar.Controllers
{
    public class InsertedController : Controller
    {
        rentacarDBEntities rentacarDB = new rentacarDBEntities();

        // GET: Inserted
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Inserted(string carId)
        {
            var carView = rentacarDB.register.FirstOrDefault(car => car.license == carId);
            Session["Image"] = carView.imageName;
            Session["Brand"] = carView.brand;
            Session["Engine"] = carView.engine;
            Session["Coupe"] = carView.coupe;
            Session["Model"] = carView.model;
            Session["Color"] = carView.color;

            // Default date values
            var defaultRent = new DateTime(2025, 01, 01);
            var defaultEnd = new DateTime(2025, 01, 01);

            // Get the rent record for this car
            var rentRecord = rentacarDB.rent.FirstOrDefault(r => r.license == carId);

            // If rentRecord is null → use defaults
            DateTime dateFrom = rentRecord?.date_rent ?? defaultRent;
            DateTime dateTo = rentRecord?.date_end ?? defaultEnd;


            ClientInfo info;

            if (rentRecord != null)
            {
                var client = rentacarDB.clients.FirstOrDefault(c => c.EGN == rentRecord.EGN);

                //Price
                double calPrice = double.Parse(carView.price.ToString());
                int days = (dateTo - dateFrom).Days;
                double price = calPrice * days;

                info = new ClientInfo
                {
                    first_name = client.first_name,
                    last_name = client.last_name,
                    date_rent = dateFrom,
                    date_end = dateTo,
                    Days = days,
                    Price = calPrice,
                    PricePD = price,
                    check = true,
                    License = carId,
                };
            }
            else
            {
                // Car is not rented → show John Doe + default dates
                info = new ClientInfo
                {
                    first_name = "Delyan",
                    last_name = "Peevski",
                    date_rent = defaultRent,
                    date_end = defaultEnd,
                    check = false,
                    License = carId,
                };
            }

            return View(info);
        }
    }
}