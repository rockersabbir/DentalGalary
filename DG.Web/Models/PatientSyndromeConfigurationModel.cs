using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class PatientSyndromeConfigurationModel : PatientSyndromeConfiguration
    {
        private PatientSyndromeConfigurationService _service;

        public PatientSyndromeConfigurationModel()
        {
            _service = new PatientSyndromeConfigurationService();
            IsActive = true;
        }

        public PatientSyndromeConfigurationModel(int? id) : this()
        {
            if (id != null)
            {
                var entry = _service.GetById(id.Value);
                if (entry != null)
                {
                    Id = entry.Id;
                    Name = entry.Name;
                    DisplayOrder = entry.DisplayOrder;
                    IsQuestionType = entry.IsQuestionType;
                    IsActive = entry.IsActive;
                    Status = entry.Status;
                    CreatedAt = entry.CreatedAt;
                    CreatedBy = entry.CreatedBy;
                    UpdatedAt = entry.UpdatedAt;
                    UpdatedBy = entry.UpdatedBy;
                }
            }
        }

        public IEnumerable<PatientSyndromeConfiguration> GetAllConfigurations()
        {
            return _service.GetAllConfigurations();
        }

        public IEnumerable<PatientSyndromeConfiguration> GetActiveConfigurations()
        {
            return _service.GetActiveConfigurations();
        }

        public void AddConfiguration()
        {
            base.Status = 1;
            base.CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _service.AddConfiguration(this);
        }

        public void EditConfiguration()
        {
            base.UpdatedAt = DateTime.Now;
            base.UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _service.EditConfiguration(this);
        }

        public void DeleteConfiguration(int id)
        {
            _service.DeleteConfiguration(id, AuthenticatedUser.GetUserFromIdentity().UserId.ToString());
        }

        public void Dispose()
        {
            _service.Dispose();
        }
    }
}
