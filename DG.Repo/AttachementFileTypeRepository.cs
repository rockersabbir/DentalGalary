using DG.Entities;
using System.Collections.Generic;
using System.Linq;

namespace DG.Repo
{
    public class AttachementFileTypeRepository : Repository<AttachementFileType>
    {
        private SCHMDbContext _context;
        public AttachementFileTypeRepository(SCHMDbContext context)
           : base(context)
        {
            _context = context;
        }
        public IEnumerable<AttachementFileType> GetAllAttachementFileTypesByFormId(string formCode)
        {
            var attachementFileTypes = _context.AttachementFileTypes.Where(x => !x.IsDeleted && x.FormCode == formCode).OrderBy(x => x.FileTypeName);
            return attachementFileTypes;
        }
        public AttachementFileType GetAttachementFileTypeByFormIdAndTypeName(string formCode, string typeName)
        {
            var attachementFileType = _context.AttachementFileTypes.FirstOrDefault(x => !x.IsDeleted && x.FormCode == formCode && x.FileTypeName.ToUpper().Contains(typeName.ToUpper()));
            return attachementFileType;
        }
    }

}
