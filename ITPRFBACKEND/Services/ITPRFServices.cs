using ITPRFBACKEND.DTO;
using ITPRFBACKEND.Models;
using ITPRFBACKEND.NewModels;
using ITPRFBACKEND.Services.Email_Services;
using ITPRFBACKEND.Services.Notification;
using ITPRFBACKEND.UserModels;
using Microsoft.EntityFrameworkCore;

namespace ITPRFBACKEND.Services
{
    public class ITPRFServices : IITPRFServices
    {
        private readonly ItprfContext _itprfContext;
        private readonly CrudDbContext _userDbContext;
        private readonly IEmailService _emailService;
        private readonly INotifService _notifService;
        public ITPRFServices(
            ItprfContext itprfContext, 
            CrudDbContext userContext, 
            IEmailService emailServices,
            INotifService notifService) 
        {
            _itprfContext = itprfContext;
            _userDbContext = userContext;
            _emailService = emailServices;
            _notifService = notifService;
        }


        public async Task<(string Message, bool Success)> CreateITPRFRequest(CreateITPRFDto dto, string email, string name)
        {
            // Get the requesting user
            var user = await _userDbContext.Cruds.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return ("User doesn't exist.", false);

            // Get the project manager
            var projectManager = await _userDbContext.Cruds
                .FirstOrDefaultAsync(u => u.Id == dto.PmId && (u.Role == "User" || u.Role == "Admin"));
            if (projectManager == null) return ("Project manager ID doesn't exist.", false);

            // Create the ITPRF request
            var itprfRequest = new ItprfRequest
            {
                Projecttype = dto.ProjectType,
                Requestid = user.Id,
                Branch = dto.Branch,
                Systemname = dto.SystemName,
                Department = dto.Department,
                Expecteddate = DateOnly.FromDateTime(dto.ExpectedDate),
                Purpose = dto.Purpose,
                Detaileddescription = dto.DetailedDescription,
                Isdeleted = false,
                Requestedby = name,
                Pmid = projectManager.Id
            };

            // Create the project approval
            var projectApproval = new ItprfProjectapproval
            {
                Pmname = projectManager.Name,
                Itprfid = itprfRequest.Itprfid,
                Projectstatus = "Pending"
            };

            // Use a transaction to ensure both are saved together
            using var transaction = await _itprfContext.Database.BeginTransactionAsync();
            try
            {
                await _itprfContext.AddAsync(itprfRequest);
                await _itprfContext.SaveChangesAsync();

                projectApproval.Itprfid = itprfRequest.Itprfid;
                await _itprfContext.AddAsync(projectApproval);
                await _itprfContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ($"Failed to create ITPRF request: {ex.Message}", false);
            }

            // ✅ Build both tasks WITHOUT awaiting them yet
            var notifTask = _notifService.SendNotifAsync(
                userId: projectManager.Id,
                title: "New ITPRF Request",
                projectType: itprfRequest.Projecttype,
                systemName: itprfRequest.Systemname,
                message: $"A new request #{itprfRequest.Itprfid} was submitted by {itprfRequest.Requestedby} from {itprfRequest.Department}.",
                type: "info"
            );

            var emailTask = _emailService.SendEmailAsync(
                toEmail: projectManager.Email,
                subject: "ITPRF Request",
                body: $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8' />
  <meta name='viewport' content='width=device-width, initial-scale=1.0'/>
  <link href='https://fonts.googleapis.com/css2?family=Poppins:wght@400;500;600;700&display=swap' rel='stylesheet'/>
</head>
<style>
@import url('https://fonts.googleapis.com/css2?family=Poppins:wght@400;500;600;700&display=swap');
</style>
<body style='margin:0; padding:0; background-color:#f4f6f9; font-family: Poppins, Arial, sans-serif;'>

  <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#f4f6f9; padding: 40px 0;'>
    <tr>
      <td align='center'>
        <table width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff; border-radius:12px; overflow:hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.08);'>

          <!-- HEADER -->
          <tr>
            <td style='background: linear-gradient(135deg, #1a73e8, #0d47a1); padding: 36px 40px; text-align:center;'>
              <div style='margin-bottom:12px;'>
                <svg xmlns='http://www.w3.org/2000/svg' width='48' height='48' viewBox='0 0 24 24'>
                  <path fill='#ffffff' d='M19 3h-4.18C14.4 1.84 13.3 1 12 1s-2.4.84-2.82 2H5a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V5a2 2 0 0 0-2-2m-7 0a1 1 0 0 1 1 1a1 1 0 0 1-1 1a1 1 0 0 1-1-1a1 1 0 0 1 1-1m2 14H7v-2h7zm3-4H7v-2h10zm0-4H7V7h10z'/>
                </svg>
              </div>
              <h1 style='margin:0; color:#ffffff; font-size:22px; font-weight:700; letter-spacing:1px; font-family:Poppins,Arial,sans-serif;'>ITPRF System</h1>
              <p style='margin:6px 0 0; color:#cce0ff; font-size:13px; font-family:Poppins,Arial,sans-serif;'>IT Project Request Form Notification</p>
            </td>
          </tr>

          <!-- GREETING -->
          <tr>
            <td style='padding: 32px 40px 0;'>
              <h2 style='margin:0; color:#1a1a2e; font-size:19px; font-weight:600; font-family:Poppins,Arial,sans-serif;'>
                Hello, {projectManager.Name}!
              </h2>
              <p style='color:#666; font-size:14px; margin-top:10px; line-height:1.7; font-family:Poppins,Arial,sans-serif;'>
                A new <strong>ITPRF Request</strong> has been submitted and is currently awaiting your approval.
                Please review the details below.
              </p>
            </td>
          </tr>

          <!-- STATUS BADGE -->
          <tr>
            <td style='padding: 14px 40px;'>
              <table cellpadding='0' cellspacing='0'>
                <tr>
                  <td style='background-color:#fff8e1; border-left:4px solid #f9a825; padding:10px 16px; border-radius:4px;'>
                    <table cellpadding='0' cellspacing='0'>
                      <tr>
                        <td style='vertical-align:middle; padding-right:8px;'>
                          <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 24 24'>
                            <path fill='#f57f17' d='M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2m0 18a8 8 0 1 1 8-8a8 8 0 0 1-8 8m.5-13H11v6l5.25 3.15l.75-1.23l-4.5-2.67Z'/>
                          </svg>
                        </td>
                        <td style='vertical-align:middle;'>
                          <span style='color:#f57f17; font-weight:600; font-size:13px; font-family:Poppins,Arial,sans-serif;'>
                            Status: For Pending Approval
                          </span>
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>
            </td>
          </tr>

          <!-- DETAILS TABLE -->
          <tr>
            <td style='padding: 4px 40px 28px;'>
              <table width='100%' cellpadding='0' cellspacing='0'
                     style='border-collapse:collapse; border:1px solid #e8eaf0; border-radius:8px; overflow:hidden;'>
                <tr style='background-color:#1a73e8;'>
                  <td colspan='2' style='padding:11px 16px;'>
                    <table cellpadding='0' cellspacing='0'>
                      <tr>
                        <td style='padding-right:8px; vertical-align:middle;'>
                          <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 24 24'>
                            <path fill='#ffffff' d='M3 13h2v-2H3zm0 4h2v-2H3zm0-8h2V7H3zm4 4h14v-2H7zm0 4h14v-2H7zM7 7v2h14V7z'/>
                          </svg>
                        </td>
                        <td style='vertical-align:middle;'>
                          <span style='color:#fff; font-weight:600; font-size:12px; font-family:Poppins,Arial,sans-serif; text-transform:uppercase; letter-spacing:0.8px;'>
                            Request Details
                          </span>
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
                <tr style='background-color:#f9fafc;'>
                  <td style='padding:12px 16px; width:42%; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='m21.41 11.58l-9-9C12.05 2.22 11.55 2 11 2H4a2 2 0 0 0-2 2v7c0 .55.22 1.05.59 1.42l9 9c.36.36.86.58 1.41.58s1.05-.22 1.41-.59l7-7c.37-.36.59-.86.59-1.41s-.23-1.06-.59-1.42M5.5 7A1.5 1.5 0 0 1 4 5.5A1.5 1.5 0 0 1 5.5 4A1.5 1.5 0 0 1 7 5.5A1.5 1.5 0 0 1 5.5 7'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Request ID</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; font-weight:600; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    #{itprfRequest.Itprfid}
                  </td>
                </tr>
                <tr>
                  <td style='padding:12px 16px; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M12 12a5 5 0 1 0-5-5a5 5 0 0 0 5 5m0 2c-5.33 0-8 2.67-8 4v2h16v-2c0-1.33-2.67-4-8-4'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Requested By</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Requestedby}
                  </td>
                </tr>
                <tr style='background-color:#f9fafc;'>
                  <td style='padding:12px 16px; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M12 12a5 5 0 1 0-5-5a5 5 0 0 0 5 5m0 2c-5.33 0-8 2.67-8 4v2h16v-2c0-1.33-2.67-4-8-4'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>From</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Department}
                  </td>
                </tr>
                <tr>
                  <td style='padding:12px 16px; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M21 16H3V4h18m0-2H3a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h5v2H6v2h12v-2h-2v-2h5a2 2 0 0 0 2-2V4a2 2 0 0 0-2-2'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>System Name</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Systemname}
                  </td>
                </tr>
                <tr style='background-color:#f9fafc;'>
                  <td style='padding:12px 16px; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M10 4H4a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-8z'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Type of Request</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Projecttype}
                  </td>
                </tr>
                <tr>
                  <td style='padding:12px 16px;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M19 4h-1V2h-2v2H8V2H6v2H5a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6a2 2 0 0 0-2-2m0 16H5V10h14zm0-12H5V6h14z'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Date Submitted</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Createdat:MMMM dd, yyyy hh:mm tt}
                  </td>
                </tr>
              </table>
            </td>
          </tr>

          <!-- CTA BUTTON -->
          <tr>
            <td style='padding: 0 40px 36px; text-align:center;'>
              <p style='color:#666; font-size:13px; margin-bottom:18px; font-family:Poppins,Arial,sans-serif;'>
                Click the button below to review and take action on this request.
              </p>
              <a href='https://yourapp.com/requests/{itprfRequest.Itprfid}/review'
                 style='display:inline-block; background:linear-gradient(135deg, #1a73e8, #0d47a1);
                        color:#ffffff; padding:14px 40px; text-decoration:none;
                        border-radius:8px; font-size:14px; font-weight:600;
                        letter-spacing:0.5px; font-family:Poppins,Arial,sans-serif;'>
                Review Request →
              </a>
            </td>
          </tr>

          <!-- DIVIDER -->
          <tr>
            <td style='padding: 0 40px;'>
              <hr style='border:none; border-top:1px solid #e8eaf0; margin:0;'/>
            </td>
          </tr>

          <!-- FOOTER -->
          <tr>
            <td style='background-color:#f9fafc; padding:20px 40px; text-align:center;'>
              <p style='margin:0; color:#aaa; font-size:11px; line-height:1.8; font-family:Poppins,Arial,sans-serif;'>
                This is an automated message from the <strong style='color:#888;'>ITPRF System</strong>.<br/>
                Please do not reply to this email.<br/>
                © {DateTime.Now.Year} ITPRF System. All rights reserved.
              </p>
            </td>
          </tr>

        </table>
      </td>
    </tr>
  </table>

