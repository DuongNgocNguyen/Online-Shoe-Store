using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Web_master.Models;

namespace Web_master.Controllers
{
    public class CartController : Controller
    {
        private ShoesShopDbContext db = new ShoesShopDbContext();
        // GET: Cart
        public ActionResult Index()
        {
            if (Session["cus_id"].Equals(""))
            {
                return RedirectToAction("Login", "Account");
            }
            if (Session["Cart"] == null)
            {
                return View("CartEmpty");
            }
            return View();
        }
        public ActionResult CartEmpty()
        {
            return View();
        }
        public ActionResult Success()
        {
            return View();
        }
        public ActionResult OrderNow(int? id)
        {
            if (Session["cus_id"].Equals(""))
            {
                return RedirectToAction("Login", "Accounts");
            }

            if (Session["Cart"] == null)
            {
                List<CartItem> lscard = new List<CartItem>
                {
                    new CartItem(db.Products.Find(id),1)
                };
                Session["Cart"] = lscard;
            }
            else
            {
                List<CartItem> lscard = (List<CartItem>)Session["Cart"];
                int check = isExisting(id);
                if (check == -1)
                    lscard.Add(new CartItem(db.Products.Find(id), 1));
                else
                    lscard[check].Quantity += 1;
                Session["Cart"] = lscard;
            }
            return RedirectToAction("Index", "Cart");
        }
        private int isExisting(int? id)
        {
            List<CartItem> cart = (List<CartItem>)Session["Cart"];
            for (int i = 0; i < cart.Count; i++)
            {
                if (cart[i].Product.PID == id) return i;
            }
            return -1;
        }
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            int check = isExisting(id);

            List<CartItem> cart = (List<CartItem>)Session["Cart"];
            cart.RemoveAt(check);
            return View("Index");
        }
        public ActionResult DeleteAll()
        {
            Session["Cart"] = null;
            return View();
        }

        public List<CartItem> ListCart()
        {
            if (Session["Cart"] == null)
            {
                List<CartItem> lscard = new List<CartItem>();
                Session["Cart"] = lscard;
            }
            List<CartItem> cart = (List<CartItem>)Session["Cart"];
            return cart;
        }
        [HttpGet]
        public ActionResult CheckOut()
        {
            var cart = Session["Cart"];
            var list = new List<CartItem>();
            if (cart != null)
            {
                list = (List<CartItem>)cart;
            }
            else
            {
                return View("CartEmpty");
            }
            return View(list);
        }
        [HttpPost]
        public ActionResult CheckOut(string checkout_address, string checkout_phone)
        {
            float total1 = 0;
            List<CartItem> lscart = (List<CartItem>)Session["Cart"];
            Customer cus = db.Customers.Find(Session["cus_id"]);
            Order order = new Order();
            order.OrderedDate = order.ConfirmDate = DateTime.Now;
            order.CID = cus.CID;
            order.Address = "bbbbbbbbbb";
            order.PhoneNumber = checkout_phone;
            foreach (CartItem item in lscart)
            {
                if (item.Product.Status == false)
                {
                    total1 = total1 + (int)(item.Quantity * item.Product.Sale_Price);
                }
                else
                {
                    total1 = total1 + (int)(item.Product.Unit_price * item.Quantity);
                }
            }
            order.TotalMoney = total1;
            Sendbill(cus.Email, "Astar shop", "Bạn vừa mua hàng có hóa đơn là " + total1);
            db.Orders.Add(order);
            db.SaveChanges();
            foreach (CartItem item in lscart)
            {
                OrderDetail orderDetail = new OrderDetail();
                orderDetail.PID = item.Product.PID;
                orderDetail.OID = order.OID;
                if (item.Product.Status == true)
                {
                    orderDetail.Price = item.Product.Unit_price;
                }
                else
                {
                    orderDetail.Price = item.Product.Sale_Price;
                }
                orderDetail.Quantity = item.Quantity;
                db.OrderDetails.Add(orderDetail);
                db.SaveChanges();
                
            }
            Session["Cart"] = null;
            return View("Success");
        }
        public static void Sendbill(String to, String subject, String body)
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

        public ActionResult UpdateCart(FormCollection fc)
        {
            string[] quantities =  fc.GetValues("quantity");
            List<CartItem> cart = (List<CartItem>)Session["Cart"];

            for (int i = 0; i < cart.Count; i++)
            {
                if (quantities[i].ToString() == null)
                {
                    cart[i].Quantity = Convert.ToInt32(quantities[i]);
                }
                
            }
            Session["Cart"] = cart;
            return View();
        }
    }
}