# Releasing

A release is a `vX.Y.Z` git tag. Pushing it runs `.github/workflows/release.yml`, which publishes the package to nuget.org and creates the GitHub Release. The `comment-audit` skill is released at the same time: users install it from `main`, and it pins the package version it was written for.

## Checklist

1. **Changelog.** Move the `## [Unreleased]` entries under a new `## [vX.Y.Z] - YYYY-MM-DD` heading in `CHANGELOG.md`, and leave an empty `## [Unreleased]` above it.
2. **Check the skill against the release.** If the release changes rule IDs, what counts as a comment, the code fix, `dotnet format` behaviour or Razor handling, update `skills/comment-audit/` to match.
3. **Pin the version.** Set `**Package version:** X.Y.Z` near the top of `skills/comment-audit/SKILL.md`.
4. **Run the skill on the sample.** Follow [samples/CommentAudit/README.md](samples/CommentAudit/README.md), using a local package, because `X.Y.Z` is not on nuget.org yet:

   ```shell
   dotnet pack src/NoComments.Analyzers.Package -c Release -p:Version=X.Y.Z -o <pack folder>
   ```

   The sample README says how to point the sample copy at the pack folder. The audit must reach every expected destination with the tests passing and no NOC diagnostics. Fix the skill and run it again until it does.
5. **Clear the local package** from the NuGet cache, so it cannot stand in for the published one: delete `~/.nuget/packages/nocomments.analyzers/X.Y.Z`.
6. **Commit** the changelog and the pin to `main`.
7. **Tag.** Run `./scripts/New-ReleaseTag.ps1 -Major`, `-Minor` or `-Patch`. It stops if the changelog heading or the skill's pin does not match the new version, or if a test fails, and otherwise tags and pushes.
8. **Check the release.** The workflow succeeded, the version is on nuget.org, and `npx skills add LeeSanderson/NoComments.Analyzers --skill comment-audit` installs the skill with the new pin.

Between steps 6 and 8, the skill on `main` pins a version that nuget.org does not have yet, so keep that gap short: tag straight after committing.
