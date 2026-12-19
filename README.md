# BoonOrg.Core

BoonOrg.Core is the meta package for BoonOrg based applications.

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

The package is written to `BoonOrg\LocalPackages\BoonOrg.Bfcs.1.7.0.nupkg`.
The repack tasks delete existing local packages of the same version before
recreating them. Both tasks build Debug packages.