using Microsoft.EntityFrameworkCore;
using SkillShare.Data;
using SkillShare.Models;

namespace SkillShare.Services;

public class LearningRequestService(IDbContextFactory<ApplicationDbContext> dbFactory)
{
    public async Task<List<LearningRequest>> GetIncomingAsync(string ownerId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        return await db.LearningRequests
            .AsNoTracking()
            .Include(request => request.Skill)
            .Where(request => request.Skill != null && request.Skill.OwnerId == ownerId)
            .OrderByDescending(request => request.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<LearningRequest>> GetForLearnerAsync(string learnerId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        return await db.LearningRequests
            .AsNoTracking()
            .Include(request => request.Skill)
            .Where(request => request.LearnerId == learnerId)
            .OrderByDescending(request => request.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> RespondAsync(Guid requestId, string ownerId, bool accept)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var newStatus = accept ? "Accepted" : "Rejected";
        var respondedAt = DateTime.UtcNow;

        var updatedCount = await db.LearningRequests
            .Where(request =>
                request.Id == requestId &&
                request.Status == "Pending" &&
                request.Skill != null &&
                request.Skill.OwnerId == ownerId)
            .ExecuteUpdateAsync(updates => updates
                .SetProperty(request => request.Status, newStatus)
                .SetProperty(request => request.RespondedAt, respondedAt));

        return updatedCount == 1;
    }
}
