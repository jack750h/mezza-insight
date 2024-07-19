using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class InventoryController : Controller
    {
        private readonly InventoryService service = new InventoryService();

        public ActionResult ManageInventory()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetInventory());
        }
    }
}