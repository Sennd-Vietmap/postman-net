using System;
using Xunit;
using Moq;
using PostmanNet.Core.Services;
using PostmanNet.Core.Models;

namespace PostmanNet.Tests
{
    public class VariableResolverTests
    {
        [Fact]
        public void Resolve_SimpleVariable_ReturnsValue()
        {
            var dataServiceMock = new Mock<IDataService>();
            var resolver = new VariableResolver(dataServiceMock.Object);
            // Assume we set a global variable via the resolver
            resolver.SetGlobalVariable("myVar", "testValue");
            var result = resolver.GetVariable("myVar");
            Assert.Equal("testValue", result);
        }

        [Fact]
        public void Resolve_EnvironmentOverridesGlobal()
        {
            var dataServiceMock = new Mock<IDataService>();
            var resolver = new VariableResolver(dataServiceMock.Object);
            // Set global and environment variables
            resolver.SetGlobalVariable("var", "global");
            resolver.SetEnvironmentVariable("var", "env");
            var result = resolver.GetVariable("var");
            // Environment should take precedence
            Assert.Equal("env", result);
        }
    }
}
