using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("Patients")]
    public class Patient : AuditableEntity
    {
        [Display(Name = "Patient ID")]
        [StringLength(50)]
        public string PatientCode { get; set; }

        [Required]
        [Display(Name = "Patient Name")]
        [StringLength(200)]
        public string Name { get; set; }

        [Display(Name = "Age")]
        public int? Age { get; set; }

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Gender")]
        [StringLength(20)]
        public string Gender { get; set; }

        [Required]
        [Display(Name = "Contact Number")]
        [StringLength(50)]
        public string ContactNumber { get; set; }

        [Required]
        [Display(Name = "Address")]
        [StringLength(500)]
        public string Address { get; set; }

        [Display(Name = "Occupation")]
        [StringLength(150)]
        public string Occupation { get; set; }

        [Display(Name = "Employer")]
        [StringLength(200)]
        public string Employer { get; set; }

        [Display(Name = "Parent's Name")]
        [StringLength(200)]
        public string ParentName { get; set; }

        [Display(Name = "Notes")]
        [StringLength(1000)]
        public string Notes { get; set; }

        [Display(Name = "Clinic")]
        public int? BranchId { get; set; }
        [ForeignKey("BranchId")]
        public virtual Branch Branch { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        public virtual ICollection<DentalPatientOperation> DentalPatientOperationCollection { get; set; }

        public Patient()
        {
            IsActive = true;
        }
    }
}
