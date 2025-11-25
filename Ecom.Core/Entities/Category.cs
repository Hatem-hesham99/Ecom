using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Entities
{
    public class Category : BaseEntity<int>
    {
        public string Name { get; set; }

        public string Description { get; set; }



        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public ICollection<Product> products { get; set; } = new HashSet<Product>();

    }
}
