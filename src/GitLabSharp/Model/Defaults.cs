using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// You can set global defaults for some keywords.
/// </summary>
public sealed record DefaultConfig
{
    /// <summary>
    /// Use `after_script` to define an array of commands to run last, after a job's `before_script` and `script` sections complete.
    /// </summary>
    [YamlMember(Alias = "after_script")]
    public ScalarOrSequence<string>? AfterScript { get; init; }

    /// <summary>
    /// Use `artifacts` to specify which files to save as job artifacts.
    /// </summary>
    [YamlMember(Alias = "artifacts")]
    public ArtifactsConfig? Artifacts { get; init; }

    /// <summary>
    /// Use `before_script` to define an array of commands that should run before each job's `script` commands, but after artifacts are restored.
    /// </summary>
    [YamlMember(Alias = "before_script")]
    public ScalarOrSequence<string>? BeforeScript { get; init; }

    /// <summary>
    /// Use `cache` to specify a list of files and directories to cache between jobs.
    /// </summary>
    [YamlMember(Alias = "cache")]
    public CacheOrList? Cache { get; init; }

    /// <summary>
    /// Use `hooks` to specify lists of commands to execute on the runner.
    /// </summary>
    [YamlMember(Alias = "hooks")]
    public HooksConfig? Hooks { get; init; }

    /// <summary>
    /// Use `id_tokens` to create ID tokens to authenticate with third party services.
    /// </summary>
    [YamlMember(Alias = "id_tokens")]
    public IReadOnlyDictionary<string, IdTokenConfig>? IdTokens { get; init; }

    /// <summary>
    /// Use Docker images.
    /// </summary>
    [YamlMember(Alias = "image")]
    public StringOrMap<ImageConfig>? Image { get; init; }

    /// <summary>
    /// Defines if a job can be canceled when made redundant by a newer run.
    /// </summary>
    [YamlMember(Alias = "interruptible")]
    public bool? Interruptible { get; init; }

    /// <summary>
    /// When and how many times a job can be auto-retried in case of a failure.
    /// </summary>
    [YamlMember(Alias = "retry")]
    public IntOrMap<RetryConfig>? Retry { get; init; }

    /// <summary>
    /// Use Docker services images.
    /// </summary>
    [YamlMember(Alias = "services")]
    public IReadOnlyList<Service>? Services { get; init; }

    /// <summary>
    /// List of tags that are used to select a runner.
    /// </summary>
    [YamlMember(Alias = "tags")]
    public ScalarOrSequence<string>? Tags { get; init; }

    /// <summary>
    /// Define a custom job-level timeout that takes precedence over the project-wide setting.
    /// </summary>
    [YamlMember(Alias = "timeout")]
    public string? Timeout { get; init; }
}

/// <summary>
/// Use `hooks` to specify lists of commands to execute on the runner.
/// </summary>
public sealed record HooksConfig
{
    /// <summary>
    /// Use `hooks:pre_get_sources_script` to specify a list of commands to execute on the runner.
    /// </summary>
    [YamlMember(Alias = "pre_get_sources_script")]
    public ScalarOrSequence<string>? PreGetSourcesScript { get; init; }
}

/// <summary>
/// Use `id_tokens` to create ID tokens to authenticate with third party services.
/// </summary>
public sealed record IdTokenConfig
{
    /// <summary>
    /// The required `aud` sub-keyword is used to configure the `aud` claim for the JWT.
    /// </summary>
    [YamlMember(Alias = "aud")]
    public ScalarOrSequence<string>? Aud { get; init; }
}
