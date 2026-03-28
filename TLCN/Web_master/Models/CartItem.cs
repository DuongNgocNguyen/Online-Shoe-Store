using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Model.EF;
namespace Web_master.Models
{
    public class CartItem
    {
        public Product product { get; set; }
        public Product Product { get; }
        public int Quantity { get; set; }
        public CartItem (Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }
    }
}