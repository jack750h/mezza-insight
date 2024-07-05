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
        private readonly SetupService service = new SetupService();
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
    }
}