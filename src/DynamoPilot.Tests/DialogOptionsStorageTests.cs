using System;
using DynamoPilot.Data;
using Xunit;

namespace DynamoPilot.Tests
{
    public class DialogOptionsStorageTests
    {
        [Fact]
        public void Capture_ReturnsOptionsUnchangedForInvalidNodeId()
        {
            var options = new object();
            Assert.Same(options, DialogOptionsStorage.Capture("not a guid", options));
            Assert.Null(DialogOptionsStorage.Get("not a guid"));
        }

        [Fact]
        public void Capture_NullRemovesStoredOptions()
        {
            var nodeId = Guid.NewGuid().ToString();
            var options = new object();

            Assert.Same(options, DialogOptionsStorage.Capture(nodeId, options));
            Assert.Null(DialogOptionsStorage.Capture(nodeId, null));
            Assert.Null(DialogOptionsStorage.Get(nodeId));
        }

        [Fact]
        public void Get_ReturnsNullForUnknownOrNonWrapperOptions()
        {
            var nodeId = Guid.NewGuid().ToString();
            Assert.Null(DialogOptionsStorage.Get(nodeId));

            var options = new object();
            DialogOptionsStorage.Capture(nodeId, options);
            Assert.Null(DialogOptionsStorage.Get(nodeId));
        }
    }
}
