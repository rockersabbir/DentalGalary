using System.ComponentModel.DataAnnotations;

namespace DG.Entities
{
    public abstract class Entity
    {
        [Key]
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
    }
}
