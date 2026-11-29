# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!--
Change types, in this order, only when a release has entries of that type:
### Added      for new features.
### Changed    for changes in existing functionality.
### Deprecated for soon-to-be removed features.
### Removed    for now removed features.
### Fixed      for any bug fixes.
### Security   in case of vulnerabilities.
Dates are ISO 8601 (YYYY-MM-DD). Latest version first. A pulled release: ## [x.y.z] - YYYY-MM-DD [YANKED]
Write links inline and absolute: a section is also the body of its GitHub release.
-->

## [Unreleased]

Nothing has been released yet. The first release is planned as `0.1.0-alpha`, with a rewritten core. Until then, this section lists the notable changes to the repository.

### Added

- Package metadata: description, tags, a package readme, an icon and a symbol package (`.snupkg`) with Source Link. CI builds are deterministic.
- Continuous integration on every pull request: build with warnings as errors and the recommended .NET analyzers, tests on `net10.0` and `net8.0` with a coverage report and a minimum coverage, a formatting check, commit message checks, CodeQL and Dependabot.
- A security policy (`SECURITY.md`) with private vulnerability reporting.
- A contributing guide (`CONTRIBUTING.md`), a code of conduct (Contributor Covenant 2.0), issue forms for bug reports and feature requests, a pull request template and a code owners file.
- A release workflow driven by version tags: it packs and validates the package on every pull request, and on a `v*` tag publishes it to nuget.org through trusted publishing and creates the GitHub release. The process is in `RELEASING.md`.

### Changed

- The library is now called Buildix: package ID, assembly and root namespace (`Buildix.*` instead of `DynamicQueryBuilder.*`). Type and member names such as `DynamicQueryBuilderSettings` and `AddDynamicQueryBuilder` are unchanged for now. The `DynamicQueryBuilder` package on nuget.org is an unrelated project.
- The repository is now `gabriel-sisjr/BuildiX`, and the documentation site moved to https://gabriel-sisjr.github.io/BuildiX/. Links to the old repository address redirect; the old site address does not.
- The license is MIT. It was an AGPL-3.0 notice with a separate commercial license.
- Target frameworks: `net10.0` and `net8.0`, instead of `net9.0` and `net8.0`. Npgsql 10.0.4 (was 9.0.3) and MySql.Data 26.10.0 (was 9.2.0).
- Project and solution paths: `src/Buildix/Buildix.csproj`, `Buildix.sln` and `tests/Buildix.Tests`, instead of `src/DynamicQueryBuilder/DynamicQueryBuilder.csproj`, `DynamicQueryBuilder.sln` and `tests/DynamicQueryBuilderTests`. A `ProjectReference` to the old library path no longer builds: point it at `src/Buildix/Buildix.csproj`.
- Building needs the .NET 10 SDK: `global.json` pins `10.0.101` (later 10.0.1xx patches are accepted), and every project compiles as C# 14.
- Line endings are normalized to LF in the repository and in checkouts on every platform (`.gitattributes`).
- The package version comes from git tags (`v0.1.0-alpha` gives `0.1.0-alpha`), following Semantic Versioning from `0.1.0-alpha`. Untagged builds are `0.1.0-alpha.0.<commits>`. It was a fixed `0.0.0.6`.
- The README and the documentation describe what the code does today: pre-alpha status, no protection against SQL injection, and the known limitations.

### Removed

- `COMMERCIAL_LICENSE.md`.
- The `build/*.sh` and `build/*.ps1` scripts. The examples reference the library project and build from a clean clone.
- The unused `.gitversion.yml` and `changelog/` folder.
- The Node tooling `commitizen`, `cz-conventional-changelog` and `standard-version`, and the pre-commit hook that ran `dotnet test` on every commit. Only husky and commitlint remain, for the commit message hook.

### Fixed

- Malformed XML documentation comments in `ComparisonOperators`.
- Pull requests no longer publish the documentation site.

### Security

- The example web API no longer contains a committed connection string. It reads it from user secrets or an environment variable.

[Unreleased]: https://github.com/gabriel-sisjr/BuildiX/commits/develop
