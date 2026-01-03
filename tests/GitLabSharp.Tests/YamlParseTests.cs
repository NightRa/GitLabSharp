using System;
using System.Collections.Generic;
using System.IO;
using GitLabSharp;
using Xunit;

namespace GitLabSharp.Tests;

public sealed class YamlParseTests
{
    [Fact]
    public void Parse_GoTemplate()
    {
        var pipeline = LoadPipeline("Go.gitlab-ci.yml");

        Assert.Equal("golang:latest", pipeline.Image?.Value);
        Assert.Equal(3, pipeline.Stages?.Count);
        Assert.True(pipeline.Jobs.ContainsKey("format"));

        var format = pipeline.Jobs["format"];
        Assert.Equal("test", format.Stage);
        Assert.Contains(GetScriptLines(format.Script), line => line.Contains("go fmt"));
    }

    [Fact]
    public void Parse_RubyTemplate()
    {
        var pipeline = LoadPipeline("Ruby.gitlab-ci.yml");

        Assert.Equal("ruby:latest", pipeline.Image?.Value);
        Assert.Equal(3, pipeline.Services?.Count);
        Assert.Equal("mysql:latest", pipeline.Services?[0].Name);
        Assert.NotNull(pipeline.Cache?.Single?.Key?.Map?.Files);
        Assert.Contains("Gemfile.lock", pipeline.Cache?.Single?.Key?.Map?.Files ?? []);
        Assert.Contains("ruby -v", GetScriptLines(pipeline.BeforeScript));
        Assert.True(pipeline.Jobs.ContainsKey("rubocop"));
    }

    [Fact]
    public void Parse_NodejsTemplate()
    {
        var pipeline = LoadPipeline("Nodejs.gitlab-ci.yml");

        Assert.Equal("node:latest", pipeline.Image?.Value);
        Assert.True(pipeline.Jobs.ContainsKey("test_async"));
        Assert.Contains("npm install", GetScriptLines(pipeline.Jobs["test_async"].Script));
        Assert.Equal("production", pipeline.Jobs["deploy"].Environment?.Value);
    }

    private static Pipeline LoadPipeline(string fileName)
    {
        var yaml = File.ReadAllText(Path.Combine("RealWorld", fileName));
        return GitLabYamlSerializer.Deserialize(yaml);
    }

    private static IReadOnlyList<string> GetScriptLines(ScalarOrSequence<string>? script)
    {
        if (script?.Sequence is { Count: > 0 } sequence)
        {
            return sequence;
        }

        if (!string.IsNullOrEmpty(script?.Scalar))
        {
            return new[] { script!.Scalar! };
        }

        return Array.Empty<string>();
    }
}
