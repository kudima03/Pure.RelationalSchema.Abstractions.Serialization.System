# Pure.RelationalSchema.Abstractions.Serialization.System

`System.Text.Json` converters for **Pure.RelationalSchema** abstract types — ready-made serialization for `ISchema`, `ITable`, `IColumn`, `IColumnType`, `IForeignKey`, and `IIndex`.

[![.NET build & test](https://github.com/kudima03/Pure.RelationalSchema.Abstractions.Serialization.System/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Abstractions.Serialization.System/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.RelationalSchema.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Abstractions.Serialization.System/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.RelationalSchema.Abstractions.Serialization.System)](https://www.nuget.org/packages/Pure.RelationalSchema.Abstractions.Serialization.System)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.RelationalSchema.Abstractions.Serialization.System` provides a set of `System.Text.Json` `JsonConverter` implementations that bridge the gap between the interface-typed Pure.RelationalSchema model and JSON serialization. Because the domain model exposes only interfaces (`ISchema`, `ITable`, etc.), the standard `System.Text.Json` serializer cannot resolve a concrete type at deserialization time — these converters handle that mapping explicitly.

All converters read and write via the concrete types from `Pure.RelationalSchema` and are collected in a single `RelationalSchemaConverters` enumerable for convenient bulk registration.

## Converters

| Class | Handles | Description |
|-------|---------|-------------|
| `ColumnConverter` | `IColumn` | Reads/writes via `Column(name, type)` |
| `ColumnTypeConverter` | `IColumnType` | Serializes as the type's name string; deserializes by matching against all known column types |
| `ForeignKeyConverter` | `IForeignKey` | Reads/writes via `ForeignKey(referencingTable, referencingColumns, referencedTable, referencedColumns)` |
| `IndexConverter` | `IIndex` | Reads/writes via `Index(isUnique, columns)` |
| `SchemaConverter` | `ISchema` | Reads/writes via `Schema(name, tables, foreignKeys)` |
| `TableConverter` | `ITable` | Reads/writes via `Table(name, columns, indexes)` |
| `RelationalSchemaConverters` | — | `IEnumerable<JsonConverter>` yielding all six converters above |

## Dependencies

- [`Pure.RelationalSchema`](https://github.com/kudima03/Pure.RelationalSchema/tree/3.0.0) — concrete implementations of the relational schema domain model (`Column`, `Table`, `Schema`, `ForeignKey`, `Index`, and all `IColumnType` variants)

This package does **not** reference converters for the primitive types the model is built from: names are `IString` and the index uniqueness flag is `IBool`. Those converters come from [`Pure.Primitives.Abstractions.Serialization.System`](https://github.com/kudima03/Pure.Primitives.Abstractions.Serialization.System) (`PrimitiveConverters`), which you install and register yourself (see [Installation](#installation) and [Usage](#usage)).

## Target Frameworks

- .NET 7
- .NET 8
- .NET 9
- .NET 10
- .NET 11

## Installation

```shell
dotnet add package Pure.RelationalSchema.Abstractions.Serialization.System
dotnet add package Pure.Primitives.Abstractions.Serialization.System --version 0.1.0-preview.1.0.0
```

`Pure.Primitives.Abstractions.Serialization.System` provides `PrimitiveConverters`, which write an `IString` as a JSON string and an `IBool` as a JSON boolean. Without them, every `IString` (table, column and schema names, and the column type name written by `ColumnTypeConverter`) is written as an array of `{"CharValue":"x"}` objects and reading the JSON back throws `NotSupportedException`.

## Usage

Register the primitive converters and then all schema converters at once via `RelationalSchemaConverters`:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Primitives.Abstractions.Serialization.System;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Serialization.System;

var options = new JsonSerializerOptions();

// IString and IBool converters; register them in addition to the schema converters.
foreach (JsonConverter converter in new PrimitiveConverters())
    options.Converters.Add(converter);

foreach (JsonConverter converter in new RelationalSchemaConverters())
    options.Converters.Add(converter);

// schema is any ISchema
string json = JsonSerializer.Serialize(schema, options);
ISchema deserialized = JsonSerializer.Deserialize<ISchema>(json, options)!;
```

## Runtime types

Each converter handles its interface and every type that implements it. A `Column`, a `StringColumnType`, a `Schema` or your own implementation is written with the same JSON as when it is declared as its interface: passed as `object`, put in a `List<StringColumnType>`, held by a property of a concrete type, or returned from an ASP.NET minimal API or MVC action (ASP.NET writes the runtime type, not the declared one):

```csharp
builder.Services.ConfigureHttpJsonOptions(x =>
{
    foreach (JsonConverter converter in new PrimitiveConverters())
        x.SerializerOptions.Converters.Add(converter);

    foreach (JsonConverter converter in new RelationalSchemaConverters())
        x.SerializerOptions.Converters.Add(converter);
});

app.MapGet("/schema", ISchema () => schema);
```

Register the converters with `AddControllers().AddJsonOptions(...)` for MVC.

Read JSON as the interface (`ISchema`, `ITable`, `IColumn`, `IColumnType`, `IForeignKey`, `IIndex`) or as the `Pure.RelationalSchema` records (`Schema`, `Table`, `Column`, `ForeignKey`, `Index`, `StringColumnType`, ...). Reading as any other implementation throws `NotSupportedException`, because the converters create the `Pure.RelationalSchema` records.
