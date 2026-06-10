namespace Insurance.Client.Models.Temp;

public sealed class FormTempDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool Selected { get; set; }
    public bool Complete { get; set; }
}
