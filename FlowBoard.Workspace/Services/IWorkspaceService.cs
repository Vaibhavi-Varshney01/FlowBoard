using FlowBoard.Workspace.DTOs;
using FlowBoard.Workspace.Models;

namespace FlowBoard.Workspace.Services
{
    public interface IWorkspaceService
    {
        Task<Workspace> CreateWorkspace(CreateWorkspaceRequest request);
        Task<Workspace> GetById(int workspaceId);
        Task<List<Workspace>> GetByOwner(int ownerId);
        Task<List<Workspace>> GetByMember(int userId);
        Task<List<Workspace>> GetPublicWorkspaces();
        Task<Workspace> UpdateWorkspace(int workspaceId, UpdateWorkspaceRequest request);
        Task DeleteWorkspace(int workspaceId, int requestingUserId);
        Task<WorkspaceMember> AddMember(int workspaceId, AddMemberRequest request);
        Task RemoveMember(int workspaceId, int userId, int requestingUserId);
        Task<WorkspaceMember> UpdateMemberRole(int workspaceId, int userId, string newRole);
        Task<List<WorkspaceMember>> GetMembers(int workspaceId);
    }
}