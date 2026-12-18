# AGENTS.md

## Purpose

This file defines how agents should work in this checkout of
`Aspose.Diagram-FOSS-for-.NET`.

The repository is source-driven. Agents must align changes to the code and
assets that are present in this checkout instead of assuming missing spec or
test folders exist.

## Current Checkout Facts

Before making changes, account for the current repository state:

- the repository contains `src/Aspose.Diagram.FOSS/` (749 .cs files), the root
  solution file `Aspose.Diagram.FOSS.sln`, `tests/Aspose.Diagram.FOSS.Tests/`
  (xUnit suite, 11 test classes) and this document
- `docs/` and `workspace/` are empty; there is no `Spec/` directory and no CI
  configuration in this checkout
- the library targets .NET 8; dependencies are declared in
  `Aspose.Diagram.FOSS.csproj` (including `Aspose.Drawing.Common` and
  `System.Text.Encoding.CodePages`) — do not add or remove packages without
  an explicit user instruction
- the only test data files are `simple.vsdx`(a simple vsdx file) and `Basic Shapes.vssx`
  (a stencil)
- the save pipeline writes single-quoted XML attributes (`F='Width*0.5'`)
  and its exact output shape is exercised by the test suite

Recheck these facts against the working tree before changing them. Do not
write instructions or code that depend on files that are not present unless
the user explicitly asks you to add them.

## Source Of Truth

When changing code or docs in this checkout, use the following priority:

1. direct user instructions
2. this `AGENTS.md`
3. the current public API and behavior in `src/Aspose.Diagram.FOSS/`
4. the xUnit suite in `tests/Aspose.Diagram.FOSS.Tests/`
5. the root `README.md`, solution file and project file

## Working Rules

All code changes should preserve the existing implementation constraints that
are visible in the repo:

- keep the `Aspose.Diagram.*` namespace layout and the public API names
- keep load and save support for the VSDX family (file and stream) intact
- keep save output deterministic and compatible with Microsoft Visio; the
  test suite asserts concrete values against `Basic Shapes.vssx`
- treat load diagnostics and master-inheritance ("Inh" formulas) behavior as
  important public behavior
- keep comments and XML doc comments in English; keep the Aspose copyright
  headers
- do not introduce a dependency on Microsoft Visio or Office

When editing existing files:

- read the surrounding code first and follow the local style
- do not revert unrelated work already present in the worktree
- avoid broad refactors unless they are required for the requested change
- update docs and tests when the public behavior they describe changes

## Implementation Workflow

For feature work or bug fixes:

1. inspect the relevant public types under `src/Aspose.Diagram.FOSS/`
   (model classes at the root and in `DiagramGroup/`, load mappers under
   `Vsdx/Mappers/`, save writers under `Vsdx/ExpVsdx/`, constants under
   `Const/`)
2. inspect the matching xUnit tests under `tests/`
3. implement the load path, save path and model behavior together
4. build the solution and run the narrowest affected test class(es)
5. update `README.md`/`CHANGELOG.md` when user-facing behavior changes

State exactly what was verified and what was not.

## Repository Map

Use the current layout as the implementation map:

- `src/Aspose.Diagram.FOSS/`: object model, `Vsdx/` load/save mappers and
  writers, `Loading/`, `Saving/`, `Manipulation/` (formula engine, geometry
  helpers), `Themes/`, `Const/` string tables, embedded preset themes
- `src/Aspose.Diagram.FOSS/Aspose.Foundation/`: OPC packaging, base utilities
- `tests/Aspose.Diagram.FOSS.Tests/`: xUnit suite and `testdata/`
- `docs/`, `workspace/`: empty in this checkout

## Build And Verification

Use Visual Studio (or the .NET 8 SDK) and run commands from the repository
root:

- `dotnet build Aspose.Diagram.FOSS.sln -c Debug`
- `dotnet test tests\Aspose.Diagram.FOSS.Tests\Aspose.Diagram.FOSS.Tests.csproj -c Debug`

Report dependency-restore failures separately from compilation failures.

For documentation-only changes, check the referenced paths, project settings
and commands; a new build is not required unless the change raises a build
concern.

## Documentation Rules

When updating docs:

- describe only behavior that exists in this checkout
- keep build instructions executable from the repository root
- prefer short, concrete examples over broad feature claims that cannot be
  verified locally
- all documentation is in English; keep the CHANGELOG aligned with Keep a
  Changelog

## Anti-Patterns

Do not:

- assume spec or CI files exist when they do not
- claim tests were updated when they were not run
- change public API names without updating the tests and docs
- add dependencies without an explicit user instruction
- claim Microsoft Visio compatibility from a successful build alone — verify
  by opening the saved file

## Expected Output Style

Agents should produce work that is:

- accurate to the current checkout
- small and explicit
- compatible with the existing API shape
- straightforward to verify with targeted builds and tests
- clear about validation limits
