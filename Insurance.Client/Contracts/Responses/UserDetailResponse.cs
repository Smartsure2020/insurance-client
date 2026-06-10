namespace Insurance.Client.Contracts.Reponses;

public sealed class UserDetailResponse
{
    public int Id { get; init; }
    public string UserType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string Cell { get; set; } = string.Empty;
}
