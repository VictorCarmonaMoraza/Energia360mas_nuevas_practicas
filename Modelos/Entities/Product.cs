using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modelos.Entities
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Column(TypeName = "varchar(150)")]
        public string ProductName { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string ProductType { get; set; }

        public DateTime CreatedAt { get; set; }

        // Relaciones necesarias para el filtrado por marca

        public List<ProductPrice> Prices { get; set; } = new List<ProductPrice>();

        public List<ProductLocation> Locations { get; set; } = new List<ProductLocation>();

        public List<ProductDetail> Details { get; set; } = new List<ProductDetail>();
    }
}
