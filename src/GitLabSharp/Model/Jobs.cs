using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Jobs configured with job keywords.
/// </summary>
public sealed record Job
{
    /// <summary>
    /// Override a set of commands that are executed after job.
    /// </summary>
    [YamlMember(Alias = "after_script")]
    public ScalarOrSequence<string>? AfterScript { get; init; }

    /// <summary>
    /// Allow job to fail. A failed job does not cause the pipeline to fail.
    /// </summary>
    [YamlMember(Alias = "allow_failure")]
    public BoolOrMap<AllowFailureConfig>? AllowFailure { get; init; }

    /// <summary>
    /// List of files and directories to attach to a job on success.
    /// </summary>
    [YamlMember(Alias = "artifacts")]
    public ArtifactsConfig? Artifacts { get; init; }

    /// <summary>
    /// Override a set of commands that are executed before job.
    /// </summary>
    [YamlMember(Alias = "before_script")]
    public ScalarOrSequence<string>? BeforeScript { get; init; }

    /// <summary>
    /// List of files that should be cached between subsequent runs.
    /// </summary>
    [YamlMember(Alias = "cache")]
    public CacheOrList? Cache { get; init; }

    /// <summary>
    /// Code coverage settings for a given job.
    /// </summary>
    [YamlMember(Alias = "coverage")]
    public string? Coverage { get; init; }

    /// <summary>
    /// Use configuration from DAST profiles on a job level.
    /// </summary>
    [YamlMember(Alias = "dast_configuration")]
    public DastConfiguration? DastConfiguration { get; init; }

    /// <summary>
    /// Restrict which artifacts are passed to a specific job by providing a list of jobs to fetch artifacts from.
    /// </summary>
    [YamlMember(Alias = "dependencies")]
    public ScalarOrSequence<string>? Dependencies { get; init; }

    /// <summary>
    /// Name of an environment to which the job deploys.
    /// </summary>
    [YamlMember(Alias = "environment")]
    public StringOrMap<EnvironmentConfig>? Environment { get; init; }

    /// <summary>
    /// Configuration entries that this job inherits from.
    /// </summary>
    [YamlMember(Alias = "extends")]
    public ScalarOrSequence<string>? Extends { get; init; }

    /// <summary>
    /// Use `hooks` to specify lists of commands to execute on the runner.
    /// </summary>
    [YamlMember(Alias = "hooks")]
    public HooksConfig? Hooks { get; init; }

    /// <summary>
    /// Authenticate with third party services using identity federation.
    /// </summary>
    [YamlMember(Alias = "identity")]
    public string? Identity { get; init; }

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
    /// Select which global defaults all jobs inherit.
    /// </summary>
    [YamlMember(Alias = "inherit")]
    public InheritConfig? Inherit { get; init; }

    /// <summary>
    /// Defines if a job can be canceled when made redundant by a newer run.
    /// </summary>
    [YamlMember(Alias = "interruptible")]
    public bool? Interruptible { get; init; }

    /// <summary>
    /// Define a custom confirmation message for a manual job.
    /// </summary>
    [YamlMember(Alias = "manual_confirmation")]
    public string? ManualConfirmation { get; init; }

    /// <summary>
    /// Execute jobs earlier than the stage ordering.
    /// </summary>
    [YamlMember(Alias = "needs")]
    public IReadOnlyList<Need>? Needs { get; init; }

    /// <summary>
    /// Upload the result of a job to use with GitLab Pages.
    /// </summary>
    [YamlMember(Alias = "pages")]
    public BoolOrMap<PagesConfig>? Pages { get; init; }

    /// <summary>
    /// How many instances of a job should be run in parallel.
    /// </summary>
    [YamlMember(Alias = "parallel")]
    public IntOrMap<ParallelConfig>? Parallel { get; init; }

    /// <summary>
    /// Instructs the runner to generate a release object.
    /// </summary>
    [YamlMember(Alias = "release")]
    public ReleaseConfig? Release { get; init; }

    /// <summary>
    /// Limit job concurrency.
    /// </summary>
    [YamlMember(Alias = "resource_group")]
    public string? ResourceGroup { get; init; }

    /// <summary>
    /// When and how many times a job can be auto-retried in case of a failure.
    /// </summary>
    [YamlMember(Alias = "retry")]
    public IntOrMap<RetryConfig>? Retry { get; init; }

    /// <summary>
    /// List of conditions to evaluate and determine selected attributes of a job, and whether or not it's created.
    /// </summary>
    [YamlMember(Alias = "rules")]
    public IReadOnlyList<Rule>? Rules { get; init; }

    /// <summary>
    /// Run configuration that is executed by a runner.
    /// </summary>
    [YamlMember(Alias = "run")]
    public IReadOnlyList<RunStep>? Run { get; init; }

    /// <summary>
    /// Shell script that is executed by a runner.
    /// </summary>
    [YamlMember(Alias = "script")]
    public ScalarOrSequence<string>? Script { get; init; }

    /// <summary>
    /// The CI/CD secrets the job needs.
    /// </summary>
    [YamlMember(Alias = "secrets")]
    public IReadOnlyDictionary<string, SecretSpec>? Secrets { get; init; }

