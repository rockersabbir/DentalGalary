using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("AdviceConfigurations")]
    public class AdviceConfiguration : AuditableEntity
    {
        [Required]
        [Display(Name = "Advice")]
        [StringLength(500)]
        public string Name { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        public AdviceConfiguration()
        {
            IsActive = true;
        }
    }
}
