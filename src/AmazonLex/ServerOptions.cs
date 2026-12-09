using AmazonLex.Servers;

namespace AmazonLex;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonLexModelBuildingV2BotsApiOptions DefaultAmazonLexModelBuildingV2BotsApi { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
    public QuaternaryOptions Quaternary { get; set; } = new();
}
