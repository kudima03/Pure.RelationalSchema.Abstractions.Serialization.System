# Changelog

All notable changes to Pure.RelationalSchema.Abstractions.Serialization.System are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.2.0.0] — 2026-12-21

### Changed

- **Breaking:** Updated the `Pure.RelationalSchema` dependency from 2.2.0 to
  3.0.0, which brings `Pure.Primitives` 4.1.0. The public API of this package
  is unchanged and the JSON it reads and writes is the same, but `Equals` now
  throws `NotSupportedException` on every schema type and primitive, so compare
  the underlying values instead (e.g. `a.Name.TextValue == b.Name.TextValue`).
  Register `PrimitiveConverters` from `Pure.Primitives.Abstractions.Serialization.System`
  0.1.0-preview.1.0.0 or later, which is built on `Pure.Primitives` 4.1.0.

## [0.1.0-preview.1.2.0] — 2026-11-11

### Added

- Added support for .NET 11 (`net11.0`) alongside the existing target frameworks.

### Changed

- Updated the `Pure.RelationalSchema` dependency from 2.1.0 to 2.2.0.

## [0.1.0-preview.1.1.0] — 2026-10-22

### Added

- The package now includes `README.md`, shown on its nuget.org page.

### Changed

- Updated the `Pure.RelationalSchema` dependency from 2.0.3 to 2.1.0.
- The assembly version is now derived from the release tag's major version, so
  it is `0.0.0.0` for 0.x releases (previously `1.0.0.0`). The public API is
  unchanged.

## [0.1.0-preview.1.0.3] — 2026-08-04

### Changed

- Updated the `Pure.RelationalSchema` dependency to 2.0.3.

## [0.1.0-preview.1.0.2] — 2026-06-17

### Fixed

- **`ColumnTypeConverter`** now recognizes `FloatColumnType` and `UuidColumnType`
  when reading — values of these column types previously failed to deserialize.

## [0.1.0-preview.1.0.1] — 2026-05-28

### Changed

- Updated the `Pure.RelationalSchema` dependency to 2.0.2.

## [0.1.0-preview.1.0.0] — 2026-05-08

### Added

- **`ColumnTypeConverter`** now recognizes `DoubleColumnType`.

### Changed

- Updated the `Pure.RelationalSchema` dependency to 2.0.1.

## [0.1.0-preview.0.2.0] — 2026-02-23

### Added

- **`RelationalSchemaConverters`** — `IEnumerable<JsonConverter>` yielding all six
  converters (`ColumnConverter`, `ColumnTypeConverter`, `ForeignKeyConverter`,
  `IndexConverter`, `SchemaConverter`, `TableConverter`) for convenient bulk
  registration with `JsonSerializerOptions.Converters`.

## [0.1.0-preview.0.1.0] — 2026-02-23

Initial release.

### Added

- **`ColumnConverter`** — `JsonConverter<IColumn>`; reads/writes via
  `Column(name, type)`.
- **`ColumnTypeConverter`** — `JsonConverter<IColumnType>`; serializes as the
  type's name string, deserializes by matching against known `IColumnType`
  implementations.
- **`ForeignKeyConverter`** — `JsonConverter<IForeignKey>`; reads/writes via
  `ForeignKey(referencingTable, referencingColumns, referencedTable, referencedColumns)`.
- **`IndexConverter`** — `JsonConverter<IIndex>`; reads/writes via
  `Index(isUnique, columns)`.
- **`SchemaConverter`** — `JsonConverter<ISchema>`; reads/writes via
  `Schema(name, tables, foreignKeys)`.
- **`TableConverter`** — `JsonConverter<ITable>`; reads/writes via
  `Table(name, columns, indexes)`.
