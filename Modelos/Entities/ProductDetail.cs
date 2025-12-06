using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entities
{
    public class ProductDetail
    {
        [Key]
        public int DetailID { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string DetailType { get; set; }

        [Column(TypeName = "varchar(max)")]
        public string Description { get; set; }

        // Metadata en SQL suele ser JSON → varchar(max)
        [Column(TypeName = "varchar(max)")]
        public string Metadata { get; set; }

        public DateTime CreatedAt { get; set; }

        // Relación con Product (1:N)
        public Product Product { get; set; }
    }
}
