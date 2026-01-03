using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `image` to specify a Docker image that the job runs in.
/// </summary>
public sealed record ImageConfig
{
    /// <summary>
    /// The name of the image, including the registry path if needed.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// Command or script to execute as the container's entry point.
    /// </summary>
    [YamlMember(Alias = "entrypoint")]
    public ScalarOrSequence<string>? Entrypoint { get; init; }

    /// <summary>
    /// Use `image:docker` to pass options to runners using the Docker executor.
    /// </summary>
    [YamlMember(Alias = "docker")]
    public ImageDockerConfig? Docker { get; init; }

    /// <summary>
    /// Use `image:kubernetes` to pass options to the GitLab Runner Kubernetes executor.
    /// </summary>
    [YamlMember(Alias = "kubernetes")]
    public ImageKubernetesConfig? Kubernetes { get; init; }

    /// <summary>
    /// The pull policy that the runner uses to fetch the Docker image.
    /// </summary>
    [YamlMember(Alias = "pull_policy")]
    public ScalarOrSequence<string>? PullPolicy { get; init; }
}

/// <summary>
/// Use `image:docker` to pass options to runners using the Docker executor.
/// </summary>
public sealed record ImageDockerConfig
{
    /// <summary>
    /// `image:docker:platform` maps to the `docker pull --platform` option.
    /// </summary>
    [YamlMember(Alias = "platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// `image:docker:user` maps to the `docker run --user` option.
    /// </summary>
    [YamlMember(Alias = "user")]
    public string? User { get; init; }
}

/// <summary>
/// Use `image:kubernetes` to pass options to the GitLab Runner Kubernetes executor.
/// </summary>
public sealed record ImageKubernetesConfig
{
    /// <summary>
    /// Specify the username or UID to use when the container runs.
    /// </summary>
    [YamlMember(Alias = "user")]
    public string? User { get; init; }
}
