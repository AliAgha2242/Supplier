using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Suppliers.Models;
using System.Runtime.Caching;
using System.Net.Http;
using System.Threading.Tasks;
using Suppliers.Repository.TaminKonandeh;
using Suppliers.Classes;

namespace Suppliers.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private  ITaminKonandeh _taminKonandeh;
        public ActionResult Index()
        {

            return View();
        }

        public ContentResult chart()
        {
            var onlineuser = UserBussiness.GetOnlineUser();

            decimal taminSN = onlineuser.TaminKonandehSN;
            decimal taminkonandeLogin = onlineuser.TaminKonandehLoginSN;
            _taminKonandeh = new TaminKonandehService();
            var chart = _taminKonandeh.GetCharts(taminSN , taminkonandeLogin);
            ViewBag.taminKonandeDs = onlineuser.TaminKonandehDs;
            return Content(chart);
        }
        public ActionResult ResetCache()
        {
            CacheData.SetCache();
            return View();
        }
        [AllowAnonymous]
        public ActionResult About()
        {
            //using (var stringContent = new StringContent("{ \"ApiID\": \"12\" }", System.Text.Encoding.UTF8, "application/json"))
            //using (var client = new HttpClient())
            //{
            //    try
            //    {
            //        var response = await client.PostAsync("http://localhost:6531/api/BarnameHamls");
            //        var result = await response.Content.ReadAsStringAsync();
                    
            //    }
            //    catch (Exception ex)
            //    {
            //        //Console.ForegroundColor = ConsoleColor.Red;
            //        //Console.WriteLine(ex.Message);
            //        //Console.ResetColor();
            //    }
            //}
            ViewBag.Message = "Your application description page.";

            return View();
        }
        [AllowAnonymous]
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        [AllowAnonymous]
        public string Editcell(int OrderID, string RequiredDate , string ShipName , string ShipCity, string Freight)
        {
            return "تغییرات با موفقیت انجام شد.";
        }

        public ActionResult test()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult test2()
        {
            return View();
        }

    }
}