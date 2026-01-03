using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Add a `spec` section to the header of a YAML file to configure the behavior of a pipeline when a configuration is added to the pipeline with the `include` keyword.
/// </summary>
public sealed record SpecConfig
{
    /// <summary>
    /// You can use `spec:inputs` to define inputs for the CI/CD configuration.
    /// </summary>
    [YamlMember(Alias = "inputs")]
    public Dictionary<string, SpecInput>? Inputs { get; init; }

    /// <summary>
    /// Use `spec:include` to include external input definitions from other files.
    /// </summary>
    [YamlMember(Alias = "include")]
    public IReadOnlyList<SpecIncludeItem>? Include { get; init; }

    /// <summary>
    /// Use `spec:component` to define which component context data is available for interpolation.
    /// </summary>
    [YamlMember(Alias = "component")]
    public IReadOnlyList<string>? Component { get; init; }
}

/// <summary>
/// You can use `spec:inputs` to define inputs for the CI/CD configuration.
/// </summary>
public sealed record SpecInput
{
    /// <summary>
    /// Inputs are mandatory when included, unless you set a default value with `spec:inputs:default`.
    /// </summary>
    [YamlMember(Alias = "default")]
    public string? Default { get; init; }

    /// <summary>
    /// Use `description` to give a description to a specific input.
    /// </summary>
    [YamlMember(Alias = "description")]
    public string? Description { get; init; }

    /// <summary>
    /// Inputs can use `options` to specify a list of allowed values for an input.
    /// </summary>
    [YamlMember(Alias = "options")]
    public IReadOnlyList<YamlValue>? Options { get; init; }

    /// <summary>
    /// Use `spec:inputs:regex` to specify a regular expression that the input must match.
    /// </summary>
    [YamlMember(Alias = "regex")]
    public string? Regex { get; init; }

    /// <summary>
    /// Use `spec:inputs:rules` to define conditional `options` and `default` values for an input based on the values of other inputs.
    /// </summary>
    [YamlMember(Alias = "rules")]
    public IReadOnlyList<SpecInputRule>? Rules { get; init; }

    /// <summary>
    /// By default, inputs expect strings. Use `spec:inputs:type` to set a different required input type.
    /// </summary>
    [YamlMember(Alias = "type")]
    public string? Type { get; init; }
}

/// <summary>
/// Use `spec:inputs:rules` to define conditional `options` and `default` values for an input based on the values of other inputs.
/// </summary>
public sealed record SpecInputRule
{
    /// <summary>
    /// A conditional expression to check input values, using `$[[ inputs.input-id ]]` syntax.
    /// </summary>
    [YamlMember(Alias = "if")]
    public string? If { get; init; }

    /// <summary>
    /// An array of allowed values for the input.
    /// </summary>
    [YamlMember(Alias = "options")]
    public IReadOnlyList<YamlValue>? Options { get; init; }

    /// <summary>
    /// The default value for the input when this rule matches.
    /// </summary>
    [YamlMember(Alias = "default")]
    public string? Default { get; init; }
}

/// <summary>
/// Use `spec:include` to include external input definitions from other files.
/// </summary>
public sealed record SpecIncludeItem
{
    /// <summary>
    /// Use `include:local` to include a file that is in the same repository and branch as the configuration file containing the `include` keyword.
    /// </summary>
    [YamlMember(Alias = "local")]
    public string? Local { get; init; }

    /// <summary>
    /// Use `include:remote` with a full URL to include a file from a different location.
    /// </summary>
    [YamlMember(Alias = "remote")]
    public string? Remote { get; init; }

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
}
