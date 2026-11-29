// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.ServiceModel;

namespace Autofac.Integration.Wcf.Specification.Test;

public class ServiceHostExtensionsTests
{
    internal interface IContractType
    {
    }

    internal class ServiceType : IContractType
    {
    }

    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single)]
    internal class SingletonServiceType : IContractType
    {
    }

    [Fact]
    public void AddDependencyInjectionBehavior_ContractTypeRegistered_ServiceBehaviorConfigured()
    {
        var builder = new ContainerBuilder();
        builder.Register(c => new ServiceType()).As<IContractType>();
        var container = builder.Build();

        var serviceHost = new ServiceHost(typeof(ServiceType));
        serviceHost.AddDependencyInjectionBehavior(typeof(IContractType), container);

        var serviceBehaviorCount = serviceHost.Description.Behaviors
            .OfType<AutofacDependencyInjectionServiceBehavior>()
            .Count();
        Assert.Equal(1, serviceBehaviorCount);
    }

    [Fact]
    public void AddDependencyInjectionBehavior_SingleInstanceContextMode_ServiceBehaviorIgnored()
    {
        var builder = new ContainerBuilder();
        builder.Register(c => new SingletonServiceType()).As<IContractType>();
        var container = builder.Build();

        var serviceHost = new ServiceHost(typeof(SingletonServiceType));
        serviceHost.AddDependencyInjectionBehavior(typeof(IContractType), container);

        var serviceBehaviorCount = serviceHost.Description.Behaviors
            .OfType<AutofacDependencyInjectionServiceBehavior>()
            .Count();
        Assert.Equal(0, serviceBehaviorCount);
    }

    [Fact]
    public void AddDependencyInjectionBehaviorWithGenericArgument_ContractTypeRegistered_ServiceBehaviorConfigured()
    {
        var builder = new ContainerBuilder();
        builder.Register(c => new ServiceType()).As<IContractType>();
        var container = builder.Build();

        var serviceHost = new ServiceHost(typeof(ServiceType));
        serviceHost.AddDependencyInjectionBehavior<IContractType>(container);

        var serviceBehaviorCount = serviceHost.Description.Behaviors
            .OfType<AutofacDependencyInjectionServiceBehavior>()
            .Count();
        Assert.Equal(1, serviceBehaviorCount);
    }
}
