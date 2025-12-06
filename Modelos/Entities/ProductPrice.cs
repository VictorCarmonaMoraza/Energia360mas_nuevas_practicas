using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entities
{
    public class ProductPrice
    {
        [Key]
        public int PriceID { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string PriceType { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }

        // Relación con Product
        public Product Product { get; set; }
    }
}
