using System.Collections.Generic;
using Xunit;
using Sprint1.Services;
using Microsoft.Extensions.Configuration;

namespace Tests
{
    public class MlServiceTests
    {
        [Fact]
        public void Predict_ReturnsExpectedLinearValue()
        {
            var inMemory = new Dictionary<string, string?>
            {
                { "ML:ModelPath", "ml-model.zip" }
            };
            var config = new ConfigurationBuilder().AddInMemoryCollection(inMemory).Build();
            var svc = new MlService(config);

            var result = svc.Predict(2.0f);

            Assert.Equal(5.0f, result, 3); // 2 * 1.5 + 2 = 5
        }
    }
}
