namespace NTUU.KPI.Chat.Server.Host.Options;

/// <summary>
/// Configuration options for Consul service discovery and clustering.
/// </summary>
public sealed class ConsulOptions
{
    public const string SectionName = "Consul";

    /// <summary>
    /// Consul HTTP API address (e.g. http://10.0.1.5:8500 for AWS private IP).
    /// </summary>
    public string Address { get; set; } = "http://localhost:8500";

    /// <summary>
    /// Optional Consul ACL token for authenticated clusters.
    /// </summary>
    public string? AclToken { get; set; }
}
