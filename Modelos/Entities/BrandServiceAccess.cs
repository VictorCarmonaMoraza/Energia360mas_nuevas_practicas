using System.ComponentModel.DataAnnotations;

namespace Modelos.Entities
{
    public class BrandServiceAccess
    {
        [Key]
        public int AccessID { get; set; }

        public int BrandID { get; set; }

        public string ServiceName { get; set; }

        public bool IsEnabled { get; set; }

        // Navigation property (opcional pero recomendado)
        public Brand Brand { get; set; }
    }
}

