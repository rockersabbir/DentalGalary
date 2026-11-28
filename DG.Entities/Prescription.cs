using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("Prescriptions")]
    public class Prescription : AuditableEntity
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

        [Display(Name = "Operation")]
        public int? DentalPatientOperationId { get; set; }

        [ForeignKey("DentalPatientOperationId")]
        public virtual DentalPatientOperation DentalPatientOperation { get; set; }

        [Display(Name = "Clinic")]
        public int? BranchId { get; set; }

        [ForeignKey("BranchId")]
        public virtual Branch Branch { get; set; }

        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime PrescriptionDate { get; set; }

        [Display(Name = "Notes")]
        [StringLength(1000)]
        public string Notes { get; set; }

        public virtual ICollection<PrescriptionMedicine> MedicineCollection { get; set; }
        public virtual ICollection<PrescriptionAdvice> AdviceCollection { get; set; }
    }
}
