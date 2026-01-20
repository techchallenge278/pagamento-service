using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using Pagamento.Infrastructure.Service;
using System.Net;
using System.Text;
using Xunit;

namespace Pagamento.Tests.Infrastructure.Services;

public class MercadoPagoPagamentoServiceTests
{
    private static IConfiguration BuildConfig(string? accessToken = "TEST_TOKEN")
    {
        var dict = new Dictionary<string, string?>
        {
            ["MercadoPago:AccessToken"] = accessToken,
            ["MercadoPago:BaseUrl"] = "https://api.mercadopago.com/",
            ["MercadoPago:NotificationUrl"] = "http://localhost/webhook",
            ["MercadoPago:CallbackUrls:Success"] = "http://localhost/success",
            ["MercadoPago:CallbackUrls:Failure"] = "http://localhost/failure",
            ["MercadoPago:CallbackUrls:Pending"] = "http://localhost/pending",
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(dict!)
            .Build();
    }

    /* ============================
       GenerateQrCodeAsync
       ============================ */

    [Fact]
    public async Task GenerateQrCodeAsync_WithSuccessResponse_ShouldReturnSandboxQr()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(r => r.Method == HttpMethod.Post),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.Created,
                Content = new StringContent(
                    "{\"Id\":\"pref_123\",\"InitPoint\":\"https://mp/init\",\"SandboxInitPoint\":\"https://mp/sandbox\"}",
                    Encoding.UTF8,
                    "application/json")
            });

        var service = new MercadoPagoPagamentoService(
            new HttpClient(handler.Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        var (qr, prefId) = await service.GenerateQrCodeAsync(Guid.NewGuid(), 10m);

        qr.Should().Be("https://mp/sandbox");
        prefId.Should().Be("pref_123");
    }

    [Fact]
    public async Task GenerateQrCodeAsync_WithInitPointOnly_ShouldReturnInitPoint()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.Created,
                Content = new StringContent(
                    "{\"Id\":\"pref_456\",\"InitPoint\":\"https://mp/init-only\"}",
                    Encoding.UTF8,
                    "application/json")
            });

        var service = new MercadoPagoPagamentoService(
            new HttpClient(handler.Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        var (qr, prefId) = await service.GenerateQrCodeAsync(Guid.NewGuid(), 10m);

        qr.Should().Be("https://mp/init-only");
        prefId.Should().Be("pref_456");
    }

    // 🔥 FECHA CONDITION DO ?? ??
    [Fact]
    public async Task GenerateQrCodeAsync_WithoutInitPointAndSandbox_ShouldReturnEmptyQr()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.Created,
                Content = new StringContent(
                    "{\"Id\":\"pref_999\"}",
                    Encoding.UTF8,
                    "application/json")
            });

        var service = new MercadoPagoPagamentoService(
            new HttpClient(handler.Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        var (qr, prefId) = await service.GenerateQrCodeAsync(Guid.NewGuid(), 10m);

        qr.Should().Be(string.Empty);
        prefId.Should().Be("pref_999");
    }

    [Fact]
    public async Task GenerateQrCodeAsync_WithoutAccessToken_ShouldThrow()
    {
        var service = new MercadoPagoPagamentoService(
            new HttpClient(new Mock<HttpMessageHandler>().Object),
            BuildConfig(accessToken: null),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        var act = async () => await service.GenerateQrCodeAsync(Guid.NewGuid(), 10m);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    /* ============================
       VerifyPagamentoAsync
       ============================ */

    [Fact]
    public async Task VerifyPagamentoAsync_WithApproved_ShouldReturnTrue()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(
                    "{\"Results\":[{\"Id\":1,\"Status\":\"approved\"}]}",
                    Encoding.UTF8,
                    "application/json")
            });

        var service = new MercadoPagoPagamentoService(
            new HttpClient(handler.Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        (await service.VerifyPagamentoAsync("pref")).Should().BeTrue();
    }

    [Fact]
    public async Task VerifyPagamentoAsync_WithAuthorized_ShouldReturnTrue()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(
                    "{\"Results\":[{\"Id\":1,\"Status\":\"authorized\"}]}",
                    Encoding.UTF8,
                    "application/json")
            });

        var service = new MercadoPagoPagamentoService(
            new HttpClient(handler.Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        (await service.VerifyPagamentoAsync("pref")).Should().BeTrue();
    }

    [Fact]
    public async Task VerifyPagamentoAsync_WithResultsNull_ShouldReturnFalse()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("{\"Results\":null}", Encoding.UTF8, "application/json")
            });

        var service = new MercadoPagoPagamentoService(
            new HttpClient(handler.Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        (await service.VerifyPagamentoAsync("pref")).Should().BeFalse();
    }

    /* ============================
       ProcessWebhook
       ============================ */

    [Fact]
    public void ProcessWebhook_WithPaymentApproved_ShouldReturnTrue()
    {
        var service = new MercadoPagoPagamentoService(
            new HttpClient(new Mock<HttpMessageHandler>().Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        var json = "{\"Action\":\"payment.updated\",\"Data\":{\"Id\":999}}";

        var ok = service.ProcessWebhook(json, out var tx, out _);

        ok.Should().BeTrue();
        tx.Should().Be("999");
    }

    [Fact]
    public void ProcessWebhook_WithActionButNoId_ShouldReturnFalse()
    {
        var service = new MercadoPagoPagamentoService(
            new HttpClient(new Mock<HttpMessageHandler>().Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        var json = "{\"Action\":\"payment.updated\",\"Data\":{}}";

        service.ProcessWebhook(json, out _, out var msg).Should().BeFalse();
        msg.Should().Be("Pagamento não foi aprovado");
    }

    // 🔥 FECHA CONDITION isPaymentEvent=false AND hasId=false
    [Fact]
    public void ProcessWebhook_WithNoActionAndNoId_ShouldReturnFalse()
    {
        var service = new MercadoPagoPagamentoService(
            new HttpClient(new Mock<HttpMessageHandler>().Object),
            BuildConfig(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<MercadoPagoPagamentoService>.Instance);

        var json = "{}";

        service.ProcessWebhook(json, out _, out var msg).Should().BeFalse();
        msg.Should().Be("Pagamento não foi aprovado");
    }
}
