namespace Insurance.Client.Providers;

public static class AssetProvider
{
    private const string _imagesBasePath = "./images";

    public const string HRSLogo = $"{_imagesBasePath}/hrs.png";
    public const string MutualFederalLogo = $"{_imagesBasePath}/mutual_federal.png";
    public const string SmartSureLogo = $"{_imagesBasePath}/smartsure.png";

    public sealed class Svg
    {
        private const string _svgBasePath = "./svgs";
        public const string Checked = $"{_svgBasePath}/checked.svg";
        public const string ClearFilter = $"{_svgBasePath}/clear-filter.svg";
        public const string Excel = $"{_svgBasePath}/excel.svg";
        public const string QuestionMark = $"{_svgBasePath}/question-mark.svg";
        public const string Send = $"{_svgBasePath}/send-doc.svg";
        public const string TimeLeft = $"{_svgBasePath}/time-left.svg";
        public const string Warning = $"{_svgBasePath}/warning.svg";
    }
}
