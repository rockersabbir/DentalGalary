using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DG.Entities
{
    [Table("LoginRecords")]
    public class LoginRecord:Entity
    {
        [MaxLength(1000)]
        public string UserId { get; set; }
        [MaxLength(1000)]
        public string SessionId { get; set; }
        public bool LoggedIn { get; set; }
        public DateTime? LoggedInDateTime { get; set; }
    }
}
