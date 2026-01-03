using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `workflow` to control pipeline behavior.
/// </summary>
public sealed record WorkflowConfig
{
    /// <summary>
    /// You can use `name` in `workflow:` to define a name for pipelines.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// The `rules` keyword in `workflow` is similar to `rules` defined in jobs, but controls whether or not a whole pipeline is created.
    /// </summary>
    [YamlMember(Alias = "rules")]
    public IReadOnlyList<WorkflowRule>? Rules { get; init; }

    /// <summary>
    /// Use `workflow:auto_cancel:on_new_commit` to configure the behavior of the auto-cancel redundant pipelines feature.
    /// </summary>
    [YamlMember(Alias = "auto_cancel")]
    public WorkflowAutoCancel? AutoCancel { get; init; }
}

/// <summary>
/// Use `workflow:auto_cancel:on_new_commit` to configure the behavior of the auto-cancel redundant pipelines feature.
/// </summary>
public sealed record WorkflowAutoCancel
{
    /// <summary>
    /// Use `workflow:auto_cancel:on_new_commit` to configure the behavior of the auto-cancel redundant pipelines feature.
    /// </summary>
    [YamlMember(Alias = "on_new_commit")]
    public string? OnNewCommit { get; init; }

    /// <summary>
    /// Use `workflow:auto_cancel:on_job_failure` to configure which jobs should be canceled as soon as one job fails.
    /// </summary>
    [YamlMember(Alias = "on_job_failure")]
    public string? OnJobFailure { get; init; }
}

/// <summary>
/// The `rules` keyword in `workflow` is similar to `rules` defined in jobs, but controls whether or not a whole pipeline is created.
/// </summary>
public sealed record WorkflowRule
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
    /// You can use `variables` in `workflow:rules` to define variables for pipeline creation.
    /// </summary>
    [YamlMember(Alias = "variables")]
    public Dictionary<string, string>? Variables { get; init; }

    /// <summary>
    /// Use `workflow:rules:auto_cancel` to configure the behavior of the `workflow:auto_cancel:on_new_commit` or the `workflow:auto_cancel:on_job_failure` features.
    /// </summary>
    [YamlMember(Alias = "auto_cancel")]
    public WorkflowAutoCancel? AutoCancel { get; init; }
}
