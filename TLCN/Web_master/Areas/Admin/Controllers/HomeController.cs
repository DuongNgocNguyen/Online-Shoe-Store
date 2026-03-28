using System;
using System.Collections.Generic;
using System.Data.Entity.SqlServer;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.DataVisualization.Charting;
using Model.DAO;
using Model.EF;
using Newtonsoft.Json;
using Web_master.Areas.Admin.Model;
using Web_master.Common;
namespace Web_master.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        ShoesShopDbContext db = new ShoesShopDbContext();
        // GET: Admin/Home
        public ActionResult Index()
        {

            if (Session["user_admin"].Equals(""))
            {
                return RedirectToAction("Login", "Home");
            }
            try
            {
                JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };

                ViewBag.DataPoints = JsonConvert.SerializeObject(db.Quantities.Where(x => x.PID < 30).Select(x => new { x = x.PID, y = x.Product.Quantities.Sum(u => u.quantity1) }).ToList(), _jsonSetting);

                return View();
            }
            catch (System.Data.Entity.Core.EntityException)
            {
                return View("Error");
            }
            catch (System.Data.SqlClient.SqlException)
            {
                return View("Error");
            }

        }
        public ActionResult Doanhthu()
        {
            List<Model.DataPoint> dataPoints = new List<Model.DataPoint>();
            List<dttheonam> dttheonams = new List<dttheonam>();
            var res = db.Database.SqlQuery<dttheonam>("SluongOrder");
            dttheonams = res.ToList();
            foreach (var item in dttheonams)
            {
                dataPoints.Add(new Model.DataPoint(item.year.ToString(), 15));
            }
            ViewBag.DataPoints = JsonConvert.SerializeObject(dataPoints);
            return View();
        }
        public ActionResult SlOrder()
        {
            try
            {
               
                JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };
                ViewBag.DataPoints = JsonConvert.SerializeObject(db.Orders
                    .GroupBy(x => x.OrderedDate.Value.Year)
                    .Select(x => new { x = x.Key, y = x.Count() })
                    .ToList(), _jsonSetting);

                return View();
            }
            catch (System.Data.Entity.Core.EntityException)
            {
                return View("Error");
            }
            catch (System.Data.SqlClient.SqlException)
            {
                return View("Error");
            }
        }
        public ActionResult Login(LoginModel model)
        {
            Session["user_admin"] = "";
            Session["user_id"] = "";
            Session["user_name"] = "";
            Session["user_username"] = "";
            Session["user_password"] = "";
            Session["user_rule"] = "";
            Session["user_status"] = "";

            ViewBag.Message = "";
            if (ModelState.IsValid)
            {
                //model.Password = encty.MD5(model.Password);
                if (!db.Admins.Where(m => m.UserName == model.UserName).Count().Equals(0))
                {
                    if (!db.Admins.Where(m => m.UserName == model.UserName && m.Password == model.Password).Count().Equals(0))
                    {
                        var user_login = db.Admins.Where(m => m.UserName == model.UserName && m.Password == model.Password).First();
                        Session["user_admin"] = 1;
                        Session["user_id"] = user_login.ID;
                        Session["user_name"] = user_login.Name;
                        Session["user_username"] = user_login.UserName;
                        Session["user_password"] = user_login.Password;

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Mật khẩu không chính xác");
                        //ViewBag.Message = "Mật khẩu không chính xác";
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Tên tài khoản không tồn tại");
                    //ViewBag.Message = "Tên tài khoản không tồn tại";
                }
            }
            else
            {
                ModelState.AddModelError("", "Thông tin không chính xác");
                //ViewBag.Messgae = "Thông tin không chính xác";
            }
            return View();
        }
    }
}