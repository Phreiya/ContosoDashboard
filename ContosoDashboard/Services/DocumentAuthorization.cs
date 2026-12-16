using ContosoDashboard.Data;
using ContosoDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoDashboard.Services;

public sealed class DocumentAuthorization
{
    private readonly ApplicationDbContext _context;
    public DocumentAuthorization(ApplicationDbContext context) => _context = context;

    public async Task<(bool Allowed, Document? Document)> GetAuthorizedDocumentAsync(int userId, int documentId)
    {
        var document = await _context.Documents
            .Include(d => d.Project).ThenInclude(p => p!.ProjectMembers)
            .Include(d => d.Shares)
            .FirstOrDefaultAsync(d => d.DocumentId == documentId);
        if (document is null) return (false, null);
        var user = await _context.Users.FindAsync(userId);
        if (user is null) return (false, null);
        if (document.UploaderUserId == userId || user.Role == UserRole.Administrator) return (true, document);
        if (document.Shares.Any(s => s.RecipientUserId == userId || s.TeamKey == user.Department)) return (true, document);
        if (document.ProjectId.HasValue)
        {
            if (document.Project?.ProjectManagerId == userId || user.Role == UserRole.ProjectManager)
                return (true, document);
            if (document.Project?.ProjectMembers.Any(m => m.UserId == userId) == true)
                return (true, document);
        }
        return (false, document);
    }

    public async Task<bool> CanUploadToProjectAsync(int userId, int? projectId)
    {
        if (!projectId.HasValue) return true;
        var user = await _context.Users.FindAsync(userId);
        if (user is null) return false;
        var project = await _context.Projects.Include(p => p.ProjectMembers).FirstOrDefaultAsync(p => p.ProjectId == projectId.Value);
        if (project is null) return false;
        return user.Role is UserRole.Administrator or UserRole.ProjectManager
            || project.ProjectManagerId == userId
            || project.ProjectMembers.Any(m => m.UserId == userId);
    }
}
