using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Moq.Protected;
using Moq;
using Xunit;
using PostmanNet.Core.Services;
using PostmanNet.Core.Models;

namespace PostmanNet.Tests
{
    public class HttpServiceTests
    {
        [Fact]
        public async Task GetRequest_ReturnsExpectedStatus()
        {
            // Arrange
            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Content = new StringContent("{\"message\":\"ok\"}")
                })
                .Verifiable();

            var httpClient = new HttpClient(handlerMock.Object);
            var httpService = new HttpService(httpClient);

            var request = new Request { Method = "GET", Url = "https://example.com" };

            // Act
            var response = await httpService.SendRequestAsync(request);

            // Assert
            Assert.Equal(200, (int)response.StatusCode);
            handlerMock.Protected().Verify("SendAsync", Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>());
        }
    }
}
