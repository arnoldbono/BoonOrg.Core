# BoonOrg.Core

BoonOrg.Core is the meta package for BoonOrg based applications.

It provides shared interfaces and components for:

- Geometry and surfaces, including shapes, meshes, grids, and geometric operations.
- Drawing and visualization, including views, rendering, colors, and textures.
- Commands, add-in actions, function calls, and scripting.
- Document storage, object identification, and service registration.
- Units, unit systems, and values with units.

BoonOrg.Core is dependent on .NET 11 SDK. Pretty sure you can built it using .NET 8 if you change the global.json file.

## Mesh collections in scripts

`call: AddTrimeshCollection(name = "Horn Collection", trimesh = [mesh1, mesh2, meshs1]);`
creates or replaces a named collection in the active document. Mesh names must
refer to existing triangle meshes; a named material must exist in the script
container. Names containing spaces may be quoted. Commas within names are not
supported. A mesh without a material is included with a null material.

Clients can retrieve `ITrimeshCollections` from the document, look up a collection
with `Get(name)`, and enumerate its `Items` for the original mesh and material references. Collections
remain available after script variables are cleared, but are not saved to
document files.

## Local NuGet package source

On Windows, create the local package directory and register it in the current
user's global NuGet configuration using PowerShell:

```powershell
New-Item -ItemType Directory -Force -Path "C:\Development\BoonOrg\LocalPackages"
dotnet nuget add source "C:\Development\BoonOrg\LocalPackages" --name "LocalPackages" --configfile "$env:APPDATA\NuGet\NuGet.Config"
```

On macOS, use Terminal:

```sh
mkdir -p "$HOME/Development/BoonOrg/LocalPackages"
dotnet nuget add source "$HOME/Development/BoonOrg/LocalPackages" --name "LocalPackages" --configfile "$HOME/.nuget/NuGet/NuGet.Config"
```

Adjust the path if your repositories are elsewhere. Check existing sources with
`dotnet nuget list source` first; if this directory is already registered, do
not add it again.

## Build the BoonOrg.Bfcs package

These instructions assume `BoonOrg.Core`, `BoonOrg.BFCS.Addin`, and `BoonOrg`
are sibling directories under `C:\Development`. Install a .NET SDK capable of
building the net11.0 projects, and register the local package source above.

1. Open `BoonOrg.Core` in VS Code and run **Tasks: Run Task** >
   **repack BoonOrg.Core**. Select the target platform (`x64` or `arm64`).
   This builds the projects in `pack\BoonOrg.Core.Build.slnx` together; add
   new projects to that solution when they need to be built for the package.
2. Open `BoonOrg.BFCS.Addin` in VS Code and run **Tasks: Run Task** >
   **repack BoonOrg.Bfcs**, selecting the same platform. The task builds its
   BFCS projects and repacks the Mapack dependency before packing BFCS.

The package is written to `BoonOrg\LocalPackages\BoonOrg.Bfcs.x.y.z.nupkg`.
The repack tasks delete existing local packages of the same version before
recreating them. Both tasks build Debug packages.

## NuGet issues.

On my old Windows 10 PC, I ran into the following issue.

`dotnet restore .\pack\BoonOrg.Core.Build.slnx`

C:\Development\BoonOrg.Core\Surfaces\BoonOrg.Surfaces.Addin\BoonOrg.Surfaces.Addin.csproj : error NU1301: The local source 'C:\Program Files (x86)\Microsoft SDKs\NuGetPackages\' doesn't exist.

The repository's `NuGet.Config` disables the inherited **Microsoft Visual Studio
Offline Packages** source, whose directory may not exist. This applies only to
this repository and leaves other configured sources, including the local package
source above, unchanged. Run `dotnet nuget list source` from the repository to
check the effective sources, then retry the restore.