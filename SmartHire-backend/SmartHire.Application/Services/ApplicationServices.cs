using SmartHire.Application.DTO.ApplicationDto;
using SmartHire.Application.Interfaces;
using SmartHire.Domain.Entities;
using SmartHire.Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartHire.Application.Services
{
    public class ApplicationServices : IApplicationService
    {
        private readonly IApplicationContract _applicationRepo;
        private readonly IJobContract _jobRepo;
        private readonly IEmailService _emailService;

        public ApplicationServices(IApplicationContract applicationRepo, IEmailService emailService,IJobContract jobRepo)
        {
            _applicationRepo = applicationRepo;
            _emailService = emailService;
            _jobRepo = jobRepo;
        }

        public async Task<int> SubmitApplicationAsync(ApplicationCreateDto dto)
        {
            try
            {
                var application = new SmartHire.Domain.Entities.Application
                {
                    JobID = dto.JobID,
                    JobSeekerID = dto.JobSeekerID,
                    ResumeID = dto.ResumeID,
                    AppliedOn = DateTime.UtcNow,
                    Status = "pending"
                };

                var validJob = _jobRepo.GetJobByIdAsync(dto.JobID);
                if (validJob!=null)
                {
                    var userId = validJob.Result.Employer.User.Email;
                    var employerName = validJob.Result.Employer.User.FullName;
                    var jobTitle = validJob.Result.Title.ToUpper();
                    string emailBody = $@"
                                        <html>
                                        <body style='font-family: Arial, sans-serif;'>
                                            <div style='max-width: 600px; margin: auto; padding: 20px; border-radius: 10px; background-color: #f9f9f9;'>
                                                <div style='text-align: center; margin-bottom: 20px;'>
                                                   <h1 style='color: #1D4ED8;'>SmartHire</h1>
                                                </div>
                                                <h2>Hi {employerName},</h2>
                                                <p>A job seeker has applied to your job <strong>{jobTitle}</strong>.</p>
                                                <p>You can log in to your employer dashboard to view and manage the application.</p>
                                                <p>Best regards,<br><strong>Smart Hire Portal</strong></p>
                                            </div>
                                        </body>
                                        </html>";

                    await _emailService.SendEmailAsync(userId, "New Application", emailBody);
                    return await _applicationRepo.SubmitApplicationAsync(application);
                }
                else
                {
                    throw new KeyNotFoundException("Job not found.");
                }
                
            }
            catch (Exception ex)
            {
                throw new Exception("Error while submitting the application.", ex);
            }
        }

        public async Task<IEnumerable<ApplicationViewDto>> GetApplicationsByJobSeekerAsync(int jobSeekerId)
        {
            try
            {
                var apps = await _applicationRepo.GetApplicationsByJobSeekerAsync(jobSeekerId);

                return apps.Select(app => new ApplicationViewDto
                {
                    ApplicationID = app.ApplicationID,
                    JobID = app.JobID,
                    JobSeekerID = app.JobSeekerID,
                    JobTitle = app.Job?.Title,
                    ResumeID = app.ResumeID,
                    Status = app.Status,
                    AppliedOn = app.AppliedOn,
                    JobSeekerName = app.JobSeeker?.User?.FullName
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving applications for job seeker with ID {jobSeekerId}.", ex);
            }
        }

        public async Task<IEnumerable<ApplicationViewDto>> GetApplicationsByJobIdAsync(int jobId)
        {
            try
            {
                var apps = await _applicationRepo.GetApplicationsByJobIdAsync(jobId);

                return apps.Select(app => new ApplicationViewDto
                {
                    ApplicationID = app.ApplicationID,
                    JobSeekerID = app.JobSeekerID,
                    JobID = app.JobID,
                    ResumeID = app.ResumeID,
                    Status = app.Status,
                    AppliedOn = app.AppliedOn,
                    JobSeekerName = app.JobSeeker?.User?.FullName,
                    JobTitle = app.Job?.Title
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving applications for job ID {jobId}.", ex);
            }
        }

        public async Task<ApplicationViewDto> GetApplicationByIdAsync(int applicationId)
        {
            try
            {
                var app = await _applicationRepo.GetApplicationByIdAsync(applicationId);
                if (app == null) return null;

                return new ApplicationViewDto
                {
                    ApplicationID = app.ApplicationID,
                    JobSeekerID = app.JobSeekerID,
                    JobID = app.JobID,
                    ResumeID = app.ResumeID,
                    Status = app.Status,
                    AppliedOn = app.AppliedOn,
                    JobTitle = app.Job?.Title,
                    JobSeekerName = app.JobSeeker?.User?.FullName
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving application with ID {applicationId}.", ex);
            }
        }

        public async Task<bool> UpdateApplicationStatusAsync(ApplicationUpdateDto dto)
        {
            try
            {
                var app = await _applicationRepo.GetApplicationByIdAsync(dto.ApplicationID);
                if (app == null) return false;

                var validUser = app.JobSeeker?.User?.Email;
                if (validUser != null)
                {

                    var subject = string.Empty;
                    var color = "#1D4ED8";

                    if ( dto.Status.ToLower() == "accepted")
                    {
                         subject = $"Congratulations! Your Application for {app.Job?.Title} has been Accepted";
                         color = "#28a745"; // Green for accepted
                    }
                    else if (dto.Status.ToLower() == "rejected")
                    {
                         subject = $"Update: Your Application for {app.Job?.Title} has been Rejected";
                         color = "#dc3545"; // Red for rejected
                    }
                    else
                    {
                         subject =$"Your application for {app.Job?.Title} is on Hold!";
                         color = "#ffc107"; // Yellow for on hold
                    }

                        var message = $@"
                                    <html>
                                    <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;'>
                                        <div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 20px; border-radius: 10px;'>
                                            <div style='text-align: center; margin-bottom: 20px;'>
                                               <h1 style='color: #1D4ED8;'>SmartHire</h1>
                                            </div>
                                            <h2 style='text-align: center;'>Hi {app.JobSeeker?.User?.FullName ?? "Job Seeker"},</h2>
                                            <p>We wanted to let you know that your application for the job titled:</p>
                                            <p style='font-size: 16px; font-weight: bold; color: #333;'>
                                                ""{app.Job?.Title}""  has been updated to:
                                            </p>
                                            <p style='font-size: 18px; font-weight: bold; color: {color};'>
                                                {dto.Status.ToUpper()}
                                            </p>
                                            <p>You can log in to your account to view more details.</p>
                                            <p>Best regards,<br><strong>Smart Hire Job Portal</strong></p>
                                        </div>
                                    </body>
                                    </html>";

                    app.Status = dto.Status;
                    await _emailService.SendEmailAsync(validUser, subject, message);

                    return await _applicationRepo.UpdateApplicationAsync(app);
                }

                throw new KeyNotFoundException("Job Seeker not found.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating status for application ID {dto.ApplicationID}.", ex);
            }
        }


        public async Task<IEnumerable<ApplicationViewDto>> FilterAndSortApplicationsAsync(int jobId, string sortBy, string filterStatus)
        {
            try
            {
                var apps = await _applicationRepo.FilterAndSortApplicationsAsync(jobId, sortBy, filterStatus);

                return apps.Select(app => new ApplicationViewDto
                {
                    ApplicationID = app.ApplicationID,
                    JobID = app.JobID,
                    JobSeekerID = app.JobSeekerID,
                    ResumeID = app.ResumeID,
                    Status = app.Status,
                    AppliedOn = app.AppliedOn
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error filtering and sorting applications for job ID {jobId}.", ex);
            }
        }
    }
}
