using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Mujahid_1288996.Models;

namespace Mujahid_1288996.Controllers
{
    [Authorize]
    public class PanjabiModelsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: PanjabiModels
        public ActionResult Index()
        {
            return View(db.PanjabiModels.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PanjabiModelId,ModelName")] PanjabiModel panjabiModel)
        {
            if (ModelState.IsValid)
            {
                db.PanjabiModels.Add(panjabiModel);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(panjabiModel);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PanjabiModel panjabiModel = db.PanjabiModels.Find(id);
            if (panjabiModel == null)
            {
                return HttpNotFound();
            }
            return View(panjabiModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PanjabiModelId,ModelName")] PanjabiModel panjabiModel)
        {
            if (ModelState.IsValid)
            {
                db.Entry(panjabiModel).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(panjabiModel);
        }
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PanjabiModel panjabiModel = db.PanjabiModels.Find(id);
            if (panjabiModel == null)
            {
                return HttpNotFound();
            }
            return View(panjabiModel);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            PanjabiModel panjabiModel = db.PanjabiModels.Find(id);
            db.PanjabiModels.Remove(panjabiModel);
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
