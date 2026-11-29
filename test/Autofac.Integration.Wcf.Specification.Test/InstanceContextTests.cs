// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Core;
using Autofac.Util;

namespace Autofac.Integration.Wcf.Specification.Test;

public class InstanceContextTests
{
    private interface IExampleService
    {
        int Id
        {
            get;
        }
    }

    private class ExampleService : IExampleService
    {
        public int Id
        {
            get; set;
        }
    }

    private class WcfPerInstanceContextModule : Module
    {
        protected override void Load(ContainerBuilder builder)
            => builder.RegisterType<ExampleService>()
                .As<IExampleService>()
                .SingleInstance();
    }

    public class PerInstanceContextModuleAccessor : IPerInstanceContextModuleAccessor
    {
        public IEnumerable<IModule> Modules { get; set; } = null!;
    }

    private class DisposeTracker : Disposable
    {
        public bool IsDisposedPublic => IsDisposed;
    }

    [Fact]
    public void CurrentWithoutOperationContextReturnsNull()
    {
        Assert.Null(AutofacInstanceContext.Current);
    }

    [Fact]
    public void DisposeDisposesResolvedInstances()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DisposeTracker>();
        var container = builder.Build();

        var impData = new ServiceImplementationData()
        {
            ConstructorString = "TestService",
            ServiceTypeToHost = typeof(DisposeTracker),
            ImplementationResolver = l => l.Resolve<DisposeTracker>(),
        };

        var context = new AutofacInstanceContext(container);
        var disposable = (DisposeTracker)context.Resolve(impData);
        Assert.False(disposable.IsDisposedPublic);
        context.Dispose();
        Assert.True(disposable.IsDisposedPublic);
    }

    [Fact]
    public void DisposeDisposesInstancesResolvedFromRegistration()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DisposeTracker>();
        var container = builder.Build();
        container.ComponentRegistry.TryGetServiceRegistration(new TypedService(typeof(DisposeTracker)), out var registration);
        var context = new AutofacInstanceContext(container);
        var disposable = (DisposeTracker)context.ResolveComponent(
            new ResolveRequest(
                new TypedService(typeof(DisposeTracker)),
                registration,
                Enumerable.Empty<Parameter>()));
        Assert.False(disposable.IsDisposedPublic);
        context.Dispose();
        Assert.True(disposable.IsDisposedPublic);
    }

    [Fact]
    public void OperationLifetimeResolvesServicesFromPerInstanceContextModules()
    {
        var builder = new ContainerBuilder();
        var accessor = new PerInstanceContextModuleAccessor
        {
            Modules = new[] { new WcfPerInstanceContextModule() },
        };
        builder.RegisterInstance(accessor).As<IPerInstanceContextModuleAccessor>();
        var container = builder.Build();
        AutofacHostFactory.Features |= Features.InstancePerContextModules;
        var context = new AutofacInstanceContext(container);
        var service = context.OperationLifetime.Resolve<IExampleService>();
        Assert.NotNull(service);
    }
}
