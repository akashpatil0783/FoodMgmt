using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMgmt.Domin.Entity
{
   public class Product:BaseAdutityEntity
    {
        public int ProductId {  get; set; }

        public long BrandId {  get; set; }

        public string ProductName {  get; set; }=string.Empty;

        public string ProductDescrptiones { get; set; } = string.Empty;

        public Brand Brand { get; set; }
    }
}
