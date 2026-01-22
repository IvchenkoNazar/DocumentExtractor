// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace DocumentExtractor.Core.Models;

/// <summary>
/// Represents a JSON Schema for data extraction.
/// </summary>
public class ExtractionSchema
{
    /// <summary>
    /// Gets or sets the type of the schema (typically "object").
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "object";

    /// <summary>
    /// Gets or sets the properties defined in the schema.
    /// </summary>
    [JsonPropertyName("properties")]
    public Dictionary<string, SchemaProperty> Properties { get; set; } = new();

    /// <summary>
    /// Gets or sets the list of required property names.
    /// </summary>
    [JsonPropertyName("required")]
    public Collection<string>? Required { get; set; }

    /// <summary>
    /// Gets or sets example data matching the schema.
    /// </summary>
    [JsonPropertyName("examples")]
    public Collection<object>? Examples { get; set; }
}

/// <summary>
/// Represents a property definition in the schema.
/// </summary>
public class SchemaProperty
{
    /// <summary>
    /// Gets or sets the type of the property.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the property.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets nested properties for object types.
    /// </summary>
    [JsonPropertyName("properties")]
    public Dictionary<string, SchemaProperty>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the items definition for array types.
    /// </summary>
    [JsonPropertyName("items")]
    public SchemaProperty? Items { get; set; }

    /// <summary>
    /// Gets or sets the required fields for nested objects.
    /// </summary>
    [JsonPropertyName("required")]
    public Collection<string>? Required { get; set; }
}
