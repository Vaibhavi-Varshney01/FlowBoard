namespace FlowBoard.Workspace.DTOs
{
    public record CreateWorkspaceRequest(
        string Name,
        string? Description,
        string OwnerId,
        string Visibility,
        string? LogoUrl
    );
}