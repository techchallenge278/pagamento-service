using Pagamento.Application.Services;
using Pagamento.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Net;
using System.Text;

namespace Pagamento.Tests.Infrastructure.Services;

public class PedidoServiceClientTests
{
    [Fact]
    public async Task UpdatePedidoStatusAsync_WithValidRequest_ShouldReturnTrue()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var status = "Paid";

        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };

        var handler = new MockHttpMessageHandler(httpResponse);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://order-service.example.com")
        };

        var configuration = new Mock<IConfiguration>();
        configuration.Setup(x => x["Services:Pedido:BaseUrl"])
            .Returns("https://order-service.example.com");

        var client = new PedidoServiceClient(
            httpClient,
            configuration.Object,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<PedidoServiceClient>.Instance);

        // Act
        var result = await client.UpdatePedidoStatusAsync(orderId, status);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task UpdatePedidoStatusAsync_WithErrorResponse_ShouldReturnFalse()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var status = "Paid";

        var httpResponse = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent("Error message", Encoding.UTF8, "application/json")
        };

        var handler = new MockHttpMessageHandler(httpResponse);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://order-service.example.com")
        };

        var configuration = new Mock<IConfiguration>();
        configuration.Setup(x => x["Services:Pedido:BaseUrl"])
            .Returns("https://order-service.example.com");

        var client = new PedidoServiceClient(
            httpClient,
            configuration.Object,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<PedidoServiceClient>.Instance);

        // Act
        var result = await client.UpdatePedidoStatusAsync(orderId, status);

        // Assert
        result.Should().BeFalse();
    }
}

// Helper class to mock HttpMessageHandler
public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpResponseMessage _response;

    public MockHttpMessageHandler(HttpResponseMessage response)
    {
        _response = response;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(_response);
    }
}

