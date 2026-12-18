# Contributing

Thank you for helping maintain Aspose.Diagram-FOSS-for-.NET.

## Before submitting

1. Read the surrounding code first and follow the local style.
2. Attach or update xUnit tests (in `tests/Aspose.Diagram.FOSS.Tests/`) for
   every feature or fix.
3. Keep the documentation in sync when public behavior changes.

## Code style

- Namespaces `Aspose.Diagram.*`; PascalCase public API
- XML doc comments on public members; English comments
- Preserve the existing dependencies (see the project file); do not add new
  ones without discussion

## Verification checklist

- Build `Aspose.Diagram.FOSS.sln` without errors
- Run the xUnit suite (11 test classes, data: Basic Shapes.vssx/.vss)

## Pull request process

1. Fork and create a feature branch
2. Describe the change and the affected areas (load path, save path, model)
3. Keep the build and all tests green
4. Open the PR
