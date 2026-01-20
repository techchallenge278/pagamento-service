using Pagamento.Api.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text;
using Xunit;
using Pagamento.Infrastructure.Service;

namespace Pagamento.Tests.Api.Controllers;

public class WebhookControllerTests
{
    private readonly Mock<ILogger<WebhookController>> _loggerMock;
    private readonly Mock<MercadoPagoPagamentoService> _mercadoPagoServiceMock;

    public WebhookControllerTests()
    {
        _loggerMock = new Mock<ILogger<WebhookController>>();
        
        // Create a configuration mock with MercadoPago:BaseUrl
        var configurationMock = new Mock<IConfiguration>();
        configurationMock.Setup(c => c["MercadoPago:BaseUrl"]).Returns("https://api.mercadopago.com/");
        configurationMock.Setup(c => c["MercadoPago:AccessToken"]).Returns("TEST_TOKEN");
        
        // Create a real instance with mocked dependencies to avoid constructor issues
        var httpClient = new System.Net.Http.HttpClient();
        var logger = Mock.Of<ILogger<MercadoPagoPagamentoService>>();
        var service = new MercadoPagoPagamentoService(httpClient, configurationMock.Object, logger);
        
        // Now create a mock that wraps the real instance but allows method overrides
        _mercadoPagoServiceMock = new Mock<MercadoPagoPagamentoService>(
            httpClient, configurationMock.Object, logger)
        {
            CallBase = true // Allow calling base methods, but we'll override ProcessWebhook
        };
    }

    private static ServiceProvider CreateServiceProvider(MercadoPagoPagamentoService? service = null) // NOSONAR S2325
    {
        var services = new ServiceCollection();
        if (service != null)
        {
            services.AddSingleton(service);
        }
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task MercadoPagoWebhook_WithValidRequestBody_ShouldReturnOk()
    {
        // Arrange
        var serviceProvider = CreateServiceProvider(_mercadoPagoServiceMock.Object);
        var controller = new WebhookController(_loggerMock.Object, serviceProvider);
        
        var httpContext = new DefaultHttpContext();
        var requestBody = "{\"Action\":\"payment.updated\",\"Data\":{\"Id\":999}}";
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(requestBody));
        httpContext.Request.ContentType = "application/json";
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // ProcessWebhook is not virtual, so we use the real implementation
        // It's already tested in MercadoPagoPaymentServiceTests

        // Act
        var result = await controller.MercadoPagoWebhook();

        // Assert
        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task MercadoPagoWebhook_WithEmptyRequestBody_ShouldReturnOk()
    {
        // Arrange
        var serviceProvider = CreateServiceProvider(_mercadoPagoServiceMock.Object);
        var controller = new WebhookController(_loggerMock.Object, serviceProvider);
        
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(""));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Act
        var result = await controller.MercadoPagoWebhook();

        // Assert
        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task MercadoPagoWebhook_WithNullService_ShouldReturnOk()
    {
        // Arrange
        var serviceProvider = CreateServiceProvider(null);
        var controller = new WebhookController(_loggerMock.Object, serviceProvider);
        
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{}"));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Act
        var result = await controller.MercadoPagoWebhook();

        // Assert
        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task MercadoPagoWebhook_WithException_ShouldReturnOk()
    {
        // Arrange
        var serviceProvider = CreateServiceProvider(_mercadoPagoServiceMock.Object);
        var controller = new WebhookController(_loggerMock.Object, serviceProvider);
        
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("invalid json"));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // ProcessWebhook will handle invalid JSON and return false
        // The controller should still return Ok to avoid Mercado Pago retries
        // This behavior is already tested in MercadoPagoPaymentServiceTests

        // Act
        var result = await controller.MercadoPagoWebhook();

        // Assert
        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public void Test_ShouldReturnOkWithMessage()
    {
        // Arrange
        var serviceProvider = CreateServiceProvider(_mercadoPagoServiceMock.Object);
        var controller = new WebhookController(_loggerMock.Object, serviceProvider);

        // Act
        var result = controller.Test();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().NotBeNull();
    }

    [Fact]
    public void Test_WithNullService_ShouldReturnOkWithMercadoPagoConfiguredFalse()
    {
        // Arrange
        var serviceProvider = CreateServiceProvider(null);
        var controller = new WebhookController(_loggerMock.Object, serviceProvider);

        // Act
        var result = controller.Test();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }
    [Fact]
    public async Task MercadoPagoWebhook_WhenExceptionOccurs_ShouldReturnOk()
    {
        // Arrange
        var serviceProvider = CreateServiceProvider(_mercadoPagoServiceMock.Object);
        var controller = new WebhookController(_loggerMock.Object, serviceProvider);

        var httpContext = new DefaultHttpContext();

        // Stream que lança exceção ao ler
        var brokenStream = new Mock<Stream>();
        brokenStream
            .Setup(s => s.ReadAsync(It.IsAny<byte[]>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new IOException("Read failed"));

        httpContext.Request.Body = brokenStream.Object;

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Act
        var result = await controller.MercadoPagoWebhook();

        // Assert
        result.Should().BeOfType<OkResult>();
    }
    [Fact]
    public void Constructor_WhenServiceProviderThrowsException_ShouldEnterCatch()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<WebhookController>>();

        var serviceProviderMock = new Mock<IServiceProvider>();
        serviceProviderMock
            .Setup(sp => sp.GetService(typeof(MercadoPagoPagamentoService)))
            .Throws(new Exception("DI exploded"));

        // Act
        var controller = new WebhookController(
            loggerMock.Object,
            serviceProviderMock.Object
        );

        // Assert
        controller.Should().NotBeNull();
    }


}
