using Mujahid_1288996.Models;
using Mujahid_1288996.Models.ViewModel;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mujahid_1288996.Controllers
{
    [Authorize]
    public class PanjabisController : Controller
    {
        
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        // GET: Panjabis
        [AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Create ()
        {
            return View();
        }
        [AllowAnonymous]
        public PartialViewResult PanjabiTable (int pg = 1)
        {
            var data = db.Panjabis
                      .Include(x => x.Stocks)
                      .Include(x => x.PanjabiModel)
                      .Include(x => x.Brand)
                      .OrderByDescending(x => x.PanjabiId)
                      .ToPagedList(pg, 5);
            return PartialView("_PanjabiTable", data);
        }

        public ActionResult CreateForm ()
        {
            PanjabiInputModel model = new PanjabiInputModel();
            model.Stocks.Add(new Stock());
            ViewBag.PanjabiModel = db.PanjabiModels.ToList();
            ViewBag.Brands = db.Brands.ToList();
            return PartialView("_CreateForm", model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> Create (PanjabiInputModel model, string act = "")
        {
            if( act == "add" )
            {
                model.Stocks.Add(new Stock());
                foreach( var e in ModelState.Values )
                {
                    e.Errors.Clear();
                    e.Value = null;
                }
                ViewBag.PanjabiModel = db.PanjabiModels.ToList();
                ViewBag.Brands = db.Brands.ToList();
            }

            if( act.StartsWith("remove") )
            {
                int index = int.Parse(act.Substring(act.IndexOf("_") + 1));
                model.Stocks.RemoveAt(index);
                foreach( var e in ModelState.Values )
                {
                    e.Errors.Clear();
                    e.Value = null;
                }
                ViewBag.PanjabiModel = db.PanjabiModels.ToList();
                ViewBag.Brands = db.Brands.ToList();
            }

            if( act == "insert" )
            {
                if( ModelState.IsValid )
                {
                    using( var tx = db.Database.BeginTransaction() )
                    {
                        try
                        {
                            var panjabi = new Panjabi
                            {
                                BrandId = model.BrandId,
                                PanjabiModelId = model.PanjabiModelId,
                                Name = model.Name,
                                ManufactureDate = model.ManufactureDate,
                                InStock = model.InStock
                            };

                            // Image
                            string ext = Path.GetExtension(model.Picture.FileName);
                            string f = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
                            string savePath = Path.Combine(Server.MapPath("~/Images"), f);
                            model.Picture.SaveAs(savePath);
                            panjabi.Picture = f;

                            db.Panjabis.Add(panjabi);
                            await db.SaveChangesAsync();   

                            // Stored Procedure call
                            foreach( var s in model.Stocks )
                            {
                                await db.Database.ExecuteSqlCommandAsync(
                                    $@"EXEC spInsertStock {(int) s.Size},{s.Price},{s.Quantity},{panjabi.PanjabiId}"
                                );
                            }

                            tx.Commit();   
                        }
                        catch
                        {
                            tx.Rollback(); 
                            throw;
                        }
                    }

                    PanjabiInputModel newModel = new PanjabiInputModel()
                    {
                        Name = "",
                        ManufactureDate = DateTime.Today
                    };
                    newModel.Stocks.Add(new Stock());

                    ViewBag.PanjabiModel = db.PanjabiModels.ToList();
                    ViewBag.Brands = db.Brands.ToList();

                    foreach( var e in ModelState.Values )
                    {
                        e.Value = null;
                    }

                    return RedirectToAction("Index");


                }
            }

            ViewBag.PanjabiModel = db.PanjabiModels.ToList();
            ViewBag.Brands = db.Brands.ToList();
            return View("_CreateForm", model);
            

        }

        [Authorize(Roles = "Admin")]
        public ActionResult Edit (int? id)
        {
            ViewBag.Id = id;
            return View();
        }

        public ActionResult EditForm (int id)
        {
            var data = db.Panjabis.FirstOrDefault(x => x.PanjabiId == id);
            if( data == null ) return new HttpNotFoundResult();
            db.Entry(data).Collection(x => x.Stocks).Load();

            PanjabiInputModel model = new PanjabiInputModel
            {
                PanjabiId = id,
                BrandId = data.BrandId,
                PanjabiModelId = data.PanjabiModelId,
                Name = data.Name,
                ManufactureDate = data.ManufactureDate,
                InStock = data.InStock,
                Stocks = data.Stocks.ToList()
            };
            ViewBag.PanjabiModels = db.PanjabiModels.ToList();
            ViewBag.Brands = db.Brands.ToList();
            ViewBag.CurrentPic = data.Picture;
            return PartialView("_EditForm", model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> Edit (PanjabiInputModel model, string act = "")
        {
            if( act == "add" )
            {
                model.Stocks.Add(new Stock());             
                foreach( var e in ModelState.Values )
                {
                    e.Errors.Clear();
                    e.Value = null;
                }
            }

            if( act.StartsWith("remove") )
            {
                int index = int.Parse(act.Substring(act.IndexOf("_") + 1));
                model.Stocks.RemoveAt(index);
                foreach( var e in ModelState.Values )
                {
                    e.Errors.Clear();
                    e.Value = null;
                }
            }

            if( act == "update" )
            {
                if( ModelState.IsValid )
                {
                    using( var tx = db.Database.BeginTransaction() )
                    {
                        try
                        {
                            var Pan = await db.Panjabis
                                .FirstOrDefaultAsync(x => x.PanjabiId == model.PanjabiId);

                            if( Pan == null )
                            {
                                return new HttpNotFoundResult();
                            }

                            Pan.Name = model.Name;
                            Pan.ManufactureDate = model.ManufactureDate;
                            Pan.InStock = model.InStock;
                            Pan.BrandId = model.BrandId;
                            Pan.PanjabiModelId = model.PanjabiModelId;

                            if( model.Picture != null )
                            {
                                string ext = Path.GetExtension(model.Picture.FileName);
                                string f = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + ext;
                                string savePath = Path.Combine(Server.MapPath("~/Images"), f);
                                model.Picture.SaveAs(savePath);
                                Pan.Picture = f;
                            }

                            await db.SaveChangesAsync();

                            await db.Database.ExecuteSqlCommandAsync(
                                $"spDeleteStockByPanjabiId {Pan.PanjabiId}"
                            );

                            foreach( var s in model.Stocks )
                            {
                                await db.Database.ExecuteSqlCommandAsync(
                                    $@"EXEC spInsertStock {(int) s.Size},{s.Price},{s.Quantity},{Pan.PanjabiId}"
                                );
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }

            ViewBag.PanjabiModels = db.PanjabiModels.ToList();
            ViewBag.Brands = db.Brands.ToList();
            ViewBag.CurrentPic = db.Panjabis
                .FirstOrDefault(x => x.PanjabiId == model.PanjabiId)?.Picture;

            return View("_EditForm", model);
        }


        public ActionResult Delete (int id)
        {
            var panjabi = db.Panjabis.Find(id);

            if( panjabi == null )
            {
                return HttpNotFound();
            }

            // Image 
            if( !string.IsNullOrEmpty(panjabi.Picture) )
            {
                string fullPath = Path.Combine(Server.MapPath("~/Images"), panjabi.Picture);
                if( System.IO.File.Exists(fullPath) )
                {
                    System.IO.File.Delete(fullPath);
                }
            }

            
            db.Database.ExecuteSqlCommand(
                "EXEC spDeleteStockByPanjabiId @p0", id
            );

        
            db.Panjabis.Remove(panjabi);
            db.SaveChanges();

            
            return RedirectToAction("Index");


        }

        
    }
}