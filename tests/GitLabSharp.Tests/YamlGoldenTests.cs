using System;
using System.IO;
using GitLabSharp;
using Xunit;

namespace GitLabSharp.Tests;

public sealed class YamlGoldenTests
{
    [Fact]
    public void BasicPipeline_MatchesGolden()
    {
        var pipeline = new Pipeline
        {
            Stages = ["build", "test"],
            Jobs =
            {
                ["build"] = new Job
                {
                    Stage = "build",
                    Script = ["echo hello world", "cl main.cpp"],
                    Artifacts = new ()
                    {
                        Paths = ["main.exe"]
                    }
                }
            }
        };

        AssertMatchesGolden(pipeline, "basic.yml");
    }

    [Fact]
    public void IncludesAndDefaults_MatchesGolden()
    {
        var pipeline = new Pipeline
        {
            Default = new ()
            {
                Image = "ruby:3.0",
                Retry = 2
            },
            Include =
            [
                new() { Local = ".gitlab-ci.production.yml" },
                new()
                {
                    Project = "my-group/my-project",
                    File = ["/templates/.builds.yml", "/templates/.tests.yml"],
                    Ref = "main"
                }
            ],
            Jobs =
            {
                ["rspec"] = new Job
                {
                    Script = "bundle exec rspec"
                }
            }
        };

        AssertMatchesGolden(pipeline, "includes-and-defaults.yml");
    }

    [Fact]
    public void WorkflowRules_MatchesGolden()
    {
        var pipeline = new Pipeline
        {
            Variables = new ()
            {
                ["PROJECT1_PIPELINE_NAME"] = "Default pipeline name"
            },
            Workflow = new ()
            {
                Name = "$PROJECT1_PIPELINE_NAME",
                Rules =
                [
                    new ()
                    {
                        If = "$CI_MERGE_REQUEST_LABELS =~ /pipeline:run-in-ruby3/",
                        Variables = new ()
                        {
                            ["PROJECT1_PIPELINE_NAME"] = "Ruby 3 pipeline"
                        }
                    },
                    new ()
                    {
                        If = "$CI_PIPELINE_SOURCE == merge_request_event",
                        Variables = new ()
                        {
                            ["PROJECT1_PIPELINE_NAME"] = "MR pipeline: $CI_MERGE_REQUEST_SOURCE_BRANCH_NAME"
                        }
                    },
                    new ()
                    {
                        If = "$CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH"
                    }
                ]
            }
        };

        AssertMatchesGolden(pipeline, "workflow-rules.yml");
    }

    [Fact]
    public void SpecHeader_MatchesGolden()
    {
        var pipeline = new Pipeline
        {
            Spec = new()
            {
                Inputs = new()
                {
                    ["environment"] = new(),
                    ["job-stage"] = new()
                }
            },
            Jobs =
            {
                ["scan-website"] = new Job
                {
                    Stage = "$[[ inputs.job-stage ]]",
                    Script = "./scan-website $[[ inputs.environment ]]"
                }
            }
        };

        AssertMatchesGolden(pipeline, "spec-header.yml");
    }

    [Fact]
    public void AdvancedJob_MatchesGolden()
    {
        var pipeline = new Pipeline
        {
            Jobs =
            {
                ["deploy"] = new Job
                {
                    Stage = "deploy",
                    Script = ["make deploy-app"],
                    Environment = new EnvironmentConfig
                    {
                        Name = "production",
                        Kubernetes = new()
                        {
                            Agent = "path/to/agent/project:agent-name",
                            ManagedResources = new()
                            {
                                Enabled = false
                            },
                            Dashboard = new()
                            {
                                Namespace = "my-namespace",
                                FluxResourcePath = "helm.toolkit.fluxcd.io/v2/namespaces/flux-system/helmreleases/helm-release-resource"
                            }
                        }
                    },
                    Needs =
                    [
                        new NeedConfig
                        {
                            Job = "build",
                            Artifacts = true
                        }
                    ],
                    Rules =
                    [
                        new ()
                        {
                            If = "$CI_COMMIT_BRANCH == $CI_DEFAULT_BRANCH"
                        }
                    ]
                }
            }
        };

        AssertMatchesGolden(pipeline, "advanced-job.yml");
    }

    private static void AssertMatchesGolden(Pipeline pipeline, string goldenFile)
    {
        var yaml = GitLabYamlSerializer.Serialize(pipeline);
        var expected = File.ReadAllText(Path.Combine("Goldens", goldenFile));

        Assert.Equal(NormalizeLineEndings(expected), NormalizeLineEndings(yaml));
    }

    private static string NormalizeLineEndings(string value)
    {
        return value.Replace("\r\n", "\n");
    }
}
