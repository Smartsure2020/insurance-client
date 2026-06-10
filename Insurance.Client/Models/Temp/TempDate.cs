using Insurance.Client.Contracts.Reponses;

namespace Insurance.Client.Models.Temp;

public sealed class TempDate
{
    public DateTime Generated { get; set; } = new();
    public bool Opened { get; set; }
    public ClientDetailResponse Client { get; set; } = new();
    public List<FormTempDto> Forms { get; set; } = new();
}
