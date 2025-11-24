using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMgmt.Domin.Entity
{
   public class Brand
    {
        
        public long BrandId {  get; set; }

        public string BrandName { get; set; }

        public long BrandNo {  get; set; }

        public string BrandDescription {  get; set; }

        public string DisplayName { get; set; }

        

    }
}
