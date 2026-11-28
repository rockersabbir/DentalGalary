using System.ComponentModel.DataAnnotations.Schema;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class GeneralConfigModel : GeneralConfig
    {
        private GeneralConfigService _generalConfigService;

        //[Required]
        //[Remote("IsAgentNameExist", "Agent", AdditionalFields = "InitialAgentName",
        //    ErrorMessage = "Agent Name already Exist")]
        //[Display(Name = "Agent Name")]
        //public new string AgentName
        //{
        //    get { return base.AgentName; }
        //    set { base.AgentName = value; }

        //}

        public GeneralConfigModel()
        {
            _generalConfigService = new GeneralConfigService();
        }

        //public GeneralConfigModel(int? id) : this()
        //{

        //    if (id != null)
        //    {
        //        var categoryEntry = _agentService.GetAgentById(id.Value);
        //        Id = categoryEntry.Id;
        //        AgentName = categoryEntry.AgentName;

        //        CreatedAt = categoryEntry.CreatedAt;
        //        CreatedBy = categoryEntry.CreatedBy;
        //        CreatedByUser = categoryEntry.CreatedByUser;
        //        UpdatedAt = categoryEntry.UpdatedAt;
        //        UpdatedBy = categoryEntry.UpdatedBy;
        //        UpdatedByUser = categoryEntry.UpdatedByUser;
        //        Status = categoryEntry.Status;
        //    }
        //}
        //public IEnumerable<Agent> GetAllAgents()
        //{
        //    return _agentService.GetAllAgents();
        //}
        //public void Add()
        //{
        //    base.Status = 1;
        //    base.CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
        //    _agentService.AddAgent(this);
        //}
        //public void Edit()
        //{
        //    base.UpdatedAt = DateTime.Now;
        //    base.UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
        //    _agentService.EditAgent(this);
        //}
        //public void Delete(int id)
        //{
        //    _agentService.DeleteAgent(id, AuthenticatedUser.GetUserFromIdentity().UserId.ToString());
        //}

        //public bool IsAgentNameExist(string AgentName, string InitialAgentName)
        //{
        //    return _agentService.IsAgentNameExist(AgentName, InitialAgentName);
        //}

        public void Dispose()
        {
            _generalConfigService.Dispose();
        }
    }
}