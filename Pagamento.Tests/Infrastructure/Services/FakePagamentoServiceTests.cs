using FluentAssertions;
using Moq;
using Pagamento.Infrastructure.Service;

namespace Pagamento.Tests.Infrastructure.Services;

public class FakePagamentoServiceTests
{
    private readonly FakePagamentoService _service;

    public FakePagamentoServiceTests()
    {
        _service = new FakePagamentoService(
            Microsoft.Extensions.Logging.Abstractions.NullLogger<FakePagamentoService>.Instance);
    }

    [Fact]
    public async Task GenerateQrCodeAsync_ShouldReturnQrCodeAndPreferenceId()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var amount = 100.50m;

        // Act
        var (qrCode, preferenceId) = await _service.GenerateQrCodeAsync(orderId, amount);

        // Assert
        qrCode.Should().NotBeNullOrEmpty();
        preferenceId.Should().NotBeNullOrEmpty();
        preferenceId.Should().StartWith("FAKE-");
        qrCode.Should().Contain("mercadopago.com.br");
    }

    [Fact]
    public async Task VerifyPagamentoAsync_WithValidPreferenceId_ShouldReturnBoolean()
    {
        // Arrange
        var preferenceId = "FAKE-123456";

        // Act
        var result = await _service.VerifyPagamentoAsync(preferenceId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task VerifyPagamentoAsync_WithEmptyPreferenceId_ShouldReturnFalse()
    {
        // Arrange
        var preferenceId = "";

        // Act
        var result = await _service.VerifyPagamentoAsync(preferenceId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task VerifyPagamentoAsync_WithNullPreferenceId_ShouldReturnFalse()
    {
        // Arrange
        string? preferenceId = null;

        // Act
        var result = await _service.VerifyPagamentoAsync(preferenceId!);

        // Assert
        result.Should().BeFalse();
    }
}

