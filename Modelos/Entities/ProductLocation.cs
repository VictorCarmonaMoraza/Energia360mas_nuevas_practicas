using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entities
{
    public class ProductLocation
    {
        [Key]
        public int LocationID { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string LocationType { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string Country { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string Region { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string City { get; set; }

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public DateTime CreatedAt { get; set; }

        // Relación con Product
        public Product Product { get; set; }
    }
}
