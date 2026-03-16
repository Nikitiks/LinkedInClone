using Domain.Entities.JopSeeker;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly ApplicationContext _context;
        public ProfileRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Guid> CreateProfileSettings(JobSeekerProfile settings)
        {
            await _context.ProfilesSettings.AddAsync(settings);
            await _context.SaveChangesAsync();

            return settings.Id;
        }

        public async Task<bool> DeleteProfileSettings(Guid id)
        {
            _context.ProfilesSettings.Remove(new JobSeekerProfile { Id = id});
            var res = await _context.SaveChangesAsync();

            return res > 0;
        }

        public async Task<JobSeekerProfile?> GetProfileSettingsById(Guid id)
        {
            return await _context.ProfilesSettings.FindAsync(id);
        }

        public async Task<List<JobSeekerProfile>> GetProfilesSettings()
        {
            return await _context.ProfilesSettings.ToListAsync();
        }

        public async Task<bool> UpdateProfileSettings(JobSeekerProfile newSettings)
        {
            _context.ProfilesSettings.Update(newSettings);
            var res = await _context.SaveChangesAsync();

            return res > 0;
        }
    }
}
