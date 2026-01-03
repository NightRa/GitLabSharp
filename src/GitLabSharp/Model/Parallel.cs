using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// How many instances of a job should be run in parallel.
/// </summary>
public sealed record ParallelConfig
{
    /// <summary>
    /// Use `parallel:matrix` to run a job multiple times in parallel in a single pipeline.
    /// </summary>
    [YamlMember(Alias = "matrix")]
    public IReadOnlyList<
        IReadOnlyDictionary<string, ScalarOrSequence<string>>
    >? Matrix { get; init; }
}
