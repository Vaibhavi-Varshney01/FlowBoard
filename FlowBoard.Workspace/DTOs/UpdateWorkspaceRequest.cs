namespace FlowBoard.Workspace.DTOs
{
    public record UpdateWorkspaceRequest(
        string Name,
        string? Description,
        string Visibility,
        string? LogoUrl
    );
}