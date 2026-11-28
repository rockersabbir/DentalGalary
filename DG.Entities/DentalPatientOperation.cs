using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("DentalPatientOperations")]
    public class DentalPatientOperation : AuditableEntity
    {
        [Required]
        [Display(Name = "Serial Number")]
        [StringLength(50)]
        public string SerialNumber { get; set; }

        [Required]
        [Display(Name = "Patient")]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime OperationDate { get; set; }

        [Display(Name = "Chief Complaint")]
        public string ChiefComplaint { get; set; }

        [Display(Name = "Investigation")]
        public string Investigation { get; set; }

        [Display(Name = "Diagnosis")]
        public string Diagnosis { get; set; }

        [Display(Name = "Treatment")]
        public string Treatment { get; set; }

        [Display(Name = "Clinic")]
        public int? BranchId { get; set; }
        [ForeignKey("BranchId")]
        public virtual Branch Branch { get; set; }

        public virtual ICollection<DentalPatientOperationSyndrome> SyndromeCollection { get; set; }
        public virtual ICollection<DentalPatientOperationItem> ItemCollection { get; set; }
    }
}
