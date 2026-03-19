using ITPRFBACKEND.DTO;
using ITPRFBACKEND.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ITPRFBACKEND.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ITPRFController : ControllerBase
    {
        private readonly IITPRFServices _itprfServices;
        public ITPRFController(IITPRFServices itprfServices)
        {
            _itprfServices = itprfServices;
        }

        [HttpPost("ITPRF-Request")]
        public async Task<IActionResult> CreateItprf([FromForm] CreateITPRFDto dto)
        {
            var email = User?.FindFirst(ClaimTypes.Email)?.Value;
            var name = User?.FindFirst(ClaimTypes.Name)?.Value;
            var result = await _itprfServices.CreateITPRFRequest(dto, email, name);

            if (!result.Success) return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        [HttpPost("ITPRF-Request-Update/{itprfId}")]
        public async Task<IActionResult> UpdateController(CreateITPRFDto dto, int itprfId)
        {
            var email = User?.FindFirst(ClaimTypes.Email)?.Value;
            var result = await _itprfServices.EditITPRFRequest(dto, itprfId, email ?? "");

            if (!result.Success) return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        [HttpGet("ShowUserRequest")]
        public async Task<IActionResult> ShowRequestController()
        {

            // Get the user's ID from claims
            var idClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out int userId))
            {
                return Unauthorized(new { Message = "Invalid user ID." });
            }

            var result = await _itprfServices.ShowUserRequest(int.Parse(idClaim));

            return Ok(result);

        }


        [HttpPost("Project-Approval")]
        public async Task<IActionResult> ApprovalRequestController(int id, int itprfId, int projectDevId)
        {
            var result = await _itprfServices.ProjectApprovalServices(id, itprfId, projectDevId);

            if (!result.Success) return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        [HttpPost("Admin-Final-Approval")]
        public async Task<IActionResult> FinalApproval(int pmid, int userId, int devId)
        {
            var result = await _itprfServices.DeveloperApprovalServices(pmid, userId, devId);
            if (!result.Success) return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }

        [HttpPost("add-itprf-approver")]
        public async Task<IActionResult> AddApproverController(int userId, int approverRole)
        {
            var idClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (idClaim == null) return BadRequest("User Id doesnt exist");
          
            var result = await _itprfServices.AddApprover(int.Parse(idClaim), userId,approverRole);

            if (!result.Success) return BadRequest(new { Message = result.Message });

            return Ok(new { Message = result.Message });
        }
    }
}
