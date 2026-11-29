// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.ServiceModel;

namespace Autofac.Integration.Wcf.Test;

public class ServiceHostExtensionsTests
{
    [Fact]
    public void AddDependencyInjectionBehavior_ContractTypeNotRegistered()
    {
        var serviceHost = new ServiceHost(typeof(ServiceType));
        var contractType = typeof(IContractType);
        var exception = Assert.Throws<ArgumentException>(
            () => serviceHost.AddDependencyInjectionBehavior(contractType, new ContainerBuilder().Build()));
        Assert.Equal("contractType", exception.ParamName);
        var message = string.Format(ServiceHostExtensionsResources.ContractTypeNotRegistered, contractType.FullName);
        Assert.Contains(message, exception.Message);
    }

    [Fact]
    public void AddDependencyInjectionBehavior_NullContainer()
    {
        var serviceHost = new ServiceHost(typeof(ServiceType));
        var exception = Assert.Throws<ArgumentNullException>(
            () => serviceHost.AddDependencyInjectionBehavior(typeof(IContractType), null!));
        Assert.Equal("container", exception.ParamName);
    }

    [Fact]
    public void AddDependencyInjectionBehavior_NullContractType()
    {
        var serviceHost = new ServiceHost(typeof(ServiceType));
        var exception = Assert.Throws<ArgumentNullException>(
            () => serviceHost.AddDependencyInjectionBehavior(null!, new ContainerBuilder().Build()));
        Assert.Equal("contractType", exception.ParamName);
    }

    [Fact]
    public void AddDependencyInjectionBehavior_NullParameters()
    {
        var serviceHost = new ServiceHost(typeof(ServiceType));
        var exception = Assert.Throws<ArgumentNullException>(
            () => serviceHost.AddDependencyInjectionBehavior(typeof(IContractType), new ContainerBuilder().Build(), null!));
        Assert.Equal("parameters", exception.ParamName);
    }

    internal interface IContractType
    {
    }

    internal class ServiceType : IContractType
    {
    }
}
