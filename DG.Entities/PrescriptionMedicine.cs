using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("PrescriptionMedicines")]
    public class PrescriptionMedicine : Entity
    {
        public int PrescriptionId { get; set; }

        [ForeignKey("PrescriptionId")]
        public virtual Prescription Prescription { get; set; }

        [Display(Name = "Medicine")]
        public int MedicineConfigurationId { get; set; }

        [ForeignKey("MedicineConfigurationId")]
        public virtual MedicineConfiguration MedicineConfiguration { get; set; }

        [StringLength(200)]
        public string MedicineNameSnapshot { get; set; }

        [StringLength(50)]
        public string StrengthSnapshot { get; set; }

        [Display(Name = "Morning")]
        public decimal Morning { get; set; }

        [Display(Name = "Noon")]
        public decimal Noon { get; set; }

        [Display(Name = "Night")]
        public decimal Night { get; set; }

        [Display(Name = "Days")]
        public int DurationDays { get; set; }

        [Display(Name = "When")]
        [StringLength(50)]
        public string Instruction { get; set; }

        public int DisplayOrder { get; set; }

        [NotMapped]
        public string DoseText
        {
            get { return Morning.ToString("0.##") + " + " + Noon.ToString("0.##") + " + " + Night.ToString("0.##"); }
        }
    }
}
