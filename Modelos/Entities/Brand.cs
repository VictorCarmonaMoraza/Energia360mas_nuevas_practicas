using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modelos.Entities
{
    public class Brand
    {
        [Key]
        public int BrandID { get; set; }

        [Column(TypeName = "varchar(150)")]
        public string BrandName { get; set; }
        
    }
}
