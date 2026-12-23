using System;
using System.IO;
using System.Linq;

using Autofac;
using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Geometry.Visualization;
using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Scripting;
using BoonOrg.Storage;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BoonOrg.Geometry.Logic.Tests
{
    [TestClass]
    public class TrimeshCollectionTests
    {
        private readonly IResolver m_resolver = TestResolver.Create();

        [TestMethod]
        public void ScriptCreatesCollectionAvailableAfterVariablesAreCleared()
        {
            var document = m_resolver.Resolve<IDocumentServer>().NewDocument();
            var mesh1 = AddMesh(document, "mesh1");
            var mesh2 = AddMesh(document, "mesh2");
            var messages = new Messages();
            var script = ReadScript(document, "call: AddTrimeshCollection(name = \"Horn Collection\", trimesh = [mesh1, mesh2]);");

            m_resolver.Resolve<IScriptCommandExecutor>().Execute(
                m_resolver.Resolve<ICommandExecuter>(), script, messages);

            Assert.IsNull(messages.Error);
            var collection = document.Get<ITrimeshCollections>().Get("Horn Collection");
            Assert.IsNotNull(collection);
            Assert.AreEqual(2, collection.Items.Count);
            Assert.AreSame(mesh1, collection.Items[0].Mesh);
            Assert.AreSame(mesh2, collection.Items[1].Mesh);
            Assert.IsNull(collection.Items[0].Material);
            Assert.AreSame(document.Get<IGeometryContainer>().Identification, mesh1.Identification.Parent);
        }

        [TestMethod]
        public void CollectionRetainsMaterialReferencesAfterContainerIsCleared()
        {
            var document = m_resolver.Resolve<IDocumentServer>().NewDocument();
            var mesh = AddMesh(document, "mesh1");
            var otherMesh = AddMesh(document, "mesh 2");
            var material = m_resolver.Resolve<IMaterial>();
            material.Identification.Rename("gold");
            mesh.Material = "gold";
            var otherMaterial = m_resolver.Resolve<IMaterial>();
            otherMaterial.Identification.Rename("silver");
            otherMesh.Material = "silver";
            var container = document.GetOrCreate<IIdentifiableContainer>();
            container.Add(material);
            container.Add(otherMaterial);

            Assert.IsTrue(ExecuteCall(container, "name = \"Horn Collection\", trimesh = [mesh1, \"mesh 2\"]"));
            container.Clear();

            var items = document.Get<ITrimeshCollections>().Get("Horn Collection").Items;
            Assert.AreSame(mesh, items[0].Mesh);
            Assert.AreSame(material, items[0].Material);
            Assert.AreSame(otherMesh, items[1].Mesh);
            Assert.AreSame(otherMaterial, items[1].Material);
        }

        [TestMethod]
        public void InvalidNamesAndMissingMeshesDoNotReplaceExistingCollection()
        {
            var document = m_resolver.Resolve<IDocumentServer>().NewDocument();
            AddMesh(document, "mesh1");
            var container = document.GetOrCreate<IIdentifiableContainer>();
            Assert.IsTrue(ExecuteCall(container, "name = group, trimesh = [mesh1]"));
            var original = document.Get<ITrimeshCollections>().Get("group");

            foreach (var parameters in new[]
            {
                "trimesh = [mesh1]",
                "name = \"\", trimesh = [mesh1]",
                "name = _, trimesh = [mesh1]",
                "name = group",
                "name = group, trimesh = []",
                "name = group, trimesh = [mesh1, missing]",
                "name = group, trimesh = [mesh1, ]"
            })
            {
                Assert.IsFalse(ExecuteCall(container, parameters), parameters);
                Assert.AreSame(original, document.Get<ITrimeshCollections>().Get("group"));
            }

            Assert.IsTrue(ExecuteCall(container, "name = group, trimesh = [mesh1]"));
            Assert.AreNotSame(original, document.Get<ITrimeshCollections>().Get("group"));
            Assert.AreEqual(1, document.Get<ITrimeshCollections>().Count);
            Assert.AreSame(document.Get<ITrimeshCollections>().Get("group"),
                document.Get<ITrimeshCollections>().Find("group"));
        }

        [TestMethod]
        public void MissingNamedMaterialFailsWithoutCreatingCollection()
        {
            var document = m_resolver.Resolve<IDocumentServer>().NewDocument();
            AddMesh(document, "mesh1").Material = "missing";
            var container = document.GetOrCreate<IIdentifiableContainer>();

            Assert.IsFalse(ExecuteCall(container, "name = group, trimesh = [mesh1]"));
            Assert.IsNull(document.Get<ITrimeshCollections>());
        }

        private ITrimesh AddMesh(IDocument document, string name)
        {
            var mesh = m_resolver.Resolve<ITrimesh>();
            mesh.Identification.Rename(name);
            document.Get<IGeometryContainer>().AddGeometry(mesh);
            return mesh;
        }

        private bool ExecuteCall(IIdentifiableContainer container, string text)
        {
            var call = m_resolver.Resolve<IFunctionCallRegistrar>().Get("AddTrimeshCollection").Single();
            var parser = m_resolver.Resolve<IParameterParser>();
            while (!string.IsNullOrEmpty(text))
            {
                Assert.IsTrue(parser.Parse(text, container, call.Parameters, out var remainder));
                text = remainder;
            }
            return call.Execute(container);
        }

        private IScriptCommandFile ReadScript(IDocument document, string text)
        {
            var path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, text);
                var reader = m_resolver.Resolve<IScriptCommandFileReader>();
                reader.Read(document, path);
                return reader.ScriptCommandFile;
            }
            finally
            {
                File.Delete(path);
            }
        }

        private sealed class Messages : IMessageHandler
        {
            public string Error { get; private set; }

            public void SendResult(string result) { }

            public void SendError(string error) => Error = error;
        }

        private sealed class TestResolver : IResolver, ITypeRegistrar
        {
            private readonly ContainerBuilder m_builder = new ContainerBuilder();
            private IContainer m_container;

            public static TestResolver Create()
            {
                var resolver = new TestResolver();
                resolver.m_builder.RegisterInstance<IResolver>(resolver);
                IModuleRegistration[] modules =
                [
                    new BoonOrg.Actions.Addin.ModuleRegistration(),
                    new BoonOrg.Commands.Addin.ModuleRegistration(),
                    new BoonOrg.Functions.Addin.ModuleRegistration(),
                    new BoonOrg.Identification.Addin.ModuleRegistration(),
                    new BoonOrg.Storage.Addin.ModuleRegistration(),
                    new BoonOrg.Scripting.Addin.ModuleRegistration(),
                    new BoonOrg.Geometry.Addin.ModuleRegistration()
                ];
                foreach (var module in modules)
                {
                    module.Register(resolver);
                }
                resolver.m_container = resolver.m_builder.Build();
                foreach (var module in modules)
                {
                    module.PostRegistration(resolver);
                }
                return resolver;
            }

            public T Resolve<T>() => m_container.Resolve<T>();
            public object Resolve(Type type) => m_container.Resolve(type);
            public bool TryResolve<T>(out T instance) where T : class => m_container.TryResolve(out instance);
            public bool TryResolve(Type type, out object instance) => m_container.TryResolve(type, out instance);
            public void RegisterType<T>() where T : class => m_builder.RegisterType<T>().As<T>();
            public void RegisterType<TConcrete, TInterface>() where TConcrete : class, TInterface =>
                m_builder.RegisterType<TConcrete>().As<TInterface>();
            public void RegisterTypeAsSingleton<TConcrete, TInterface>() where TConcrete : class, TInterface =>
                m_builder.RegisterType<TConcrete>().As<TInterface>().SingleInstance();
        }
    }
}
