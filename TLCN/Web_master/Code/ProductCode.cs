using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList;
using Model.EF;
using System.Data.SqlClient;

namespace Web_master.Code
{
    public class ProductCode
    {
        ShoesShopDbContext db = new ShoesShopDbContext();
        public List<Product> ProductbyID(int id)
        {
            return db.Products.Where(x => x.CaID == id).ToList();
        }
        public IEnumerable<Product> ListAllPaging(string searchString, int page, int pageSize)
        {

            IQueryable<Product> model = db.Products;
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString));
            }
            return model.OrderByDescending(x => x.PID).ToPagedList(page, pageSize);
            //return db.Products.OrderByDescending(x => x.PID).ToPagedList(page, pageSize);
        }

        public List<Product> ListProduct()
        {
            return db.Products.Where(x => x.Status == true).ToList();
        }
        public List<Product> ListRelatedProducts(long productId)
        {
            var product = db.Products.Find(productId);
            return db.Products.Where(x => x.PID != productId && x.CaID == product.CaID).ToList();
        }
        public List<Product> BestSeller()
        {
            List<Product> model = new List<Product>();
            var res = this.db.Database.SqlQuery<Product>("proc_BesSeller");
            model = res.ToList();
            return model.OrderByDescending(x => x.Unit_price).ToList();
        }

        public List<Product> RecommendedProduct(int id)
        {
            List<Product> model = new List<Product>();
            var idparameter = new SqlParameter("@id", id);

            var res = this.db.Database.SqlQuery<Product>("proc_RecommendProduct @id", idparameter);
            model = res.ToList();
            return model.OrderByDescending(x => x.Unit_price).ToList();
        }

        public partial class BSLmodel
        {
            public int PID { get; set; }
            public int sl { get; set; }

        }
    }
}