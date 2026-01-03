using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Instructs the runner to generate a release object.
/// </summary>
public sealed record ReleaseConfig
{
    /// <summary>
    /// Required. The Git tag for the release.
    /// </summary>
    [YamlMember(Alias = "tag_name")]
    public string? TagName { get; init; }

    /// <summary>
    /// If the tag does not exist, the newly created tag is annotated with the message specified by `tag_message`.
    /// </summary>
    [YamlMember(Alias = "tag_message")]
    public string? TagMessage { get; init; }

    /// <summary>
    /// The release name. If omitted, it is populated with the value of `release: tag_name`.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// The long description of the release.
    /// </summary>
    [YamlMember(Alias = "description")]
    public string? Description { get; init; }

    /// <summary>
    /// The `ref` for the release, if the `release: tag_name` doesn't exist yet.
    /// </summary>
    [YamlMember(Alias = "ref")]
    public string? Ref { get; init; }

    /// <summary>
    /// The title of each milestone the release is associated with.
    /// </summary>
    [YamlMember(Alias = "milestones")]
    public IReadOnlyList<string>? Milestones { get; init; }

    /// <summary>
    /// The date and time when the release is ready.
    /// </summary>
    [YamlMember(Alias = "released_at")]
    public string? ReleasedAt { get; init; }

    /// <summary>
    /// Use `release:assets:links` to include asset links in the release.
    /// </summary>
    [YamlMember(Alias = "assets")]
    public ReleaseAssets? Assets { get; init; }
}

/// <summary>
/// Use `release:assets:links` to include asset links in the release.
/// </summary>
public sealed record ReleaseAssets
{
    /// <summary>
    /// Use `release:assets:links` to include asset links in the release.
    /// </summary>
    [YamlMember(Alias = "links")]
    public IReadOnlyList<ReleaseAssetLink>? Links { get; init; }
}

/// <summary>
/// Use `release:assets:links` to include asset links in the release.
/// </summary>
public sealed record ReleaseAssetLink
{
    /// <summary>
    /// name
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// url
    /// </summary>
    [YamlMember(Alias = "url")]
    public string? Url { get; init; }

    /// <summary>
    /// filepath
    /// </summary>
    [YamlMember(Alias = "filepath")]
    public string? Filepath { get; init; }

    /// <summary>
    /// link_type
    /// </summary>
    [YamlMember(Alias = "link_type")]
    public string? LinkType { get; init; }
}
