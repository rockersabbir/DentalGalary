using DG.Entities;
using DG.Services;
using System.Collections.Generic;

namespace DG.Web.Models
{
    public class AttachementFileTypeModel : AttachementFileType
    {
        private AttachementFileTypeService _attachementFileTypeService;

        public AttachementFileTypeModel()
        {
            _attachementFileTypeService = new AttachementFileTypeService();
        }

        public AttachementFileTypeModel(int id) : this()
        {
            var attachementFileTypeEntity = _attachementFileTypeService.GetAttachementFileType(id);
            if (attachementFileTypeEntity != null)
            {
                Id = attachementFileTypeEntity.Id;
                FormCode = attachementFileTypeEntity.FormCode;
                FileTypeName = attachementFileTypeEntity.FileTypeName;
            }
        }

        public IEnumerable<AttachementFileType> GetAllAttachementFileType()
        {
            return _attachementFileTypeService.GetAllAttachementFileTypes();
        }
        public void AddAttachementFileType()
        {
            this.CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _attachementFileTypeService.AddAttachementFileType(this);
        }

        public void EditAttachementFileType()
        {
            this.UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _attachementFileTypeService.EditAttachementFileType(this);
        }

        public void DeleteAttachementFileType(int id)
        {
            _attachementFileTypeService.DeleteAttachementFileType(id);
        }

        public AttachementFileType GetAttachementTypeByFormCodeAndTypeName(string formCode, string typeName)
        {
            return _attachementFileTypeService.GetAttachementFileTypeByFormCodeAndTypeName(formCode, typeName);
        }
        public void Dispose()
        {
            _attachementFileTypeService.Dispose();
        }
    }
}