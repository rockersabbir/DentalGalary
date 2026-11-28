using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("PasswordPolicyConfigs")]
   public class PasswordPolicyConfig:AuditableEntity
    {
        [Display(Name = "User Type")]
        [MaxLength(1000)]
        public string UserType { get; set; }
        [Display(Name = "Max Length")]
        public int MaxLegth { get; set; }
        [Display(Name = "Min Length")]
        public int MinLegth { get; set; }

        [Display(Name = "Lower Case")]
        public bool RequireLowerCase { get; set; }
        [Display(Name = "Min Lower Case")]
        public int? MinLowerCase { get; set; }

        [Display(Name = "Upper Case")]
        public bool RequireUpperCase { get; set; }
        [Display(Name = "Min Upper Case")]
        public int? MinUpperCase { get; set; }

        [Display(Name = "Special Character")]
        public bool RequireSpecialChar { get; set; }
        [Display(Name = "Min Special Character")]
        public int? MinSpecialChar { get; set; }

        [Display(Name = "Numeric Character")]
        public bool RequiredNumericChar { get; set; }
        [Display(Name = "Min Numeric Character")]
        public int? MinNumber { get; set; }

        [Display(Name = "Un-authorize Access no. for Lock")]
        public int? LockUnathorizeAccess { get; set; }
        

        [Display(Name = "Password Expire")]
   
        public int? PasswordExpire { get; set; }

        [Display(Name = "Session Time Out (Min)")]
     
        public int? SessionOutTime { get; set; }


    }
}
