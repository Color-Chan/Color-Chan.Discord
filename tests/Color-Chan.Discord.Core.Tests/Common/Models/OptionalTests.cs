using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using Color_Chan.Discord.Core.Common.Models;
using NUnit.Framework;
using Shouldly;

namespace Color_Chan.Discord.Core.Tests.Common.Models;

[TestFixture]
public class OptionalTests
{
    [Test]
    public void Should_not_have_value_when_not_set()
    {
        // Arrange
        Optional<string?> optional = default;

        // Act & Assert
        optional.HasValue.ShouldBeFalse();
        optional.ToString().ShouldBe("not set");
        Should.Throw<InvalidOperationException>(() => optional.Value);
    }

    [Test]
    public void Should_have_value_when_set_to_null()
    {
        // Act
        Optional<string?> optional = null;

        // Assert
        optional.HasValue.ShouldBeTrue();
        optional.Value.ShouldBeNull();
        optional.ToString().ShouldBe("null");
        optional.ShouldNotBe(default);
    }

    [Test]
    public void Should_have_value_when_set_to_default_value()
    {
        // Act
        Optional<int> optional = 0;

        // Assert
        optional.HasValue.ShouldBeTrue();
        optional.Value.ShouldBe(0);
        optional.ShouldNotBe(default);
    }

    [TestCaseSource(nameof(GetOptionalProperties))]
    public void Should_not_be_written_when_not_set(PropertyInfo property)
    {
        // Act
        var attribute = property.GetCustomAttribute<JsonIgnoreAttribute>();

        // Assert
        attribute.ShouldNotBeNull().Condition.ShouldBe(JsonIgnoreCondition.WhenWritingDefault);
    }

    private static IEnumerable<TestCaseData> GetOptionalProperties()
    {
        return typeof(Optional<>).Assembly.GetTypes()
            .SelectMany(type => type.GetProperties())
            .Where(property => property.PropertyType.IsGenericType && property.PropertyType.GetGenericTypeDefinition() == typeof(Optional<>))
            .Select(property => new TestCaseData(property).SetArgDisplayNames($"{property.DeclaringType?.Name}.{property.Name}"));
    }
}