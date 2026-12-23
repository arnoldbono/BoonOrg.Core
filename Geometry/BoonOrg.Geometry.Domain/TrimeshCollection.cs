// (c) 2026 Roland Boon

using System.Collections.Generic;
using System.Linq;

using BoonOrg.Geometry.Visualization;
using BoonOrg.Identification;
using BoonOrg.Identification.Domain;

namespace BoonOrg.Geometry.Domain
{
    public sealed class TrimeshCollection : GeometryItem, ITrimeshCollection
    {
        public TrimeshCollection(IIdentity identity, IEnumerable<(ITrimesh Mesh, IMaterial Material)> items)
            : base(identity)
        {
            Items = System.Array.AsReadOnly(items.ToArray());
        }

        public IReadOnlyList<(ITrimesh Mesh, IMaterial Material)> Items { get; }
    }

    internal sealed class TrimeshCollections : IdentifiableCollection<ITrimeshCollection>, ITrimeshCollections,
        IIdentifiableCollection<ITrimeshCollection>
    {
        public TrimeshCollections(IIdentity identity) : base(identity)
        {
        }

        public ITrimeshCollection Get(string name) =>
            this.FirstOrDefault(collection => NameEquals(collection.Identification.Name, name));

        ITrimeshCollection IIdentifiableCollection<ITrimeshCollection>.Find(string name) => Get(name);
    }
}
