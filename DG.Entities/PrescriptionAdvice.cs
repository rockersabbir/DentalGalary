using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("PrescriptionAdvices")]
    public class PrescriptionAdvice : Entity
    {
        public int PrescriptionId { get; set; }

        [ForeignKey("PrescriptionId")]
        public virtual Prescription Prescription { get; set; }

        public int? AdviceConfigurationId { get; set; }

        [ForeignKey("AdviceConfigurationId")]
        public virtual AdviceConfiguration AdviceConfiguration { get; set; }

        [StringLength(500)]
        public string AdviceTextSnapshot { get; set; }

        public int DisplayOrder { get; set; }
    }
}
