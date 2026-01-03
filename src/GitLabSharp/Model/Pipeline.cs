using System;
using System.Collections.Generic;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// A GitLab CI/CD pipeline configuration includes:
/// </summary>
public sealed record Pipeline : IYamlConvertible
{
    /// <summary>
    /// Define specifications for external configuration files.
    /// </summary>
    public SpecConfig? Spec { get; init; }

    /// <summary>
    /// Custom default values for job keywords.
    /// </summary>
    public DefaultConfig? Default { get; init; }

    /// <summary>
    /// Import configuration from other YAML files.
    /// </summary>
    public IncludeValue? Include { get; init; }

    /// <summary>
    /// Default image for jobs that do not define one.
    /// </summary>
    public StringOrMap<ImageConfig>? Image { get; init; }

    /// <summary>
    /// Default services for jobs that do not define any.
    /// </summary>
    public IReadOnlyList<Service>? Services { get; init; }

    /// <summary>
    /// Default commands to run before job scripts.
    /// </summary>
    public ScalarOrSequence<string>? BeforeScript { get; init; }

    /// <summary>
    /// Default commands to run after job scripts.
    /// </summary>
    public ScalarOrSequence<string>? AfterScript { get; init; }

    /// <summary>
    /// Default cache configuration.
    /// </summary>
    public CacheOrList? Cache { get; init; }

    /// <summary>
    /// The names and order of the pipeline stages.
    /// </summary>
    public IReadOnlyList<ScalarOrSequence<string>>? Stages { get; init; }

    /// <summary>
    /// Define default CI/CD variables for all jobs in the pipeline.
    /// </summary>
    public Dictionary<string, VariableValue>? Variables { get; init; }

    /// <summary>
    /// Control what types of pipeline run.
    /// </summary>
    public WorkflowConfig? Workflow { get; init; }

    /// <summary>
    /// Jobs configured with job keywords.
    /// </summary>
    public IDictionary<string, Job> Jobs { get; init; } = new Dictionary<string, Job>();

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        emitter.Emit(new MappingStart());

        WriteIfNotNull(emitter, serializer, "default", Default);
        WriteIfNotNull(emitter, serializer, "include", Include);
        WriteIfNotNull(emitter, serializer, "image", Image);
        WriteIfNotNull(emitter, serializer, "services", Services);
        WriteIfNotNull(emitter, serializer, "before_script", BeforeScript);
        WriteIfNotNull(emitter, serializer, "after_script", AfterScript);
        WriteIfNotNull(emitter, serializer, "cache", Cache);
        WriteIfNotNull(emitter, serializer, "stages", Stages);
        WriteIfNotNull(emitter, serializer, "variables", Variables);
        WriteIfNotNull(emitter, serializer, "workflow", Workflow);

        if (Jobs is not null)
        {
            foreach (var pair in Jobs)
            {
                emitter.Emit(new Scalar(pair.Key));
                serializer(pair.Value);
            }
        }

        emitter.Emit(new MappingEnd());
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for Pipeline.");
    }

    private static void WriteIfNotNull(
        IEmitter emitter,
        ObjectSerializer serializer,
        string key,
        object? value
    )
    {
        if (value is null)
        {
            return;
        }

        emitter.Emit(new Scalar(key));
        serializer(value);
    }
}
