
using System;

namespace DG.Entities
{
  
    public class AttachementFileType : AuditableEntity
    {
        public string FileTypeName { get; set; }
        public string FormCode { get; set; }
    }
}
