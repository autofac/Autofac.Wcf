// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Core;

namespace Autofac.Integration.Wcf.Test;

public class AutofacInstanceContextFixture
{
    [Fact]
    public void Ctor_RequiresParentScope()
    {
        Assert.Throws<ArgumentNullException>(() => new AutofacInstanceContext(null!));
    }

    [Fact]
    public void Resolve_RequiresServiceImplementationData()
    {
        var context = new AutofacInstanceContext(new ContainerBuilder().Build());
        Assert.Throws<ArgumentNullException>(() => context.Resolve(null!));
    }

    [Fact]
    public void Resolve_InstanceContextModulesRegistrationHandlesNullModules()
    {
        var builder = new ContainerBuilder();
        var accessor = new PerInstanceContextModuleAccessor();
        builder.RegisterInstance(accessor).As<IPerInstanceContextModuleAccessor>();
        var container = builder.Build();
        var context = new AutofacInstanceContext(container);
        Assert.NotNull(context);
    }

    [Fact]
    public void Resolve_InstanceContextRegisteredModulesHandlesResolveOptionalNull()
    {
        var builder = new ContainerBuilder();
        var container = builder.Build();
        var context = new AutofacInstanceContext(container);
        Assert.NotNull(context);
    }

    public class PerInstanceContextModuleAccessor : IPerInstanceContextModuleAccessor
    {
        public IEnumerable<IModule> Modules { get; set; } = null!;
    }
}
