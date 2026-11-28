using DG.Entities;
using DG.Repo;
using System.Collections.Generic;


namespace DG.Services
{
    public class AttachementFileService
    {
        private SCHMDbContext _context;
        private AttachementFileUnitOfWork _attachementFileUnitOfWork;

        public AttachementFileService()
        {
            _context = new SCHMDbContext();
            _attachementFileUnitOfWork = new AttachementFileUnitOfWork(_context);
        }

        public IEnumerable<AttachementFile> GetAttachementFiles()
        {
            return _attachementFileUnitOfWork.AttachementFileRepository.GetAll();
        }
        public AttachementFile GetAttachementFileById(int id)
        {

            return _attachementFileUnitOfWork.AttachementFileRepository.GetById(id);
        }
        public void AddAttachementFile(AttachementFile attachementFile)
        {
            _attachementFileUnitOfWork.AttachementFileRepository.Add(attachementFile);
            _attachementFileUnitOfWork.Save();
        }
        public void EditAttachementFile()
        {
            _attachementFileUnitOfWork.Save();
        }
        public IEnumerable<AttachementFile> GetFilesByFormCode(string formCode, int? recordId)
        {
            return _attachementFileUnitOfWork.AttachementFileRepository.GetFilesByFormCode(formCode, recordId);
        }
        public IEnumerable<AttachementFile> GetFilesByFormCodeAndTypeName(string SFormCode, int? SRecordId, string STypeName)
        {
            return _attachementFileUnitOfWork.AttachementFileRepository.GetFilesByFormCodeAndTypeName(SFormCode, SRecordId, STypeName);
        }
        public void RemoveAttachementFileFromDatabaseById(int id)
        {
            _attachementFileUnitOfWork.AttachementFileRepository.DeletePermanent(id);
            _attachementFileUnitOfWork.Save();
        }
        public void Dispose()
        {
            _attachementFileUnitOfWork.Dispose();
        }
    }
}
