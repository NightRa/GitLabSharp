using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// Use `secrets` to specify CI/CD secrets to retrieve from an external secrets provider.
/// </summary>
public sealed record SecretSpec
{
    /// <summary>
    /// Use `secrets:vault` to specify secrets provided by a HashiCorp Vault.
    /// </summary>
    [YamlMember(Alias = "vault")]
    public StringOrMap<VaultConfig>? Vault { get; init; }

    /// <summary>
    /// Use `secrets:gcp_secret_manager` to specify secrets provided by GCP Secret Manager.
    /// </summary>
    [YamlMember(Alias = "gcp_secret_manager")]
    public GcpSecretManagerConfig? GcpSecretManager { get; init; }

    /// <summary>
    /// Use `secrets:azure_key_vault` to specify secrets provided by a Azure Key Vault.
    /// </summary>
    [YamlMember(Alias = "azure_key_vault")]
    public AzureKeyVaultConfig? AzureKeyVault { get; init; }

    /// <summary>
    /// Use `secrets:file` to configure the secret to be stored as either a `file` or `variable` type CI/CD variable.
    /// </summary>
    [YamlMember(Alias = "file")]
    public bool? File { get; init; }

    /// <summary>
    /// Use `secrets:token` to explicitly select a token to use when authenticating with the external secrets provider by referencing the token's CI/CD variable.
    /// </summary>
    [YamlMember(Alias = "token")]
    public string? Token { get; init; }
}

/// <summary>
/// Use `secrets:vault` to specify secrets provided by a HashiCorp Vault.
/// </summary>
public sealed record VaultConfig
{
    /// <summary>
    /// Name of the secrets engine.
    /// </summary>
    [YamlMember(Alias = "engine")]
    public VaultEngineConfig? Engine { get; init; }

    /// <summary>
    /// Path to the secret.
    /// </summary>
    [YamlMember(Alias = "path")]
    public string? Path { get; init; }

    /// <summary>
    /// Name of the field where the password is stored.
    /// </summary>
    [YamlMember(Alias = "field")]
    public string? Field { get; init; }
}

/// <summary>
/// Use `secrets:vault` to specify secrets provided by a HashiCorp Vault.
/// </summary>
public sealed record VaultEngineConfig
{
    /// <summary>
    /// Name of the secrets engine.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// Path to the secrets engine.
    /// </summary>
    [YamlMember(Alias = "path")]
    public string? Path { get; init; }
}

/// <summary>
/// Use `secrets:gcp_secret_manager` to specify secrets provided by GCP Secret Manager.
/// </summary>
public sealed record GcpSecretManagerConfig
{
    /// <summary>
    /// Name of the secret.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// Version of the secret.
    /// </summary>
    [YamlMember(Alias = "version")]
    public int? Version { get; init; }
}

/// <summary>
/// Use `secrets:azure_key_vault` to specify secrets provided by a Azure Key Vault.
/// </summary>
public sealed record AzureKeyVaultConfig
{
    /// <summary>
    /// Name of the secret.
    /// </summary>
    [YamlMember(Alias = "name")]
    public string? Name { get; init; }

    /// <summary>
    /// Version of the secret.
    /// </summary>
    [YamlMember(Alias = "version")]
    public string? Version { get; init; }
}
