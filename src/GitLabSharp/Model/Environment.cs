using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Name of an environment to which the job deploys.
/// </summary>
public sealed record EnvironmentConfig
{
    /// <summary>
    /// Set a name for an environment.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// Set a URL for an environment.
    /// </summary>
    [YamlMember(Alias = "url")]
    public string? Url { get; init; }

    /// <summary>
    /// Closing (stopping) environments can be achieved with the `on_stop` keyword defined under `environment`.
    /// </summary>
    [YamlMember(Alias = "on_stop")]
    public string? OnStop { get; init; }

    /// <summary>
    /// Use the `action` keyword to specify how the job interacts with the environment.
    /// </summary>
    [YamlMember(Alias = "action")]
    public string? Action { get; init; }

    /// <summary>
    /// The `auto_stop_in` keyword specifies the lifetime of the environment.
    /// </summary>
    [YamlMember(Alias = "auto_stop_in")]
    public string? AutoStopIn { get; init; }

    /// <summary>
    /// Use the `kubernetes` keyword to configure the dashboard for Kubernetes and GitLab-managed Kubernetes resources for an environment.
    /// </summary>
    [YamlMember(Alias = "kubernetes")]
    public EnvironmentKubernetesConfig? Kubernetes { get; init; }
}

/// <summary>
/// Use the `kubernetes` keyword to configure the dashboard for Kubernetes and GitLab-managed Kubernetes resources for an environment.
/// </summary>
public sealed record EnvironmentKubernetesConfig
{
    /// <summary>
    /// A string specifying the GitLab agent for Kubernetes.
    /// </summary>
    [YamlMember(Alias = "agent")]
    public string? Agent { get; init; }

    /// <summary>
    /// A hash with the `dashboard:namespace` and `dashboard:flux_resource_path` keywords to configure the dashboard for Kubernetes for the environment.
    /// </summary>
    [YamlMember(Alias = "dashboard")]
    public EnvironmentKubernetesDashboardConfig? Dashboard { get; init; }

    /// <summary>
    /// A hash with the `enabled` keyword to configure the GitLab-managed Kubernetes resources for the environment.
    /// </summary>
    [YamlMember(Alias = "managed_resources")]
    public EnvironmentKubernetesManagedResourcesConfig? ManagedResources { get; init; }

    /// <summary>
    /// A string representing the Kubernetes namespace where the environment is deployed.
    /// </summary>
    [YamlMember(Alias = "namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// A string representing the full path to the Flux resource, such as a `HelmRelease`.
    /// </summary>
    [YamlMember(Alias = "flux_resource_path")]
    public string? FluxResourcePath { get; init; }
}

/// <summary>
/// A hash with the `dashboard:namespace` and `dashboard:flux_resource_path` keywords to configure the dashboard for Kubernetes for the environment.
/// </summary>
public sealed record EnvironmentKubernetesDashboardConfig
{
    /// <summary>
    /// A string representing the Kubernetes namespace where the environment is deployed.
    /// </summary>
    [YamlMember(Alias = "namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// A string representing the full path to the Flux resource, such as a `HelmRelease`.
    /// </summary>
    [YamlMember(Alias = "flux_resource_path")]
    public string? FluxResourcePath { get; init; }
}

/// <summary>
/// A hash with the `enabled` keyword to configure the GitLab-managed Kubernetes resources for the environment.
/// </summary>
public sealed record EnvironmentKubernetesManagedResourcesConfig
{
    /// <summary>
    /// A boolean value indicating whether GitLab-managed Kubernetes resources are enabled for the environment.
    /// </summary>
    [YamlMember(Alias = "enabled")]
    public bool? Enabled { get; init; }
}
