using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DG.Entities
{

    [Table("GeneralConfigs")]
    public class GeneralConfig : AuditableEntity
    {
        [Required]
        public string ConfigKey { get; set; }
        [Required]
        public string ConfigValue { get; set; }

       
    }
}
