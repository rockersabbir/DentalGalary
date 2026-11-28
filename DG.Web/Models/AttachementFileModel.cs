using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using DG.Services;
using DG.Entities;

namespace DG.Web.Models
{
    public class AttachementFileModel
    {
        public IEnumerable<HttpPostedFileBase> FileBase { get; set; }
        public int? FileTypeId { get; set; }
        private AttachementFileService _attachementFileService { get; set; }
        public AttachementFileModel()
        {
            _attachementFileService = new AttachementFileService();
        }

        public AttachementFile SaveAttachementFile(HttpPostedFileBase fileBase, string formCode, int? authenticatedUserId, int? fileTypeId, int recordId = 0)
        {
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileBase.FileName);
            var fileExtension = Path.GetExtension(fileBase.FileName);
            // var finalFileName = fileNameWithoutExt + "_" + formId + "_" + string.Format("{0:yyMMddhhmmss}", DateTime.Now) + fileExtension;
            var finalFileName = Guid.NewGuid() + fileExtension;
            string folderPathWithCurrentMonth = "/Uploads/" + DateTime.Now.Year + "/" + DateTime.Now.ToString("MMMM") + "/";
            string serverPath = HttpContext.Current.Server.MapPath("~" + folderPathWithCurrentMonth);
            // If directory does not exist, create it. 
            if (!Directory.Exists(serverPath))
            {
                Directory.CreateDirectory(serverPath);
            }
            var path = Path.Combine(serverPath, finalFileName);
            fileBase.SaveAs(path);

            var attachementFileEntity = new AttachementFile
            {
                OrginalFileName = fileBase.FileName,
                FormCode = formCode,
                RecordId = recordId,
                FileName = finalFileName,
                FileExtension = fileExtension,
                FileTypeId = fileTypeId,
                FileLocation = folderPathWithCurrentMonth + finalFileName,
            };
            _attachementFileService.AddAttachementFile(attachementFileEntity);
            return attachementFileEntity;
        }

        public void DeleteAttachementFile(int id)
        {
            var file = _attachementFileService.GetAttachementFileById(id);
            if (file == null)
            {
                return;
            }
            if (!string.IsNullOrEmpty(file.FileLocation))
            {
                var physicalPath = HttpContext.Current.Server.MapPath("~" + file.FileLocation);
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }
            _attachementFileService.RemoveAttachementFileFromDatabaseById(id);
        }
        public AttachementFile GetAttachementFileById(int id)
        {
            return _attachementFileService.GetAttachementFileById(id);
        }

        public IEnumerable<AttachementFile> GetFilesByFormCode(string formCode, int? recordId)
        {
            return _attachementFileService.GetFilesByFormCode(formCode, recordId);
        }
        public IEnumerable<AttachementFile> GetFilesByFormCodeAndTypeName(string formCode, int? SRecordId, string typeName)
        {
            return _attachementFileService.GetFilesByFormCodeAndTypeName(formCode, SRecordId, typeName);
        }
        public void Dispose()
        {
            _attachementFileService.Dispose();
        }
    }
}