using AmazonLex.Core.Models;
using AmazonLex.Servers;

namespace AmazonLex;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonLexModelBuildingV2BotsApi(string path) =>
        _options.DefaultAmazonLexModelBuildingV2BotsApi.Resolve(_environment, path);
    internal UrlTemplate Tertiary(string path) => _options.Tertiary.Resolve(_environment, path);
    internal UrlTemplate Quaternary(string path) => _options.Quaternary.Resolve(_environment, path);
}
