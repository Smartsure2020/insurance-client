namespace Insurance.Client.Contracts.Requests;

public sealed class SignatureRequest
{
    public string AccountId { get; set; } = string.Empty;
    public string Signature { get; set; } = string.Empty;
    public string SignatureContentType { get; set; } = string.Empty;
    public int Height { get; set; }
    public int Width { get; set; }

    public string SignatureInitial { get; set; } = string.Empty;
    public string SignatureInitialContentType { get; set; } = string.Empty;
    public int InitialHeight { get; set; }
    public int InitialWidth { get; set; }
}