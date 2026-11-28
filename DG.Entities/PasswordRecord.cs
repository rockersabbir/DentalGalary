using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("PasswordRecords")]
   public class PasswordRecord:Entity
    {
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [MaxLength(1000)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public DateTime? CreateAt { get; set; }
    }
}
