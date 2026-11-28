using DG.Entities;
using DG.Repo;
using System;
using System.Collections.Generic;
using System.Linq;


namespace DG.Services
{
    public class AttachementFileTypeService
    {
        private SCHMDbContext _context;
        private AttachementFileTypeUnitOfWork _attachementFileTypeUnitOfWork;

        public AttachementFileTypeService()
        {
            _context = new SCHMDbContext();
            _attachementFileTypeUnitOfWork = new AttachementFileTypeUnitOfWork(_context);
        }

        public IEnumerable<AttachementFileType> GetAllAttachementFileTypes()
        {
            var attachementFileTypes = _attachementFileTypeUnitOfWork.AttachementFileTypeRepository.GetAll().OrderBy(x => x.FormCode).ThenBy(x => x.FileTypeName);
            return attachementFileTypes;
        }
        public IEnumerable<AttachementFileType> GetAllAttachementFileTypesByFormCode(string formCode)
        {
            var attachementFileTypes = _attachementFileTypeUnitOfWork.AttachementFileTypeRepository.GetAllAttachementFileTypesByFormId(formCode);
            return attachementFileTypes;
        }
        public AttachementFileType GetAttachementFileTypeByFormCodeAndTypeName(string formCode, string typeName)
        {
            var attachementFileType = _attachementFileTypeUnitOfWork.AttachementFileTypeRepository.GetAttachementFileTypeByFormIdAndTypeName(formCode, typeName);
            return attachementFileType;
        }
        public AttachementFileType GetAttachementFileType(int id)
        {
            AttachementFileType attachementFileType = _attachementFileTypeUnitOfWork.AttachementFileTypeRepository.GetById(id);
            return attachementFileType;
        }
        public void AddAttachementFileType(AttachementFileType attachementFileType)
        {
            var newAttachementFileType = new AttachementFileType
            {
                FileTypeName = attachementFileType.FileTypeName,
                FormCode = attachementFileType.FormCode,
                CreatedBy = attachementFileType.CreatedBy
            };
            _attachementFileTypeUnitOfWork.AttachementFileTypeRepository.Add(newAttachementFileType);
            _attachementFileTypeUnitOfWork.Save();
        }
        public void EditAttachementFileType(AttachementFileType attachementFileType)
        {
            var newAttachementFileType = GetAttachementFileType(attachementFileType.Id);
            newAttachementFileType.FileTypeName = attachementFileType.FileTypeName;
            newAttachementFileType.FormCode = attachementFileType.FormCode;
            newAttachementFileType.UpdatedAt = attachementFileType.UpdatedAt;
            newAttachementFileType.UpdatedBy = attachementFileType.UpdatedBy;
            _attachementFileTypeUnitOfWork.Save();
        }

        public void DeleteAttachementFileType(int id)
        {
            _attachementFileTypeUnitOfWork.AttachementFileTypeRepository.Delete(id);
            _attachementFileTypeUnitOfWork.Save();
        }
        public void Dispose()
        {
            _attachementFileTypeUnitOfWork.Dispose();
        }
    }
}
