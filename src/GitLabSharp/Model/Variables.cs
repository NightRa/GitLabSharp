using System;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Variables defined in a top-level `variables` section act as default variables for all jobs.
/// </summary>
public sealed record VariableValue : IYamlConvertible
{
    /// <summary>
    /// Use the `value` keyword to define a pipeline-level (default) variable's value.
    /// </summary>
    public string? Value { get; }

    /// <summary>
    /// Variables defined in a top-level `variables` section act as default variables for all jobs.
    /// </summary>
    public VariableConfig? Config { get; }

    public VariableValue(string value)
    {
        Value = value;
    }

    public VariableValue(VariableConfig config)
    {
        Config = config;
    }

    public static implicit operator VariableValue(string value) => new(value);

    public static implicit operator VariableValue(VariableConfig config) => new(config);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Config is not null)
        {
            serializer(Config);
            return;
        }

        serializer(Value);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for VariableValue.");
    }
}

/// <summary>
/// Variables defined in a top-level `variables` section act as default variables for all jobs.
/// </summary>
public sealed record VariableConfig
{
    /// <summary>
    /// Use the `value` keyword to define a pipeline-level (default) variable's value.
    /// </summary>
    [YamlMember(Alias = "value")]
    public string? Value { get; init; }

    /// <summary>
    /// Use the `description` keyword to define a description for a default variable.
    /// </summary>
    [YamlMember(Alias = "description")]
    public string? Description { get; init; }

    /// <summary>
    /// Use `variables:options` to define an array of values that are selectable in the UI when running a pipeline manually.
    /// </summary>
    [YamlMember(Alias = "options")]
    public ScalarOrSequence<string>? Options { get; init; }

    /// <summary>
    /// Use the `expand` keyword to configure a variable to be expandable or not.
    /// </summary>
    [YamlMember(Alias = "expand")]
    public bool? Expand { get; init; }
}
