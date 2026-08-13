# Project rules for Claude

## What this is

MatBlazorWizardControl is an example project that shows a wizard control built with
[Blazor](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor) and
[MatBlazor](https://www.matblazor.com/). It is a demo, not a published NuGet package, and there are
no tests.

Solution `src/MatBlazorWizardControl/MatBlazorWizardControl.sln` with three projects:

- `MatBlazor.Demo` (`Microsoft.NET.Sdk.Razor`) holds everything that matters:
  - `WizardControl.razor` / `WizardControl.razor.cs`: the wizard itself, renders the progress bar
    and the child `WizardElement`s. `CurrentStep` recalculates `Progress` and calls
    `StateHasChanged`.
  - `WizardElement.razor` / `WizardElement.razor.cs`: one step, renders its `ChildContent` only
    while `Step` equals `CurrentStep`.
  - `Index.razor` / `Index.razor.cs`: the demo page with the two example steps, the previous and
    next buttons and the button locking logic.
  - `RegistrationState.cs`: the state of the demo page. `IndexBase` owns one instance and passes
    the values down as normal component parameters, it is not a `CascadingParameter`.
  - `ExampleParameters.cs`: the demo form model with data annotations.
  - `MainLayout.razor` / `MainLayout.razor.cs`: the layout with the app bar, the navigation drawer
    and the theme menu. The theme itself comes in as a `CascadingParameter` of type `MatTheme`,
    supplied by the `MatThemeProvider` in the `App.razor` of the host.
- `MatBlazor.Demo.ClientApp` (`Microsoft.NET.Sdk.BlazorWebAssembly`): Blazor WebAssembly host.
- `MatBlazor.Demo.ServerApp` (`Microsoft.NET.Sdk.Web`): Blazor Server host, still uses the classic
  `Startup.cs` with `ConfigureServices` and `Configure`.

Both host projects reference `MatBlazor.Demo` and only provide `App.razor`, `_Imports.razor` and
the hosting plumbing. Their `App.razor` holds the `MatToastContainer`, the `MatThemeProvider` and
the router. A change to the control belongs in `MatBlazor.Demo`, not in a host.

## Build and run

```powershell
dotnet build src/MatBlazorWizardControl/MatBlazorWizardControl.sln
dotnet run --project src/MatBlazorWizardControl/MatBlazor.Demo.ServerApp   # https://localhost:5001
dotnet run --project src/MatBlazorWizardControl/MatBlazor.Demo.ClientApp   # http://localhost:62766
```

- `MatBlazor.Demo` and `MatBlazor.Demo.ClientApp` target `net10.0`, `MatBlazor.Demo.ServerApp`
  targets `net10.0-windows`, so building the whole solution needs Windows.
- `TreatWarningsAsErrors` is enabled in all three projects. Every warning breaks the build,
  including the analyzer rules configured in `src/MatBlazorWizardControl/.editorconfig` at severity
  `warning` (for example `IDE0005` for unused usings and the `this.` qualification rules).
- `NuGetAudit` runs in `all` mode, so vulnerable transitive packages also fail the build. `NU1803`
  (HTTP source usage during restore) is the one warning that is suppressed via `NoWarn`.
- Since .NET 10, NuGet prunes packages that the shared framework already provides. Do not add a
  `PackageReference` to one of them (`System.Net.Http.Json` for example), it fails the build with
  `NU1510` because warnings are errors.
- MatBlazor is pinned to 2.10.0 in all three projects. Check component APIs against that version,
  not against newer documentation.
- **There are no tests in this repository.** Never claim a test run happened. Verification means a
  clean build and, where it matters, starting one of the two host applications and clicking through
  the wizard.

## Code conventions

Follow the surrounding code, it is consistent throughout:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and member, no exceptions.
- Razor components are split into `Xyz.razor` plus a code behind class `XyzBase` in
  `Xyz.razor.cs`, wired up with `@inherits XyzBase`. Logic goes into the code behind, the `.razor`
  file stays markup.
- `Nullable` and `ImplicitUsings` are enabled. New `using` directives belong in the `GlobalUsings.cs`
  of the respective project, not at the top of a file (the editorconfig wants usings inside the
  namespace and flags misplaced ones).
- Fields, properties, methods and events are always accessed with `this.` qualification.
- Analyzer warnings are fixed, not silenced. The only accepted `#pragma warning disable` are the two
  that already exist and cannot be resolved: `BL0007` on `WizardControl.CurrentStep` (the setter has
  to do work) and `IDE0065` around the global usings. Do not add new ones.

## Git

- **Never use `git commit --amend`**, not even for a commit that has not been pushed yet. Write a
  follow up commit instead. The versions of this repository come from GitVersion and are derived
  from tags that sit on exact commits, so rewriting a commit silently changes what a tag points at.
- The same goes for every other form of history rewriting (`rebase`, `reset --hard` on pushed
  commits, force pushes). If something is wrong, fix it with a new commit.

## Releasing

- Version numbers come from GitVersion.MsBuild, do not edit assembly versions by hand. GitVersion
  derives the version from the latest git tag (`1.0.9`, `1.0.8`, ...), so a release means tagging
  the commit, not editing a version property.
- Add an entry at the top of `Changelog.md` in the existing format:
  `* **Version 1.0.10.0 (2026-08-09)** : Short description.`
- There is no installer, no publish script and no CI configuration in this repository. The AppVeyor
  badge in `README.md` points to a build that is configured outside of the repository, and
  `.github/workflows` is empty.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
