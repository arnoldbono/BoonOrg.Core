// (c) 2026 Roland Boon

using System.Collections.Generic;

using BoonOrg.Geometry.Visualization;
using BoonOrg.Identification;

namespace BoonOrg.Geometry
{
    /// <summary>A named group of mesh and material references.</summary>
    public interface ITrimeshCollection : IIdentifiable
    {
        IReadOnlyList<(ITrimesh Mesh, IMaterial Material)> Items { get; }
    }

    /// <summary>Collections available in the active document.</summary>
    public interface ITrimeshCollections : IIdentifiableCollection<ITrimeshCollection>
    {
        ITrimeshCollection Get(string name);
    }
}
