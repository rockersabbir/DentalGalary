using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("DentalPatientOperationItems")]
    public class DentalPatientOperationItem : Entity
    {
        public int DentalPatientOperationId { get; set; }

        [ForeignKey("DentalPatientOperationId")]
        public virtual DentalPatientOperation DentalPatientOperation { get; set; }

        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ItemDate { get; set; }

        [Display(Name = "Treatment Record")]
        [StringLength(1000)]
        public string TreatmentRecord { get; set; }

        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Display(Name = "Paid")]
        public decimal Paid { get; set; }

        [Display(Name = "Due")]
        public decimal Due { get; set; }

        [Display(Name = "Patient Signature")]
        [StringLength(200)]
        public string PatientSignature { get; set; }

        [Display(Name = "Doctor Signature")]
        [StringLength(200)]
        public string DoctorSignature { get; set; }
    }
}
