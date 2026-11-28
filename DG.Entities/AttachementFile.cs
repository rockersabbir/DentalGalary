
using System;
using System.ComponentModel.DataAnnotations;

namespace DG.Entities
{
    public class AttachementFile : Entity
    {
        [Required]
        public string FormCode { get; set; }
        public int RecordId { get; set; }
        public int? FileTypeId { get; set; }
        public virtual AttachementFileType FileType { get; set; }
        public string FileName { get; set; }
        public string OrginalFileName { get; set; }
        public string FileExtension { get; set; }
        public string FileLocation { get; set; }

        
    }
}
