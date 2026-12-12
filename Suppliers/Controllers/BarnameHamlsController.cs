using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using Suppliers.Models;

namespace Suppliers.Controllers
{
    public class BarnameHamlsController : ApiController
    {
        private SaleHistoryEntities db = new SaleHistoryEntities();

        //// GET: api/BarnameHamls
        //public IQueryable<abBarnamehamlTamin> GetBarnameHaml()
        //{
        //    return db.abBarnamehamlTamin;
        //}

        //// GET: api/BarnameHamls/5
        //[ResponseType(typeof(abBarnamehamlTamin))]
        //public async Task<IHttpActionResult> GetBarnameHaml(int id)
        //{
        //    abBarnamehamlTamin barnameHaml = await db.abBarnamehamlTamin.FindAsync(id);
        //    if (barnameHaml == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(barnameHaml);
        //}

        //// PUT: api/BarnameHamls/5
        //[ResponseType(typeof(void))]
        //public async Task<IHttpActionResult> PutBarnameHaml(int id, abBarnamehamlTamin barnameHaml)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    if (id != barnameHaml.BarnameHamlSN)
        //    {
        //        return BadRequest();
        //    }

        //    db.Entry(barnameHaml).State = EntityState.Modified;

        //    try
        //    {
        //        await db.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!BarnameHamlExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return StatusCode(HttpStatusCode.NoContent);
        //}

        // POST: api/BarnameHamls
        //[ResponseType(typeof(BarnameHaml))]


        [AllowAnonymous]
        [HttpPost]
        [Route("api/BarnameHamls/{ApiID}/{ApiHash}/{OrderNO}/{KalaNO}/{MeghdareKarton}/{MeghdareAdad}/{ErsalDate}")]
        public async Task<string> PostBarnameHaml(decimal  ApiID , string ApiHash, string OrderNO, string KalaNO, int MeghdareKarton, int MeghdareAdad, string ErsalDate)
        {
            var taminkonande = db.wrpTaminKonandehLogin.Where(p => p.TaminKonandehSN == ApiID).FirstOrDefault();

            if (taminkonande != null)
            {
                if (taminkonande.ApiHash != ApiHash)
                {
                    return "Access Denied";
                }
                   
            }
            else
            {
                return "Access Denied";
            }
            abBarnamehamlTamin barnameHaml = new abBarnamehamlTamin();
            barnameHaml.VahedeTejariSN = ApiID;
            barnameHaml.OrderNO = OrderNO;
            barnameHaml.KalaNO = KalaNO;
            barnameHaml.MeghdareKarton = MeghdareKarton;
            barnameHaml.MeghdareAdad = MeghdareAdad;
            barnameHaml.ErsalDate = ErsalDate;
            barnameHaml.SabtDate = DateTime.Now;
            barnameHaml.IsReceive = 0;
            barnameHaml.IsSend =0;
            
            db.abBarnamehamlTamin.Add(barnameHaml);
            await db.SaveChangesAsync();

            return "ثبت با موفقیت انجام شد .";
        }

        ////// DELETE: api/BarnameHamls/5
        ////[ResponseType(typeof(abBarnamehamlTamin))]
        ////public async Task<IHttpActionResult> DeleteBarnameHaml(int id)
        ////{
        ////    abBarnamehamlTamin barnameHaml = await db.abBarnamehamlTamin.FindAsync(id);
        ////    if (barnameHaml == null)
        ////    {
        ////        return NotFound();
        ////    }

        ////    db.abBarnamehamlTamin.Remove(barnameHaml);
        ////    await db.SaveChangesAsync();

        ////    return Ok(barnameHaml);
        ////}

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool BarnameHamlExists(int id)
        {
            return db.abBarnamehamlTamin.Count(e => e.BarnameHamlSN == id) > 0;
        }
    }
}