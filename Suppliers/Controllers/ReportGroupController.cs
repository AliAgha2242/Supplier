using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Suppliers.Models;
using Suppliers.Classes;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using System.Web.Caching;
using System.Globalization;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI;
using Suppliers.Repository.Foroosh;
using Suppliers.Common;
using Suppliers.Repository.TaminKonandeh;
using Suppliers.Repository.VahedTejari;
using Suppliers.Repository.Kala;

using Suppliers.ModelViews;

namespace Suppliers.Controllers
{
    public class ReportGroupController : Controller
    {
        //SaleHistoryEntities db = new SaleHistoryEntities();
        ITaminKonandeh taminKonandeh;
        IVahedTejari vahedTejari;
        IForoosh foroosh;
        IKala kala;

        //------------------Shared ----------------------------------------------------
        public ActionResult GetKala(string TaminkonandehList, bool byKalaNO)
        {
            kala = new KalaService();
            if (TaminkonandehList == "null") { TaminkonandehList = null; }
            var onlineuser = UserBussiness.GetOnlineUser();
            List<decimal> UserTaminKonandehList = new List<decimal>();
            if (TaminkonandehList != null && TaminkonandehList != "")
            {
                var Kala = kala.getKalaTaminkonandehDropDown(TaminkonandehList, byKalaNO);
                return Json(Kala, JsonRequestBehavior.AllowGet);
            }
            else
            {
                if (onlineuser.TaminKonandehSN == 111.111M || onlineuser.TaminKonandehSN == 555.555M)
                {
                    var Kala = kala.getKalaTaminkonandehDropDown("", byKalaNO);
                    return Json(Kala, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN).ToList();
                    if (Taminkonandeh.Count == 1)
                    {
                        var taminkonandesn = Taminkonandeh.FirstOrDefault().TaminKonandehSN;
                        var Kala = kala.getKalaTaminkonandehDropDown(taminkonandesn.ToString(), byKalaNO);
                        return Json(Kala, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        var tamikonandehs = string.Empty;
                        foreach (var item in Taminkonandeh)
                        {
                            tamikonandehs += item.TaminKonandehSN + ",";
                        }
                        tamikonandehs = tamikonandehs.Substring(0, tamikonandehs.Length - 1);
                        var Kala = kala.getKalaTaminkonandehDropDown(tamikonandehs, byKalaNO);

                        return Json(Kala, JsonRequestBehavior.AllowGet);
                    }
                }
            }


        }
        [HttpPost]
        public ActionResult ExportToExcel1(string contentType, string base64, string fileName)
        {
            var fileContents = Convert.FromBase64String(base64);

            return File(fileContents, contentType, fileName);

        }
        public ActionResult ExportToExcel(string contentType, string base64, string fileName)
        {
            var fileContents = Convert.FromBase64String(base64);

            return File(fileContents, contentType, fileName);

        }

        //------------------ForooshMojoodiShoab ----------------------------------------------------

        public ActionResult ForooshMojoodiShoab()
        {

            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش و موجودی شعب");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshMojoodiShoab"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.TaminKonandeh = TaminKonandeh;

            return View();
        }
        public ActionResult ForooshMojoodiShoab_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, bool forExcel)
        {
            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش فروش و موجودی شعب # TaminKonandehSNs : {TaminKonandehSNs}");

            if (TaminKonandehSNs == null || TaminKonandehSNs == "" || TaminKonandehSNs == "null")
            {
                TaminKonandehSNs = "";
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    taminKonandeh = new TaminKonandehService();
                    var TaminKonandegan = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null);
                    foreach (var item in TaminKonandegan)
                    {
                        TaminKonandehSNs = TaminKonandehSNs + item.TaminKonandehSN.ToString() + ',';
                    }
                }

            }
            taminKonandeh = new TaminKonandehService();
            var q = taminKonandeh.getAmalkardeShoabTaminKonandehKhas(TaminKonandehSNs, onlineuser.VahedeTejariSN, onlineuser.TaminKonandehLoginSN, forExcel)
                ;

