using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Defines a downstream pipeline trigger.
/// </summary>
public sealed record TriggerConfig
{
    /// <summary>
    /// Use `trigger:project` to declare that a job is a "trigger job" which starts a multi-project pipeline.
    /// </summary>
    [YamlMember(Alias = "project")]
    public string? Project { get; init; }

    /// <summary>
    /// By default, the multi-project pipeline triggers for the default branch. Use `trigger:branch` to specify a different branch.
    /// </summary>
    [YamlMember(Alias = "branch")]
    public string? Branch { get; init; }

    /// <summary>
    /// Use `trigger:strategy` to force the `trigger` job to wait for the downstream pipeline to complete.
    /// </summary>
    [YamlMember(Alias = "strategy")]
    public string? Strategy { get; init; }

    /// <summary>
    /// Use `trigger:forward` to specify what to forward to the downstream pipeline.
    /// </summary>
    [YamlMember(Alias = "forward")]
    public TriggerForwardConfig? Forward { get; init; }

    /// <summary>
    /// Use `trigger:include` to declare that a job is a "trigger job" which starts a child pipeline.
    /// </summary>
    [YamlMember(Alias = "include")]
    public TriggerInclude? Include { get; init; }

    /// <summary>
    /// Use `trigger:inputs` to set the inputs for a multi-project pipeline that uses `spec:inputs`.
    /// </summary>
    [YamlMember(Alias = "inputs")]
    public IReadOnlyDictionary<string, InputValue>? Inputs { get; init; }
}

/// <summary>
/// Use `trigger:forward` to specify what to forward to the downstream pipeline.
/// </summary>
public sealed record TriggerForwardConfig
{
    /// <summary>
    /// `yaml_variables`: `true` (default), or `false`. When `true`, variables defined in the trigger job are passed to downstream pipelines.
    /// </summary>
    [YamlMember(Alias = "yaml_variables")]
    public bool? YamlVariables { get; init; }

    /// <summary>
    /// `pipeline_variables`: `true` or `false` (default). When `true`, pipeline variables are passed to the downstream pipeline.
    /// </summary>
    [YamlMember(Alias = "pipeline_variables")]
    public bool? PipelineVariables { get; init; }
}

/// <summary>
/// Use `trigger:include` to declare that a job is a "trigger job" which starts a child pipeline.
/// </summary>
[CollectionBuilder(typeof(TriggerInclude), "Create")]
public sealed record TriggerInclude : IYamlConvertible, IEnumerable<TriggerIncludeItem>
{
    /// <summary>
    /// `trigger:include:local` for a path to a child pipeline configuration file.
    /// </summary>
    public string? LocalPath { get; }

    /// <summary>
    /// Use `trigger:include` to declare that a job is a "trigger job" which starts a child pipeline.
    /// </summary>
    public IReadOnlyList<TriggerIncludeItem>? Items { get; }

    public TriggerInclude(string localPath)
    {
        LocalPath = localPath;
    }

    public TriggerInclude(IReadOnlyList<TriggerIncludeItem> items)
    {
        Items = items;
    }

    public static implicit operator TriggerInclude(string localPath) => new(localPath);

    public static implicit operator TriggerInclude(List<TriggerIncludeItem> items) =>
        new((IReadOnlyList<TriggerIncludeItem>)items);

    public static implicit operator TriggerInclude(TriggerIncludeItem[] items) =>
        new((IReadOnlyList<TriggerIncludeItem>)items);

    public static TriggerInclude Create(ReadOnlySpan<TriggerIncludeItem> items) =>
        new((IReadOnlyList<TriggerIncludeItem>)items.ToArray());

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Items is not null)
        {
            serializer(Items);
            return;
        }

        serializer(LocalPath);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for TriggerInclude.");
    }

    public IEnumerator<TriggerIncludeItem> GetEnumerator()
    {
        if (Items is not null)
        {
            return Items.GetEnumerator();
        }

        if (LocalPath is not null)
        {
            var localItem = new TriggerIncludeItem { Local = LocalPath };
            return ((IEnumerable<TriggerIncludeItem>)new[] { localItem }).GetEnumerator();
        }

        return ((IEnumerable<TriggerIncludeItem>)Array.Empty<TriggerIncludeItem>()).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// Use `trigger:include` to declare that a job is a "trigger job" which starts a child pipeline.
/// </summary>
public sealed record TriggerIncludeItem
{
    /// <summary>
    /// `trigger:include:local` for a path to a child pipeline configuration file.
    /// </summary>
    [YamlMember(Alias = "local")]
    public string? Local { get; init; }

    /// <summary>
    /// `trigger:include:project` to trigger a child pipeline with a configuration file in a different project.
    /// </summary>
    [YamlMember(Alias = "project")]
    public string? Project { get; init; }

    /// <summary>
    /// `trigger:include:template` to trigger a child pipeline with a CI/CD template.
    /// </summary>
    [YamlMember(Alias = "template")]
    public string? Template { get; init; }

    /// <summary>
    /// `trigger:include:artifact` to trigger a dynamic child pipeline.
    /// </summary>
    [YamlMember(Alias = "artifact")]
    public string? Artifact { get; init; }

    /// <summary>
    /// `trigger:include:local` for a path to a child pipeline configuration file.
    /// </summary>
    [YamlMember(Alias = "file")]
    public ScalarOrSequence<string>? File { get; init; }

    /// <summary>
    /// The ref to retrieve the file from.
    /// </summary>
    [YamlMember(Alias = "ref")]
    public string? Ref { get; init; }

    /// <summary>
    /// Use `trigger:include:inputs` to set the inputs for a child pipeline that uses `spec:inputs`.
    /// </summary>
    [YamlMember(Alias = "inputs")]
    public IReadOnlyDictionary<string, InputValue>? Inputs { get; init; }
}
