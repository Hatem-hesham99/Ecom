using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities
{
    public class Photo : BaseEntity<int>
    {
        public string ImageName { get; set; }

        public int productionID { get; set; }

        [ForeignKey(nameof(productionID))]
        public virtual Product Product { get; set; }


    }
}
