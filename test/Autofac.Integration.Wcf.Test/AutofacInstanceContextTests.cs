// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Core;

namespace Autofac.Integration.Wcf.Test;

public class AutofacInstanceContextTests
{
    [Fact]
    public void Ctor_ModuleAccessorWithNullModules()
    {
        var builder = new ContainerBuilder();
        var accessor = new PerInstanceContextModuleAccessor();
        builder.RegisterInstance(accessor).As<IPerInstanceContextModuleAccessor>();
        var container = builder.Build();
        var context = new AutofacInstanceContext(container);
        Assert.NotNull(context);
    }

    [Fact]
    public void Ctor_NoModuleAccessorRegistered()
    {
        var builder = new ContainerBuilder();
        var container = builder.Build();
        var context = new AutofacInstanceContext(container);
        Assert.NotNull(context);
    }

    [Fact]
    public void Ctor_NullParentScope()
    {
        Assert.Throws<ArgumentNullException>(() => new AutofacInstanceContext(null!));
    }

    [Fact]
    public void Resolve_NullServiceImplementationData()
    {
        var context = new AutofacInstanceContext(new ContainerBuilder().Build());
        Assert.Throws<ArgumentNullException>(() => context.Resolve(null!));
    }

    public class PerInstanceContextModuleAccessor : IPerInstanceContextModuleAccessor
    {
        public IEnumerable<IModule> Modules { get; set; } = null!;
    }
}
