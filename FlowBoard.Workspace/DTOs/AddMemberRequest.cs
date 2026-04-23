namespace FlowBoard.Workspace.DTOs
{
    public record AddMemberRequest(
        string UserId,
        string Role
    );
}