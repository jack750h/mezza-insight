using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebFrontEnd.Controllers
{
    [RoutePrefix("api")]
    public class DataController : ApiController
    {
        private readonly DataService service = new DataService();

        [Route("getRecipes")]
        [HttpGet]
        public IHttpActionResult GetRecipes()
        {
            return Ok(service.GetRecipes());
        }

        [Route("getRecipeIngredients")]
        [HttpGet]
        public IHttpActionResult GetRecipeIngredients()
        {
            return Ok(service.GetRecipeIngredients());
        }

        [Route("getPallets")]
        [HttpGet]
        public IHttpActionResult GetPallets()
        {
            return Ok(service.GetPallets());
        }

        [Route("getPalletLocations")]
        [HttpGet]
        public IHttpActionResult GetPalletLocations()
        {
            return Ok(service.GetPalletLocations());
        }

        [Route("insertConsumption")]
        [HttpPost]
        public IHttpActionResult InsertConsumption([FromBody] Consumption info)
        {
            try
            {
                service.InsertConsumption(info);

                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertPalletLocation")]
        [HttpPost]
        public IHttpActionResult InsertPalletLocation([FromBody] PalletLocation info)
        {
            try
            {
                service.InsertPalletLocation(info);

                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertBatchTracking")]
        [HttpPost]
        public IHttpActionResult InsertBatchTracking([FromBody] BatchTracking info)
        {
            try
            {
                service.InsertBatchTracking(info);

                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
