using Domain.Entities.JopSeeker;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IProfileRepository
    {
        Task<JobSeekerProfile?> GetProfileSettingsById(Guid id);
        Task<List<JobSeekerProfile>> GetProfilesSettings();
        Task<Guid> CreateProfileSettings(JobSeekerProfile settings);
        Task<bool> UpdateProfileSettings(JobSeekerProfile newSettings);
        Task<bool> DeleteProfileSettings(Guid id);
    }
}
