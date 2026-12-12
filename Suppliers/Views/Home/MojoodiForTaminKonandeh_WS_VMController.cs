using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Suppliers.ModelViews;
using Suppliers.Models;

namespace Suppliers.Views.Home
{
    public class MojoodiForTaminKonandeh_WS_VMController : Controller
    {
        private SaleHistoryEntities db = new SaleHistoryEntities();

        // GET: MojoodiForTaminKonandeh_WS_VM
        public ActionResult Index()
        {
            return View(db.MojoodiForTaminKonandeh_WS_VM.ToList());
        }

        // GET: MojoodiForTaminKonandeh_WS_VM/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MojoodiForTaminKonandeh_WS_VM mojoodiForTaminKonandeh_WS_VM = db.MojoodiForTaminKonandeh_WS_VM.Find(id);
            if (mojoodiForTaminKonandeh_WS_VM == null)
            {
                return HttpNotFound();
            }
            return View(mojoodiForTaminKonandeh_WS_VM);
        }

        // GET: MojoodiForTaminKonandeh_WS_VM/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MojoodiForTaminKonandeh_WS_VM/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Tarikh,VahedetejariSN,VahedetejariDS,TaminKonandehDS,TaminKonandehSN,KalaNO,KalaDS,ShomarehRahgiri,EnghezaDate,KalaSN,Mojoodi,MojoodiZayeat,MojoodiDarRah,MojoodiLock,MojoodiRiali,UpdateTime,UniqueID,TimeStamp")] MojoodiForTaminKonandeh_WS_VM mojoodiForTaminKonandeh_WS_VM)
        {
            if (ModelState.IsValid)
            {
                db.MojoodiForTaminKonandeh_WS_VM.Add(mojoodiForTaminKonandeh_WS_VM);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(mojoodiForTaminKonandeh_WS_VM);
        }

        // GET: MojoodiForTaminKonandeh_WS_VM/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MojoodiForTaminKonandeh_WS_VM mojoodiForTaminKonandeh_WS_VM = db.MojoodiForTaminKonandeh_WS_VM.Find(id);
            if (mojoodiForTaminKonandeh_WS_VM == null)
            {
                return HttpNotFound();
            }
            return View(mojoodiForTaminKonandeh_WS_VM);
        }

        // POST: MojoodiForTaminKonandeh_WS_VM/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Tarikh,VahedetejariSN,VahedetejariDS,TaminKonandehDS,TaminKonandehSN,KalaNO,KalaDS,ShomarehRahgiri,EnghezaDate,KalaSN,Mojoodi,MojoodiZayeat,MojoodiDarRah,MojoodiLock,MojoodiRiali,UpdateTime,UniqueID,TimeStamp")] MojoodiForTaminKonandeh_WS_VM mojoodiForTaminKonandeh_WS_VM)
        {
            if (ModelState.IsValid)
            {
                db.Entry(mojoodiForTaminKonandeh_WS_VM).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(mojoodiForTaminKonandeh_WS_VM);
        }

        // GET: MojoodiForTaminKonandeh_WS_VM/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MojoodiForTaminKonandeh_WS_VM mojoodiForTaminKonandeh_WS_VM = db.MojoodiForTaminKonandeh_WS_VM.Find(id);
            if (mojoodiForTaminKonandeh_WS_VM == null)
            {
                return HttpNotFound();
            }
            return View(mojoodiForTaminKonandeh_WS_VM);
        }

        // POST: MojoodiForTaminKonandeh_WS_VM/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            MojoodiForTaminKonandeh_WS_VM mojoodiForTaminKonandeh_WS_VM = db.MojoodiForTaminKonandeh_WS_VM.Find(id);
            db.MojoodiForTaminKonandeh_WS_VM.Remove(mojoodiForTaminKonandeh_WS_VM);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
