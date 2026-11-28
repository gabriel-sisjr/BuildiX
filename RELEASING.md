# Releasing Buildix

This page is for the maintainer. It explains where the package version comes from, what the release workflow does, the one-time setup on nuget.org and GitHub, and how to cut a release.

**Nothing has been published, and nothing may be published before roadmap item F2-17.** The current code concatenates values into the SQL text and still depends on the database drivers, so it must not reach nuget.org. The first release is `0.1.0-alpha`, with only the rewritten core package (F2-17). Until then, use only the rehearsal described below, and do not push `v*` tags.

## Versions

The version comes from git tags, through [MinVer](https://github.com/adamralph/minver) (configured in `src/Directory.Build.props`). No project file contains a version.

| Commit                                        | Package version            |
| --------------------------------------------- | -------------------------- |
| Tagged `v0.1.0-alpha`                         | `0.1.0-alpha`              |
| 3 commits after `v0.1.0-alpha`                | `0.1.0-alpha.3`            |
| Tagged `v1.0.0`                               | `1.0.0`                    |
| 2 commits after `v1.0.0`                      | `1.0.1-alpha.0.2`          |
| No tag in its history (today)                 | `0.1.0-alpha.0.<height>`   |

- Tags are `v` followed by a [Semantic Versioning 2.0](https://semver.org/spec/v2.0.0.html) version. A tag without the `v` is ignored.
- The height is the number of commits since the tag, or since the first commit when there is no tag. Where the history diverges, MinVer counts along the first path it follows, first parent first, so merge commits can make it smaller than `git rev-list --count`.
- The assembly version is `<major>.0.0.0`, so `0.0.0.0` for every `0.x` release. The file version is `<major>.<minor>.<patch>.0`, and the informational version is the full version plus the commit.
- MinVer needs the full history. In a shallow clone it gives a wrong version without any warning: a commit two commits after `v0.1.0` comes out as `0.1.0-alpha.0` instead of `0.1.1-alpha.0.2`, lower than the release before it. So every workflow that builds the library checks out with `fetch-depth: 0`.

## The release workflow

`.github/workflows/release.yml`, workflow name `Release`, has two jobs.

| Trigger                                       | Pack and validate      | Publish |
| --------------------------------------------- | ---------------------- | ------- |
| Push of a tag `v*`                            | Release run            | Yes     |
| Pull request                                  | Rehearsal              | Skipped |
| Run workflow (Actions tab, `workflow_dispatch`) | Rehearsal            | Skipped |

**Pack and validate** (read-only token) runs on every trigger:

1. Checks out the full history. A pull request builds its head commit.
2. Builds and packs `src/Buildix/Buildix.csproj` in Release, as a CI build (deterministic paths): a `.nupkg` and a `.snupkg`.
3. Validates the package with `meziantou.validate-nuget-package` and its default rules, with no exclusions: metadata, icon, readme, XML documentation, symbols, determinism, and Source Link (every source file URL is downloaded from GitHub and its hash compared).
4. Reads the version from the package file name.
5. On a release run only, checks the tag (`.github/scripts/check-release-tag.sh`):
   - the tag is `v` followed by the package version;
   - the tag points at the commit that was built (`HEAD`);
   - a pre-release (a version with `-`) is tagged on a commit of the first-parent history of `develop`, and a stable version on one of `main` (DECISIONS.md, D6). The first-parent history holds the commits the branch itself moved to, such as the merge commit of each pull request, which passed the required checks. A commit of a merged feature branch is in the history of `develop` too, but never passed them on its own, so its tag is refused.
6. Extracts the release notes from `CHANGELOG.md` (`.github/scripts/release-notes.sh`): on a release run, the section of the version, which must exist and have entries; on a rehearsal, `[Unreleased]`, which may be empty. The notes also go to the job summary.
7. Uploads the artifact `release`: `packages/` (`.nupkg` and `.snupkg`) and `release-notes.md`.

**Publish** runs only for a pushed `v*` tag, after Pack and validate succeeds, in the environment `nuget`. It is the only job with `id-token: write` and `contents: write`, and it does not check out or build the code:

1. Fails if the repository variable `NUGET_USER` is empty.
2. Downloads the artifact.
3. Exchanges a GitHub OIDC token for a nuget.org API key valid for one hour (`NuGet/login`, trusted publishing). No API key is stored in the repository.
4. Pushes the `.nupkg` to nuget.org; the `.snupkg` next to it goes with it. `--skip-duplicate` lets a re-run get past a version that the first attempt already pushed.
5. Creates the GitHub release for the tag, with the release notes and the packages as assets, marked as a pre-release when the version has a `-`.

## One-time setup (maintainer)

These steps are done by the maintainer on nuget.org and in the GitHub settings. Nothing in the repository does them, and the first release fails until they are done.

**The GitHub protection is mandatory, and it comes before the trusted publishing policy.** The policy checks only the repository owner, the repository, the workflow file name and the environment of the run that asks for a key. The `if:` of the `Publish` job and the checks of `check-release-tag.sh` live in files that anyone with push access can change on a branch, so they do not protect the policy. What protects it is the environment `nuget` and the rulesets below, which only a repository administrator can change, in the settings. Do steps 3 to 5 before step 6, so the policy never exists without them.

1. **Two-factor authentication on nuget.org.** nuget.org requires it on every account; it is set on the Microsoft account used to sign in.
2. **Reserve the `Buildix` prefix.** Send an email to account@nuget.org with the nuget.org owner name and the prefix `Buildix` ([ID prefix reservation](https://learn.microsoft.com/en-us/nuget/nuget-org/id-prefix-reservation)). Once reserved, packages whose ID starts with the prefix are accepted only from its owner.
3. **Environment `nuget`.** In Settings, Environments, create `nuget` before any release run: a run creates a missing environment without protection rules.
   - **Deployment branches and tags:** Selected branches and tags, with a single rule of type Tag and pattern `v*`. Add no branch rule: a branch rule `v*` would match branches such as `v1`, and a run on that branch could then deploy.
   - **Required reviewers:** yourself, so every publish waits for your approval. As the only reviewer, leave "Prevent self-review" off, or you cannot approve your own release.
   - **Allow administrators to bypass configured protection rules:** off, so the review also applies to administrators.
4. **Tag ruleset for `v*`.** In Settings, Rules, Rulesets, New tag ruleset: active, targeting the tags `refs/tags/v*` (pattern `v*`), with the rules Restrict creations, Restrict updates and Restrict deletions, and only the maintainer in the bypass list (the Repository admin role, in a personal repository). Only the maintainer can then create, move or delete a version tag.
5. **Ruleset for `main`.** A branch ruleset targeting `main`, with Restrict deletions and Block force pushes. A stable tag must be on the first-parent history of `origin/main`, so `main` must not be deleted or rewritten. `develop` is protected by its own ruleset (DECISIONS.md, D6).
6. **Trusted publishing policy on nuget.org.** Only after steps 3 to 5. Click your user name, then Trusted Publishing, and add a policy ([docs](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)):
   - Repository Owner: `gabriel-sisjr`
   - Repository: `DynamicQueryBuilder`
   - Workflow File: `release.yml` (the file name only)
   - Environment: `nuget`. Required here: without it, any job of `release.yml` could get a key, whatever its environment.

   A policy applies to every package of its owner unless its scopes say otherwise, so limit its package scope to `Buildix` and `Buildix.*`: it must not be able to publish the owner's other packages. The scopes must allow publishing a new package, because `Buildix` does not exist on nuget.org yet, and new versions of it.
7. **Repository variable `NUGET_USER`.** In Settings, Secrets and variables, Actions, Variables: the nuget.org profile name (user name) of the account that created the policy, not its email address.

Optional hardening:

- In Settings, Actions, General, require actions to be pinned to a full-length commit SHA, and allow only the actions the workflows use: `actions/checkout`, `actions/setup-dotnet`, `actions/setup-node`, `actions/upload-artifact`, `actions/download-artifact`, `github/codeql-action`, `JamesIves/github-pages-deploy-action` and `NuGet/login`. The workflows already pin every action by SHA; the setting makes GitHub refuse a workflow that does not.
- Add a `cooldown` to `.github/dependabot.yml`, so Dependabot proposes a new version of an action or a package only some days after its release, when a compromised release has usually been found and pulled.

## Rehearsal

- Every pull request runs `Pack and validate`. Open the run in the Actions tab: the job summary shows the version and the `[Unreleased]` notes, and the `release` artifact holds the packages and the notes.
- Once `release.yml` is on `develop`, Actions, Release, Run workflow does the same for a branch.
- Locally, from the repository root:

  ```bash
  dotnet tool restore
  dotnet pack src/Buildix/Buildix.csproj -c Release -p:ContinuousIntegrationBuild=true -o artifacts/packages
  dotnet meziantou.validate-nuget-package artifacts/packages/*.nupkg --excluded-rule-ids 119,120
  bash .github/scripts/release-notes.sh CHANGELOG.md Unreleased
  ```

  `ContinuousIntegrationBuild=true` makes the build deterministic, as in CI (without it the validator reports 112). Rules 119 and 120 download each source file from GitHub at the built commit, so they fail for commits that are not pushed; the workflow runs them.

## Cutting a pre-release (alpha, beta, rc)

Pre-releases are tagged on `develop`.

1. Open a pull request to `develop` that updates `CHANGELOG.md`:
   - move the entries of `[Unreleased]` into a new section `## [0.1.0-alpha] - YYYY-MM-DD` below it, and leave `## [Unreleased]` empty;
   - at the bottom, point `[Unreleased]` at `https://github.com/gabriel-sisjr/DynamicQueryBuilder/compare/v0.1.0-alpha...HEAD` and add `[0.1.0-alpha]: https://github.com/gabriel-sisjr/DynamicQueryBuilder/releases/tag/v0.1.0-alpha` (for later versions, `compare/v<previous>...v<new>`).
2. Merge it. Check that its rehearsal showed the expected version and notes.
3. Tag the merge commit and push the tag:

   ```bash
   git fetch origin
   git tag -a v0.1.0-alpha -m "Buildix 0.1.0-alpha" origin/develop
   git push origin v0.1.0-alpha
   ```

4. Follow the `Release` run and approve the `Publish` job (the environment `nuget` requires your review). Then check the package on nuget.org (validation and indexing can take a while) and the GitHub release.

## Cutting a stable release

Stable versions are tagged on `main`, which only moves by fast-forward to the `develop` commit being released (DECISIONS.md, D6).

1. Update `CHANGELOG.md` in a pull request to `develop`, as above, with `## [1.0.0] - YYYY-MM-DD`, and merge it.
2. Fast-forward `main` to that commit. Git refuses the push if it is not a fast-forward:

   ```bash
   git fetch origin
   git push origin <commit>:refs/heads/main
   ```

3. Tag the same commit and push the tag:

   ```bash
   git tag -a v1.0.0 -m "Buildix 1.0.0" <commit>
   git push origin v1.0.0
   ```

## When something fails

- **Pack and validate fails on a tag:** nothing was published. Fix the cause in a pull request, delete the tag (`git push origin :refs/tags/v0.1.0-alpha` and `git tag -d v0.1.0-alpha`), and tag again.
- **Publish fails at the login:** check `NUGET_USER`, the policy fields (owner, repository, workflow file, environment), its package scope and the environment name, then re-run the failed job.
- **The push succeeded but the GitHub release was not created:** re-run the `Publish` job; `--skip-duplicate` skips the version that is already on nuget.org.
- **A bad version was published:** a version on nuget.org cannot be replaced or deleted, only unlisted. Publish a fixed version, unlist the bad one, and mark it in `CHANGELOG.md` as `## [x.y.z] - YYYY-MM-DD [YANKED]`.
