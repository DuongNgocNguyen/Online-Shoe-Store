using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.EF;
namespace Model.DAO
{
    public class AdminDao
    {
        ShoesShopDbContext db = null;
        public AdminDao()
        {
            db = new ShoesShopDbContext();
        }

        public long Insert(Admin entity)
        {
            db.Admins.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }
        public long InsertForFacebook(Admin entity)
        {
            var user = db.Admins.SingleOrDefault(x => x.UserName == entity.UserName);
            if (user == null)
            {
                db.Admins.Add(entity);
                db.SaveChanges();
                return entity.ID;
            }
            else
            {
                return user.ID;
            }
        }
        public int Login(string userName, string passWord)
        {
            var result = db.Admins.Count(x => x.UserName == userName && x.Password == passWord);
            if (result > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
        public Admin GetById(string userName)
        {
            return db.Admins.SingleOrDefault(x => x.UserName == userName);
        }
    }
}