</body>
</html>
        ",
                isHtml: true
            );

            // ✅ Run both tasks at the same time
            try
            {
                await Task.WhenAll(notifTask, emailTask);
            }
            catch
            {
                if (notifTask.IsFaulted)
                    Console.WriteLine($"[WS Notif] Failed: {notifTask.Exception?.GetBaseException().Message}");

                if (emailTask.IsFaulted)
                    Console.WriteLine($"[Email] Failed: {emailTask.Exception?.GetBaseException().Message}");
            }

            return ("ITPRF request successfully created.", true);
        }

        public async Task<(string Message, bool Success)> EditITPRFRequest(CreateITPRFDto dto, int itprfId, string email)
        {
            var user = await _userDbContext.Cruds.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return ("User doesnt exist.", false);

            var request = await _itprfContext.ItprfRequests.FirstOrDefaultAsync(i => i.Itprfid == itprfId);
            if(request == null) return ("ITPRF Id doesnt exist.", false);

            request.Purpose = dto.Purpose;
            request.Expecteddate = DateOnly.FromDateTime(dto.ExpectedDate);
            request.Systemname = dto.SystemName;
            request.Projecttype = dto.ProjectType;
     
            request.Isdeleted = false;
            request.Department = dto.Department;
            request.Detaileddescription = dto.DetailedDescription;
            request.Updatedat = DateTime.UtcNow;
            request.Branch = dto.Branch;

            await _itprfContext.SaveChangesAsync();

            return ("ITPRF request successfully updated.", true);

        }

        public async Task<object> ShowUserRequest(int id)
        {
            var user = await _userDbContext.Cruds.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return null;

            var userRequests = await _itprfContext.ItprfRequests
                .Where(r => r.Requestedby == user.Name)
                .Select(r => new
                {
                    r.Itprfid,
                    r.Projecttype,
                    r.Purpose,
                    r.Expecteddate,
                    
                    ProjectApproval = r.ItprfProjectapprovals.Select(p => new
                    {
                        p.Pmname,
                        
                        p.Projectstatus
                    }).ToList()
                })
                .ToListAsync();

            if (userRequests == null || !userRequests.Any()) return null;

            return userRequests;
        }


        public async Task<(string Message, bool Success)> ProjectApprovalServices(int id, int itprfId, int projectDevId)
        {
            var user = await _userDbContext.Cruds
                .FirstOrDefaultAsync(u => u.Id == id && u.Role == "Project Manager");
            if (user == null) return ("The role of account that you are using is not a project manager role.", false);

            var itprfApproval = await _itprfContext.ItprfProjectapprovals
                .FirstOrDefaultAsync(a => a.Itprfid == itprfId);
            if (itprfApproval == null) return ("ITPRF id doesn't exist.", false);

            // ✅ Fix: removed the hardcoded == 148 condition
            var pDevAdmin = await _userDbContext.Cruds
                .FirstOrDefaultAsync(u => u.Id == projectDevId);
            if (pDevAdmin == null) return ("Project Developer Id doesn't exist.", false);

            // ✅ Fix: fetch the original ItprfRequest to access full fields
            var itprfRequest = await _itprfContext.ItprfRequests
                .FirstOrDefaultAsync(r => r.Itprfid == itprfId);
            if (itprfRequest == null) return ("ITPRF request doesn't exist.", false);

            // Update approval status
            itprfApproval.Projectstatus = "Approved";
            itprfApproval.stages = 1;
            itprfApproval.Approveat = DateTime.UtcNow;
            itprfApproval.remarks = "DONE";

            // Create project developer record
            var pDev = new ItprfProjectdeveloper
            {
                Pmid = itprfApproval.Pmid,
                Pdname = pDevAdmin.Name,
                Status = "Pending",
                Createdat = DateTime.UtcNow,
                itprfid = itprfApproval.Itprfid,
            };

            // ✅ Save everything first before sending notifications
            using var transaction = await _itprfContext.Database.BeginTransactionAsync();
            try
            {
                await _itprfContext.AddAsync(pDev);
                await _itprfContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ($"Failed to save approval: {ex.Message}", false);
            }

            // ✅ Build notif and email tasks (no await yet)
            var notifTask = _notifService.SendNotifAsync(
                userId: pDevAdmin.Id,
                title: "ITPRF Request Approved",
                projectType: itprfRequest.Projecttype,
                systemName: itprfRequest.Systemname,
                message: $"Request #{itprfApproval.Itprfid} for '{itprfRequest.Systemname}' has been approved by Project Manager {user.Name}. Please assign a programmer.",
                type: "success"
            );

            var emailTask = _emailService.SendEmailAsync(
                toEmail: pDevAdmin.Email,
                subject: "ITPRF Request Approved",
                body: $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8' />
  <meta name='viewport' content='width=device-width, initial-scale=1.0'/>
  <link href='https://fonts.googleapis.com/css2?family=Poppins:wght@400;500;600;700&display=swap' rel='stylesheet'/>
</head>
<style>
@import url('https://fonts.googleapis.com/css2?family=Poppins:wght@400;500;600;700&display=swap');
</style>
<body style='margin:0; padding:0; background-color:#f4f6f9; font-family:Poppins,Arial,sans-serif;'>

  <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#f4f6f9; padding:40px 0;'>
    <tr>
      <td align='center'>
        <table width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff; border-radius:12px; overflow:hidden; box-shadow:0 4px 20px rgba(0,0,0,0.08);'>

          <!-- HEADER -->
          <tr>
            <td style='background:linear-gradient(135deg,#1a73e8,#0d47a1); padding:36px 40px; text-align:center;'>
              <div style='margin-bottom:12px;'>
                <svg xmlns='http://www.w3.org/2000/svg' width='48' height='48' viewBox='0 0 24 24'>
                  <path fill='#ffffff' d='M19 3h-4.18C14.4 1.84 13.3 1 12 1s-2.4.84-2.82 2H5a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V5a2 2 0 0 0-2-2m-7 0a1 1 0 0 1 1 1a1 1 0 0 1-1 1a1 1 0 0 1-1-1a1 1 0 0 1 1-1m2 14H7v-2h7zm3-4H7v-2h10zm0-4H7V7h10z'/>
                </svg>
              </div>
              <h1 style='margin:0; color:#ffffff; font-size:22px; font-weight:700; letter-spacing:1px; font-family:Poppins,Arial,sans-serif;'>ITPRF System</h1>
              <p style='margin:6px 0 0; color:#cce0ff; font-size:13px; font-family:Poppins,Arial,sans-serif;'>IT Project Request Form Notification</p>
            </td>
          </tr>

          <!-- GREETING -->
          <tr>
            <td style='padding:32px 40px 0;'>
              <!-- ✅ Fix: use pDevAdmin.Name instead of hardcoded text -->
              <h2 style='margin:0; color:#1a1a2e; font-size:19px; font-weight:600; font-family:Poppins,Arial,sans-serif;'>
                Hello, {pDevAdmin.Name}!
              </h2>
              <p style='color:#666; font-size:14px; margin-top:10px; line-height:1.7; font-family:Poppins,Arial,sans-serif;'>
                The Project Manager <strong>{user.Name}</strong> has approved the ITPRF request below.
                You can now view the request and assign an available programmer to begin development.
              </p>
            </td>
          </tr>

          <!-- STATUS BADGE -->
          <tr>
            <td style='padding:14px 40px;'>
              <table cellpadding='0' cellspacing='0'>
                <tr>
                  <td style='background-color:#e8f5e9; border-left:4px solid #2e7d32; padding:10px 16px; border-radius:4px;'>
                    <table cellpadding='0' cellspacing='0'>
                      <tr>
                        <td style='vertical-align:middle; padding-right:8px;'>
                          <!-- Check Icon -->
                          <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 24 24'>
                            <path fill='#2e7d32' d='M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2m-2 15l-5-5l1.41-1.41L10 14.17l7.59-7.59L19 8z'/>
                          </svg>
                        </td>
                        <td style='vertical-align:middle;'>
                          <span style='color:#2e7d32; font-weight:600; font-size:13px; font-family:Poppins,Arial,sans-serif;'>
                            Status: Approved by Project Manager
                          </span>
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>
            </td>
          </tr>

          <!-- DETAILS TABLE -->
          <tr>
            <td style='padding:4px 40px 28px;'>
              <table width='100%' cellpadding='0' cellspacing='0'
                     style='border-collapse:collapse; border:1px solid #e8eaf0; border-radius:8px; overflow:hidden;'>

                <tr style='background-color:#1a73e8;'>
                  <td colspan='2' style='padding:11px 16px;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='16' height='16' viewBox='0 0 24 24'>
                          <path fill='#ffffff' d='M3 13h2v-2H3zm0 4h2v-2H3zm0-8h2V7H3zm4 4h14v-2H7zm0 4h14v-2H7zM7 7v2h14V7z'/>
                        </svg>
                      </td>
                      <td style='vertical-align:middle;'>
                        <span style='color:#fff; font-weight:600; font-size:12px; font-family:Poppins,Arial,sans-serif; text-transform:uppercase; letter-spacing:0.8px;'>
                          Request Details
                        </span>
                      </td>
                    </tr></table>
                  </td>
                </tr>

                <tr style='background-color:#f9fafc;'>
                  <td style='padding:12px 16px; width:42%; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='m21.41 11.58l-9-9C12.05 2.22 11.55 2 11 2H4a2 2 0 0 0-2 2v7c0 .55.22 1.05.59 1.42l9 9c.36.36.86.58 1.41.58s1.05-.22 1.41-.59l7-7c.37-.36.59-.86.59-1.41s-.23-1.06-.59-1.42M5.5 7A1.5 1.5 0 0 1 4 5.5A1.5 1.5 0 0 1 5.5 4A1.5 1.5 0 0 1 7 5.5A1.5 1.5 0 0 1 5.5 7'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Request ID</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; font-weight:600; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    #{itprfApproval.Itprfid}
                  </td>
                </tr>

                <tr>
                  <td style='padding:12px 16px; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M12 12a5 5 0 1 0-5-5a5 5 0 0 0 5 5m0 2c-5.33 0-8 2.67-8 4v2h16v-2c0-1.33-2.67-4-8-4'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Requested By</td>
                    </tr></table>
                  </td>
                  <!-- ✅ Fix: use itprfRequest.Requestedby (from ItprfRequest, not ItprfProjectapproval) -->
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Requestedby}
                  </td>
                </tr>

                <tr style='background-color:#f9fafc;'>
                  <td style='padding:12px 16px; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M12 12a5 5 0 1 0-5-5a5 5 0 0 0 5 5m0 2c-5.33 0-8 2.67-8 4v2h16v-2c0-1.33-2.67-4-8-4'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Department</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Department}
                  </td>
                </tr>

                <tr>
                  <td style='padding:12px 16px; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M21 16H3V4h18m0-2H3a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h5v2H6v2h12v-2h-2v-2h5a2 2 0 0 0 2-2V4a2 2 0 0 0-2-2'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>System Name</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Systemname}
                  </td>
                </tr>

                <tr style='background-color:#f9fafc;'>
                  <td style='padding:12px 16px; border-bottom:1px solid #eee;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M10 4H4a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-8z'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Project Type</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; border-bottom:1px solid #eee; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Projecttype}
                  </td>
                </tr>

                <tr>
                  <td style='padding:12px 16px;'>
                    <table cellpadding='0' cellspacing='0'><tr>
                      <td style='padding-right:8px; vertical-align:middle;'>
                        <svg xmlns='http://www.w3.org/2000/svg' width='15' height='15' viewBox='0 0 24 24'>
                          <path fill='#1a73e8' d='M19 4h-1V2h-2v2H8V2H6v2H5a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6a2 2 0 0 0-2-2m0 16H5V10h14zm0-12H5V6h14z'/>
                        </svg>
                      </td>
                      <td style='color:#888; font-size:13px; font-family:Poppins,Arial,sans-serif; vertical-align:middle;'>Date Submitted</td>
                    </tr></table>
                  </td>
                  <td style='padding:12px 16px; color:#1a1a2e; font-size:13px; font-family:Poppins,Arial,sans-serif;'>
                    {itprfRequest.Createdat:MMMM dd, yyyy hh:mm tt}
                  </td>
                </tr>

              </table>
            </td>
          </tr>

          <!-- CTA BUTTON -->
          <tr>
            <td style='padding:0 40px 36px; text-align:center;'>
              <p style='color:#666; font-size:13px; margin-bottom:18px; font-family:Poppins,Arial,sans-serif;'>
                Click the button below to view the request and assign a programmer.
              </p>
              <a href='https://yourapp.com/requests/{itprfApproval.Itprfid}'
                 style='display:inline-block; background:linear-gradient(135deg,#1a73e8,#0d47a1);
                        color:#ffffff; padding:14px 40px; text-decoration:none;
                        border-radius:8px; font-size:14px; font-weight:600;
                        letter-spacing:0.5px; font-family:Poppins,Arial,sans-serif;'>
                View Request →
              </a>
            </td>
          </tr>

          <!-- DIVIDER -->
          <tr>
            <td style='padding:0 40px;'>
              <hr style='border:none; border-top:1px solid #e8eaf0; margin:0;'/>
            </td>
          </tr>

          <!-- FOOTER -->
          <tr>
            <td style='background-color:#f9fafc; padding:20px 40px; text-align:center;'>
              <p style='margin:0; color:#aaa; font-size:11px; line-height:1.8; font-family:Poppins,Arial,sans-serif;'>
                This is an automated message from the <strong style='color:#888;'>ITPRF System</strong>.<br/>
                Please do not reply to this email.<br/>
                © {DateTime.Now.Year} ITPRF System. All rights reserved.
              </p>
            </td>
          </tr>

        </table>
      </td>
    </tr>
  </table>

