using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `include` to include external YAML files in your CI/CD configuration.
/// </summary>
[CollectionBuilder(typeof(IncludeValue), "Create")]
public sealed record IncludeValue : IYamlConvertible, IEnumerable<IncludeItem>
{
    /// <summary>
    /// Use `include:local` to include a file that is in the same repository and branch as the configuration file containing the `include` keyword.
    /// </summary>
    public string? LocalPath { get; }

    /// <summary>
    /// Use `include` to include external YAML files in your CI/CD configuration.
    /// </summary>
    public IncludeItem? Item { get; }

    /// <summary>
    /// Use `include` to include external YAML files in your CI/CD configuration.
    /// </summary>
    public IReadOnlyList<IncludeItem>? Items { get; }

    public IncludeValue(string localPath)
    {
        LocalPath = localPath;
    }

    public IncludeValue(IncludeItem item)
    {
        Item = item;
    }

    public IncludeValue(IReadOnlyList<IncludeItem> items)
    {
        Items = items;
    }

    public static implicit operator IncludeValue(string localPath) => new(localPath);

    public static implicit operator IncludeValue(IncludeItem item) => new(item);

    public static implicit operator IncludeValue(List<IncludeItem> items) =>
        new((IReadOnlyList<IncludeItem>)items);

    public static implicit operator IncludeValue(IncludeItem[] items) =>
        new((IReadOnlyList<IncludeItem>)items);

    public static IncludeValue Create(ReadOnlySpan<IncludeItem> items) =>
        new((IReadOnlyList<IncludeItem>)items.ToArray());

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Items is not null)
        {
            serializer(Items);
            return;
        }

        if (Item is not null)
        {
            serializer(Item);
            return;
        }

        serializer(LocalPath);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for IncludeValue.");
    }

    public IEnumerator<IncludeItem> GetEnumerator()
    {
        if (Items is not null)
        {
            return Items.GetEnumerator();
        }

        if (Item is not null)
        {
            return ((IEnumerable<IncludeItem>)new[] { Item }).GetEnumerator();
        }

        if (LocalPath is not null)
        {
            var localItem = new IncludeItem { Local = LocalPath };
            return ((IEnumerable<IncludeItem>)new[] { localItem }).GetEnumerator();
        }

        return ((IEnumerable<IncludeItem>)Array.Empty<IncludeItem>()).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// Use `include` to include external YAML files in your CI/CD configuration.
/// </summary>
public sealed record IncludeItem
{
    /// <summary>
    /// Use `include:local` to include a file that is in the same repository and branch as the configuration file containing the `include` keyword.
    /// </summary>
    [YamlMember(Alias = "local")]
    public string? Local { get; init; }

    /// <summary>
    /// The full GitLab project path.
    /// </summary>
    [YamlMember(Alias = "project")]
    public string? Project { get; init; }

    /// <summary>
    /// A full file path, or array of file paths, relative to the root directory (`/`).
    /// </summary>
    [YamlMember(Alias = "file")]
    public ScalarOrSequence<string>? File { get; init; }

    /// <summary>
    /// The ref to retrieve the file from.
    /// </summary>
    [YamlMember(Alias = "ref")]
    public string? Ref { get; init; }

    /// <summary>
    /// Use `include:remote` with a full URL to include a file from a different location.
    /// </summary>
    [YamlMember(Alias = "remote")]
    public string? Remote { get; init; }

    /// <summary>
    /// Use `include:template` to include `.gitlab-ci.yml` templates.
    /// </summary>
    [YamlMember(Alias = "template")]
    public string? Template { get; init; }

    /// <summary>
    /// Use `include:component` to add a CI/CD component to the configuration.
    /// </summary>
    [YamlMember(Alias = "component")]
    public string? Component { get; init; }

    /// <summary>
    /// Use `include:inputs` to set the values for input parameters when the included configuration uses `spec:inputs` and is added to the pipeline.
    /// </summary>
    [YamlMember(Alias = "inputs")]
    public IReadOnlyDictionary<string, InputValue>? Inputs { get; init; }

    /// <summary>
    /// You can use `rules` with `include` to conditionally include other configuration files.
    /// </summary>
    [YamlMember(Alias = "rules")]
    public IReadOnlyList<IncludeRule>? Rules { get; init; }

    /// <summary>
    /// Use `integrity` with `include:remote` to specifiy a SHA256 hash of the included remote file.
    /// </summary>
    [YamlMember(Alias = "integrity")]
    public string? Integrity { get; init; }
}

/// <summary>
/// You can use `rules` with `include` to conditionally include other configuration files.
/// </summary>
public sealed record IncludeRule
{
    /// <summary>
    /// Use `rules:if` clauses to specify when to add a job to a pipeline:
    /// </summary>
    [YamlMember(Alias = "if")]
    public string? If { get; init; }

    /// <summary>
    /// Use `rules:changes` to run jobs based on files changed in the repository.
    /// </summary>
    [YamlMember(Alias = "changes")]
    public ChangesValue? Changes { get; init; }

    /// <summary>
    /// Use `rules:exists` to run jobs only when certain files exist in the repository.
    /// </summary>
    [YamlMember(Alias = "exists")]
    public ExistsValue? Exists { get; init; }
}
