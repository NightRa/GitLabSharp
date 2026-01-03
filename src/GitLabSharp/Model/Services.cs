using System;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `services` to specify any additional Docker images that your scripts require to run successfully.
/// </summary>
public sealed record Service : IYamlConvertible
{
    /// <summary>
    /// The name of the image, including the registry path if needed.
    /// </summary>
    public string? Name { get; }

    /// <summary>
    /// Use `services` to specify any additional Docker images that your scripts require to run successfully.
    /// </summary>
    public ServiceConfig? Config { get; }

    public Service(string name)
    {
        Name = name;
    }

    public Service(ServiceConfig config)
    {
        Config = config;
    }

    public static implicit operator Service(string name) => new(name);

    public static implicit operator Service(ServiceConfig config) => new(config);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Config is not null)
        {
            serializer(Config);
            return;
        }

        serializer(Name);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for Service.");
    }
}

/// <summary>
/// Use `services` to specify any additional Docker images that your scripts require to run successfully.
/// </summary>
public sealed record ServiceConfig
{
    /// <summary>
    /// The name of the image, including the registry path if needed.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// CI/CD variables are supported, but not for `alias`.
    /// </summary>
    [YamlMember(Alias = "alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// Command or script to execute as the container's entry point.
    /// </summary>
    [YamlMember(Alias = "entrypoint")]
    public ScalarOrSequence<string>? Entrypoint { get; init; }

    /// <summary>
    /// Command or script to execute as the container's entry point.
    /// </summary>
    [YamlMember(Alias = "command")]
    public ScalarOrSequence<string>? Command { get; init; }

    /// <summary>
    /// The pull policy that the runner uses to fetch the Docker image.
    /// </summary>
    [YamlMember(Alias = "pull_policy")]
    public ScalarOrSequence<string>? PullPolicy { get; init; }

    /// <summary>
    /// Use `services:docker` to pass options to the Docker executor of a GitLab Runner.
    /// </summary>
    [YamlMember(Alias = "docker")]
    public ServiceDockerConfig? Docker { get; init; }

    /// <summary>
    /// Use `services:kubernetes` to pass options to the GitLab Runner Kubernetes executor.
    /// </summary>
    [YamlMember(Alias = "kubernetes")]
    public ServiceKubernetesConfig? Kubernetes { get; init; }
}

/// <summary>
/// Use `services:docker` to pass options to the Docker executor of a GitLab Runner.
/// </summary>
public sealed record ServiceDockerConfig
{
    /// <summary>
    /// `services:docker:platform` maps to the `docker pull --platform` option.
    /// </summary>
    [YamlMember(Alias = "platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// `services:docker:user` maps to the `docker run --user` option.
    /// </summary>
    [YamlMember(Alias = "user")]
    public string? User { get; init; }
}

/// <summary>
/// Use `services:kubernetes` to pass options to the GitLab Runner Kubernetes executor.
/// </summary>
public sealed record ServiceKubernetesConfig
{
    /// <summary>
    /// Specify the username or UID to use when the container runs.
    /// </summary>
    [YamlMember(Alias = "user")]
    public string? User { get; init; }
}