</body>
</html>
        ",
                isHtml: true
            );

            // ✅ Run notif + email at the same time
            try
            {
                await Task.WhenAll(notifTask, emailTask);
            }
            catch
            {
                if (notifTask.IsFaulted)
                    Console.WriteLine($"[WS Notif] Failed: {notifTask.Exception?.GetBaseException().Message}");
                if (emailTask.IsFaulted)
                    Console.WriteLine($"[Email] Failed: {emailTask.Exception?.GetBaseException().Message}");
            }

            return ("ITPRF approved by the project manager.", true);  // ✅ Fix: was returning false
        }

        public async Task<(string Message, bool Success)> DeveloperApprovalServices(int pmid, int userId, int devId)
        {
            var user = await _userDbContext.Cruds.FirstOrDefaultAsync(u => u.Id == userId && u.Role == "Admin");

            if (user == null) return ("User id doesnt exist.", false);

            var projectApprov = await _itprfContext.ItprfProjectdevelopers
                .FirstOrDefaultAsync(pd => pd.Pdid == pmid);
            if (projectApprov == null) return ("project approval id doesnt exist", false);

            projectApprov.Status = "Approved";
            
            await _itprfContext.SaveChangesAsync();

            var devProg = await _userDbContext.Cruds.FirstOrDefaultAsync(u => u.Id == devId && u.Role == "User");

            if (devProg == null) return ("Programmer id doesnt exist.", false);
            //choose developer

            var dev = new ItprfProjectdevelopment
            {
                Devname = devProg.Name,
                Itprfid = projectApprov.itprfid,
            };

            await _itprfContext.ItprfProjectdevelopment.AddAsync(dev);
            await _itprfContext.SaveChangesAsync(); 
            return ("Request succesfully approved by the admin, and there already chosen developer to develop the request.", true);
        }


        // Add ITPRF Approver

        public async Task<(string Message, bool Success)> AddApprover(int id, int userId, int approverRole)
        {
            var user = await _userDbContext.Cruds.FirstOrDefaultAsync(u => u.Id == id );
            if (user == null) return ("User doesnt exist", false);

            var approver = await _userDbContext.Cruds.FirstOrDefaultAsync(u => u.Id == userId);
            if (approver == null) return ("Approver account doesnt exist.", false);
            
            var newApprover = new ItprfApprover
            {
                Approvername = approver.Name,
                Approverid = approver.Id,   
                Approverrole = approverRole
            };

            await _itprfContext.AddAsync(newApprover);
            await _itprfContext.SaveChangesAsync();


            await _emailService.SendEmailAsync(
                toEmail: approver.Email,
                subject: "ITPRF Approver Assignment",
                body: $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8' />
  <meta name='viewport' content='width=device-width, initial-scale=1.0'/>
</head>

<body style='margin:0; padding:0; background-color:#f4f6f9; font-family:Arial, sans-serif;'>

  <table width='100%' cellpadding='0' cellspacing='0' style='padding:30px 10px;'>
    <tr>
      <td align='center'>

        <!-- Main Card -->
        <table width='520' cellpadding='0' cellspacing='0' style='background:#ffffff; border-radius:12px; overflow:hidden; box-shadow:0 6px 18px rgba(0,0,0,0.08);'>
          
          <!-- Header -->
          <tr>
            <td style='background:linear-gradient(90deg,#4e73df,#1cc88a); padding:20px; text-align:center; color:#fff;'>
              <h2 style='margin:0; font-size:20px;'>ITPRF System</h2>
              <p style='margin:5px 0 0; font-size:13px;'>Approver Assignment Notification</p>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style='padding:30px; color:#444; font-size:14px; line-height:1.6;'>

              <p style='margin:0;'>Greetings,</p>
              <h3 style='margin:5px 0 15px; color:#2c3e50;'>{approver.Name}</h3>

              <p>
                You have been assigned as an <strong>Approver</strong> for an ITPRF request.
              </p>

              <!-- Role Badge -->
              <p style='margin:20px 0;'>
                <span style='background:#eef2ff; color:#4e73df; padding:8px 14px; border-radius:20px; font-size:12px; font-weight:600;'>
                  Role: {approverRole}
                </span>
              </p>

              <p>
                Please log in to the system to review and take the necessary action.
              </p>

              <!-- Button -->
              <div style='text-align:center; margin:30px 0;'>
                <a href='#' 
                   style='background:#4e73df; color:#ffffff; padding:12px 25px; text-decoration:none; border-radius:6px; font-weight:600; font-size:14px; display:inline-block;'>
                   View Request
                </a>
              </div>

              <p style='margin-top:30px;'>
                Thank you,<br/>
                <strong>ITPRF System</strong>
              </p>

            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style='background:#f8f9fc; text-align:center; padding:15px; font-size:12px; color:#999;'>
              This is an automated message. Please do not reply.
            </td>
          </tr>

        </table>

      </td>
    </tr>
  </table>

</body>
</html>
",
                isHtml: true
            );


            return ("New Approver Successfully Added.", true);
        }
    }
}
