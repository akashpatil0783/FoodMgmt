using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodMgmt.Domin.Entity;

namespace FoodMgmt.Applictiones.Interface
{
   public interface IBrandServires
    {
      public List<Brand>GetBrand();
     public Brand GetById(long BrandId);

    public long Update(Brand brand);

    }

}
