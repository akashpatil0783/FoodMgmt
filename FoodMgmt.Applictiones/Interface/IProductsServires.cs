using FoodMgmt.Domin.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMgmt.Applictiones.Interface
{
    public interface IProductsServires
    {
        //List<Product>GetProducts();
        public IEnumerable<Product> GetProducts();
    }
}
