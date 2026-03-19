using ITPRFBACKEND.DTO;
using System.ComponentModel.DataAnnotations;

namespace ITPRFBACKEND.Services
{
    public interface IITPRFServices
    {
        Task<(string Message, bool Success)> CreateITPRFRequest(CreateITPRFDto dto, string email, string Name);
        Task<(string Message, bool Success)> EditITPRFRequest(CreateITPRFDto dto, int itprfId, string email);
        Task<object> ShowUserRequest(int id);

        //Approval
        Task<(string Message, bool Success)> ProjectApprovalServices(int  id, int itprfId, int projectDevId);

        //Project Developer Approval
        Task<(string Message, bool Success)> DeveloperApprovalServices(int pmid, int userId, int devId);

        //Add Approver
        Task<(string Message, bool Success)> AddApprover(int id, int userId, int approverRole);
    }
}