            return Json(q.ToDataSourceResult(request));
        }

        //------------------ForooshMojoodiKala ----------------------------------------------------

        public ActionResult ForooshMojoodiKala()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش و موجودی کالا");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshMojoodiKala"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.Default = TaminKonandeh.FirstOrDefault();
            return View();
        }
        public ActionResult ForooshMojoodiKala_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string KalaSNs, int? RefreshSession, bool isForExel)
        {
            if (TaminKonandehSNs == "null") { TaminKonandehSNs = null; }
            if (KalaSNs == "null") { KalaSNs = null; }

            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش فروش و موجودی کالا # TaminKonandehSNs : {TaminKonandehSNs} | KalaSNs :{KalaSNs} ");
            if (TaminKonandehSNs == null || TaminKonandehSNs == "" || TaminKonandehSNs == "null")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }
            foroosh = new ForooshService();
            if (RefreshSession == null && !isForExel)
            {
                return Json(null);
            }
            var q = foroosh.getForooshMojoodiKala(TaminKonandehSNs, KalaSNs, onlineuser.TaminKonandehLoginSN, isForExel).OrderBy(p => p.KalaDs);

            return Json(q.ToDataSourceResult(request));
        }

        //------------------ForooshMojoodiKalaShoab ----------------------------------------------------

        public ActionResult ForooshMojoodiKalaShoab()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش و موجودی کالایی شعب");
            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshMojoodiKalaShoab"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.defaultTamin = TaminKonandeh.FirstOrDefault();
            vahedTejari = new VahedTejariServices();
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(a => a.VahedeTejariSN);

            return View();
        }
        public ActionResult ForooshMojoodiKalaShoab_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string KalaSNs, string VahedeTejariSNs, int? RefreshSession, bool isForExel)

        {
            if (TaminKonandehSNs == "null") { TaminKonandehSNs = null; }
            if (KalaSNs == "null") { KalaSNs = null; }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = null; }

            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش فروش و موجودی کالایی شعب # TaminKonandehSNs:{TaminKonandehSNs} | KalaSNs:{KalaSNs} | VahedeTejariSNs :{VahedeTejariSNs}");
            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN).ToList();
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }
            if (RefreshSession == null)
            {
                return Json(null);
            }
            foroosh = new ForooshService();
            var q = foroosh.getForooshMojoodiKalaShoab(TaminKonandehSNs, VahedeTejariSNs, KalaSNs, onlineuser.TaminKonandehLoginSN, isForExel)
                .OrderBy(d => d.KalaNo);

            return Json(q.ToDataSourceResult(request));
        }


        //------------------ForooshMojoodiKalaShoabMahanehNew ----------------------------------------------------

        public ActionResult ForooshMojoodiKalaShoabMahanehNew()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش و موجودی کالایی شعب ماهانه");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshMojoodiKalaShoabMahanehNew"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            vahedTejari = new VahedTejariServices();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.firstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            ViewBag.Sal = vahedTejari.getSal().OrderByDescending(a => a.SalCode);
            ViewBag.Mah = vahedTejari.getMah().OrderBy(a => a.MahCode);
            ViewBag.currentSal = DateTime.Now.getCurrentShamsiSal();
            ViewBag.currentMah = DateTime.Now.getCurrentShamsiMah();
            return View();
        }

        //[OutputCache(Duration = 530, VaryByCustom = "TaminKonandehSNs;VahedeTejariSNs;Sals;Mahs;Type;RefreshSession")]
        public ActionResult ForooshMojoodiKalaShoabMahanehNew_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string VahedeTejariSNs, string Sals, string Mahs, int? Type, int? RefreshSession)
        {
            if (RefreshSession == null)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }


            if (TaminKonandehSNs == "null") { TaminKonandehSNs = null; }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = null; }
            if (Sals == "null") { Sals = null; }
            if (Mahs == "null") { Mahs = null; }
            if (Type == null) { Type = 0; }

            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش فروش و موجودی کالایی شعب ماهانه # TaminKonandehSNs:{TaminKonandehSNs} |Sals:{Sals} | Mahs:{Mahs} | Type:{Type.GetValueOrDefault()}");
            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN).ToList();
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }
            foroosh = new ForooshService();
            var data = foroosh.getForooshMojoodiKalaShoabMahanehNew(TaminKonandehSNs, Sals, Mahs, VahedeTejariSNs, null, Type);
            foroosh.listByCalculatedeSum(ref data);
            return Json(data.OrderByDescending(a => a.Mojudi).OrderByDescending(d => d.IsSumRow).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        // ------------------ AmalkardeKalaeeyMoshtariyan ----------------------------------------------------

        public ActionResult AmalkardeKalaeeyMoshtariyan()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش عملکرد کالایی مشتریان");
            vahedTejari = new VahedTejariServices();
            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "AmalkardeKalaeeyMoshtariyan"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.Shoab = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            ViewBag.NoeAsnaf = vahedTejari.getNoeAsnaf();
            ViewBag.Sal = vahedTejari.getSal().OrderByDescending(p => p.SalCode);
            ViewBag.Mah = vahedTejari.getMah().OrderBy(p => p.MahCode);
            ViewBag.currentMah = DateTime.Now.getCurrentShamsiMah();
            ViewBag.currentSal = DateTime.Now.getCurrentShamsiSal();
            return View();
        }

        //[OutputCache(Duration = 530, VaryByCustom = "TaminKonandehSNs;VahedeTejariSNs;Sals;Mahs;Type;RefreshSession")]
        public ActionResult AmalkardeKalaeeyMoshtariyan_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string VahedeTejariSNs, string Sals, string Mahs, string NoeAsnafSNs, string KalaNOs, int? RefreshSession)
        {
            if (Sals == "null" || Mahs == "null")
            {
                return Json(null);
            }
            if (KalaNOs == "null") KalaNOs = "";
            var onlineuser = UserBussiness.GetOnlineUser();
            if (onlineuser.TaminKonandehSN == 111.111M && onlineuser.TaminKonandehSN == 555.555M)
            {
                if (RefreshSession == null)
                {
                    return Json(null);
                }
            }


            if (TaminKonandehSNs == "null")
            {
                //TaminKonandehSNs = "";
                return Json(null);
            }
            if (VahedeTejariSNs == "null")
            {
                if (RefreshSession == null)
                {
                    VahedeTejariSNs = "34.935";
                }
                else
                {
                    VahedeTejariSNs = "";
                }

            }
            if (Sals == "null")
            {
                if (RefreshSession == null)
                {
                    Sals = "98";
                }
                else
                {
                    Sals = "";

                }

            }
            if (Mahs == "null")
            {
                if (RefreshSession == null)
                {
                    Mahs = "1";
                }
                else
                {
                    Mahs = "";
                }

            }
            if (NoeAsnafSNs == "null") { NoeAsnafSNs = ""; }
            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش عملکرد کالایی مشتریان # TaminKonandehSNs:{TaminKonandehSNs}|VahedeTejariSNs:{VahedeTejariSNs}|Sals:{Sals}|Mahs:{Mahs}|NoeAsnafSNs:{NoeAsnafSNs}|KalaNOs:{KalaNOs}");
            if (RefreshSession == null)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
            vahedTejari = new VahedTejariServices();
            var data = vahedTejari.GetAmalkardeKalayeeMoshtarianMahaneh(TaminKonandehSNs, VahedeTejariSNs, Sals, Mahs, NoeAsnafSNs, KalaNOs);

            if (data == null)
                return Json(null, JsonRequestBehavior.AllowGet);
            try
            {
                return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }

        }
        public List<Suppliers.ModelViews.AmalkardeKalayeeMoshtarian_VM> GetData(string TaminKonandehSNs, string VahedeTejariSNs, string Sals, string Mahs, string NoeAsnafSNs, int? RefreshSession)
        {
            if (TaminKonandehSNs == "null") { TaminKonandehSNs = null; }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = null; }
            if (Sals == "null") { Sals = null; }
            if (Mahs == "null") { Mahs = null; }
            if (NoeAsnafSNs == "null") { NoeAsnafSNs = null; }
            var onlineuser = UserBussiness.GetOnlineUser();
            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }

            foroosh = new ForooshService();
            vahedTejari = new VahedTejariServices();
            var data = vahedTejari.GetAmalkardeKalayeeMoshtarianMahaneh(TaminKonandehSNs, VahedeTejariSNs, Sals, Mahs, NoeAsnafSNs, "");
            return data.ToList();
        }
        public ActionResult ExportToExcel2(string TaminKonandehSNs, string VahedeTejariSNs, string Sals, string Mahs, string NoeAsnafSNs, string KalaNOs, int? RefreshSession)
        {
            var gv = new GridView();
            //gv.DataSource = GetData(TaminKonandehSNs, VahedeTejariSNs, Sals, Mahs, NoeAsnafSNs, RefreshSession).Select(p => new { فروشگاه = p.ShopName, تاریخ = p.Tarikh, شعبه = p.VahedeTejariDs, شهر = p.city, صنف = p.AsnafDs, نوع_اصناف = p.NoeAsnafDs, مشتری = p.MoshtariDs, کدمشتری = p.Moshtarino, p.GLN, منطقه = p.Mantagheh, کد_محصول = p.Kalano, نام_محصول = p.Kalads, تعداد_در_کارتن = p.LastTedadAjza, تعداد_فروش_خالص = p.TedadeForusheKhales, ریال_فروش_خالص = p.ForusheKhales });
            vahedTejari = new VahedTejariServices();
            var data = vahedTejari.GetAmalkardeKalayeeMoshtarianMahaneh(TaminKonandehSNs, VahedeTejariSNs, Sals, Mahs, NoeAsnafSNs, KalaNOs);
            if (data.Count > 1)
            {
                data = data.Where(s => s.IsSumRow == false).ToList();
            }
            gv.DataSource = data.Select(p => new
            {
                فروشگاه = p.ShopName,
                تاریخ = p.Tarikh.GetValueOrDefault()
                ,
                شعبه = p.VahedeTejariDs,
                شهر = p.city,
                صنف = p.AsnafDs,
                نوع_اصناف = p.NoeAsnafDs,
                مشتری = p.MoshtariDs
                ,
                کدمشتری = p.Moshtarino,
                p.GLN,
                منطقه = p.Mantagheh,
                کد_محصول = p.Kalano,
                نام_محصول = p.Kalads
                ,
                تعداد_در_کارتن = p.LastTedadAjza.GetValueOrDefault(),
                تعداد_فروش_خالص = p.TedadeForusheKhales.GetValueOrDefault()
                ,
                ریال_فروش_خالص = p.ForusheKhales.GetValueOrDefault()
            });
            gv.DataBind();

            StringWriter objStringWriter = new StringWriter();
            HtmlTextWriter objHtmlTextWriter = new HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);

            HttpContext.Response.AddHeader("Content-Type", "application/ms-excel");
            HttpContext.Response.AddHeader("Content-Disposition", String.Format("{0}; filename=AmalkardKalayeeMoshtarianMahaneh.xls; size={1}",
                false ? "inline" : "attachment", 100000));
            HttpContext.Response.Output.Write(objStringWriter.ToString());
            HttpContext.Response.End();
            return View();
        }


        //------------------ZamaneBeroozResani ----------------------------------------------------
        public ActionResult ZamaneBeroozResani()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش زمان به روز رسانی");
            return View();
        }
        public ActionResult ZamaneBeroozResani_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs)
        {
            vahedTejari = new VahedTejariServices();
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش زمان به روز رسانی # TaminKonandehSNs:{TaminKonandehSNs}");
            var data = vahedTejari.getBeroozRasani();
            return Json(data.ToDataSourceResult(request));

        }
        [HttpPost]
        public ActionResult ZamaneBeroozResani_Excel(string contentType, string base64, string fileName)
        {
            var fileContents = Convert.FromBase64String(base64);

            return File(fileContents, contentType, fileName);
        }


        //------------------RavandForooshNew ----------------------------------------------------

        public ActionResult RavandForooshNew()

        {
            vahedTejari = new VahedTejariServices();
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش روند فروش");
            taminKonandeh = new TaminKonandehService();
            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "RavandForooshNew"))
            {
                return View("NoAccess");
            }
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.firstDayOfMonth = Utils.getFirstDayOfMonthShamsi().AddSlashToDateString().convertPersianDateToMilady();

            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            if (onlineuser != null && onlineuser.UserName == Suppliers.Classes.UserBussiness.ISUserByRole(onlineuser.UserName, 10))

                ViewBag.ShowJayezeColumn = 1;
            else
                ViewBag.ShowJayezeColumn = 0;
            
            if (onlineuser != null && onlineuser.UserName == Suppliers.Classes.UserBussiness.ISUserByRole(onlineuser.UserName, 12))

                ViewBag.ShowMojudiRoozColumn = 1;
            else
                ViewBag.ShowMojudiRoozColumn = 0;

            return View();
        }
        public ActionResult RavandForooshNew_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, string StartDate, string EndDate, int? TypeShobe, int? TypeRooz, int? FactorDateIsChecked, int? RefreshSession)
        {

            if (TaminKonandehSNs == "null") { return null; }
            if (KalaSNs == "null") { KalaSNs = ""; }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = ""; }

            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.
                FillLogEvents(onlineuser.UserName
                , $"اجرای گزارش روند فروش # TaminKonandehSNs:{TaminKonandehSNs}|VahedeTejariSNs:{VahedeTejariSNs}|KalaSNs:{KalaSNs}|StartDate:{StartDate}|EndDate:{EndDate}|TypeShobe:{TypeShobe.GetValueOrDefault()}|TypeRooz:{TypeRooz.GetValueOrDefault()}|FactorDateIsChecked:{FactorDateIsChecked.GetValueOrDefault()}");
            // "برای وضعیت در سطح شرکت شعبه نباید فیلتر شود"            
            if (TypeShobe == 0 && VahedeTejariSNs != "" && VahedeTejariSNs != null)
            {
                return null;
            }

            if (StartDate == null || StartDate == "")
            {
                DateTime SD = DateTime.Now.AddDays(-30);
                StartDate = Utils.getShamsiDate(SD);
            }

            if (EndDate == null || EndDate == "")
            {

                EndDate = Utils.getShamsiDate(DateTime.Now);
            }

            if (TypeShobe == null)
            {
                TypeShobe = 1;
            }

            if (TypeRooz == null)
            {
                TypeRooz = 1;
            }

            string NormalStartDate = Utils.getDateWithoutslash(StartDate);
            string NormalEndDate = Utils.getDateWithoutslash(EndDate);


            if (TypeShobe == 1)
                ViewBag.ShowShobe = 0;
            else
                ViewBag.ShowShobe = 1;

            if (RefreshSession == null)
            {
                return Json(null);
            }

            Suppliers.Repository.Foroosh.IRavandForoosh ravandForoosh;
            ravandForoosh = new RavandForooshService();
            var result = ravandForoosh._GetRavandeForoosh(TaminKonandehSNs, VahedeTejariSNs
                , KalaSNs, NormalStartDate, NormalEndDate, TypeShobe, TypeRooz, FactorDateIsChecked);

            return Json(result.ToDataSourceResult(request));

        }


        //------------------ForooshMojodi_Codegeneric ----------------------------------------------------
        public ActionResult ForooshMojodi_Codegeneric()

        {
            Session["TaminKonandehSNs"] = null;
            Session["VahedeTejariSNs"] = null;
            Session["KalaSNs"] = null;
            Session["TypeShobe"] = null;
            Session["TypeMojoodi"] = null;
            Session["FirstLoad"] = 1;
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش و موجودی دارو با کد ژنریک");
            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshMojodi_Codegeneric"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            vahedTejari = new VahedTejariServices();
            var TaminKonandeh = taminKonandeh.GetTaminKonandeh_Darooe_VM(onlineuser.TaminKonandehSN, null)
                .OrderBy(p => p.TaminKonandehSN);

            ViewBag.FirstTaminkonandeh = TaminKonandeh.FirstOrDefault(a => a.TaminKonandehSN != 0M);
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.vahedtejari = vahedTejari.getVahedTejariGhasemforDropDown();
            return View();
        }

        public ActionResult ForooshMojodi_Codegeneric_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, int? TypeShobe, int? TypeMojoodi, int? RefreshSession)
        {

            if (TaminKonandehSNs == "null")
            {
                return Json(null);
            }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = null; }

            int firstload = (int)Session["FirstLoad"];
            if (RefreshSession == 1)
            {
                //Session["TaminKonandehSNs"] = null;
                Session["VahedeTejariSNs"] = null;
                Session["KalaSNs"] = null;
                Session["TypeShobe"] = null;
                Session["TypeMojoodi"] = null;
                Session["FirstLoad"] = 2;
            }
            if (TaminKonandehSNs != null && TaminKonandehSNs != "" && TaminKonandehSNs != "0.000") { Session["TaminKonandehSNs"] = TaminKonandehSNs; }
            if (VahedeTejariSNs != null && VahedeTejariSNs != "") { Session["VahedeTejariSNs"] = VahedeTejariSNs; }
            if (KalaSNs != null && KalaSNs != "") { Session["KalaSNs"] = KalaSNs; }
            if (TypeShobe != null) { Session["TypeShobe"] = TypeShobe; }
            if (TypeMojoodi != null) { Session["TypeMojoodi"] = TypeMojoodi; }
            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش فروش و موجودی دارو با کد ژنریک # TaminKonandehSNs:{TaminKonandehSNs}|VahedeTejariSNs:{VahedeTejariSNs}|KalaSNs:{KalaSNs}|TypeShobe:{TypeShobe.GetValueOrDefault()}|TypeMojoodi:{TypeMojoodi.GetValueOrDefault()}");
            if (TaminKonandehSNs == null || TaminKonandehSNs == "" || TaminKonandehSNs == "0.000")
            {

                if (Session["TaminKonandehSNs"] == null)
                {
                    taminKonandeh = new TaminKonandehService();
                    var FirstTaminkonandeh = taminKonandeh.GetTaminKonandeh_Darooe_VM(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN).FirstOrDefault();
                    TaminKonandehSNs = FirstTaminkonandeh.TaminKonandehSN.ToString();
                }
                else
                {
                    TaminKonandehSNs = (string)Session["TaminKonandehSNs"];
                }
            }

            if (VahedeTejariSNs == null || VahedeTejariSNs == "")
            {
                if (Session["VahedeTejariSNs"] == null)
                {
                    vahedTejari = new VahedTejariServices();
                    var ghasemBranchs = vahedTejari.getVahedTejariGhasemforDropDown();
                    foreach (var item2 in ghasemBranchs)
                    {
                        VahedeTejariSNs = VahedeTejariSNs + item2.VahedeTejariSN.ToString() + ',';
                    }
                }
                else
                {
                    VahedeTejariSNs = (string)Session["VahedeTejariSNs"];
                }
            }

            if (KalaSNs == null || KalaSNs == "")
            {
                if (Session["KalaSNs"] == null)
                {
                    KalaSNs = "";
                }
                else
                {
                    KalaSNs = (string)Session["KalaSNs"];
                }
            }

            if (TypeShobe == null)
            {
                if (Session["TypeShobe"] == null)
                {
                    TypeShobe = 0;
                }
                else
                {
                    TypeShobe = (int)Session["TypeShobe"];
                }
            }


            if (TypeMojoodi == null)
            {
                if (Session["TypeMojoodi"] == null)
                {
                    TypeMojoodi = 0;
                }
                else
                {
                    TypeMojoodi = (int)Session["TypeMojoodi"];
                }
            }


            if (RefreshSession != null || firstload != 1)
            {
                IForoosh foroosh = new ForooshService();
                var result = foroosh.GetForooshMojodi_Codegeneric(TaminKonandehSNs, VahedeTejariSNs
                    , KalaSNs, TypeShobe.GetValueOrDefault(), TypeMojoodi.GetValueOrDefault());

                return Json(result.ToDataSourceResult(request));
            }
            else
            { return Json(null); }
        }

        [HttpPost]
        public ActionResult ForooshMojodi_Codegeneric_Excel(string contentType, string base64, string fileName)
        {
            var fileContents = Convert.FromBase64String(base64);

            return File(fileContents, contentType, fileName);
        }

        public ActionResult ForooshMojodi_Codegeneric_TaminKonandeh()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            //Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "اجرای گزارش فروش و موجودی دارو با کد ژنریک");
            taminKonandeh = new TaminKonandehService();
            var TaminKonandeh = taminKonandeh.GetTaminKonandeh_Darooe_VM(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
            return Json(TaminKonandeh, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ForooshMojodi_Codegeneric_VahedeTejari()
        {
            vahedTejari = new VahedTejariServices();
            var Shoab = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            return Json(Shoab, JsonRequestBehavior.AllowGet);
        }


        //------------------MojoodiTaminkonandeganParsdaroo ----------------------------------------------------
        public ActionResult MojoodiTaminkonandeganParsdaroo()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش موجودی مواد اولیه پارس دارو");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "MojoodiTaminkonandeganParsdaroo"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
            ViewBag.TaminKonandeh = TaminKonandeh;
            return View();
        }
        public ActionResult MojoodiTaminkonandeganParsdaroo_Read([DataSourceRequest] DataSourceRequest request)
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "اجرای گزارش موجودی مواد اولیه پارس دارو");
            taminKonandeh = new TaminKonandehService();
            var q = taminKonandeh.getMojoodiParsDaroo_VM();
            return Json(q.ToDataSourceResult(request));
        }

        //------------------VazyateEnghezayeKala-----------------------------------------------------------------

        public ActionResult VazyateEnghezayeKala()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش وضعیت انقضای کالا");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "VazyateEnghezayeKala"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            vahedTejari = new VahedTejariServices();
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            return View();
        }
        public ActionResult VazyateEnghezayeKala_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string KalaSNs, string VahedeTejariSNs, int? RefreshSession)

        {
            if (TaminKonandehSNs == "null")
            {
                return Json(null);
            }
            if (KalaSNs == "null") { KalaSNs = null; }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = null; }

            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش وضعیت انقضای کالا # TaminKonandehSNs:{TaminKonandehSNs}|KalaSNs:{KalaSNs}|VahedeTejariSNs:{VahedeTejariSNs}");
            taminKonandeh = new TaminKonandehService();
            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN).ToList();
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }
            var data = taminKonandeh.getKalaMojoodiEnghezaDate(TaminKonandehSNs, KalaSNs, VahedeTejariSNs);
            return Json(data.ToDataSourceResult(request));

        }


        //------------------rpForooshPakhshKala ----------------------------------------------------

        public ActionResult ForooshPakhshKala()

        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش کالا در شعب با تاریخ پخش");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshPakhshKala"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            vahedTejari = new VahedTejariServices();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            return View();
        }
        public ActionResult ForooshPakhshKala_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string VahedeTejariSNs, string KalaSNs, string Startdate, string Enddate, int? RefreshSession)
        {
            if (TaminKonandehSNs == "null") { TaminKonandehSNs = ""; }
            if (KalaSNs == "null") { KalaSNs = ""; }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = ""; }



            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "اجرای گزارش فروش کالا در شعب با تاریخ پخش");
            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M && RefreshSession == null)
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }


            if (Startdate == null || Startdate == "")
            {
                DateTime SD = DateTime.Now.AddDays(-30);

                Startdate = Utils.getShamsiDate(SD);
            }

            if (Enddate == null || Enddate == "")
            {

                Enddate = Utils.getShamsiDate(DateTime.Now);
            }



            string NormalStartDate = Utils.getDateWithoutslash(Startdate);
            string NormalEndDate = Utils.getDateWithoutslash(Enddate);

            if (RefreshSession != null || TaminKonandehSNs != "")
            {

                foroosh = new ForooshService();
                var data = foroosh.getForooshPakhshKala(TaminKonandehSNs, VahedeTejariSNs, KalaSNs, NormalStartDate, NormalEndDate);
                return Json(data.ToDataSourceResult(request));
            }

            return Json(null);
        }


        //------------------AmalkardeKalaeeyMoshtariyan_Address ----------------------------------------------------

        public ActionResult AmalkardeKalaeeyMoshtariyan_Address()
        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش عملکرد کالایی مشتریان  شعب ماهانه با آدرس");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "AmalkardeKalaeeyMoshtariyan_Address"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            vahedTejari = new VahedTejariServices();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.Shoab = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            ViewBag.NoeAsnaf = vahedTejari.getNoeAsnaf().OrderBy(p => p.NoeAsnafDs);
            ViewBag.Sal = vahedTejari.getSal().OrderByDescending(p => p.SalCode);
            ViewBag.Mah = vahedTejari.getMah().OrderBy(p => p.MahCode);
            ViewBag.CurrentMonth = DateTime.Now.getCurrentShamsiMah();
            ViewBag.CurrentSal = DateTime.Now.getCurrentShamsiSal();
            return View();
        }

        [OutputCache(Duration = 530, VaryByCustom = "TaminKonandehSNs;VahedeTejariSNs;Sals;Mahs;Type;RefreshSession")]
        public ActionResult AmalkardeKalaeeyMoshtariyan_Address_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string VahedeTejariSNs, string Sals, string Mahs, string NoeAsnafSNs, string KalaNOs, int? RefreshSession)
        {
            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName
                , $"اجرای گزارش عملکرد کالایی مشتریان  شعب ماهانه با آدرس # TaminKonandehSNs:{TaminKonandehSNs}|VahedeTejariSNs:{VahedeTejariSNs}|Sals:{Sals}|Mahs:{Mahs}|NoeAsnafSNs:{NoeAsnafSNs}|KalaNOs:{KalaNOs}");

            if (onlineuser.TaminKonandehSN == 111.111M && onlineuser.TaminKonandehSN == 555.555M)
            {
                if (RefreshSession == null)
                {
                    return Json(null);
                }
            }


            if (TaminKonandehSNs == "null")
            {
                //TaminKonandehSNs = "";
                return Json(null);
            }
            if (VahedeTejariSNs == "null")
            {
                if (RefreshSession == null)
                {
                    VahedeTejariSNs = "34.935";
                }
                else
                {
                    VahedeTejariSNs = "";
                }

            }
            if (Sals == "null")
            {
                if (RefreshSession == null)
                {
                    Sals = "97";
                }
                else
                {
                    Sals = "";

                }

            }
            if (Mahs == "null")
            {
                if (RefreshSession == null)
                {
                    Mahs = "1";
                }
                else
                {
                    Mahs = "";
                }

            }
            if (NoeAsnafSNs == "null") { NoeAsnafSNs = ""; }

            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh =
                        taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }
            if (RefreshSession == null)
            {
                return Json(null);
            }
            vahedTejari = new VahedTejariServices();
            var data = vahedTejari.GetAmalkardeKalayeeMoshtarianMahaneh(TaminKonandehSNs, VahedeTejariSNs,
                Sals, Mahs, NoeAsnafSNs, KalaNOs);
            if (data == null)
                return Json(null);
            return Json(data.ToDataSourceResult(request));

        }
        public ActionResult ExportToExcel2_Address(string TaminKonandehSNs, string VahedeTejariSNs, string Sals, string Mahs, string NoeAsnafSNs, int? RefreshSession)
        {
            var gv = new GridView();
            gv.DataSource = GetData(TaminKonandehSNs, VahedeTejariSNs, Sals, Mahs, NoeAsnafSNs, RefreshSession).Select(p => new { فروشگاه = p.ShopName, تاریخ = p.Tarikh, شعبه = p.VahedeTejariDs, شهر = p.city, صنف = p.AsnafDs, نوع_اصناف = p.NoeAsnafDs, مشتری = p.MoshtariDs, کدمشتری = p.Moshtarino, p.GLN, منطقه = p.Mantagheh, آدرس = p.Address, کد_محصول = p.Kalano, نام_محصول = p.Kalads, تعداد_در_کارتن = p.LastTedadAjza, تعداد_فروش_خالص = p.TedadeForusheKhales, ریال_فروش_خالص = p.ForusheKhales });
            gv.DataBind();

            StringWriter objStringWriter = new StringWriter();
            HtmlTextWriter objHtmlTextWriter = new HtmlTextWriter(objStringWriter);
            gv.RenderControl(objHtmlTextWriter);

            HttpContext.Response.AddHeader("Content-Type", "application/ms-excel");
            HttpContext.Response.AddHeader("Content-Disposition", String.Format("{0}; filename=DemoExcel.xls; size={1}",
                false ? "inline" : "attachment", 100000));
            HttpContext.Response.Output.Write(objStringWriter.ToString());
            HttpContext.Response.End();
            return View();
        }


        //------------------TaminMojoodiWebService ----------------------------------------------------

        public ActionResult TaminMojoodiWebService()

        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش موجودی معادل وب سرویس");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "TaminMojoodiWebService"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            vahedTejari = new VahedTejariServices();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            return View();
        }
        public ActionResult TaminMojoodiWebService_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string VahedeTejariSNs, string Tarikh, int? RefreshSession)
        {
            if (TaminKonandehSNs == "null")
            {

                return Json(null);
            }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = null; }


            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $" اجرای گزارش موجودی معادل وب سرویس# TaminKonandehSNs:{TaminKonandehSNs}|VahedeTejariSNs:{VahedeTejariSNs}|Tarikh:{Tarikh}");
            taminKonandeh = new TaminKonandehService();

            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {

                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }

            if (Tarikh == null || Tarikh == "")
            {
                DateTime SD = DateTime.Now.AddDays(-30);
                Tarikh = Utils.getShamsiDate(SD);
            }




            string NormalStartDate = Utils.getDateWithoutslash(Tarikh);


            if (RefreshSession != null || TaminKonandehSNs != "")
            {

                var data = taminKonandeh.getMojoodiForTaminKonandeh_WS(TaminKonandehSNs, VahedeTejariSNs, NormalStartDate);
                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                var jsonResult = Json(data.ToDataSourceResult(request));
                jsonResult.MaxJsonLength = int.MaxValue;
                return (jsonResult);
            }
            var data2 = taminKonandeh.getMojoodiForTaminKonandeh_WS("123456.000", VahedeTejariSNs, NormalStartDate);
            return Json(data2.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }


        //------------------TaminForooshWebService ----------------------------------------------------

        public ActionResult TaminForooshWebService()

        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش معادل وب سرویس");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "TaminForooshWebService"))
            {
                return View("NoAccess");
            }
            ViewBag.showCustomers = 1;
            taminKonandeh = new TaminKonandehService();
            vahedTejari = new VahedTejariServices();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            return View();
        }
        public ActionResult TaminForooshWebService_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string VahedeTejariSNs, string AzTarikh, string TaTarikh, int? RefreshSession, bool? showWithCustomersInfo)
        {

            if (RefreshSession == null)
            {
                return Json(null);
            }
            if (TaminKonandehSNs == "null")
            {
                return Json(null);
            }
            if (VahedeTejariSNs == "null") { VahedeTejariSNs = null; }
            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش فروش معادل وب سرویس # TaminKonandehSNs:{TaminKonandehSNs}|VahedeTejariSNs:{VahedeTejariSNs}|AzTarikh:{AzTarikh}|TaTarikh:{TaTarikh}");
            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    taminKonandeh = new TaminKonandehService();
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN).ToList();
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }

            if (AzTarikh == null || AzTarikh == "")
            {
                DateTime SD = DateTime.Now.AddDays(-30);
                AzTarikh = Utils.getShamsiDate(SD).getDateWithoutslash();
            }


            if (TaTarikh == null || TaTarikh == "")
            {

                TaTarikh = Utils.getShamsiDate(DateTime.Now).getDateWithoutslash();
            }
            string NormalStartDate = AzTarikh.getDateWithoutslash();
            string NormalEndDate = TaTarikh.getDateWithoutslash();

            if (RefreshSession != null || TaminKonandehSNs != "")
            {
                foroosh = new ForooshService();
                var data = foroosh.GetForooshForTaminKonandeh_WS(TaminKonandehSNs, VahedeTejariSNs, NormalStartDate, NormalEndDate, showWithCustomersInfo.Value)
                    .OrderBy(p => p.FactorDate);

                //return Json(data.ToDataSourceResult(request));

                var jsonResult = Json(data.ToDataSourceResult(request));
                jsonResult.MaxJsonLength = int.MaxValue;
                return (jsonResult);
            }
            foroosh = new ForooshService();
            var data2 = foroosh.GetForooshForTaminKonandeh_WS("123456", VahedeTejariSNs, NormalStartDate, NormalEndDate, showWithCustomersInfo.Value);
            return Json(data2.ToDataSourceResult(request));
        }

        //ورود به گزارش فروش معادل وب سرویس بدون اطلاعات مشتریان
        public ActionResult ForooshWebService()

        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش معادل وب سرویس بدون اطلاعات مشتریان");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshWebService"))
            {
                return View("NoAccess");
            }
            ViewBag.showCustomers = 0;
            taminKonandeh = new TaminKonandehService();
            vahedTejari = new VahedTejariServices();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            return View("TaminForooshWebService");
        }

        ///////////////////////////////////////////////
        ///
        public ActionResult TaghirNerkhWebService()

        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش تغییر نرخ");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "TaghirNerkhWebService"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            return View();
        }
        public ActionResult TaghirNerkhWebService_Read([DataSourceRequest] DataSourceRequest request, string TaminKonandehSNs, string AzTarikh, string TaTarikh, int? RefreshSession)
        {
            if (RefreshSession == null)
            {
                return Json(null);
            }
            if (TaminKonandehSNs == "null") { TaminKonandehSNs = null; }
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش تغییر نرخ # TaminKonandehSNs:{TaminKonandehSNs}|AzTarikh:{AzTarikh}|TaTarikh:{TaTarikh}");

            taminKonandeh = new TaminKonandehService();

            if (TaminKonandehSNs == null || TaminKonandehSNs == "")
            {
                if (onlineuser.TaminKonandehSN != 111.111M && onlineuser.TaminKonandehSN != 555.555M)
                {
                    var Taminkonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);
                    TaminKonandehSNs = Taminkonandeh.FirstOrDefault().TaminKonandehSN.ToString();
                }
            }

            if (AzTarikh == null || AzTarikh == "")
            {
                DateTime SD = DateTime.Now.AddDays(-30);
                PersianCalendar pc = new PersianCalendar();

                AzTarikh = Utils.getShamsiDate(SD);
            }


            if (TaTarikh == null || TaTarikh == "")
            {

                TaTarikh = Utils.getShamsiDate(DateTime.Now);
            }

            if (RefreshSession != null || TaminKonandehSNs != "")
            {

                var data = taminKonandeh.getTaghirNerkh_Web(TaminKonandehSNs, AzTarikh.getDateWithoutslash(), TaTarikh.getDateWithoutslash());
                return Json(data.ToDataSourceResult(request));
            }
            var data2 = taminKonandeh.getTaghirNerkh_Web("123456.000", AzTarikh.getDateWithoutslash(), TaTarikh.getDateWithoutslash());
            return Json(data2.ToDataSourceResult(request));
        }


        /////////////////////////////////////////////////////////////////////////
        ///

        //------------------ForooshkhalesMojoodi ----------------------------------------------------

        public ActionResult ForooshkhalesMojoodi()

        {
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش فروش خالص و موجودی");

            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshkhalesMojoodi"))
            {
                return View("NoAccess");
            }
            taminKonandeh = new TaminKonandehService();
            vahedTejari = new VahedTejariServices();
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);

            return View();
        }
        public ActionResult ForooshkhalesMojoodi_Read([DataSourceRequest] DataSourceRequest request, decimal TaminKonandehSNs, string StartDate, string EndDate, int? RefreshSession)
        {
            var onlineuser = UserBussiness.GetOnlineUser();

            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش فروش خالص و موجودی # TaminKonandehSNs:{TaminKonandehSNs}|StartDate:{StartDate}|EndDate:{EndDate}");
            if (StartDate == null || StartDate == "")
            {
                DateTime SD = DateTime.Now.AddDays(-30);

                StartDate = Utils.getShamsiDate(SD);
            }

            if (EndDate == null || EndDate == "")
            {
                EndDate = Utils.getShamsiDate(DateTime.Now);
            }

            string NormalStartDate = Utils.getDateWithoutslash(StartDate);
            string NormalEndDate = Utils.getDateWithoutslash(EndDate);

            if (RefreshSession != null || TaminKonandehSNs != 0)
            {
                foroosh = new ForooshService();
                var data2 = foroosh.GetForooshMojoodi_ForWS(TaminKonandehSNs, NormalStartDate, NormalEndDate)
                    .OrderBy(s => s.ProductName);
                return Json(data2.ToDataSourceResult(request));
            }
            foroosh = new ForooshService();
            var data = foroosh.GetForooshMojoodi_ForWS(123456M, NormalStartDate, NormalEndDate).ToList();
            return Json(data.ToDataSourceResult(request));


        }
        [HttpGet]
        public ActionResult ForooshTaminkonandehgan()
        {
            vahedTejari = new VahedTejariServices();
            var onlineuser = UserBussiness.GetOnlineUser();
            Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, "ورود به گزارش درخواست فروش تامین کننده");
            taminKonandeh = new TaminKonandehService();
            if (!UserBussiness.ISAccessToReport(onlineuser.UserName, "ForooshTaminkonandehgan"))
            {
                return View("NoAccess");
            }
            var TaminKonandeh = taminKonandeh.getTaminkonandehForDropdown(onlineuser.TaminKonandehSN, null).OrderBy(p => p.TaminKonandehSN);

            ViewBag.firstDayOfMonth = Utils.getFirstDayOfMonthShamsi().AddSlashToDateString().convertPersianDateToMilady();

            ViewBag.FirstTaminKonandeh = TaminKonandeh.FirstOrDefault();
            ViewBag.TaminKonandeh = TaminKonandeh;
            ViewBag.VahedeTejari = vahedTejari.getVahedTejariGhasemforDropDown().OrderBy(p => p.VahedeTejariDs);
            if (onlineuser != null && onlineuser.UserName == Suppliers.Classes.UserBussiness.ISUserByRole(onlineuser.UserName, 10))

                ViewBag.ShowJayezeColumn = 1;
            else
                ViewBag.ShowJayezeColumn = 0;

            if (onlineuser != null && onlineuser.UserName == Suppliers.Classes.UserBussiness.ISUserByRole(onlineuser.UserName, 12))

                ViewBag.ShowMojudiRoozColumn = 1;
            else
                ViewBag.ShowMojudiRoozColumn = 0;

            return View();

           
        }
        public ActionResult ForooshTaminkonandehgan_Read([DataSourceRequest] DataSourceRequest request , int? RefreshSession)
        {
            if (RefreshSession == null)
            {
                return Json(null);
            }
           
            var onlineuser = UserBussiness.GetOnlineUser();
            //Suppliers.Classes.UserBussiness.FillLogEvents(onlineuser.UserName, $"اجرای گزارش تغییر نرخ # TaminKonandehSNs:{TaminKonandehSNs}|AzTarikh:{AzTarikh}|TaTarikh:{TaTarikh}");

            foroosh = new ForooshService();
            var result = foroosh.GetForooshByDarkhastTaminkonande();
            return Json(result.ToDataSourceResult(request));

           
        }



    }
}