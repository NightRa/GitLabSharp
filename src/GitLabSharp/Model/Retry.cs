using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `retry` to configure how many times a job is retried if it fails.
/// </summary>
public sealed record RetryConfig
{
    /// <summary>
    /// `retry:max` is the maximum number of retries, like `retry`.
    /// </summary>
    [YamlMember(Alias = "max")]
    public int? Max { get; init; }

    /// <summary>
    /// Use `retry:when` with `retry:max` to retry jobs for only specific failure cases.
    /// </summary>
    [YamlMember(Alias = "when")]
    public ScalarOrSequence<string>? When { get; init; }

    /// <summary>
    /// Use `retry:exit_codes` with `retry:max` to retry jobs for only specific failure cases.
    /// </summary>
    [YamlMember(Alias = "exit_codes")]
    public ScalarOrSequence<int>? ExitCodes { get; init; }
}

/// <summary>
/// Allow job to fail. A failed job does not cause the pipeline to fail.
/// </summary>
public sealed record AllowFailureConfig
{
    /// <summary>
    /// Use `allow_failure:exit_codes` to control when a job should be allowed to fail.
    /// </summary>
    [YamlMember(Alias = "exit_codes")]
    public ScalarOrSequence<int>? ExitCodes { get; init; }
}
