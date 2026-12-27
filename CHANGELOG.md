# Change Log - SecureHive.Pagination

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/)
and this project adheres to [Semantic Versioning](http://semver.org/).

## [Unreleased]

## [2.0.0] - 2026-12-27

### Added

- Filters and cursors support `DateOnly`, `TimeOnly`, and `TimeSpan` fields.

### Changed

- `SecureHive.Pagination` now includes the source generator, so a single package reference is enough.
- JSON numbers and booleans in filters and cursors no longer require reflection-based JSON serialization.
- Generated `In` filters call `Enumerable.Contains` instead of the span overload, so they also work with interpreted expressions.

### Removed

- **Breaking:** The separate `SecureHive.Pagination.Generator` package is no longer published. Remove its reference when upgrading.

## [1.0.0] - 2026-12-22

### Added

- Initial release of the source-generated pagination library.
- Configurable filtering, sorting, grouping validation, offset pagination, and keyset pagination for `IQueryable<TEntity>`.
- Attribute-based configuration with support for separate profile classes and entity/property-level definitions.
- Request/result DTOs and validation helpers in the runtime package.
- Minimal API sample with PostgreSQL.
- First GitHub Packages release, migrated from Azure DevOps. `SecureHive.Pagination` targets .NET 11.
