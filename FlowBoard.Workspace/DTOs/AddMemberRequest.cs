namespace FlowBoard.Workspace.DTOs
{
    public record AddMemberRequest(
        int UserId,
        string Role
    );
}