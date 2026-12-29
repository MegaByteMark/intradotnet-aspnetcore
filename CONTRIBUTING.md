# Contributing

Contributions are welcome! Please open an issue or submit a pull request.

## Building and testing

The projects target `net10.0` and `net11.0`. `global.json` pins the .NET 11 SDK (`11.0.101`, `rollForward: latestFeature`) which builds both target frameworks, and selects the Microsoft.Testing.Platform runner for `dotnet test`. The .NET 10 runtime (installed with the .NET 10 SDK) is required to execute the `net10.0` tests. NuGet dependencies are locked with `packages.lock.json`.

```sh
dotnet restore --locked-mode
dotnet build --no-restore
dotnet test --no-restore
```

## Releasing to NuGet (Trusted Publishing)

Releases are published to nuget.org from the `Publish to NuGet` workflow (`.github/workflows/publish.yml`) using [NuGet Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) with GitHub Actions OIDC. No long-lived NuGet API key is stored in the repository.

### One-time setup

1. **GitHub environment** — create an environment named `nuget-release` in the repository settings:
   - Add required reviewers so publishing requires approval.
   - Add a deployment branch and tag policy that allows the `main` branch and `v*` tags.
2. **NuGet username secret** — add a repository or `nuget-release` environment secret named `NUGET_USER` containing the nuget.org username (not the email address).
3. **nuget.org Trusted Publishing policy** — on nuget.org, add a Trusted Publishing policy for this package with:
   - Repository owner: `MegaByteMark`
   - Repository: `intradotnet-aspnetcore`
   - Workflow file: `publish.yml`
   - Environment: `nuget-release`

### Release steps

1. Update `<Version>` in `intradotnet-aspnetcore/intradotnet-aspnetcore.csproj`.
2. Commit the change and merge it to `main`.
3. Tag the release and push the tag:

   ```sh
   git tag vX.Y.Z
   git push origin vX.Y.Z
   ```

4. Approve the `nuget-release` deployment when the workflow waits for approval.

The workflow restores locked dependencies, runs the tests for both target frameworks, verifies that the tag matches the project version and that the version is not already published on NuGet, packs the package, obtains a short-lived API key via GitHub OIDC (`NuGet/login`), and pushes the package to nuget.org.

Manual runs via `workflow_dispatch` are allowed from `main` or a `v*` tag only and go through the same version checks.

### Workflow security

- Third-party actions are pinned to full commit SHAs.
- Checkout uses `persist-credentials: false`.
- Workflows request minimal permissions (`contents: read`; `id-token: write` only in the publish job).
