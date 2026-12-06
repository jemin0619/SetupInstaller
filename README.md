# SetupInstaller

A WPF "program setup tool" built with **Clean/Hexagonal Architecture + MVVM**, designed to be highly change-resilient so that the *Check* and *Setup* workflows can be swapped or extended for other installer types.

---

## Architecture Overview

```
SetupInstaller/
├── src/
│   ├── SetupInstaller.Domain          # Core domain (entities, ports, services)
│   ├── SetupInstaller.Application     # Use cases, step orchestration
│   ├── SetupInstaller.Infrastructure  # Adapters (file system, INI, CSV, XML, ping, etc.)
│   └── SetupInstaller.Presentation   # WPF MVVM UI
└── tests/
    └── SetupInstaller.Tests           # xUnit unit tests
```

### Layer responsibilities

| Layer | Responsibility |
|---|---|
| **Domain** | Entities (`AppSettings`, `StepResult`, `NetworkSession`, …), value objects (`IniValidationRule`, `ComboBoxMapping`), port interfaces (`ICheckStep`, `ISetupStep`, `IBackupStep`, adapters), domain services (validation, resolution logic) |
| **Application** | Use cases (`CheckUseCase`, `SetupUseCase`, `BackupUseCase`) and concrete step implementations that compose domain services and ports |
| **Infrastructure** | Concrete adapters: `LocalFileSystemService`, `IniParserAdapter`, `CsvReaderAdapter`, `XmlEditorAdapter`, `PingServiceAdapter`, `NetworkServiceAdapter`, `ProprietaryFileEditorAdapter`, `JsonSettingsRepository` |
| **Presentation** | WPF MVVM: `MainViewModel`, `SettingsViewModel`, `MainWindow`, `SettingsWindow`, `RelayCommand`, converters |

---

## UI Sections

| # | UI element | Description |
|---|---|---|
| 0 | **Backup button** | Runs all `IBackupStep` implementations using the path from Settings |
| 1 | **Settings button** | Opens `SettingsWindow` to configure controller, file paths, remote PC info, INI rules, and ComboBox mappings |
| 2 | **Check button** | Executes 8 check steps; each step's status lights up a color box (gray → green/red/orange) |
| 3 | **Name TextBox** | Populated automatically by Check step 6 (CSV read) |
| 4 | **IP TextBox** | Populated when the user selects a network session from the list below |
| 5 | **ComboBox** | Filled from the configured source directory on startup; updated by Check step 7 |
| 6 | **Setup button** | Executes 4 setup steps; each step's status lights up a color box |

---

## Check Workflow (8 steps)

| Step | What it does |
|---|---|
| 1 | **Ping** the configured controller (name + password from Settings) |
| 2 | **File existence** check (path from Settings) |
| 3 | **File A validation** – reads content into a model and applies domain business rules |
| 4 | **File B validation** – same as above for File B |
| 5 | **INI file validation** – evaluates all `IniValidationRule` items configured in Settings |
| 6 | **CSV read** – reads CSV (columns A, B), finds the record where A == 10000, puts B in the *Name* TextBox |
| 7 | **ComboBox resolution** – reads a specific INI key from File D and maps it to a ComboBox item via the configured `ComboBoxMapping` list |
| 8 | **Network sessions** – reads controller network config and shows selectable IPv4 addresses |

---

## Setup Workflow (4 steps)

| Step | What it does |
|---|---|
| 1 | **Move file** – moves the configured source file to the destination path |
| 2 | **XML modification** – edits the configured XML file at a specified XPath |
| 3 | **Proprietary file modification** – reads and writes a key=value proprietary file |
| 4 | **Additional requirements** – uses `SetupRequirementsService` to detect and apply any missing entries to the target file |

---

## Settings

Settings are persisted to `settings.json` (next to the executable) using `JsonSettingsRepository`.

### Configurable items

- **Controller**: name/hostname + password
- **File paths**: per step (File A, B, C INI, D, CSV, source, destination, XML, proprietary, target, backup)
- **Remote PC info** (per path/section): IP address, account, password
- **ComboBox source directory**: directory whose filenames populate the ComboBox on startup
- **ComboBox INI key**: the [Section] / Key to read from File D in Check step 7
- **INI Validation Rules** (dynamic add/remove):
  - Section, Key, Condition (`ShouldBe` / `ShouldNotBe`), Value
- **ComboBox Mappings** (dynamic add/remove):
  - Config Key, Recognized Value → Mapped Combo Item

---

## Adding a New Installer Type

