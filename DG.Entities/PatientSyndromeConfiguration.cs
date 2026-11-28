using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("PatientSyndromeConfigurations")]
    public class PatientSyndromeConfiguration : AuditableEntity
    {
        [Required]
        [Display(Name = "Name")]
        [StringLength(500)]
        public string Name { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Question Type")]
        public bool IsQuestionType { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        public PatientSyndromeConfiguration()
        {
            IsActive = true;
        }
    }
}
