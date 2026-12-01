# ELO Client Libraries Required

This project ships multiple `.csproj` files in the same directory, one per
supported ELO version (`ELOPosta - ELO 20.csproj`, `ELOPosta - ELO 23.csproj`).
ELO 20 and ELO 23 are the LTS (Long-Term Support) releases this project
targets. They share the same codebase and use a common ELO facade internally,
but each references a different version of the proprietary ELO SDK client
library (`EloixClientCS.dll`), which may use a different underlying protocol
to communicate with the ELO services.

Each `Resources/V*` subfolder corresponds to one of these builds
(`V20` → ELO 20, `V23` → ELO 23) and must contain the matching
`EloixClientCS.dll`.

These DLLs are owned by ELO Digital Office GmbH and cannot be redistributed
with this open-source project. Before building a given
`ELOPosta - ELO *.csproj` variant, obtain the matching `EloixClientCS.dll`
from your ELO installation media or ELO partner, and place it in the
corresponding `Resources/V*` folder.

## Adding support for a new ELO release

To add a new interface version (e.g. for an upcoming ELO 24 release):

1. **Create the resources folder**
   Add `Resources/V24/` and place the new `EloixClientCS.dll` (and any
   accompanying `.xml`/`.pdb` files) from the ELO 24 SDK there.

2. **Copy an existing `.csproj`**
   Duplicate the closest existing project file, e.g.
   `ELOPosta - ELO 23.csproj` → `ELOPosta - ELO 24.csproj`, in the same
   directory as the other project files.

3. **Update the project reference**
   In the new `.csproj`, locate the `<Reference Include="EloixClientCS, ...">`
   element and update the `Version` in the include string and the
   `<HintPath>` to point at the new folder:

4. **Update the project GUID and assembly name (if duplicated by copy)**
   When duplicating a `.csproj` by copy-paste, make sure the new file has a
   unique `<ProjectGuid>` and, if needed, a distinct `<AssemblyName>` /
   `<RootNamespace>` so build outputs don't collide with the other versions.

5. **Add the new project to the solution**
   In Visual Studio: **File > Open > Project/Solution**, or right-click the
   solution in Solution Explorer → **Add > Existing Project...**, and select
   the new `ELOPosta - ELO 24.csproj`.

6. **Verify build configurations**
   Open **Configuration Manager** (`Build > Configuration Manager...`) and
   confirm the new project is included in the solution's build configurations
   you intend to use (Debug/Release, etc.), matching how the existing ELO
   version projects are configured.

7. **Adjust version-specific code, if any**
   If the new ELO release requires protocol or API differences beyond what
   the shared facade already abstracts, isolate those changes behind the
   existing facade/interface rather than branching with `#if` compiler
   directives across the shared codebase, to keep all version projects
   building from the same source files.

8. **Update `.gitignore` (usually not required)**
   The existing glob pattern `Resources/*/EloixClient*.*` already covers any
   new `V*` folder automatically, so no changes should be needed there.