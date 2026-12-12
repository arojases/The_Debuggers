using Microsoft.EntityFrameworkCore;
using SkillShare.Data;
using SkillShare.Models;

namespace SkillShare.Services
{
    public class SkillService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        public async Task<List<Skill>> GetAllAsync()
        {
            using var db = await dbFactory.CreateDbContextAsync();
            return await db.Skills.Include(s => s.Category)   // also load the category
                                  .OrderByDescending(s => s.CreatedAt).ToListAsync();
        }

        public async Task<List<Skill>> SearchAsync(string? searchText, int? categoryId, string sortBy)
        {
            using var db = await dbFactory.CreateDbContextAsync();

            var query = db.Skills.Include(s => s.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(s => EF.Functions.ILike(s.Title, $"%{searchText.Trim()}%"));
            }

            if (categoryId is not null)
            {
                query = query.Where(s => s.CategoryId == categoryId);
            }

            query = sortBy switch
            {
                "az" => query.OrderBy(s => s.Title),
                "oldest" => query.OrderBy(s => s.CreatedAt),
                _ => query.OrderByDescending(s => s.CreatedAt)
            };

            return await query.ToListAsync();
        }

        public async Task<Skill?> GetByIdAsync(Guid id)
        {
            using var db = await dbFactory.CreateDbContextAsync();
            return await db.Skills.Include(s => s.Category).FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            using var db = await dbFactory.CreateDbContextAsync();
            return await db.Categories.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task CreateAsync(Skill skill, string userId)
        {
            using var db = await dbFactory.CreateDbContextAsync();
            skill.OwnerId = userId;
            skill.CreatedAt = DateTime.UtcNow;
            db.Skills.Add(skill);
            await db.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Skill updated, string userId)
        {
            using var db = await dbFactory.CreateDbContextAsync();
            var skill = await db.Skills.FindAsync(updated.Id);
            if (skill is null || skill.OwnerId != userId) return false;
            skill.Title = updated.Title;
            skill.Description = updated.Description;
            skill.CategoryId = updated.CategoryId;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id, string userId)
        {
            using var db = await dbFactory.CreateDbContextAsync();
            var skill = await db.Skills.FindAsync(id);
            if (skill is null || skill.OwnerId != userId) return false;
            db.Skills.Remove(skill);
            await db.SaveChangesAsync();
            return true;
        }


        public async Task<List<Skill>> GetByOwnerAsync(string userId)
        {
            using var db = await dbFactory.CreateDbContextAsync();

            return await db.Skills
                .AsNoTracking()
                .Include(s => s.Category)
                .Where(s => s.OwnerId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

    }
}
