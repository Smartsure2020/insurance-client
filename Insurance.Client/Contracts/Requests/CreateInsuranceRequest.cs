namespace Insurance.Client.Contracts.Requests;

public sealed class CreateInsuranceRequest
{
    public string Insurer { get; set; } = string.Empty;
    public string PolicyNo { get; set; } = string.Empty;
    public int InsuranceTypeId { get; set; }
    public int InsurancePeriodId { get; set; }
    public decimal? Premium { get; set; }
    public decimal? NetPremium { get; set; }
    public decimal? Sasria { get; set; }
    public decimal? Assist { get; set; }
    public decimal? VAPS { get; set; }
    public decimal? Fees { get; set; }
    public decimal Total => CalcTotal();

    public decimal CalcTotal()
    {
        decimal value = 0m;

        if (Premium.HasValue) value += Premium.Value;

        if (NetPremium.HasValue) value += NetPremium.Value;

        if (Sasria.HasValue) value += Sasria.Value;

        if (Assist.HasValue) value += Assist.Value;

        if (VAPS.HasValue) value += VAPS.Value;

        if (Fees.HasValue) value += Fees.Value;

        return value;
    }
}