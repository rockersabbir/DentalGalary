using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("Branches")]
    public class Branch : AuditableEntity
    {
        [Required]
        [Display(Name = "Clinic")]
        [StringLength(200)]
        public string Name { get; set; }

        [Display(Name = "Address")]
        [StringLength(500)]
        public string Address { get; set; }

        [Display(Name = "Phone")]
        [StringLength(50)]
        public string Phone { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        public Branch()
        {
            IsActive = true;
        }
    }
}
