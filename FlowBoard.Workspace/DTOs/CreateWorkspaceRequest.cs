namespace FlowBoard.Workspace.DTOs
{
    public record CreateWorkspaceRequest(
        string Name,
        string? Description,
        int OwnerId,
        string Visibility,
        string? LogoUrl
    );
}