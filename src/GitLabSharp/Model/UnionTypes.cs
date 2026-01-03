using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace GitLabSharp;

/// <summary>
/// A string or array of strings containing shell commands to execute.
/// </summary>
[CollectionBuilder(typeof(ScalarOrSequenceBuilder), "Create")]
public sealed record ScalarOrSequence<T> : IYamlConvertible, IEnumerable<T>
{
    /// <summary>
    /// A string or array of strings containing shell commands to execute.
    /// </summary>
    public T? Scalar { get; }

    /// <summary>
    /// A string or array of strings containing shell commands to execute.
    /// </summary>
    public IReadOnlyList<T>? Sequence { get; }

    public ScalarOrSequence(T scalar)
    {
        Scalar = scalar;
    }

    public ScalarOrSequence(IReadOnlyList<T> sequence)
    {
        Sequence = sequence;
    }

    public static implicit operator ScalarOrSequence<T>(T value) => new(value);

    public static implicit operator ScalarOrSequence<T>(T[] values) =>
        new((IReadOnlyList<T>)values);

    public static implicit operator ScalarOrSequence<T>(List<T> values) =>
        new((IReadOnlyList<T>)values);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Sequence is not null)
        {
            serializer(Sequence);
            return;
        }

        serializer(Scalar);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for ScalarOrSequence.");
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (Sequence is not null)
        {
            return Sequence.GetEnumerator();
        }

        if (Scalar is not null)
        {
            return ((IEnumerable<T>)[Scalar]).GetEnumerator();
        }

        return ((IEnumerable<T>)Array.Empty<T>()).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// The name of the image, including the registry path if needed.
/// </summary>
public sealed record StringOrMap<T> : IYamlConvertible
    where T : class
{
    /// <summary>
    /// The name of the image, including the registry path if needed.
    /// </summary>
    public string? Value { get; }

    /// <summary>
    /// Use `image` to specify a Docker image that the job runs in.
    /// </summary>
    public T? Map { get; }

    public StringOrMap(string value)
    {
        Value = value;
    }

    public StringOrMap(T map)
    {
        Map = map;
    }

    public static implicit operator StringOrMap<T>(string value) => new(value);

    public static implicit operator StringOrMap<T>(T map) => new(map);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Map is not null)
        {
            serializer(Map);
            return;
        }

        serializer(Value);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for StringOrMap.");
    }
}

/// <summary>
/// Use `allow_failure` to determine whether a pipeline should continue running when a job fails.
/// </summary>
public sealed record BoolOrMap<T> : IYamlConvertible
    where T : class
{
    /// <summary>
    /// Use `allow_failure` to determine whether a pipeline should continue running when a job fails.
    /// </summary>
    public bool? Bool { get; }

    /// <summary>
    /// Use `allow_failure` to determine whether a pipeline should continue running when a job fails.
    /// </summary>
    public T? Map { get; }

    public BoolOrMap(bool value)
    {
        Bool = value;
    }

    public BoolOrMap(T map)
    {
        Map = map;
    }

    public static implicit operator BoolOrMap<T>(bool value) => new(value);

    public static implicit operator BoolOrMap<T>(T map) => new(map);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Map is not null)
        {
            serializer(Map);
            return;
        }

        serializer(Bool);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for BoolOrMap.");
    }
}

/// <summary>
/// Use `retry` to configure how many times a job is retried if it fails.
/// </summary>
public sealed record IntOrMap<T> : IYamlConvertible
    where T : class
{
    /// <summary>
    /// Use `retry` to configure how many times a job is retried if it fails.
    /// </summary>
    public int? Value { get; }

    /// <summary>
    /// Use `retry` to configure how many times a job is retried if it fails.
    /// </summary>
    public T? Map { get; }

    public IntOrMap(int value)
    {
        Value = value;
    }

    public IntOrMap(T map)
    {
        Map = map;
    }

    public static implicit operator IntOrMap<T>(int value) => new(value);

    public static implicit operator IntOrMap<T>(T map) => new(map);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Map is not null)
        {
            serializer(Map);
            return;
        }

        serializer(Value);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for IntOrMap.");
    }
}

/// <summary>
/// Use `cache` to specify a list of files and directories to cache between jobs.
/// </summary>
[CollectionBuilder(typeof(CacheOrList), "Create")]
public sealed record CacheOrList : IYamlConvertible, IEnumerable<CacheConfig>
{
    /// <summary>
    /// Use `cache` to specify a list of files and directories to cache between jobs.
    /// </summary>
    public CacheConfig? Single { get; }

    /// <summary>
    /// Use `cache` to specify a list of files and directories to cache between jobs.
    /// </summary>
    public IReadOnlyList<CacheConfig>? Many { get; }

    public CacheOrList(CacheConfig single)
    {
        Single = single;
    }

    public CacheOrList(IReadOnlyList<CacheConfig> many)
    {
        Many = many;
    }

    public static implicit operator CacheOrList(CacheConfig single) => new(single);

    public static implicit operator CacheOrList(List<CacheConfig> many) =>
        new((IReadOnlyList<CacheConfig>)many);

    public static implicit operator CacheOrList(CacheConfig[] many) =>
        new((IReadOnlyList<CacheConfig>)many);

