using Model.EF;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Web_master.Areas.Admin.Controllers
{
    public class StatisticalController : Controller
    {
        ShoesShopDbContext db = new ShoesShopDbContext();
        // GET: Admin/statistical
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public JsonResult AjaxMethod()
        {
            string query = "select DATEPART(YEAR, ConfirmDate) as [Year] , Sum(TotalMoney) as TotalMoney";
            query += " from[Order] where ConfirmDate is not null group by DATEPART(YEAR, ConfirmDate) order by[Year]";
            string constr = @"Data Source=.;Initial Catalog=ShoesShop;Integrated Security=True;MultipleActiveResultSets=True;Application Name=EntityFramework";
            List<object> chartData = new List<object>();
            chartData.Add(new object[]
                            {
                            "Year", "TotalMoney"
                            });
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand(query))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = con;
                    con.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            chartData.Add(new object[]
                            {
                            sdr["Year"].ToString(), sdr["TotalMoney"]
                            });
                        }
                    }

                    con.Close();
                }
            }

            return Json(chartData);
        }

        public ActionResult Hangtrongkho()
        {
            JsonSerializerSettings _jsonSetting = new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore };

            ViewBag.DataPoints = JsonConvert.SerializeObject(db.Quantities.Select(x => new { x = x.PID, y = x.Product.Quantities.Sum(u => u.quantity1) }).ToList(), _jsonSetting);
            return View();
        }
    }
}