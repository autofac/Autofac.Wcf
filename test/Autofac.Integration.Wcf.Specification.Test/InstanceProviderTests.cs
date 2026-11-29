// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.ServiceModel;
using Autofac.Core;
using Autofac.Util;

namespace Autofac.Integration.Wcf.Specification.Test;

public class InstanceProviderTests
{
    internal class BadService
    {
        public BadService(Disposable item) => throw new Exception("Boom!!!");
    }

    [Fact]
    public void GetInstanceDisposesLifetimeScopeWhenServiceConstructorThrows()
    {
        var builder = new ContainerBuilder();
        var released = false;
        builder.RegisterType<Disposable>().OnRelease(d => released = true);
        builder.RegisterType<BadService>();
        var container = builder.Build();
        var data = new ServiceImplementationData { ImplementationResolver = l => l.Resolve<BadService>() };
        var provider = new AutofacInstanceProvider(container, data);
        var context = new InstanceContext(new object());

        Assert.Throws<DependencyResolutionException>(() => provider.GetInstance(context));

        Assert.True(released);
    }
}
