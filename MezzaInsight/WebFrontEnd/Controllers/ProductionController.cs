using Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace WebFrontEnd.Controllers
{
    public class ProductionController : Controller
    {
        private readonly ProductionService service = new ProductionService();
        private readonly LookupsService lookups = new LookupsService();

        // GET: Production
        public ActionResult ManageProduction()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        public ActionResult ProductionByDates()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            ViewBag.StartDate = DateTime.Now;
            ViewBag.EndDate = DateTime.Now;
            return View();
        }

        [HttpPost]
        public ActionResult ProductionByDates(DateTime? startDate, DateTime? endDate)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            ViewBag.StartDate = DateTime.Now;
            ViewBag.EndDate = DateTime.Now;

            if (!startDate.HasValue)
            {
                ViewBag.Msg = "Start Date is required!";
                return View();
            }
            if (startDate.Value > DateTime.Now)
            {
                ViewBag.Msg = "Start Date cannot be in the future!";
                return View();
            }

            if (!endDate.HasValue)
            {
                ViewBag.Msg = "End Date is required!";
                return View();
            }
            if (endDate.Value < startDate.Value)
            {
                ViewBag.Msg = "End Date cannot be before Start Date!";
                return View();
            }

            return View("ProductionByDatesResult", service.GetProductionByDate(startDate, endDate));
        }
    }
}