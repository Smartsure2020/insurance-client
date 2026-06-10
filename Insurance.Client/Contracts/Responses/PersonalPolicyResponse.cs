namespace Insurance.Client.Contracts.Reponses;

public sealed class PersonalPolicyResponse
{
    public string AccountId { get; set; }
    public DateTime  DateCreated { get; set; }
    public bool  Active { get; set; }
    public PolicyItemResponse Policy { get; set; } = new();
}