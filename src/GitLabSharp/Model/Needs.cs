using System;
using System.Collections.Generic;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `needs` to execute jobs out-of-order.
/// </summary>
public sealed record Need : IYamlConvertible
{
    /// <summary>
    /// The job to download artifacts from.
    /// </summary>
    public string? JobName { get; }

    /// <summary>
    /// Use `needs` to execute jobs out-of-order.
    /// </summary>
    public NeedConfig? Config { get; }

    public Need(string jobName)
    {
        JobName = jobName;
    }

    public Need(NeedConfig config)
    {
        Config = config;
    }

    public static implicit operator Need(string jobName) => new(jobName);

    public static implicit operator Need(NeedConfig config) => new(config);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Config is not null)
        {
            serializer(Config);
            return;
        }

        serializer(JobName);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for Need.");
    }
}

/// <summary>
/// Use `needs` to execute jobs out-of-order.
/// </summary>
public sealed record NeedConfig
{
    /// <summary>
    /// The job to download artifacts from.
    /// </summary>
    [YamlMember(Alias = "job")]
    public string? Job { get; init; }

    /// <summary>
    /// A full project path, including namespace and group.
    /// </summary>
    [YamlMember(Alias = "project")]
    public string? Project { get; init; }

    /// <summary>
    /// The ref to download artifacts from.
    /// </summary>
    [YamlMember(Alias = "ref")]
    public string? Ref { get; init; }

    /// <summary>
    /// You can mirror the pipeline status from an upstream pipeline to a job by using the `needs:pipeline` keyword.
    /// </summary>
    [YamlMember(Alias = "pipeline")]
    public string? Pipeline { get; init; }

    /// <summary>
    /// Use `artifacts: true` (default) or `artifacts: false` to control when artifacts are downloaded in jobs that use `needs`.
    /// </summary>
    [YamlMember(Alias = "artifacts")]
    public bool? Artifacts { get; init; }

    /// <summary>
    /// To need a job that sometimes does not exist in the pipeline, add `optional: true` to the `needs` configuration.
    /// </summary>
    [YamlMember(Alias = "optional")]
    public bool? Optional { get; init; }

    /// <summary>
    /// Use `needs:parallel:matrix` to execute jobs out-of-order depending on parallelized jobs.
    /// </summary>
    [YamlMember(Alias = "parallel")]
    public NeedParallel? Parallel { get; init; }
}

/// <summary>
/// Use `needs:parallel:matrix` to execute jobs out-of-order depending on parallelized jobs.
/// </summary>
public sealed record NeedParallel
{
    /// <summary>
    /// Use `needs:parallel:matrix` to execute jobs out-of-order depending on parallelized jobs.
    /// </summary>
    [YamlMember(Alias = "matrix")]
    public IReadOnlyList<IReadOnlyDictionary<string, string>>? Matrix { get; init; }
}
