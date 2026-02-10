using SmartHire.Application.DTO.ResumeDto;
using SmartHire.Application.Interfaces;
using SmartHire.Domain.Entities;
using SmartHire.Infrastructure.Contracts;
using System;
using System.IO;
using System.Threading.Tasks;

namespace SmartHire.Application.Services
{
    /// <summary>
    /// Service class responsible for resume-related operations such as add, delete, download, and retrieve.
    /// Implements the IResumeService interface.
    /// </summary>
    public class ResumeService : IResumeService
    {
        private readonly IResumeContract _resumeContract;

        /// <summary>
        /// Constructor injecting the IResumeContract dependency.
        /// </summary>
        /// <param name="resumeContract">Resume repository contract</param>
        public ResumeService(IResumeContract resumeContract)
        {
            _resumeContract = resumeContract;
        }

        /// <summary>
        /// Adds a new resume by mapping the DTO to the Resume entity.
        /// </summary>
        /// <param name="dto">Resume DTO containing resume data</param>
        /// <returns>Resume DTO of the newly added resume</returns>
        public async Task<ResumeDto> AddResumeAsync(ResumeDto dto)
        {
            var resume = new Resume
            {
                UserID = dto.UserID,
                CoverLetter = dto.CoverLetter,
                FilePath = dto.FilePath,
                UploadedOn = DateTime.Now
            };

            var addedResume = await _resumeContract.AddResumeAsync(resume);

            return new ResumeDto
            {
                ResumeID = addedResume.ResumeID,
                UserID = addedResume.UserID,
                CoverLetter = addedResume.CoverLetter,
                FilePath = addedResume.FilePath,
                UploadedOn = addedResume.UploadedOn
            };
        }

        /// <summary>
        /// Deletes a resume based on the provided resume ID.
        /// </summary>
        /// <param name="resumeId">ID of the resume to delete</param>
        /// <returns>True if deletion was successful; otherwise false</returns>
        public async Task<bool> DeleteResumeAsync(int resumeId)
        {
            return await _resumeContract.DeleteResumeAsync(resumeId);
        }

        /// <summary>
        /// Downloads the resume file as a byte array.
        /// </summary>
        /// <param name="resumeId">ID of the resume to download</param>
        /// <returns>Byte array of file content if found; otherwise null</returns>
        public async Task<byte[]> DownloadResumeAsync(int resumeId)
        {
            var resume = await _resumeContract.GetResumeByIdAsync(resumeId);
            if (resume == null || string.IsNullOrEmpty(resume.FilePath) || !File.Exists(resume.FilePath))
                return null;

            return await File.ReadAllBytesAsync(resume.FilePath);
        }

        /// <summary>
        /// Retrieves resume details by resume ID and maps to ResumeDto.
        /// </summary>
        /// <param name="resumeId">ID of the resume</param>
        /// <returns>Resume DTO if found; otherwise null</returns>
        public async Task<ResumeDto> GetResumeByIdAsync(int resumeId)
        {
            var resume = await _resumeContract.GetResumeByIdAsync(resumeId);
            if (resume == null) return null;

            return new ResumeDto
            {
                ResumeID = resume.ResumeID,
                UserID = resume.UserID,
                CoverLetter = resume.CoverLetter,
                FilePath = resume.FilePath,
                UploadedOn = resume.UploadedOn
            };
        }

        /// <summary>
        /// get resume by user id
        /// </summary>
        public async Task<ResumeDto> GetResumeByUserIdAsync(int userId)
        {
            var resumes = await _resumeContract.GetResumesByUserIdAsync(userId);
            if (resumes == null) return null;
            var resume = resumes.FirstOrDefault();
            return new ResumeDto
            {
                ResumeID = resume.ResumeID,
                UserID = resume.UserID,
                CoverLetter = resume.CoverLetter,
                FilePath = resume.FilePath,
                UploadedOn = resume.UploadedOn
            };


        }

    }
}
