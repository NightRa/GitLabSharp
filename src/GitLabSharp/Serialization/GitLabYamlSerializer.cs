using System.IO;
using YamlDotNet.Serialization;

namespace GitLabSharp;

public static class GitLabYamlSerializer
{
    public static ISerializer CreateSerializer()
    {
        return new SerializerBuilder()
            .DisableAliases()
            .ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitNull)
            .Build();
    }

    public static string Serialize(Pipeline pipeline)
    {
        var serializer = CreateSerializer();

        if (pipeline.Spec is null)
        {
            return serializer.Serialize(pipeline);
        }

        var header = serializer.Serialize(new SpecHeader { Spec = pipeline.Spec });
        var body = serializer.Serialize(pipeline with { Spec = null });

        return "---\n" + header + "---\n" + body;
    }

    public static void Serialize(TextWriter writer, Pipeline pipeline)
    {
        writer.Write(Serialize(pipeline));
    }

    private sealed record SpecHeader
    {
        [YamlMember(Alias = "spec")]
        public SpecConfig? Spec { get; init; }
    }
}
