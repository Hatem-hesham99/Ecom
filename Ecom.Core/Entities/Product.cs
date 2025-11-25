using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public List<Photo> Photos { get; set; } 
        public int CategoryaId { get; set; }
        [ForeignKey(nameof(CategoryaId))]
        public virtual Category Category { get; set; }
    }
}
