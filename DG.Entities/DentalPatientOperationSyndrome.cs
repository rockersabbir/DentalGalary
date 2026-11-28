using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("DentalPatientOperationSyndromes")]
    public class DentalPatientOperationSyndrome : Entity
    {
        public int DentalPatientOperationId { get; set; }

        [ForeignKey("DentalPatientOperationId")]
        public virtual DentalPatientOperation DentalPatientOperation { get; set; }

        public int? PatientSyndromeConfigurationId { get; set; }

        [ForeignKey("PatientSyndromeConfigurationId")]
        public virtual PatientSyndromeConfiguration PatientSyndromeConfiguration { get; set; }

        [Display(Name = "Syndrome")]
        [StringLength(500)]
        public string SyndromeNameSnapshot { get; set; }

        [Display(Name = "Question Type")]
        public bool IsQuestionTypeSnapshot { get; set; }

        [Display(Name = "Response")]
        public bool? Response { get; set; }

        public int DisplayOrder { get; set; }
    }
}