The Check and Setup workflows are lists of `ICheckStep` / `ISetupStep` implementations registered with the DI container. To create a different installer type:

1. Create new step classes implementing `ICheckStep` or `ISetupStep` in your project.
2. In `App.xaml.cs`, replace (or add alongside) the existing step registrations:

```csharp
// Remove existing steps
services.AddTransient<ICheckStep, PingCheckStep>();
// …

// Add your custom steps
services.AddTransient<ICheckStep, MyCustomCheckStep1>();
services.AddTransient<ICheckStep, MyCustomCheckStep2>();
```

3. Adjust the number of status boxes in `MainWindow.xaml` to match your step count.

No other changes are required — `CheckUseCase` and `SetupUseCase` discover steps by index from the DI-resolved `IEnumerable<ICheckStep>`.

---

## Running

Prerequisites: **.NET 8 SDK** + **Windows** (WPF requires Windows).

```bash
dotnet run --project src/SetupInstaller.Presentation
```

Or open `SetupInstaller.sln` in Visual Studio 2022+ and press **F5**.

---

## Running Tests

```bash
dotnet test tests/SetupInstaller.Tests
```

All unit tests are in `SetupInstaller.Tests` and cover:

- Domain service logic (INI validation, ComboBox resolution, file validation)
- Application step logic (ping step, CSV read step)
- Use case orchestration (check use case step sequencing and cancellation)

---

## Project Dependencies

| Package | Used in |
|---|---|
| `Microsoft.Extensions.DependencyInjection` | Presentation (DI container) |
| `Microsoft.Extensions.Logging` / `.Abstractions` | All layers (structured logging) |
| `Microsoft.Extensions.Logging.Console` | Presentation (console log sink) |
| `xunit` + `FluentAssertions` + `Moq` | Tests only |

## Matching integration example

`SetupInstaller.Application.Matching` contains an adapter-independent example for
reviewing rows that an existing exact matcher could not match. It does not read
Excel, call OpenAI, query MariaDB, store feedback, or register itself in the WPF
application. Supply those integrations in the target application.

1. Provide each row with a unique, stable `Id` (including sheet identity), a
   `GroupKey` chosen according to domain relationships, and its existing
   `ExactMatch`, if any. Map the real Spec into `MatchingSpec`. Candidate IDs
   must uniquely identify a candidate within that row; retain the complete
   `(Code, Position, Type, UpdateTo)` identity when mapping to the database.
2. Implement `IMatchingContextProvider`. For each requested unmatched row return
   one `RowCandidates`, including an empty candidate list when none were found.
   Retrieve applicable approved knowledge and relevant precedents for the Spec
   and group. Exact matches in the group are supplied for context, not for
   modification. The provider must not omit rows when a query fails.
3. Implement `IMatchingAdvisor`. Send the Spec, requested rows, each row's
   candidates, relevant exact matches, knowledge and precedents. Tell the model
   to treat these values as data, select only a candidate provided for that row,
   cite only supplied knowledge/precedent IDs, and use `needs_review` with a
   null candidate when evidence is insufficient. Configure OpenAI Structured
   Outputs with `MatchAdviceJson.SchemaName`, `MatchAdviceJson.Schema` and
   strict mode, and deserialize the completed output with
   `MatchAdviceJson.Deserialize`. Check refusal, finish status and absent output
   before deserialization. Translate expected API, refusal, incomplete-output
   and parsing failures into `MatchingProviderException`; propagate cancellation.
   Do not log prompts or sensitive data.
4. Construct `MatchRowsUseCase` with the two adapters, a logger, and a positive
   maximum row count per request. It groups and chunks unmatched rows, checks
   response coverage and candidate/source IDs, and preserves input order and
   exact matches. Invalid LLM responses and reported provider failures yield
   `ProviderError` for that batch; no-candidate rows yield `NeedsReview`.
   Context-provider failures propagate rather than being presented as no results.
5. Treat `Suggested` as a recommendation, not an automatic match. Validate
   domain-specific constraints across the entire sheet, including any
   uniqueness requirements, before approval or future automatic application.
   ID validation does not prove a cited rule applies or an explanation is true.

The row limit is not a token budget: a large group, exact-match context or
candidate list can still exceed model limits. The host must choose meaningful
groups, limit retrieved context without excluding plausible candidates, and
enforce input/output token budgets. Splitting a group can hide relationships
between chunks, so cross-chunk validation is essential. The supplied contracts
are examples, not a complete domain model or an implementation of feedback and
knowledge management. Review sensitive-data and API-key handling before sending
any Spec, database data or history to an external API.
