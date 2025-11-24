using FoodMgmt.Applictiones.Interface;
using FoodMgmt.Domin.Entity;
using FoodMgmt.Infrastruchares.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMgmt.Applictiones.Servires
{
  public class BrandServires:IBrandServires
    {
        private readonly AppDBContext _appDBContext;
        public BrandServires(AppDBContext appDBContext)
        {
            _appDBContext = appDBContext;
            
        }

        public List<Brand> GetBrand()
        {

            var brand = _appDBContext.Brand.ToList();
            return brand;
        }
         public Brand GetById(long BrandId)
        {

            var brand = _appDBContext.Brand.Find(BrandId);
            return brand;
        }

        public long Update(Brand brand)
        {
            var result = _appDBContext.Brand.Find(brand.BrandId);
            if (result == null)
                return 0;

            result.BrandName = brand.BrandName;
            result.BrandNo = brand.BrandNo;
            result.BrandDescription = brand.BrandDescription;
            result.DisplayName = brand.DisplayName;
        
           _appDBContext.Update(result);

          var res =_appDBContext.SaveChanges();
             return res;
        }
    }

}
