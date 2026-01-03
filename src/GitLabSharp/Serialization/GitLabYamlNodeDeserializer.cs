using System;
using System.Collections;
using System.Collections.Generic;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace GitLabSharp;

internal sealed class GitLabYamlNodeDeserializer : INodeDeserializer
{
    public bool Deserialize(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (TryDeserializeReadOnlyList(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (
            TryDeserializeReadOnlyDictionary(
                parser,
                expectedType,
                nestedObjectDeserializer,
                out value
            )
        )
        {
            return true;
        }

        if (TryDeserializePipeline(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (
            TryDeserializeScalarOrSequence(
                parser,
                expectedType,
                nestedObjectDeserializer,
                out value
            )
        )
        {
            return true;
        }

        if (TryDeserializeStringOrMap(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeBoolOrMap(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeIntOrMap(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeBoolOrList(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeCacheOrList(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeIncludeValue(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeNeed(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeChangesValue(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeExistsValue(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeService(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeVariableValue(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeTriggerInclude(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeInputValue(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        if (TryDeserializeYamlValue(parser, expectedType, nestedObjectDeserializer, out value))
        {
            return true;
        }

        value = null;
        return false;
    }

    private static bool TryDeserializeReadOnlyList(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (!IsGenericType(expectedType, typeof(IReadOnlyList<>), out var itemType))
        {
            value = null;
            return false;
        }

        if (!parser.Accept<SequenceStart>())
        {
            value = null;
            return false;
        }

        var listType = typeof(List<>).MakeGenericType(itemType);
        value = nestedObjectDeserializer(parser, listType);
        return true;
    }

    private static bool TryDeserializeReadOnlyDictionary(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (
            !IsGenericType(
                expectedType,
                typeof(IReadOnlyDictionary<,>),
                out var keyType,
                out var valueType
            )
        )
        {
            value = null;
            return false;
        }

        if (!parser.Accept<MappingStart>())
        {
            value = null;
            return false;
        }

        var dictType = typeof(Dictionary<,>).MakeGenericType(keyType, valueType);
        value = nestedObjectDeserializer(parser, dictType);
        return true;
    }

    private static bool TryDeserializePipeline(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(Pipeline))
        {
            value = null;
            return false;
        }

        if (!parser.Accept<MappingStart>())
        {
            value = null;
            return false;
        }

        SpecConfig? spec = null;
        DefaultConfig? defaultConfig = null;
        IncludeValue? include = null;
        StringOrMap<ImageConfig>? image = null;
        IReadOnlyList<Service>? services = null;
        ScalarOrSequence<string>? beforeScript = null;
        ScalarOrSequence<string>? afterScript = null;
        CacheOrList? cache = null;
        IReadOnlyList<ScalarOrSequence<string>>? stages = null;
        Dictionary<string, VariableValue>? variables = null;
        WorkflowConfig? workflow = null;
        var jobs = new Dictionary<string, Job>(StringComparer.Ordinal);

        parser.Consume<MappingStart>();

        while (!parser.Accept<MappingEnd>())
        {
            var key = (string?)nestedObjectDeserializer(parser, typeof(string)) ?? string.Empty;

            switch (key)
            {
                case "spec":
                    spec = (SpecConfig?)nestedObjectDeserializer(parser, typeof(SpecConfig));
                    break;
                case "default":
                    defaultConfig = (DefaultConfig?)nestedObjectDeserializer(
                        parser,
                        typeof(DefaultConfig)
                    );
                    break;
                case "include":
                    include = (IncludeValue?)nestedObjectDeserializer(parser, typeof(IncludeValue));
                    break;
                case "image":
                    image = (StringOrMap<ImageConfig>?)nestedObjectDeserializer(
                        parser,
                        typeof(StringOrMap<ImageConfig>)
                    );
                    break;
                case "services":
                    services = (IReadOnlyList<Service>?)nestedObjectDeserializer(
                        parser,
                        typeof(List<Service>)
                    );
                    break;
                case "before_script":
                    beforeScript = (ScalarOrSequence<string>?)nestedObjectDeserializer(
                        parser,
                        typeof(ScalarOrSequence<string>)
                    );
                    break;
                case "after_script":
                    afterScript = (ScalarOrSequence<string>?)nestedObjectDeserializer(
                        parser,
                        typeof(ScalarOrSequence<string>)
                    );
                    break;
                case "cache":
                    cache = (CacheOrList?)nestedObjectDeserializer(parser, typeof(CacheOrList));
                    break;
                case "stages":
                    stages = (IReadOnlyList<ScalarOrSequence<string>>?)nestedObjectDeserializer(
                        parser,
                        typeof(List<ScalarOrSequence<string>>)
                    );
                    break;
                case "variables":
                    variables = (Dictionary<string, VariableValue>?)nestedObjectDeserializer(
                        parser,
                        typeof(Dictionary<string, VariableValue>)
                    );
                    break;
                case "workflow":
                    workflow = (WorkflowConfig?)nestedObjectDeserializer(
                        parser,
                        typeof(WorkflowConfig)
                    );
                    break;
                default:
                    if (parser.Accept<MappingStart>())
                    {
                        var job = (Job?)nestedObjectDeserializer(parser, typeof(Job));
                        if (job is not null)
                        {
                            jobs[key] = job;
                        }
                    }
                    else
                    {
                        _ = nestedObjectDeserializer(parser, typeof(object));
                    }
                    break;
            }
        }

        parser.Consume<MappingEnd>();

        value = new Pipeline
        {
            Spec = spec,
            Default = defaultConfig,
            Include = include,
            Image = image,
            Services = services,
            BeforeScript = beforeScript,
            AfterScript = afterScript,
            Cache = cache,
            Stages = stages,
            Variables = variables,
            Workflow = workflow,
            Jobs = jobs,
        };
        return true;
    }

    private static bool TryDeserializeScalarOrSequence(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (!IsGenericType(expectedType, typeof(ScalarOrSequence<>), out var itemType))
        {
            value = null;
            return false;
        }

        if (parser.Accept<SequenceStart>())
        {
            var listType = typeof(List<>).MakeGenericType(itemType);
            var list = nestedObjectDeserializer(parser, listType);
            if (list is null)
            {
                value = null;
                return true;
            }

            value = Activator.CreateInstance(expectedType, list);
            return true;
        }

        var scalar = nestedObjectDeserializer(parser, itemType);
        if (scalar is null)
        {
            value = null;
            return true;
        }

        value = Activator.CreateInstance(expectedType, scalar);
        return true;
    }

    private static bool TryDeserializeStringOrMap(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (!IsGenericType(expectedType, typeof(StringOrMap<>), out var mapType))
        {
            value = null;
            return false;
        }

        if (parser.Accept<MappingStart>())
        {
            var map = nestedObjectDeserializer(parser, mapType);
            if (map is null)
            {
                value = null;
                return true;
            }

            value = Activator.CreateInstance(expectedType, map);
            return true;
        }

        var scalar = (string?)nestedObjectDeserializer(parser, typeof(string));
        if (string.IsNullOrEmpty(scalar))
        {
            value = null;
            return true;
        }

        value = Activator.CreateInstance(expectedType, scalar);
        return true;
    }

    private static bool TryDeserializeBoolOrMap(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (!IsGenericType(expectedType, typeof(BoolOrMap<>), out var mapType))
        {
            value = null;
            return false;
        }

        if (parser.Accept<MappingStart>())
        {
            var map = nestedObjectDeserializer(parser, mapType);
            if (map is null)
            {
                value = null;
                return true;
            }

            value = Activator.CreateInstance(expectedType, map);
            return true;
        }

        var scalar = (bool?)nestedObjectDeserializer(parser, typeof(bool));
        if (scalar is null)
        {
            value = null;
            return true;
        }

        value = Activator.CreateInstance(expectedType, scalar);
        return true;
    }

    private static bool TryDeserializeIntOrMap(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (!IsGenericType(expectedType, typeof(IntOrMap<>), out var mapType))
        {
            value = null;
            return false;
        }

        if (parser.Accept<MappingStart>())
        {
            var map = nestedObjectDeserializer(parser, mapType);
            if (map is null)
            {
                value = null;
                return true;
            }

            value = Activator.CreateInstance(expectedType, map);
            return true;
        }

        var scalar = nestedObjectDeserializer(parser, typeof(int));
        if (scalar is null)
        {
            value = null;
            return true;
        }

        value = Activator.CreateInstance(expectedType, scalar);
        return true;
    }

    private static bool TryDeserializeBoolOrList(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (!IsGenericType(expectedType, typeof(BoolOrList<>), out var itemType))
        {
            value = null;
            return false;
        }

        if (parser.Accept<SequenceStart>())
        {
            var listType = typeof(List<>).MakeGenericType(itemType);
            var list = nestedObjectDeserializer(parser, listType);
            if (list is null)
            {
                value = null;
                return true;
            }

            value = Activator.CreateInstance(expectedType, list);
            return true;
        }

        var scalar = (bool?)nestedObjectDeserializer(parser, typeof(bool));
        if (scalar is null)
        {
            value = null;
            return true;
        }

        value = Activator.CreateInstance(expectedType, scalar);
        return true;
    }

    private static bool TryDeserializeCacheOrList(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(CacheOrList))
        {
            value = null;
            return false;
        }

        if (parser.Accept<SequenceStart>())
        {
            var list = (List<CacheConfig>?)nestedObjectDeserializer(
                parser,
                typeof(List<CacheConfig>)
            );
            value = list is null ? null : new CacheOrList(list);
            return true;
        }

        var single = (CacheConfig?)nestedObjectDeserializer(parser, typeof(CacheConfig));
        value = single is null ? null : new CacheOrList(single);
        return true;
    }

    private static bool TryDeserializeIncludeValue(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(IncludeValue))
        {
            value = null;
            return false;
        }

        if (parser.Accept<SequenceStart>())
        {
            var items = ReadIncludeItems(parser, nestedObjectDeserializer);
            value = new IncludeValue(items);
            return true;
        }

        if (parser.Accept<MappingStart>())
        {
            var item = (IncludeItem?)nestedObjectDeserializer(parser, typeof(IncludeItem));
            value = item is null ? null : new IncludeValue(item);
            return true;
        }

        var scalar = (string?)nestedObjectDeserializer(parser, typeof(string));
        value = string.IsNullOrEmpty(scalar) ? null : new IncludeValue(scalar);
        return true;
    }

    private static bool TryDeserializeNeed(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(Need))
        {
            value = null;
            return false;
        }

        if (parser.Accept<MappingStart>())
        {
            var config = (NeedConfig?)nestedObjectDeserializer(parser, typeof(NeedConfig));
            value = config is null ? null : new Need(config);
            return true;
        }

        var scalar = (string?)nestedObjectDeserializer(parser, typeof(string));
        value = string.IsNullOrEmpty(scalar) ? null : new Need(scalar);
        return true;
    }

    private static bool TryDeserializeChangesValue(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(ChangesValue))
        {
            value = null;
            return false;
        }

        if (parser.Accept<MappingStart>())
        {
            var config = (ChangesConfig?)nestedObjectDeserializer(parser, typeof(ChangesConfig));
            value = config is null ? null : new ChangesValue(config);
            return true;
        }

        var paths = (List<string>?)nestedObjectDeserializer(parser, typeof(List<string>));
        value = paths is null ? null : new ChangesValue(paths);
        return true;
    }

    private static bool TryDeserializeExistsValue(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(ExistsValue))
        {
            value = null;
            return false;
        }

        if (parser.Accept<MappingStart>())
        {
            var config = (ExistsConfig?)nestedObjectDeserializer(parser, typeof(ExistsConfig));
            value = config is null ? null : new ExistsValue(config);
            return true;
        }

        var paths = (List<string>?)nestedObjectDeserializer(parser, typeof(List<string>));
        value = paths is null ? null : new ExistsValue(paths);
        return true;
    }

    private static bool TryDeserializeService(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(Service))
        {
            value = null;
            return false;
        }

        if (parser.Accept<MappingStart>())
        {
            var config = (ServiceConfig?)nestedObjectDeserializer(parser, typeof(ServiceConfig));
            value = config is null ? null : new Service(config);
            return true;
        }

        var scalar = (string?)nestedObjectDeserializer(parser, typeof(string));
        value = string.IsNullOrEmpty(scalar) ? null : new Service(scalar);
        return true;
    }

    private static bool TryDeserializeVariableValue(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(VariableValue))
        {
            value = null;
            return false;
        }

        if (parser.Accept<MappingStart>())
        {
            var config = (VariableConfig?)nestedObjectDeserializer(parser, typeof(VariableConfig));
            value = config is null ? null : new VariableValue(config);
            return true;
        }

        var scalar = (string?)nestedObjectDeserializer(parser, typeof(string));
        value = string.IsNullOrEmpty(scalar) ? null : new VariableValue(scalar);
        return true;
    }

    private static bool TryDeserializeTriggerInclude(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(TriggerInclude))
        {
            value = null;
            return false;
        }

        if (parser.Accept<SequenceStart>())
        {
            var items = ReadTriggerIncludeItems(parser, nestedObjectDeserializer);
            value = new TriggerInclude(items);
            return true;
        }

        if (parser.Accept<MappingStart>())
        {
            var item = (TriggerIncludeItem?)nestedObjectDeserializer(
                parser,
                typeof(TriggerIncludeItem)
            );
            value = item is null ? null : new TriggerInclude(new List<TriggerIncludeItem> { item });
            return true;
        }

        var scalar = (string?)nestedObjectDeserializer(parser, typeof(string));
        value = string.IsNullOrEmpty(scalar) ? null : new TriggerInclude(scalar);
        return true;
    }

    private static bool TryDeserializeInputValue(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(InputValue))
        {
            value = null;
            return false;
        }

        var raw = nestedObjectDeserializer(parser, typeof(object));
        value = ConvertToInputValue(raw);
        return true;
    }

    private static bool TryDeserializeYamlValue(
        IParser parser,
        Type expectedType,
        Func<IParser, Type, object?> nestedObjectDeserializer,
        out object? value
    )
    {
        if (expectedType != typeof(YamlValue))
        {
            value = null;
            return false;
        }

        var raw = nestedObjectDeserializer(parser, typeof(object));
        value = ConvertToYamlValue(raw);
        return true;
    }

    private static bool IsGenericType(Type type, Type genericDefinition, out Type typeArgument)
    {
        if (type.IsGenericType && type.GetGenericTypeDefinition() == genericDefinition)
        {
            typeArgument = type.GetGenericArguments()[0];
            return true;
        }

        typeArgument = typeof(object);
        return false;
    }

    private static bool IsGenericType(
        Type type,
        Type genericDefinition,
        out Type keyType,
        out Type valueType
    )
    {
        if (type.IsGenericType && type.GetGenericTypeDefinition() == genericDefinition)
        {
            var args = type.GetGenericArguments();
            keyType = args[0];
            valueType = args[1];
            return true;
        }

        keyType = typeof(object);
        valueType = typeof(object);
        return false;
    }

    private static List<IncludeItem> ReadIncludeItems(
        IParser parser,
        Func<IParser, Type, object?> nestedObjectDeserializer
    )
    {
        var items = new List<IncludeItem>();

        parser.Consume<SequenceStart>();

        while (!parser.Accept<SequenceEnd>())
        {
            if (parser.Accept<Scalar>())
            {
                var local = (string?)nestedObjectDeserializer(parser, typeof(string));
                if (!string.IsNullOrEmpty(local))
                {
                    items.Add(new IncludeItem { Local = local });
                }

                continue;
            }

            var item = (IncludeItem?)nestedObjectDeserializer(parser, typeof(IncludeItem));
            if (item is not null)
            {
                items.Add(item);
            }
        }

        parser.Consume<SequenceEnd>();
        return items;
    }

    private static List<TriggerIncludeItem> ReadTriggerIncludeItems(
        IParser parser,
        Func<IParser, Type, object?> nestedObjectDeserializer
    )
    {
        var items = new List<TriggerIncludeItem>();

        parser.Consume<SequenceStart>();

        while (!parser.Accept<SequenceEnd>())
        {
            if (parser.Accept<Scalar>())
            {
                var local = (string?)nestedObjectDeserializer(parser, typeof(string));
                if (!string.IsNullOrEmpty(local))
                {
                    items.Add(new TriggerIncludeItem { Local = local });
                }

                continue;
            }

            var item = (TriggerIncludeItem?)nestedObjectDeserializer(
                parser,
                typeof(TriggerIncludeItem)
            );
            if (item is not null)
            {
                items.Add(item);
            }
        }

        parser.Consume<SequenceEnd>();
        return items;
    }

    private static InputValue ConvertToInputValue(object? raw)
    {
        return raw switch
        {
            bool boolValue => new InputValue(boolValue),
            byte intValue => new InputValue((long)intValue),
            sbyte intValue => new InputValue((long)intValue),
            short intValue => new InputValue((long)intValue),
            ushort intValue => new InputValue((long)intValue),
            int intValue => new InputValue((long)intValue),
            uint intValue => new InputValue((long)intValue),
            long intValue => new InputValue(intValue),
            ulong intValue => new InputValue((long)intValue),
            float floatValue => new InputValue((double)floatValue),
            double floatValue => new InputValue(floatValue),
            decimal floatValue => new InputValue((double)floatValue),
            string text => new InputValue(text),
            null => new InputValue(string.Empty),
            _ => new InputValue(raw.ToString() ?? string.Empty),
        };
    }

    private static YamlValue ConvertToYamlValue(object? raw)
    {
        switch (raw)
        {
            case null:
                return string.Empty;
            case string text:
                return text;
            case bool boolValue:
                return boolValue;
            case byte intValue:
                return (long)intValue;
            case sbyte intValue:
                return (long)intValue;
            case short intValue:
                return (long)intValue;
            case ushort intValue:
                return (long)intValue;
            case int intValue:
                return (long)intValue;
            case uint intValue:
                return (long)intValue;
            case long intValue:
                return intValue;
            case ulong intValue:
                return (long)intValue;
            case float floatValue:
                return (double)floatValue;
            case double floatValue:
                return floatValue;
            case decimal floatValue:
                return (double)floatValue;
            case IDictionary mapping:
                return ConvertMapping(mapping);
            case IEnumerable sequence when raw is not string:
                return ConvertSequence(sequence);
            default:
                return raw.ToString() ?? string.Empty;
        }
    }

    private static Dictionary<string, YamlValue> ConvertMapping(IDictionary mapping)
    {
        var result = new Dictionary<string, YamlValue>(StringComparer.Ordinal);

        foreach (DictionaryEntry entry in mapping)
        {
            var key = entry.Key?.ToString() ?? string.Empty;
            result[key] = ConvertToYamlValue(entry.Value);
        }

        return result;
    }

    private static List<YamlValue> ConvertSequence(IEnumerable sequence)
    {
        var result = new List<YamlValue>();

        foreach (var item in sequence)
        {
            result.Add(ConvertToYamlValue(item));
        }

        return result;
    }
}
