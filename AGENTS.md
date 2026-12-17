# todo-blazor: agent context

Guidance for coding agents working in this repository.

## Project overview

A todo list web application: Blazor Server on .NET 10 / C#, with MongoDB for the todo items and the ASP.NET Core Identity users.
It is shipped as the `devprofr/todoblazor` container image.
The Helm chart is `charts/todoblazor` of `devpro/helm-charts`, cloned in `~/repos/helm-charts`.
It pins the image tag, so it moves to a new version once `pkg.yml` has published the image, and a renamed setting is changed there too.

Path                              | Role
----------------------------------|-----------------------------------------------------------------------------------
`src/BlazorApp`                   | The application: pages, Identity, repositories, configuration and the `Dockerfile`
`test/BlazorApp.UnitTests`        | Unit tests, which need no service
`test/BlazorApp.IntegrationTests` | In-process host tests, which need MongoDB
`test/BlazorApp.PlaywrightTests`  | Browser tests: Reqnroll features and smoke tests, which need MongoDB and Chromium
`demo`                            | OpenTelemetry Collector configuration used by `compose.yaml`

## Working rules

- **Every command runs in the foreground, and the agent waits for it.**
  No background command, no subagent, no fork, no parallel task, even for a long command, research or a read-only investigation.
- **The machine is left as it was found, apart from the intended changes.**
  What a check creates, a container, a process, a worktree, a scratch file, is removed whether it passes or fails.
- Linters are never run by an agent, and never imitated by hand: no `markdownlint`, no `yamllint`, no rewrapping a paragraph so a tool is quieter.
  The pipeline runs them, and the owner decides about every finding.
  Test commands are not linters.
- `neatmd` is a formatter, not a linter.
  If installed, as the npm package or in `~/repos/neatmd` (`node ~/repos/neatmd/bin/cli.js`), it runs with `--check` on every changed Markdown file,
  and each change it proposes is read: a right one is kept, a wrong one is reported as a neatmd issue instead of applied.
- Preserve existing comments and formatting when editing a file.
- If installed, the IstarCI daemon runs the pipeline on every commit by itself, so an agent never starts a run.
  `istarci wait` waits for the run of `HEAD` and prints the log of each job that failed, and the `pre-push` hook gates a push on it.
  IstarCI is recommended but optional: the CI is the GitHub Actions pipeline, which IstarCI only runs locally first.
- Test before code when applicable: a regression test is seen failing for the stated reason before the fix.
- Commit only when asked, and **never push**.
  A commit goes on the current branch, and a feature branch is created only when a commit is asked for and the checkout is on `main`.
  A commit never names the agent (Claude, for example), so it has no `Co-Authored-By` line for it.
  Its first line is short and sums up the change, then an empty line, then the details.
- Shell scripts are `snake_case` and committed with the executable bit (`git update-index --chmod=+x`).
- Headers stay: short documentation still has sections.
- Documentation is as short as possible.

## Hard rules

- **A third-party container image is never run on this workstation.**
  No `docker run` and no `docker pull` of an image not published by Docker or by GitHub, scanners, linters and helper images included.
  A tool is installed as a local binary, and a tool with no local install path is left unwired and reported, never run from an image as a workaround.
  The images the repository already names, in `.istarci.yml`, a compose file, a `Dockerfile` or a task, were chosen by the owner and are the only exception.
- **Only GitHub Actions published by `github` or `docker` are used in workflows.**
  The reusable workflows and actions of `devpro/github-workflow-parts` are also allowed.
- **A tool is downloaded from its official release, and its SHA256 checksum is verified.**
  This holds for a workflow, a pipeline, a script and a Dockerfile, for every tool that no package manager of the runner or the image provides.
  An action outside the catalog becomes such an explicit download.
- **The tooling is bash and Node.js only.**
  A helper or a script is never written in Python.

## Writing style

Applies to Markdown, code comments, commit messages, chat replies, command output, input descriptions, error messages and prose in scripts.

- **Natural, simple English, in the style of ASD-STE100.**
  Short sentences in the active voice, with common words.
- **A comment says why, not what, and the why is timeless.**
  The code says what it does.
  A comment records only what cannot be read off it: the failure it prevents, the constraint that made the obvious shape wrong, the alternative rejected and why.
  Never "used to", never "this replaced": a comment is not a conversation log.
- **A code comment starts with a verb and lower case, without a full stop when it is a single sentence.**
  "sets X for Y", "uses X, because Y", "does X, so that Y".
  Not "Read by X as Y, the Z being W".
- **One thought per line.**
  Every sentence starts on its own line, and a long one breaks at a clause boundary (after a comma, before "and" or "so"), never mid-clause.
  Lines follow `.editorconfig`: at most 180 characters, and 240 in Markdown.
- **No em dash, no en dash, nor a spaced hyphen standing in for one.**
  A colon, a comma, or a full stop.
- **No second person.**
  "The working tree", not "your working tree"; "the repositories", not "your repositories"; `<token>`, not `<your-token>`.
- Conventions are the repository's: a report states what the repository does, not what the reader asked for.
- `ini` is the fence language for `.properties` blocks, and `>` marks UI navigation, for example **Settings > General**.

## Conventions

- NuGet versions are managed centrally in `Directory.Packages.props`: `PackageReference` entries in csproj files have no `Version` attribute.
  Transitive pinning is on, so a version listed there without a `PackageReference` still applies to a transitive package.
- Release version is `VersionPrefix` in `Directory.Build.props`, and `task dev:bump` moves it to the next patch version.
- The application stays on the .NET LTS version, so Microsoft and MongoDB EF packages stay on the matching major version.
- Base images are SUSE BCI, named by tag and not by digest.
- MongoDB field names are camelCase through the `ConventionPack` of `InfrastructureServiceCollectionExtensions`, and a multi-word field is written in snake_case with `[BsonElement]`.
  The Identity fields are mapped one by one in `ApplicationDbContext`.
- A required setting is read with `TryGetSection`, which stops the application at startup when the value is missing.
- C# style is set in `.editorconfig`.
- The root `README.md` stays as short as possible, and contributor-facing material lives in `CONTRIBUTING.md`.
- Target platform is Linux, including WSL2, and `bash`.

## Commands

```bash
dotnet build
dotnet run --project src/BlazorApp   # http://localhost:5147

dotnet test --project test/BlazorApp.UnitTests
dotnet test                          # every suite
```

Tests use xunit v3 on the Microsoft Testing Platform (`global.json`).
The integration and browser tests need MongoDB on `localhost:27017`, and use the `todolist` database unless `DatabaseSettings__DatabaseName` names another one.
The browser tests need the Chromium build of the referenced Playwright version, which `playwright.ps1 install chromium` installs, see [CONTRIBUTING.md](CONTRIBUTING.md#test-setup).
