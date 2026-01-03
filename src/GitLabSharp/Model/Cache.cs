using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `cache` to specify a list of files and directories to cache between jobs.
/// </summary>
public sealed record CacheConfig
{
    /// <summary>
    /// Use the `cache:paths` keyword to choose which files or directories to cache.
    /// </summary>
    [YamlMember(Alias = "paths")]
    public IReadOnlyList<string>? Paths { get; init; }

    /// <summary>
    /// Use the `cache:key` keyword to give each cache a unique identifying key.
    /// </summary>
    [YamlMember(Alias = "key")]
    public StringOrMap<CacheKeyConfig>? Key { get; init; }

    /// <summary>
    /// Use `untracked: true` to cache all files that are untracked in your Git repository.
    /// </summary>
    [YamlMember(Alias = "untracked")]
    public bool? Untracked { get; init; }

    /// <summary>
    /// Use `cache:unprotect` to set a cache to be shared between protected and unprotected branches.
    /// </summary>
    [YamlMember(Alias = "unprotect")]
    public bool? Unprotect { get; init; }

    /// <summary>
    /// Use `cache:when` to define when to save the cache, based on the status of the job.
    /// </summary>
    [YamlMember(Alias = "when")]
    public string? When { get; init; }

    /// <summary>
    /// To change the upload and download behavior of a cache, use the `cache:policy` keyword.
    /// </summary>
    [YamlMember(Alias = "policy")]
    public string? Policy { get; init; }

    /// <summary>
    /// Use `cache:fallback_keys` to specify a list of keys to try to restore cache from if there is no cache found for the `cache:key`.
    /// </summary>
    [YamlMember(Alias = "fallback_keys")]
    public IReadOnlyList<string>? FallbackKeys { get; init; }
}

/// <summary>
/// Use the `cache:key` keyword to give each cache a unique identifying key.
/// </summary>
public sealed record CacheKeyConfig
{
    /// <summary>
    /// Use `cache:key:files` to generate a new cache key when the content of the specified files change.
    /// </summary>
    [YamlMember(Alias = "files")]
    public IReadOnlyList<string>? Files { get; init; }

    /// <summary>
    /// Use `cache:key:files_commits` to generate a new cache key when the latest commit changes for the specified files.
    /// </summary>
    [YamlMember(Alias = "files_commits")]
    public IReadOnlyList<string>? FilesCommits { get; init; }

    /// <summary>
    /// Use `cache:key:prefix` to combine a prefix with the SHA computed for `cache:key:files`.
    /// </summary>
    [YamlMember(Alias = "prefix")]
    public string? Prefix { get; init; }
}
