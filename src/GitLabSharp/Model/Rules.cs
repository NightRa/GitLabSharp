using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `rules` to include or exclude jobs in pipelines.
/// </summary>
public sealed record Rule
{
    /// <summary>
    /// Use `rules:if` clauses to specify when to add a job to a pipeline:
    /// </summary>
    [YamlMember(Alias = "if")]
    public string? If { get; init; }

    /// <summary>
    /// Use `rules:changes` to specify when to add a job to a pipeline by checking for changes to files.
    /// </summary>
    [YamlMember(Alias = "changes")]
    public ChangesValue? Changes { get; init; }

    /// <summary>
    /// Use `exists` to run a job when certain files or directories exist in the repository.
    /// </summary>
    [YamlMember(Alias = "exists")]
    public ExistsValue? Exists { get; init; }

    /// <summary>
    /// Each rules must have at least one of: `if`, `changes`, `exists`, `when`.
    /// </summary>
    [YamlMember(Alias = "when")]
    public string? When { get; init; }

    /// <summary>
    /// Rules can also optionally be combined with: `allow_failure`.
    /// </summary>
    [YamlMember(Alias = "allow_failure")]
    public bool? AllowFailure { get; init; }

    /// <summary>
    /// Rules can also optionally be combined with: `needs`.
    /// </summary>
    [YamlMember(Alias = "needs")]
    public IReadOnlyList<Need>? Needs { get; init; }

    /// <summary>
    /// Rules can also optionally be combined with: `variables`.
    /// </summary>
    [YamlMember(Alias = "variables")]
    public IReadOnlyDictionary<string, string>? Variables { get; init; }

    /// <summary>
    /// Rules can also optionally be combined with: `interruptible`.
    /// </summary>
    [YamlMember(Alias = "interruptible")]
    public bool? Interruptible { get; init; }
}

/// <summary>
/// Use `rules:changes` to specify when to add a job to a pipeline by checking for changes to files.
/// </summary>
[CollectionBuilder(typeof(ChangesValue), "Create")]
public sealed record ChangesValue : IYamlConvertible, IEnumerable<string>
{
    /// <summary>
    /// Use `rules:changes` to specify that a job only be added to a pipeline when specific files are changed, and use `rules:changes:paths` to specify the files.
    /// </summary>
    public IReadOnlyList<string>? Paths { get; }

    /// <summary>
    /// Use `rules:changes` to specify when to add a job to a pipeline by checking for changes to files.
    /// </summary>
    public ChangesConfig? Config { get; }

    public ChangesValue(IReadOnlyList<string> paths)
    {
        Paths = paths;
    }

    public ChangesValue(ChangesConfig config)
    {
        Config = config;
    }

    public static implicit operator ChangesValue(List<string> paths) =>
        new((IReadOnlyList<string>)paths);

    public static implicit operator ChangesValue(string[] paths) =>
        new((IReadOnlyList<string>)paths);

    public static implicit operator ChangesValue(ChangesConfig config) => new(config);

    public static ChangesValue Create(ReadOnlySpan<string> paths) =>
        new((IReadOnlyList<string>)paths.ToArray());

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Config is not null)
        {
            serializer(Config);
            return;
        }

        serializer(Paths);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for ChangesValue.");
    }

    public IEnumerator<string> GetEnumerator()
    {
        if (Paths is not null)
        {
            return Paths.GetEnumerator();
        }

        if (Config?.Paths is not null)
        {
            return Config.Paths.GetEnumerator();
        }

        return ((IEnumerable<string>)Array.Empty<string>()).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// Use `rules:changes` to specify when to add a job to a pipeline by checking for changes to files.
/// </summary>
public sealed record ChangesConfig
{
    /// <summary>
    /// Use `rules:changes` to specify that a job only be added to a pipeline when specific files are changed, and use `rules:changes:paths` to specify the files.
    /// </summary>
    [YamlMember(Alias = "paths")]
    public IReadOnlyList<string>? Paths { get; init; }

    /// <summary>
    /// Use `rules:changes:compare_to` to specify which ref to compare against for changes to the files listed under `rules:changes:paths`.
    /// </summary>
    [YamlMember(Alias = "compare_to")]
    public string? CompareTo { get; init; }
}

/// <summary>
/// Use `exists` to run a job when certain files or directories exist in the repository.
/// </summary>
[CollectionBuilder(typeof(ExistsValue), "Create")]
public sealed record ExistsValue : IYamlConvertible, IEnumerable<string>
{
    /// <summary>
    /// Use `exists` to run a job when certain files or directories exist in the repository.
    /// </summary>
    public IReadOnlyList<string>? Paths { get; }

    /// <summary>
    /// Use `exists` to run a job when certain files or directories exist in the repository.
    /// </summary>
    public ExistsConfig? Config { get; }

    public ExistsValue(IReadOnlyList<string> paths)
    {
        Paths = paths;
    }

    public ExistsValue(ExistsConfig config)
    {
        Config = config;
    }

    public static implicit operator ExistsValue(List<string> paths) =>
        new((IReadOnlyList<string>)paths);

    public static implicit operator ExistsValue(string[] paths) =>
        new((IReadOnlyList<string>)paths);

    public static implicit operator ExistsValue(ExistsConfig config) => new(config);

    public static ExistsValue Create(ReadOnlySpan<string> paths) =>
        new((IReadOnlyList<string>)paths.ToArray());

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Config is not null)
        {
            serializer(Config);
            return;
        }

        serializer(Paths);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for ExistsValue.");
    }

    public IEnumerator<string> GetEnumerator()
    {
        if (Paths is not null)
        {
            return Paths.GetEnumerator();
        }

        if (Config?.Paths is not null)
        {
            return Config.Paths.GetEnumerator();
        }

        return ((IEnumerable<string>)Array.Empty<string>()).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// Use `exists` to run a job when certain files or directories exist in the repository.
/// </summary>
public sealed record ExistsConfig
{
    /// <summary>
    /// Use `exists` to run a job when certain files or directories exist in the repository.
    /// </summary>
    [YamlMember(Alias = "paths")]
    public IReadOnlyList<string>? Paths { get; init; }

    /// <summary>
    /// Use `rules:exists:project` to specify the location in which to search for the files listed under `rules:exists:paths`.
    /// </summary>
    [YamlMember(Alias = "project")]
    public string? Project { get; init; }

    /// <summary>
    /// The ref to retrieve the file from.
    /// </summary>
    [YamlMember(Alias = "ref")]
    public string? Ref { get; init; }
}
