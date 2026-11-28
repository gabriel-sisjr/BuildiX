# Contributing to Buildix

Thanks for your interest in Buildix.

Buildix is pre-alpha, and a rewrite of the core is planned before the first release
([ROADMAP.md](ROADMAP.md), in Portuguese). Before you start on anything larger than a small
fix, open an issue to discuss it: the code you want to change may be about to be replaced.

- **Bugs and feature requests:** open an issue with one of the forms.
- **Questions:** use
  [GitHub Discussions](https://github.com/gabriel-sisjr/DynamicQueryBuilder/discussions).
- **Security vulnerabilities:** never in public. Follow [SECURITY.md](SECURITY.md).
- **Conduct:** everyone who takes part follows the [Code of Conduct](CODE_OF_CONDUCT.md).

## Prerequisites

- **Git**, with the full history. The package version comes from git tags (MinVer), and a
  shallow clone gives a wrong version without any warning.
- **.NET 10 SDK.** `global.json` pins `10.0.101` with `rollForward: latestPatch`: you need
  10.0.101 or a later 10.0.1xx patch. Preview SDKs are not accepted.
- **.NET 8 runtime**, to run the tests on `net8.0`. The .NET 8 SDK includes it. The 10.0
  SDK still does the build, because `global.json` selects it.
- **Node.js 24 and Yarn 1** (`package.json` pins `yarn@1.22.22`), only for the commit message
  hook. Nothing in the library or its build needs Node.

## Setting up

```bash
git clone https://github.com/gabriel-sisjr/DynamicQueryBuilder.git
cd DynamicQueryBuilder
yarn install
```

Without write access to the repository, fork it, clone your fork and open the pull request
from it.

`yarn install` installs commitlint and husky. Husky's `prepare` script points git's
`core.hooksPath` at `.husky/_`, so the `commit-msg` hook (`.husky/commit-msg`) checks every
commit message. There is no pre-commit hook: run the build, the tests and the format check
yourself before you push.

## Build, test and format

These are the commands of the CI job `Build and test` (`.github/workflows/ci.yml`), which also
measures coverage (see [Coverage](#coverage)). Run them from the repository root:

```bash
dotnet restore Buildix.sln
dotnet format Buildix.sln --verify-no-changes --no-restore --verbosity normal
dotnet build Buildix.sln -c Release --no-restore
dotnet test Buildix.sln -c Release --no-build -- RunConfiguration.TreatNoTestsAsError=true
```

- **Build.** Every compiler, analyzer and NuGet warning is an error, and the .NET 10
  analyzers run in Recommended mode (`Directory.Build.props`). Fix the warning instead of
  suppressing it. A suppression is pointwise and justified: see
  `src/Buildix/GlobalSuppressions.cs`, the tests section of `.editorconfig` and the inline
  `#pragma warning disable CA1304, CA1311` around `ToUpper` in
  `src/Buildix/Builders/QueryBuilder.cs` (the culture-invariant fix changes the generated
  SQL, so it waits for F2-06).
- **Format.** `.editorconfig` defines whitespace, code style and naming rules.
  `dotnet format Buildix.sln` without `--verify-no-changes` fixes most of what the check
  reports.
- **Tests.** `tests/Buildix.Tests` runs on `net10.0` and `net8.0`, every framework the
  library targets. A change keeps both green.

Where the build settings live:

- `Directory.Build.props`: settings shared by every project, including the target
  frameworks (`BuildixLibraryTargetFrameworks`, `BuildixAppTargetFramework`).
- `src/Directory.Build.props`: package metadata and versioning, for the projects under `src/`.
- `Directory.Packages.props`: every package version (central package management). A project
  file references a package without a version.
- `.config/dotnet-tools.json`: the local .NET tools, restored with `dotnet tool restore`.

### Coverage

The job `Build and test` measures the test coverage of the library and fails when it falls
below a minimum:

| Coverage | Minimum | Measured when the minimum was set |
| -------- | ------- | --------------------------------- |
| Lines    | 75%     | 75.6% (196 of 259)                |
| Branches | 66%     | 66.4% (83 of 125)                 |

The coverage of `net10.0` and `net8.0` is merged into one report. The job summary of every run
shows it, and the artifact `coverage-report` holds the HTML report.

To run the same check locally, after the build:

```bash
rm -rf TestResults coverage
dotnet test Buildix.sln -c Release --no-build \
  --collect:"XPlat Code Coverage" --results-directory TestResults
dotnet tool restore
dotnet reportgenerator "-reports:TestResults/**/coverage.cobertura.xml" -targetdir:coverage \
  "-reporttypes:MarkdownSummaryGithub;JsonSummary;HtmlInline" \
  minimumCoverageThresholds:lineCoverage=75 minimumCoverageThresholds:branchCoverage=66
```

Then open `coverage/index.html`. Delete `TestResults/` before each run, as above: the report
merges every coverage file it finds there, including those of older runs.

The minimum is a ratchet. When a pull request raises the coverage, raise the minimum in
`ci.yml` and in this table to the new values rounded down to an integer. Never lower it to let
a change pass. The values must be integers, one argument per key, without a leading dash:
ReportGenerator silently ignores `-minimumCoverageThresholds:...`.

### Documentation site

The documentation site is built with docfx. The workflow `.github/workflows/docfx.yml` builds
it on every pull request to `develop`:

```bash
dotnet tool restore
dotnet restore
dotnet docfx docfx.json --warningsAsErrors
```

The site goes to `_site/`; add `--serve` to preview it locally.

## Branches

The branch model is decision D6 in [DECISIONS.md](DECISIONS.md) (in Portuguese).

- `develop` is the default and integration branch. Every change reaches it through a pull
  request: direct pushes, force-pushes and deleting it are refused.
- `main` only receives stable releases. The maintainer fast-forwards it to the `develop`
  commit being released. Do not open pull requests to `main`.

Create your branch from `develop`, with a short descriptive name such as `fix/<topic>` or
`feature/<topic>`.

## Commit messages

Commits follow [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/), checked
by commitlint with `@commitlint/config-conventional` (`commitlint.config.js`):

```text
type(scope): subject

Body: what changed and why.

Footer
```

- **type** is one of `build`, `chore`, `ci`, `docs`, `feat`, `fix`, `perf`, `refactor`,
  `revert`, `style` or `test`, in lowercase. The scope is optional, for example `ci`,
  `build`, `pack` or `deps`.
- **subject** starts in lowercase, is in the imperative ("add", not "added") and has no
  final period.
- The header is at most 100 characters, and every line of the body and the footer is at most
  100 characters. A blank line separates the header, the body and the footer.
- A breaking change gets a `!` after the type or scope (`feat(api)!: ...`) or a footer
  `BREAKING CHANGE: ...`.

Two places check them:

- locally, the `commit-msg` hook;
- on every pull request, the job `Lint commit messages` (`.github/workflows/commitlint.yml`),
  which checks the pull request title and every commit of the pull request.

To check a message or your branch's commits yourself:

```bash
echo "docs(readme): fix a broken link" | yarn --silent commitlint
yarn --silent commitlint --from origin/develop --to HEAD
```

## Pull requests

Open the pull request against `develop` and fill in the template: What, Why, How to test and
Notes. `.github/CODEOWNERS` requests a review from the maintainer.

A pull request is merged with a merge commit or squashed. Both put its text in the history of
`develop`, so:

- **The title** follows the commit convention. GitHub uses it, followed by ` (#N)`, as the
  header of the merge commit, so the title plus ` (#N)` must fit in 100 characters. The job
  `Lint commit messages` checks exactly that. A squash takes the title too when the pull
  request has more than one commit.
- **The description** becomes the body of the merge commit. Keep every line at 100 characters
  or less, and delete the template sections you leave empty.
- **Every commit** of the pull request reaches `develop` with a merge commit, so each one must
  pass commitlint. Squash fixup commits before the review ends.

Checks that run on every pull request:

- `Build and test` (CI): format, build and tests. Required to merge.
- `Lint commit messages` (Commit messages): the pull request title and every commit.
- `Analyze (...)` (CodeQL): code scanning of C#, workflows and JavaScript.
- `build` (Build and Deploy DocFX): the documentation site builds without warnings.
- `Pack and validate` (Release): a rehearsal; the package packs and passes validation.

Only `Build and test` is required by the repository rules today. `Lint commit messages` is
planned to become required once its workflow is on the default branch. Either way, a pull
request is merged with every check green.

**Documentation is part of the change.** When a change affects names, behavior, commands or
configuration, update in the same pull request every page it affects: `README.md`,
`index.md` (the home page of the documentation site: link to files outside the site with
absolute GitHub URLs), `docs/`, `examples/README.md`, `SECURITY.md` and this file. Add notable
changes to the `[Unreleased]` section of [CHANGELOG.md](CHANGELOG.md).

### Dependabot pull requests

Dependabot opens weekly update pull requests (`.github/dependabot.yml`). Its NuGet updater
always writes "Bump" with a capital B, and the other updaters copy the casing of the last
Dependabot commit on `develop`. commitlint rejects "Bump". Dependabot's own commits are exempt
(`commitlint.config.js`), but the title is not: change "Bump" to "bump" in the title before
merging. Editing the title runs the check again.

An update of the .NET SDK in `global.json` raises the minimum SDK that every machine needs, so
check that the new version is available before merging it.

## Security, conduct and releases

- **Security:** report vulnerabilities privately, as described in [SECURITY.md](SECURITY.md).
- **Conduct:** the [Code of Conduct](CODE_OF_CONDUCT.md) applies to every space of the
  project. Report incidents to gabriel.sistemasjr@gmail.com.
- **Releases:** the maintainer cuts them, following [RELEASING.md](RELEASING.md). Nothing is
  published yet.

## License

Buildix is licensed under the [MIT license](LICENSE). By contributing, you agree that your
contributions are licensed under it. There is no contributor license agreement.
