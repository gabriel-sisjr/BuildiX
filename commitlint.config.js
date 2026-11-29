// Commit messages follow the Conventional Commits rules of @commitlint/config-conventional.
// The commit-msg hook (.husky/commit-msg) checks local commits; the "Commit messages"
// workflow (.github/workflows/commitlint.yml) checks the PR title and every PR commit.

// Dependabot's NuGet updater always writes "Bump" with a capital B, ignoring the
// commit-message options, and subject-case rejects it. Only Dependabot's own commits are
// skipped: the header must be a dependency bump AND the message must have the
// "Signed-off-by: dependabot[bot]" line Dependabot adds to every commit. The trailer is plain text, so this exemption is a
// convenience, not a security boundary. PR titles stay strict: lowercase "Bump" in the
// title before merging, because the title becomes the header of the merge (or squash)
// commit on the default branch.
const dependabotHeader = /^(chore|build)\(deps(-dev)?\): Bump /;
const dependabotTrailer = /^Signed-off-by: dependabot\[bot\] <support@github\.com>$/m;

module.exports = {
  extends: ['@commitlint/config-conventional'],
  ignores: [(message) => dependabotHeader.test(message) && dependabotTrailer.test(message)],
};
