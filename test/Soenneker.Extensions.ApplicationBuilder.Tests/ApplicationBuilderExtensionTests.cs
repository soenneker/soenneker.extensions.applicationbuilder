using System;
using Microsoft.Extensions.Configuration;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.ApplicationBuilder.Tests;

public sealed class ApplicationBuilderExtensionTests : UnitTest
{
    [Test]
    public void MissingOrDisabledPageDoesNotRequireAnEnvironment()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        ApplicationBuilderExtension.AddDeveloperExceptionPage(null!, config);
        config["DeveloperExceptionPage"] = " false ";
        ApplicationBuilderExtension.AddDeveloperExceptionPage(null!, config);
    }

    [Test]
    public void InvalidPageSettingStillThrows()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["DeveloperExceptionPage"] = "invalid";
        Assert.Throws<InvalidOperationException>(() => ApplicationBuilderExtension.AddDeveloperExceptionPage(null!, config));
    }
}
