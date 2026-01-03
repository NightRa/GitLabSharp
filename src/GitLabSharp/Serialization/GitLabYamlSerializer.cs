using System.IO;
using YamlDotNet.RepresentationModel;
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

    public static IDeserializer CreateDeserializer()
    {
        return new DeserializerBuilder()
            .IgnoreUnmatchedProperties()
            .WithNodeDeserializer(new GitLabYamlNodeDeserializer(), s => s.OnTop())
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

    public static Pipeline Deserialize(string yaml)
    {
        using var reader = new StringReader(yaml);
        return Deserialize(reader);
    }

    public static Pipeline Deserialize(TextReader reader)
    {
        var stream = new YamlStream();
        stream.Load(reader);

        var deserializer = CreateDeserializer();
        SpecConfig? spec = null;
        Pipeline? pipeline = null;

        foreach (var document in stream.Documents)
        {
            if (IsSpecHeader(document.RootNode))
            {
                var header = DeserializeDocument<SpecHeader>(deserializer, document);
                spec = header?.Spec;
                continue;
            }

            pipeline = DeserializeDocument<Pipeline>(deserializer, document);
        }

        pipeline ??= new Pipeline();

        if (spec is not null && pipeline.Spec is null)
        {
            pipeline = pipeline with { Spec = spec };
        }

        return pipeline;
    }

    private sealed record SpecHeader
    {
        [YamlMember(Alias = "spec")]
        public SpecConfig? Spec { get; init; }
    }

    private static bool IsSpecHeader(YamlNode node)
    {
        if (node is not YamlMappingNode mapping || mapping.Children.Count != 1)
        {
            return false;
        }

        foreach (var keyNode in mapping.Children.Keys)
        {
            if (keyNode is YamlScalarNode scalar)
            {
                return string.Equals(scalar.Value, "spec", System.StringComparison.Ordinal);
            }
        }

        return false;
    }

    private static T? DeserializeDocument<T>(IDeserializer deserializer, YamlDocument document)
        where T : class
    {
        var yaml = SerializeDocument(document);
        return deserializer.Deserialize<T>(yaml);
    }

    private static string SerializeDocument(YamlDocument document)
    {
        var stream = new YamlStream(document);
        using var writer = new StringWriter();
        stream.Save(writer, assignAnchors: false);
        return writer.ToString();
    }
}
