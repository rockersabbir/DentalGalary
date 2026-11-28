using DG.Entities;
using System.Collections.Generic;
using System.Linq;

namespace DG.Repo
{
    public class AttachementFileRepository : BaseRepository<AttachementFile>
    {
        private SCHMDbContext _context;

        public AttachementFileRepository(SCHMDbContext context) : base(context)
        {
            _context = context;

        }
        public IEnumerable<AttachementFile> GetFilesByFormId(string SFormCode, int? SFileTypeId, string SFileName, int? SRecordId)
        {
            return _context.AttachementFiles.Where(x => !x.IsDeleted && x.FormCode == SFormCode && (SFileTypeId == null || x.FileTypeId == SFileTypeId) && (SFileName == null || x.FileName == SFileName) && (SRecordId == null || x.RecordId == SRecordId)).ToList();
        }
        public IEnumerable<AttachementFile> GetFilesByFormCode(string formCode, int? recordId)
        {
            return _context.AttachementFiles.Where(x => !x.IsDeleted && x.FormCode == formCode && (recordId == null || x.RecordId == recordId)).ToList();
        }
        public IEnumerable<AttachementFile> GetFilesByFormCodeAndTypeName(string SFormCode, int? SRecordId, string typeName)
        {
            return _context.AttachementFiles.Where(x => !x.IsDeleted && x.FormCode == SFormCode && (SRecordId == null || x.RecordId == SRecordId) && (typeName == null || x.FileType.FileTypeName == typeName)).ToList();
        }
    }
}
