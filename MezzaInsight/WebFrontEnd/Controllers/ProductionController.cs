using Microsoft.Reporting.WebForms;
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
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            return View("ProductionByDatesResult", service.GetProductionByDates(startDate, endDate));
        }

        
        public ActionResult ProductionByDatesReport(DateTime? startDate, DateTime? endDate)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");


            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            List<Production> info = service.GetProductionByDates(startDate.Value, endDate.Value);
            ViewBag.Count = info.Count;
            ViewBag.ReportViewer = GenerateProductionByDates(info);

            TempData["ProductionStartDate"] = startDate.Value;
            TempData["ProductionEndDate"] = endDate.Value;

            return View("ProductionByDatesReportGo");
        }

        private ReportViewer GenerateProductionByDates(List<Production> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionByDates.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionInfo", info));

            return reportViewer;
        }

        public ActionResult ProductionByDatesReportGo()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");
            else
            {
                TempData["ProductionStartDate"] = (DateTime)TempData["ProductionStartDate"];
                TempData["ProductionEndDate"] = (DateTime)TempData["ProductionEndDate"];

                return View();
            }
        }
        public ActionResult ProductionByRoomAndDates()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.Devices = service.GetProductionDevices();
            ViewBag.StartDate = DateTime.Now;
            ViewBag.EndDate = DateTime.Now;
            return View();
        }

        [HttpPost]
        public ActionResult ProductionByRoomAndDates(int deviceID, DateTime? startDate, DateTime? endDate)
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
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            return View("ProductionByRoomAndDatesResult", service.GetProductionByRoomAndDates(startDate, endDate, deviceID));
        }
        
    }
}