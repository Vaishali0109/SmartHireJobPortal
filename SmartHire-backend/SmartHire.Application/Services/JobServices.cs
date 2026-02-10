using SmartHire.Application.DTO.JobDto;
using SmartHire.Application.Interfaces;
using SmartHire.Domain.Entities;
using SmartHire.Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Application.Services
{
    // Service class implementing job-related business logic
    public class JobServices : IJobService
    {
        // Repository interface for job data access operations
        private readonly IJobContract _jobRepository;

        // Constructor injection for the repository dependency
        public JobServices(IJobContract jobRepository)
        {
            _jobRepository = jobRepository;
        }

        // Adds a new job by mapping AddJobDto to Job entity and calling repository
        public async Task AddJobAsync(AddJobDto newJob)
        {
            var jobEntity = new Job
            {
                EmployerID = newJob.EmployerId,
                Title = newJob.Title,
                Description = newJob.Description,
                CompanyLocation = newJob.CompanyLocation,
                CTC = newJob.CTC,
                PostedDate = newJob.PostedDate,
                ExpiryDate = newJob.ExpiryDate,
                Category = newJob.Category,
                IsActive = newJob.IsActive,
            };
            await _jobRepository.AddJobAsync(jobEntity);
        }

        // Deletes a job based on the provided job ID
        public async Task DeleteJobAsync(int jobId)
        {
            await _jobRepository.DeleteJobAsync(jobId);
        }

        // Retrieves all jobs and maps them to a list of JobDTOs
        public async Task<IEnumerable<JobDTO>> GetAllJobsAsync()
        {
            var jobs = await _jobRepository.GetAllJobsAsync();
            var JobDto = jobs.Select(job => new JobDTO
            {
                JobID = job.JobID,
                EmployerID = job.EmployerID,
                EmployerName = job.Employer?.User?.FullName,
                CompanyName = job.Employer?.CompanyName,
                ContactNumber = job.Employer?.ContactNumber,
                Title = job.Title,
                CompanyLocation = job.CompanyLocation,
                Description = job.Description,
                CTC = job.CTC,
                PostedDate = job.PostedDate,
                ExpiryDate = job.ExpiryDate,
                Category = job.Category,
                IsActive = job.IsActive,
                ApplicationsCount = job.Applications?.Count ?? 0


            });
            return JobDto;
        }

        // Retrieves a specific job by its ID and maps to JobDTO
        public async Task<JobDTO> GetJobByIdAsync(int jobId)
        {
            var jobData = await _jobRepository.GetJobByIdAsync(jobId);
            var jobDto = new JobDTO
            {
                JobID = jobData.JobID,
                EmployerID = jobData.EmployerID,
                EmployerName = jobData.Employer?.User?.FullName,
                CompanyName = jobData.Employer?.CompanyName,
                ContactNumber = jobData.Employer?.ContactNumber,
                Title = jobData.Title,
                CompanyLocation = jobData.CompanyLocation,
                Description = jobData.Description,
                CTC = jobData.CTC,
                PostedDate = jobData.PostedDate,
                Category = jobData.Category,
                IsActive = jobData.IsActive
            };
            return jobDto;
        }

        // Retrieves all jobs posted by a specific employer and maps to JobDTOs
        public async Task<IEnumerable<JobDTO>> PostedJobs(int employerId)
        {
            var jobsList = await _jobRepository.PostedJobs(employerId);
            var jobDtoList = jobsList.Select(jobData => new JobDTO
            {
                JobID = jobData.JobID,
                EmployerID = jobData.EmployerID,
                EmployerName = jobData.Employer?.User?.FullName,
                CompanyName = jobData.Employer?.CompanyName,
                ContactNumber = jobData.Employer?.ContactNumber,
                Title = jobData.Title,
                CompanyLocation = jobData.CompanyLocation,
                Description = jobData.Description,
                CTC = jobData.CTC,
                PostedDate = jobData.PostedDate,
                ExpiryDate = jobData.ExpiryDate,
                Category = jobData.Category,
                ApplicationsCount = jobData.Applications?.Count ?? 0,
                IsActive = jobData.ExpiryDate<DateTime.Now ? false : jobData.IsActive
            });
            return jobDtoList;
        }

        // Searches for jobs matching a keyword and returns a list of JobDTOs
        public async Task<IEnumerable<JobDTO>> SearchJobAsync(string searchWord)
        {
            var jobsList = await _jobRepository.SearchJobAsync(searchWord);
            var jobDtoList = jobsList.Select(jobData => new JobDTO
            {
                JobID = jobData.JobID,
                EmployerID = jobData.EmployerID,
                EmployerName = jobData.Employer?.User?.FullName,
                CompanyName = jobData.Employer?.CompanyName,
                ContactNumber = jobData.Employer?.ContactNumber,
                Title = jobData.Title,
                CompanyLocation = jobData.CompanyLocation,
                Description = jobData.Description,
                CTC = jobData.CTC,
                PostedDate = jobData.PostedDate,
                ExpiryDate = jobData.ExpiryDate,
                Category = jobData.Category,
                IsActive = jobData.IsActive
            });

            return jobDtoList;
        }


        // Updates specific fields (expiry and active status) of an existing job
        public async Task UpdateJobAsync(UpdateJobDTO newJob, int id)
        {
            var existingJob = await _jobRepository.GetJobByIdAsync(id);
            if (existingJob == null) return;

            if(newJob.ExpiryDate != null && newJob.ExpiryDate>DateTime.Now)
            {
                existingJob.ExpiryDate = (DateTime)newJob.ExpiryDate;
                existingJob.IsActive = true;
            }
                

            if(newJob.IsActive != null)
                existingJob.IsActive = (bool)newJob.IsActive;

            await _jobRepository.UpdateJobAsync(existingJob);
        }
    }
}
