using SPTarkov.Server.Core.Models.Spt.Mod;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace RecoilReworkServer
{
    public record Metadata : IModMetadata
    {
        public string ModGuid { get; init; } = "com.pein.recoilrework2";
        public string Name { get; init; } = "Recoil Rework Rewrite";
        public string Author { get; init; } = "pein";
        public List<string>? Contributors { get; init; } = [];
        public Version Version { get; init; } = new Version("2.0.0");
        public Range SptVersion { get; init; } = new Range("~5.0.0");
        public List<string>? Incompatibilities { get; init; } = [];
        public Dictionary<string, Range>? ModDependencies { get; init; } = [];
        public string? Url { get; init; } = "https://github.com/peinwastaken/SPTRecoilRework-rewrite";
        public string License { get; init; } = "MIT";
        public bool HasPrepatcher { get; init; } = false;
    }
}