    /// <summary>
    /// Use Docker services images.
    /// </summary>
    [YamlMember(Alias = "services")]
    public IReadOnlyList<Service>? Services { get; init; }

    /// <summary>
    /// Defines a job stage.
    /// </summary>
    [YamlMember(Alias = "stage")]
    public string? Stage { get; init; }

    /// <summary>
    /// Delay job execution for a specified duration. Requires `when: delayed`.
    /// </summary>
    [YamlMember(Alias = "start_in")]
    public string? StartIn { get; init; }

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

    /// <summary>
    /// Defines a downstream pipeline trigger.
    /// </summary>
    [YamlMember(Alias = "trigger")]
    public StringOrMap<TriggerConfig>? Trigger { get; init; }

    /// <summary>
    /// Define CI/CD variables for individual jobs.
    /// </summary>
    [YamlMember(Alias = "variables")]
    public IReadOnlyDictionary<string, VariableValue>? Variables { get; init; }

    /// <summary>
    /// When to run job.
    /// </summary>
    [YamlMember(Alias = "when")]
    public string? When { get; init; }
}

/// <summary>
/// Use the `dast_configuration` keyword to specify a site profile and scanner profile to be used in a CI/CD configuration.
/// </summary>
public sealed record DastConfiguration
{
    /// <summary>
    /// Use `site_profile` to specify the site profile to be used in the job.
    /// </summary>
    [YamlMember(Alias = "site_profile")]
    public string? SiteProfile { get; init; }

    /// <summary>
    /// Use `scanner_profile` to specify the scanner profile to be used in the job.
    /// </summary>
    [YamlMember(Alias = "scanner_profile")]
    public string? ScannerProfile { get; init; }
}

/// <summary>
/// Select which global defaults all jobs inherit.
/// </summary>
public sealed record InheritConfig
{
    /// <summary>
    /// Use `inherit:default` to control the inheritance of default keywords.
    /// </summary>
    [YamlMember(Alias = "default")]
    public BoolOrList<string>? Default { get; init; }

    /// <summary>
    /// Use `inherit:variables` to control the inheritance of default variables keywords.
    /// </summary>
    [YamlMember(Alias = "variables")]
    public BoolOrList<string>? Variables { get; init; }
}

/// <summary>
/// Use `inherit` to control inheritance of default keywords and variables.
/// </summary>
[CollectionBuilder(typeof(BoolOrListBuilder), "Create")]
public sealed record BoolOrList<T> : IYamlConvertible, IEnumerable<T>
{
    /// <summary>
    /// Use `inherit:default` to control the inheritance of default keywords.
    /// </summary>
    public bool? Bool { get; }

    /// <summary>
    /// Use `inherit:variables` to control the inheritance of default variables keywords.
    /// </summary>
    public IReadOnlyList<T>? List { get; }

    public BoolOrList(bool value)
    {
        Bool = value;
    }

    public BoolOrList(IReadOnlyList<T> list)
    {
        List = list;
    }

    public static implicit operator BoolOrList<T>(bool value) => new(value);

    public static implicit operator BoolOrList<T>(T[] values) => new((IReadOnlyList<T>)values);

    public static implicit operator BoolOrList<T>(List<T> values) => new((IReadOnlyList<T>)values);

    public void Write(
        YamlDotNet.Core.IEmitter emitter,
        YamlDotNet.Serialization.ObjectSerializer serializer
    )
    {
        if (List is not null)
        {
            serializer(List);
            return;
        }

        serializer(Bool);
    }

    public void Read(
        YamlDotNet.Core.IParser parser,
        System.Type expectedType,
        YamlDotNet.Serialization.ObjectDeserializer nestedObjectDeserializer
    )
    {
        throw new System.NotSupportedException("Deserialization is not supported for BoolOrList.");
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (List is not null)
        {
            return List.GetEnumerator();
        }

        return ((IEnumerable<T>)Array.Empty<T>()).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class BoolOrListBuilder
{
    public static BoolOrList<T> Create<T>(ReadOnlySpan<T> values) =>
        new((IReadOnlyList<T>)values.ToArray());
}

/// <summary>
/// Use `run` to define a series of steps to be executed in a job.
/// </summary>
public sealed record RunStep
{
    /// <summary>
    /// A string representing the name of the step.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// A string or array of strings containing shell commands to execute.
    /// </summary>
    [YamlMember(Alias = "script")]
    public ScalarOrSequence<string>? Script { get; init; }

    /// <summary>
    /// A string identifying a predefined step to run.
    /// </summary>
    [YamlMember(Alias = "step")]
    public string? Step { get; init; }

    /// <summary>
    /// Optional. A hash of environment variables specific to this step.
    /// </summary>
    [YamlMember(Alias = "env")]
    public IReadOnlyDictionary<string, string>? Env { get; init; }

    /// <summary>
    /// Optional. A hash of input parameters for predefined steps.
    /// </summary>
    [YamlMember(Alias = "inputs")]
    public IReadOnlyDictionary<string, InputValue>? Inputs { get; init; }
}
