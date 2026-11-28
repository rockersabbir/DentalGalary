using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("MedicineConfigurations")]
    public class MedicineConfiguration : AuditableEntity
    {
        [Required]
        [Display(Name = "Medicine")]
        [StringLength(200)]
        public string Name { get; set; }

        [Display(Name = "Strength")]
        [StringLength(50)]
        public string Strength { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        public MedicineConfiguration()
        {
            IsActive = true;
        }
    }
}
