using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("ExpenseCategories")]
    public class ExpenseCategory : AuditableEntity
    {
        [Required]
        [Display(Name = "Name")]
        [StringLength(200)]
        public string Name { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        public ExpenseCategory()
        {
            IsActive = true;
        }
    }
}