    public static CacheOrList Create(ReadOnlySpan<CacheConfig> values) =>
        new((IReadOnlyList<CacheConfig>)values.ToArray());

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        if (Many is not null)
        {
            serializer(Many);
            return;
        }

        serializer(Single);
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for CacheOrList.");
    }

    public IEnumerator<CacheConfig> GetEnumerator()
    {
        if (Many is not null)
        {
            return Many.GetEnumerator();
        }

        if (Single is not null)
        {
            return ((IEnumerable<CacheConfig>)new[] { Single }).GetEnumerator();
        }

        return ((IEnumerable<CacheConfig>)Array.Empty<CacheConfig>()).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// Supported values: A string, numeric value, or boolean.
/// </summary>
public sealed record InputValue : IYamlConvertible
{
    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public enum InputValueKind
    {
        String,
        Integer,
        Float,
        Bool,
    }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public InputValueKind Kind { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public string? StringValue { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public long? IntegerValue { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public double? FloatValue { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public bool? BoolValue { get; }

    public InputValue(string value)
    {
        Kind = InputValueKind.String;
        StringValue = value;
    }

    public InputValue(long value)
    {
        Kind = InputValueKind.Integer;
        IntegerValue = value;
    }

    public InputValue(double value)
    {
        Kind = InputValueKind.Float;
        FloatValue = value;
    }

    public InputValue(bool value)
    {
        Kind = InputValueKind.Bool;
        BoolValue = value;
    }

    public static implicit operator InputValue(string value) => new(value);

    public static implicit operator InputValue(int value) => new(value);

    public static implicit operator InputValue(long value) => new(value);

    public static implicit operator InputValue(double value) => new(value);

    public static implicit operator InputValue(bool value) => new(value);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        switch (Kind)
        {
            case InputValueKind.String:
                serializer(StringValue);
                break;
            case InputValueKind.Integer:
                serializer(IntegerValue);
                break;
            case InputValueKind.Float:
                serializer(FloatValue);
                break;
            case InputValueKind.Bool:
                serializer(BoolValue);
                break;
            default:
                serializer(StringValue);
                break;
        }
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for InputValue.");
    }
}

/// <summary>
/// Supported values: A string, numeric value, or boolean.
/// </summary>
public sealed record YamlValue : IYamlConvertible
{
    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public enum YamlValueKind
    {
        String,
        Integer,
        Float,
        Bool,
        Sequence,
        Mapping,
    }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public YamlValueKind Kind { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public string? StringValue { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public long? IntegerValue { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public double? FloatValue { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public bool? BoolValue { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public IReadOnlyList<YamlValue>? SequenceValue { get; }

    /// <summary>
    /// Supported values: A string, numeric value, or boolean.
    /// </summary>
    public IReadOnlyDictionary<string, YamlValue>? MappingValue { get; }

    private YamlValue(string value)
    {
        Kind = YamlValueKind.String;
        StringValue = value;
    }

    private YamlValue(long value)
    {
        Kind = YamlValueKind.Integer;
        IntegerValue = value;
    }

    private YamlValue(double value)
    {
        Kind = YamlValueKind.Float;
        FloatValue = value;
    }

    private YamlValue(bool value)
    {
        Kind = YamlValueKind.Bool;
        BoolValue = value;
    }

    private YamlValue(IReadOnlyList<YamlValue> sequence)
    {
        Kind = YamlValueKind.Sequence;
        SequenceValue = sequence;
    }

    private YamlValue(IReadOnlyDictionary<string, YamlValue> mapping)
    {
        Kind = YamlValueKind.Mapping;
        MappingValue = mapping;
    }

    public static implicit operator YamlValue(string value) => new(value);

    public static implicit operator YamlValue(int value) => new(value);

    public static implicit operator YamlValue(long value) => new(value);

    public static implicit operator YamlValue(double value) => new(value);

    public static implicit operator YamlValue(bool value) => new(value);

    public static implicit operator YamlValue(List<YamlValue> value) =>
        new((IReadOnlyList<YamlValue>)value);

    public static implicit operator YamlValue(Dictionary<string, YamlValue> value) =>
        new((IReadOnlyDictionary<string, YamlValue>)value);

    public void Write(IEmitter emitter, ObjectSerializer serializer)
    {
        switch (Kind)
        {
            case YamlValueKind.String:
                serializer(StringValue);
                break;
            case YamlValueKind.Integer:
                serializer(IntegerValue);
                break;
            case YamlValueKind.Float:
                serializer(FloatValue);
                break;
            case YamlValueKind.Bool:
                serializer(BoolValue);
                break;
            case YamlValueKind.Sequence:
                serializer(SequenceValue);
                break;
            case YamlValueKind.Mapping:
                serializer(MappingValue);
                break;
            default:
                serializer(StringValue);
                break;
        }
    }

    public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
    {
        throw new NotSupportedException("Deserialization is not supported for YamlValue.");
    }
}

public static class ScalarOrSequenceBuilder
{
    public static ScalarOrSequence<T> Create<T>(ReadOnlySpan<T> values) =>
        new((IReadOnlyList<T>)values.ToArray());
}
