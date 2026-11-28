using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DG.Entities
{
    [Table("UserRolePermissions")]
    public class UserRolePermission : Entity
    {
        public int RoleId { get; set; }
        [ForeignKey("RoleId")]
        public virtual UserRole Role { get; set; }
        [MaxLength(1000)]
        public string Permission { get; set; }
    }
}
