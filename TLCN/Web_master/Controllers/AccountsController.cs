using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Web_master.Code;
using Model.EF;
using System.Data.Entity.Migrations;
using System.Net.Mail;
using Web_master.Common;
namespace Web_master.Controllers
{
    public class AccountsController : Controller
    {
        ShoesShopDbContext db = new ShoesShopDbContext();
        // GET: Accounts
        public ActionResult Index()
        {
            return View();
        }

        //Edit
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CID,Name,BirthDay,Address,Tel,Email,Password")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View(customer);
        }
        //Register
        public bool CheckEmail(string Email)
        {
            return db.Customers.Count(x => x.Email == Email) > 0;
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register([Bind(Include = "CID,Name,BirthDay,Address,Tel,Email,Password")] Customer customer)
        {
            if (ModelState.IsValid)
            {

                if (CheckEmail(customer.Email))
                {
                    ModelState.AddModelError("", "Email đã tồn tại");
                }
                else
                {
                    customer.Password = Encode.EncodePassword(customer.Password);
                    db.Customers.Add(customer);
                    db.SaveChanges();
                    return RedirectToAction("Login", "Accounts");

                }

            }

            return View(customer);
        }
        //Login
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Customer model)
        {
            Session["cus"] = "";
            Session["cus_id"] = "";
            Session["cus_Name"] = null;
            Session["cus_Email"] = null;
            Session["cus_Password"] = "";

            if (ModelState.IsValid)
            {
                //model.Password = Encryptor.MD5Hash(model.Password);
                if (!db.Customers.Where(m => m.Email == model.Email).Count().Equals(0))
                {
                    model.Password = Encode.EncodePassword(model.Password);
                    if (!db.Customers.Where(m => m.Email == model.Email && m.Password == model.Password).Count().Equals(0))
                    {
                        var user_login = db.Customers.Where(m => m.Email == model.Email && m.Password == model.Password).First();

                        Session["cus"] = 1;
                        Session["cus_id"] = user_login.CID;
                        Session["cus_Name"] = user_login.Name;
                        Session["cus_Email"] = user_login.Email;
                        Session["cus_Password"] = user_login.Password;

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
                    ModelState.AddModelError("", "Email không tồn tại");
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
        public ActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ChangePassword(string newpass, string conf)
        {
            if (Session["cus_id"].Equals(""))
            {
                return RedirectToAction("Login");
            }
            if (ModelState.IsValid)
            {

                Customer cus = db.Customers.Find(Session["cus_id"]);

                newpass = Encode.EncodePassword(newpass);
                conf = Encode.EncodePassword(conf);
                if (cus.Password != newpass)
                {
                    if (newpass == conf)
                    {
                        Customer customer = db.Customers.Where(x => x.CID == cus.CID).First();
                        customer.Password = newpass;
                        db.SaveChanges();
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Confirm Password sai");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Password không thay đổi");
                }

            }
            
            return View();
        }
        public ActionResult Logout(Customer model)
        {
            Session.Abandon();
            Session.Clear();

            return RedirectToAction("Index", "Home");
        }
        //Forgot password
        [AllowAnonymous]
        public ActionResult Forgot()
        {
            return View();
        }
        [AllowAnonymous, HttpPost]
        public ActionResult Forgot(String Email)
        {
            Random generator = new Random();
            int r = generator.Next(1, 1000000);
            string TokenCode = r.ToString().PadLeft(6, '0');
            var cust = db.Customers.Where(x => x.Email == Email).FirstOrDefault();
            if (!db.Customers.Where(m => m.Email == Email).Count().Equals(0))
            {
                //string TokenCode = Guid.NewGuid().ToString();
                Customer customer = db.Customers.Where(x => x.Email == Email).First();
                customer.Password = TokenCode;
                db.SaveChanges();
                Send(Email, "Your Password has been reset", "Your password: " + TokenCode);
                cust.Password = Encode.EncodePassword(TokenCode);
                db.SaveChanges();
                return View("Resetpasswd");
            }
            else
            {
                ModelState.AddModelError("", "Email không tồn tại !");
                return View();
            }
        }
        public static void Send(String to, String subject, String body)
        {
            var from = "MD Shop <drkiller1230@gmail.com> ";
            var message = new MailMessage();
            message.IsBodyHtml = true;
            message.From = new MailAddress(from);
            message.To.Add(new MailAddress(to));
            message.Subject = subject;
            message.Body = body;
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("drkiller1230@gmail.com", "Qminh180399"),
                EnableSsl = true
            };
            // Gởi mail
            client.Send(message);
        }
        public ActionResult Resetpasswd()
        {
            return View();
        }

    }
}