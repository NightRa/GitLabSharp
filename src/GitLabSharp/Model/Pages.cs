using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `pages` to define a GitLab Pages job that uploads static content to GitLab.
/// </summary>
public sealed record PagesConfig
{
    /// <summary>
    /// Use `pages.publish` to configure the content directory of a `pages` job.
    /// </summary>
    [YamlMember(Alias = "publish")]
    public string? Publish { get; init; }

    /// <summary>
    /// Use `pages.path_prefix` to configure a path prefix for parallel deployments of GitLab Pages.
    /// </summary>
    [YamlMember(Alias = "path_prefix")]
    public string? PathPrefix { get; init; }

    /// <summary>
    /// Use `expire_in` to specify how long a deployment should be available before it expires.
    /// </summary>
    [YamlMember(Alias = "expire_in")]
    public string? ExpireIn { get; init; }
}
