using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_master.Code
{
    public class CustomerCode
    {
        ShoesShopDbContext db = new ShoesShopDbContext();
        public IEnumerable<Customer> ListAllPaging(string searchString, int page, int pageSize)
        {

            IQueryable<Customer> model = db.Customers;
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString));
            }

            return model.OrderByDescending(x => x.CID).ToPagedList(page, pageSize);
        }
    }
}