// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Text.Json;
using DocumentExtractor.Core.Models;
using FluentAssertions;
using Xunit;

namespace DocumentExtractor.Core.Tests.Models;

/// <summary>
/// Unit tests for <see cref="ExtractionSchema"/> serialization and behavior.
/// </summary>
public class ExtractionSchemaTests
{
    [Fact]
    public void SerializeExtractionSchema_WithSimpleProperties_ProducesCorrectJson()
    {
        // Arrange
        var schema = new ExtractionSchema
        {
            Type = "object",
            Properties = new Dictionary<string, SchemaProperty>
            {
                ["name"] = new SchemaProperty
                {
                    Type = "string",
                    Description = "Person's full name",
                },
                ["age"] = new SchemaProperty
                {
                    Type = "number",
                    Description = "Person's age",
                },
            },
            Required = new Collection<string> { "name" },
        };

        // Act
        var json = JsonSerializer.Serialize(schema);
        var deserialized = JsonSerializer.Deserialize<ExtractionSchema>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Type.Should().Be("object");
        deserialized.Properties.Should().HaveCount(2);
        deserialized.Properties["name"].Type.Should().Be("string");
        deserialized.Properties["name"].Description.Should().Be("Person's full name");
        deserialized.Properties["age"].Type.Should().Be("number");
        deserialized.Required.Should().ContainSingle().Which.Should().Be("name");
    }

    [Fact]
    public void SerializeExtractionSchema_WithNestedObject_ProducesCorrectJson()
    {
        // Arrange
        var schema = new ExtractionSchema
        {
            Type = "object",
            Properties = new Dictionary<string, SchemaProperty>
            {
                ["person"] = new SchemaProperty
                {
                    Type = "object",
                    Description = "Person information",
                    Properties = new Dictionary<string, SchemaProperty>
                    {
                        ["firstName"] = new SchemaProperty
                        {
                            Type = "string",
                            Description = "First name",
                        },
                        ["lastName"] = new SchemaProperty
                        {
                            Type = "string",
                            Description = "Last name",
                        },
                    },
                    Required = new Collection<string> { "firstName", "lastName" },
                },
            },
        };

        // Act
        var json = JsonSerializer.Serialize(schema);
        var deserialized = JsonSerializer.Deserialize<ExtractionSchema>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Properties.Should().ContainKey("person");
        var personProp = deserialized.Properties["person"];
        personProp.Type.Should().Be("object");
        personProp.Properties.Should().NotBeNull();
        personProp.Properties!.Should().HaveCount(2);
        personProp.Properties["firstName"].Type.Should().Be("string");
        personProp.Properties["lastName"].Type.Should().Be("string");
        personProp.Required.Should().HaveCount(2);
    }

    [Fact]
    public void SerializeExtractionSchema_WithArrayProperty_ProducesCorrectJson()
    {
        // Arrange
        var schema = new ExtractionSchema
        {
            Type = "object",
            Properties = new Dictionary<string, SchemaProperty>
            {
                ["tags"] = new SchemaProperty
                {
                    Type = "array",
                    Description = "List of tags",
                    Items = new SchemaProperty
                    {
                        Type = "string",
                    },
                },
            },
        };

        // Act
        var json = JsonSerializer.Serialize(schema);
        var deserialized = JsonSerializer.Deserialize<ExtractionSchema>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Properties.Should().ContainKey("tags");
        var tagsProp = deserialized.Properties["tags"];
        tagsProp.Type.Should().Be("array");
        tagsProp.Items.Should().NotBeNull();
        tagsProp.Items!.Type.Should().Be("string");
    }

    [Fact]
    public void SerializeExtractionSchema_WithComplexNestedStructure_ProducesCorrectJson()
    {
        // Arrange
        var schema = new ExtractionSchema
        {
            Type = "object",
            Properties = new Dictionary<string, SchemaProperty>
            {
                ["company"] = new SchemaProperty
                {
                    Type = "object",
                    Properties = new Dictionary<string, SchemaProperty>
                    {
                        ["name"] = new SchemaProperty { Type = "string" },
                        ["employees"] = new SchemaProperty
                        {
                            Type = "array",
                            Items = new SchemaProperty
                            {
                                Type = "object",
                                Properties = new Dictionary<string, SchemaProperty>
                                {
                                    ["name"] = new SchemaProperty { Type = "string" },
                                    ["role"] = new SchemaProperty { Type = "string" },
                                },
                            },
                        },
                    },
                },
            },
        };

        // Act
        var json = JsonSerializer.Serialize(schema);
        var deserialized = JsonSerializer.Deserialize<ExtractionSchema>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Properties["company"].Properties.Should().ContainKey("employees");
        var employeesProp = deserialized.Properties["company"].Properties!["employees"];
        employeesProp.Type.Should().Be("array");
        employeesProp.Items.Should().NotBeNull();
        employeesProp.Items!.Type.Should().Be("object");
        employeesProp.Items.Properties.Should().HaveCount(2);
    }

    [Fact]
    public void SerializeExtractionSchema_WithExamples_ProducesCorrectJson()
    {
        // Arrange
        var schema = new ExtractionSchema
        {
            Type = "object",
            Properties = new Dictionary<string, SchemaProperty>
            {
                ["name"] = new SchemaProperty { Type = "string" },
            },
            Examples = new Collection<object>
            {
                new { name = "John Doe" },
                new { name = "Jane Smith" },
            },
        };

        // Act
        var json = JsonSerializer.Serialize(schema);
        var deserialized = JsonSerializer.Deserialize<ExtractionSchema>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Examples.Should().NotBeNull();
        deserialized.Examples.Should().HaveCount(2);
    }

    [Fact]
    public void DeserializeExtractionSchema_FromJsonString_ParsesCorrectly()
    {
        // Arrange
        var json = """
        {
            "type": "object",
            "properties": {
                "invoiceNumber": {
                    "type": "string",
                    "description": "Invoice number"
                },
                "amount": {
                    "type": "number",
                    "description": "Total amount"
                }
            },
            "required": ["invoiceNumber", "amount"]
        }
        """;

        // Act
        var schema = JsonSerializer.Deserialize<ExtractionSchema>(json);

        // Assert
        schema.Should().NotBeNull();
        schema!.Type.Should().Be("object");
        schema.Properties.Should().HaveCount(2);
        schema.Properties["invoiceNumber"].Type.Should().Be("string");
        schema.Properties["amount"].Type.Should().Be("number");
        schema.Required.Should().HaveCount(2);
    }

    [Fact]
    public void ExtractionSchema_EmptySchema_HasDefaultValues()
    {
        // Arrange & Act
        var schema = new ExtractionSchema();

        // Assert
        schema.Type.Should().Be("object");
        schema.Properties.Should().NotBeNull();
        schema.Properties.Should().BeEmpty();
        schema.Required.Should().BeNull();
        schema.Examples.Should().BeNull();
    }

    [Fact]
    public void SchemaProperty_WithNullDescription_SerializesCorrectly()
    {
        // Arrange
        var property = new SchemaProperty
        {
            Type = "string",
            Description = null,
        };

        // Act
        var json = JsonSerializer.Serialize(property);
        var deserialized = JsonSerializer.Deserialize<SchemaProperty>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Type.Should().Be("string");
        deserialized.Description.Should().BeNull();
    }
}
