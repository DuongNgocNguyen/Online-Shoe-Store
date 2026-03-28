using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.EF;
using Web_master.Code;
using System.Web.UI.DataVisualization.Charting;
using System.IO;
using System.Text;
using System.Drawing;
using System.Data.SqlClient;
using System.Data;

namespace Web_master.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        ShoesShopDbContext db = new ShoesShopDbContext();
        public ActionResult Index(string searchString, int page = 1, int pagesize = 8)
        {
            var products = new ProductCode();
            var model = products.ListAllPaging(searchString, page, pagesize);
            return View(model);
        }
        public ActionResult Feedback()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Feedback([Bind(Include = "FID,Fname,Email,Fcontent,Fdate")] Feedback model)
        {
            if(ModelState.IsValid)
            {
                try
                {
                    model.Fdate = DateTime.Now;
                    db.Feedbacks.Add(model);
                    db.SaveChanges();
                    ViewBag.MyMessage = "Thank you for your feedback. We will contact you later";
                    return View();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }


            return View();
        }
        public ActionResult BestSeller()
        {
            var products = new ProductCode();
            var model = products.BestSeller();
            return View(model);
        }
        public ActionResult NewProduct()
        {

            return View(db.Products.OrderByDescending(x => x.PID).Take(16).ToList());
        }

        public ActionResult RecommendProduct()
        {
            int id = Convert.ToInt32(Session["cus_id"].ToString());
            var products = new ProductCode();
            var model = products.RecommendedProduct(id);
            return View(model);
        }

        public ActionResult ProductbyID(int id)
        {
            var products = new ProductCode();
            var model = products.ProductbyID(id);
            return View(model);
        }
    }
}