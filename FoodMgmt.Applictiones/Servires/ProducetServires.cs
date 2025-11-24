using FoodMgmt.Applictiones.Interface;
using FoodMgmt.Domin.Entity;
using FoodMgmt.Infrastruchares.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMgmt.Applictiones.Servires
{
    public class ProducetServires : IProductsServires
    {
        private readonly AppDBContext _appDbContext;
        public ProducetServires(AppDBContext appDBContext)
        {
            _appDbContext = appDBContext;
        }
        //public List<Product> GetProducts()
        //{
        //    var products = _appDbContext.Product.ToList();
        //    return products;

        //}

        //public IEnumerable<Product> GetProducts()
        //{
        //    var products = _appDbContext.Product
        //                           .Include(p => p.Brand)   // Load foreign key (Brand) data
        //                           .ToList();

        //    return products;
        //}
        public IEnumerable<Product> GetProducts()
        {
            var products = (from p in _appDbContext.Product
                            select new
                            {
                                Product = p,
                                Brand = p.Brand
                            })
               .ToList()
               .Select(x => x.Product);  // if you want IEnumerable<Product>
            return products;

        }

    }
}
