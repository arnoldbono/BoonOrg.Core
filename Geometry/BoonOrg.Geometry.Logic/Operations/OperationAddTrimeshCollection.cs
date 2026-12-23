// (c) 2026 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry.Domain;
using BoonOrg.Geometry.Visualization;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace BoonOrg.Geometry.Logic.Operations
{
    internal sealed class OperationAddTrimeshCollection : Operation
    {
        private readonly IDocumentServer m_documentServer;
        private readonly Func<IIdentity> m_identityFunc;

        public OperationAddTrimeshCollection(IParameterCollection parameters,
            IDocumentServer documentServer, Func<IIdentity> identityFunc) : base(parameters)
        {
            m_documentServer = documentServer;
            m_identityFunc = identityFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (container == null || m_documentServer.Document is not IDocument document ||
                !Parameters.GetString("name", out var nameText) ||
                !TryGetName(nameText, out var name) ||
                !Parameters.GetString("trimesh", out var meshText) ||
                !TryGetMeshNames(meshText, out var meshNames))
            {
                return false;
            }

            var geometry = document.Get<IGeometryContainer>();
            var items = new List<(ITrimesh Mesh, IMaterial Material)>();
            foreach (var meshName in meshNames)
            {
                var mesh = geometry?.Get(meshName) as ITrimesh ?? container.FindByName<ITrimesh>(meshName);
                if (mesh == null)
                {
                    return false;
                }

                IMaterial material = null;
                if (!string.IsNullOrWhiteSpace(mesh.Material))
                {
                    material = container.FindByName<IMaterial>(mesh.Material);
                    if (material == null)
                    {
                        return false;
                    }
                }

                items.Add((mesh, material));
            }

            var collection = new TrimeshCollection(m_identityFunc(), items);
            collection.Identification.Rename(name);
            if (string.IsNullOrWhiteSpace(collection.Identification.Name))
            {
                return false;
            }
            var collections = document.GetOrCreate<ITrimeshCollections>();
            var existing = collections.Get(name);
            if (existing != null)
            {
                collections.Remove(existing);
            }
            collections.Add(collection);
            return true;
        }

        private static bool TryGetMeshNames(string text, out List<string> names)
        {
            names = new List<string>();
            text = text.Trim();
            if (text.Length < 2 || text[0] != '[' || text[text.Length - 1] != ']')
            {
                return false;
            }

            foreach (var item in text.Substring(1, text.Length - 2).Split(','))
            {
                if (!TryGetName(item, out var name))
                {
                    return false;
                }
                names.Add(name);
            }
            return true;
        }

        private static bool TryGetName(string text, out string name)
        {
            name = text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            if (name[0] == '"' || name[0] == '\'')
            {
                if (name.Length < 2 || name[name.Length - 1] != name[0])
                {
                    return false;
                }
                name = name.Substring(1, name.Length - 2).Trim();
                if (name.Contains('"') || name.Contains('\''))
                {
                    return false;
                }
            }
            else if (name.Contains('"') || name.Contains('\''))
            {
                return false;
            }
            return !string.IsNullOrWhiteSpace(name);
        }
    }
}
