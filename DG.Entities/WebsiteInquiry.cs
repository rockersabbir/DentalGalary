using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("WebsiteInquiries")]
    public class WebsiteInquiry : AuditableEntity
    {
        [Required]
        [StringLength(200)]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [StringLength(200)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Preferred date")]
        [DataType(DataType.Date)]
        public DateTime? PreferredDate { get; set; }

        [StringLength(1000)]
        [Display(Name = "Message")]
        public string Message { get; set; }
    }
}
