using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Xunit.Sdk;

[assembly: RegisterXunitSerializer(
    typeof(Packman.Testing.ReferenceTests.TestCaseDataSerializer),
    typeof(Packman.Testing.TestCaseDescription)
)]

namespace Packman.Testing.ReferenceTests;

public class TestCaseDataSerializer : IXunitSerializer
{
    public bool IsSerializable(
        Type type,
        object? value,
        [NotNullWhen(false)] out string? failureReason
    )
    {
        failureReason = "Type unknown";
        return type == typeof(TestCaseDescription);
    }

    public string Serialize(object value)
    {
        return Serialization.SerializeTestCase((TestCaseDescription)value);
    }

    public object Deserialize(Type type, string serializedValue)
    {
        return Serialization.DeserializeTestCase(serializedValue);
    }
}
