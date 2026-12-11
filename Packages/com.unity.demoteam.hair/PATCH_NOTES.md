# Demo Team Hair — Unity 6000.7 compatibility patch

This is a source-level compatibility patch for the archived Demo Team Hair package
(version 0.19.0-preview.1).

Changes:
- Replaced Unity object identity reads with `GetEntityId()` in Unity 6000.7 paths.
- Updated `RenderParams.instanceID` to `RenderParams.entityId` in Unity 6000.7.
- Kept the package's existing `int` runtime/GPU handle layouts by mapping full `EntityId`
  values to package-local integer handles. No `EntityId` is truncated or converted to int.
- Hashes full `EntityId` values when deriving identity-based cache/checksum hashes.
- Kept legacy API paths behind version checks for older Unity versions.

Important:
- This patch has been statically inspected, but it has not been compiled or run inside Unity.
- The package is an old preview release. Further API or rendering issues may appear after import.
- Test in a copy of the project before using it in the main project.
