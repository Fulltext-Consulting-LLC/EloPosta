# Contributing to ELOPosta

Thank you for considering a contribution to ELOPosta! This document describes
the project structure, naming conventions, and test environment setup needed
to work on the codebase.

## Project Overview

ELOPosta is an interface connecting the **ELO ECM Suite** document management
system with Hungarian postal/mailing systems (**WinPA** and **Magyar Posta
EFJ**). The codebase bridges two domains:

- **ELO side**: the ELO ECM document management system (English-oriented API,
  German vendor: ELO Digital Office GmbH).
- **Postázó (mailing) side**: Hungarian postal/dispatch systems (WinPA,
  Magyar Posta EFJ, Excel-based mail logbooks), which use Hungarian domain
  terminology throughout.

Because of this dual-domain nature, naming conventions intentionally differ
between the two sides of the codebase. See below.

## Naming Conventions

### English-oriented (ELO side)

Code that interfaces directly with the ELO ECM Suite SDK (`EloixClientCS`)
uses **English naming**, matching ELO's own API conventions:

- Classes: `ELOHelper`, `IXConnection`, `DocMask`, `EditInfo_and_Map`
- Fields/properties referencing ELO concepts: `ELOName`, `eloFields`,
  `okeymap` (ELO object key map), `extmap` (ELO map/extended data)
- Prefix `ELO` (all caps) for classes/constants directly wrapping ELO SDK
  concepts, e.g. `C_MAPPREFIX`, `ELOHelper`.

When adding new ELO-facing code, follow standard C# naming conventions
(PascalCase for public members, camelCase for locals/private fields) and
use English terminology consistent with the ELO SDK's own vocabulary
(`Sord`, `Mask`, `WFDiagram`, `WFNode`, etc. — these are ELO SDK terms and
should **not** be translated).

### Hungarian-oriented (Postázó / mailing side)

Code that interfaces with the Hungarian postal/mailing systems uses
**Hungarian domain naming**, since these are Hungary-specific postal
systems with no direct English equivalent and the terminology is
industry-standard in the Hungarian postal/document-management field:

- Classes: `EloWinpaFb`, `EloWinpaSql`, `EloWinpa`, `MpEfeljv8`,
  `MpEfeljv85` (`Mp` = Magyar Posta, `Efj` = Elektronikus Feladójegyzék)
- Config/data fields: `kuldszerv` (küldő szerv), `iktszerv` (iktató szerv),
  `iktidopont` (iktatás időpontja), `targy` (tárgy/subject), `postahely`,
  `kuldmod` (küldés módja), `atadmod` (átadás módja), `postafiok`, etc.
- Status strings also remain in Hungarian, matching the ELO mask/keyword
  values configured in `config.xml`, e.g. `"4 - Iktatás alatt"`,
  `"6 - Postázandó"`.

**Guideline:** Do not translate existing Hungarian field/method names to
English, and do not introduce new English names for postal-domain concepts
that already have an established Hungarian term in the codebase. This keeps
the code aligned with the Hungarian postal/ELO configuration (`config.xml`)
that end users and ELO administrators maintain, who typically work in
Hungarian. Mixing translated and untranslated terms for the same concept
creates confusion between config keys, field names, and code.

### General mixed-domain rule of thumb

- If a symbol represents a concept from the **ELO SDK** (connections, sords,
  masks, workflows, maps) → use the English SDK term.
- If a symbol represents a concept from the **Hungarian postal/mailing
  domain** (WinPA, EFJ, postázó fields) → use the existing Hungarian term.
- Avoid inventing new mixed/hybrid terms; check `PostaConfigField.cs` and
  `config.xml` for the canonical existing name before adding a new field.

## Test Environment

Some integration tests (`elopostatest` project) run against a **live ELO
test server** and require a matching ELO configuration. Keep the test
environment synced with the Docker-based ELO test configuration referenced
in code comments (see `ELOHelper.createTestSords`, marked
`!!! Keep synced with the test docker config !!!`).

### Required test configuration

- **`TEST_ARC_PATH`**: the ELO archive path under which test documents are
  created and cleaned up during test runs:
  ```
  ARCPATH:/Z_Feldolgozandó_állományok/Iktatás alatt
  ```
- Test system assumption, that this path is used in ELO automations to file and 
- follow the changes made by ELO worklfows/processes. 
  This path must exist in the ELO test instance's filing plan before running
  tests (`XmlConfigTest.CreateELoObjects` and related tests create `Sord`
  objects under this path). The `Z_` prefix groups system specific folders apart
  from business defined archive structures in the ELO filing plan, and
  "Feldolgozandó állományok" / "Iktatás alatt" reflect the "to be processed" /
  "in registration" status used for test documents.

- A reachable **ELO test server** connection configured via `config.xml`
  (the same configuration file used by `PostaConfig.getPostaConfig()`),
  pointing at a test/sandbox ELO repository — **never** point tests at a
  production ELO instance, since tests create and mutate `Sord` objects.

- Tests that spin up `MainWindow` (`mwInit`/`mwDone` in `XmlConfigTest`)
  require `[STAThread]` due to WPF's threading model — keep this attribute
  on any new test that instantiates WPF objects.

### Running tests

1. Ensure the ELO test server/Docker container is running and reachable.
2. Verify `config.xml` points at the test server and that
   `ARCPATH:/Z_Feldolgozandó_állományok/Iktatás alatt` exists in its filing
   plan.
3. Run the `elopostatest` test project from Visual Studio's Test Explorer.

## Building Multiple ELO Versions

This project supports two ELO LTS (Long-Term Support) releases, each with
its own `.csproj` in the same directory:

- `ELOPosta - ELO 20.csproj` → ELO 20
- `ELOPosta - ELO 23.csproj` → ELO 23

Each references its own copy of the proprietary `EloixClientCS.dll` client
library from `Resources/V20/` or `Resources/V23/` respectively — see
`Resources/README.md` for details on obtaining these libraries (they are
not included in this repository) and on adding support for a new ELO
release.

## General Guidelines

- Keep ELO-facing code and postal/mailing-facing code cleanly separated by
  namespace (`ELOPosta.elo` vs. `ELOPosta.postazo`/`ELOPosta.db`) — avoid
  introducing direct dependencies from postal-system classes back into
  `ELOHelper` internals; go through the existing facade methods instead.
- Avoid adding new `test_*`-prefixed helper methods to production classes
  like `ELOHelper`; prefer isolating test-only scaffolding in the
  `elopostatest` project where possible.
- Log errors using `log4net` (`log.Error(...)`) instead of silently
  swallowing exceptions in `catch` blocks.
- Feel free to fix existing anti-patterns you may find.

## EFJ specific Guidelines

- You may find traces of EFJ integration in his codebase. It never went into 
  production and never got certified by Magyar Posta. If you intend to certify 
  this on your own, please make sure none of your certification details, like 
  licence numbers is published within this repository. 
- Feel free to add your prepared test cases ready for the "bevizsgalo" process.