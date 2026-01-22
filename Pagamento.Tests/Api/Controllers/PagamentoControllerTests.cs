using Pagamento.Api.Controllers;
using Pagamento.Api.Models;
using Pagamento.Application.Commands;
using Pagamento.Application.Common.Exceptions;
using Pagamento.Application.Queries;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using System.Globalization;
using System.Text;
using System.Linq;

namespace Pagamento.Tests.Api.Controllers;

public class PagamentoControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly Mock<ILogger<PagamentoController>> _loggerMock;
    private readonly PagamentoController _controller;

    public PagamentoControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _loggerMock = new Mock<ILogger<PagamentoController>>();
        _controller = new PagamentoController(_mediatorMock.Object, _loggerMock.Object);
    }

    // ✅ Normalização robusta (resolve "não" vs "não" no Linux do GitHub Actions)
    private static string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // FormD separa letras + marcas (til/acentos). Removemos as marcas NonSpacingMark.
        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var c in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return sb.ToString().ToLowerInvariant();
    }

    [Fact]
    public async Task ProcessCheckout_WithValidRequest_ShouldReturnCreatedResult()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 100.50m;
        var commandResult = new ProcessCheckoutCommandResult
        {
            PagamentoId = Guid.NewGuid(),
            PedidoId = pedidoId,
            QrCode = "https://qr-code-url.com",
            PreferenceId = "pref_123",
            Status = "Pending",
            TotalAmount = amount,
            ProcessedAt = DateTime.UtcNow
        };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ProcessCheckoutCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(commandResult);

        // Act
        var result = await _controller.ProcessCheckout(pedidoId, amount);

        // Assert
        result.Should().BeOfType<CreatedAtActionResult>();
        var createdAtResult = result as CreatedAtActionResult;
        createdAtResult!.ActionName.Should().Be(nameof(_controller.GetPagamentoStatus));
        createdAtResult.RouteValues!["pedidoId"].Should().Be(pedidoId);
        createdAtResult.Value.Should().Be(commandResult);
    }

    [Fact]
    public async Task ProcessCheckout_WithZeroAmount_ShouldReturnBadRequest()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 0m;

        // Act
        var result = await _controller.ProcessCheckout(pedidoId, amount);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = result as BadRequestObjectResult;
        badRequest!.Value.Should().BeOfType<ErrorResponse>();
        var errorResponse = badRequest.Value as ErrorResponse;
        errorResponse!.Errors.Should().Contain("O valor do pedido deve ser maior que zero");
    }

    [Fact]
    public async Task ProcessCheckout_WithNegativeAmount_ShouldReturnBadRequest()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = -10m;

        // Act
        var result = await _controller.ProcessCheckout(pedidoId, amount);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ProcessCheckout_WithNotFoundException_ShouldReturnNotFound()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 100.50m;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ProcessCheckoutCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotFoundException("pedido not found"));

        // Act
        var result = await _controller.ProcessCheckout(pedidoId, amount);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = result as NotFoundObjectResult;
        notFound!.Value.Should().BeOfType<ErrorResponse>();
    }

    [Fact]
    public async Task ProcessCheckout_WithValidationException_ShouldReturnBadRequest()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 100.50m;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ProcessCheckoutCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Validation failed"));

        // Act
        var result = await _controller.ProcessCheckout(pedidoId, amount);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ProcessCheckout_WithGenericException_ShouldReturnStatusCode500()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 100.50m;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ProcessCheckoutCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Internal error"));

        // Act
        var result = await _controller.ProcessCheckout(pedidoId, amount);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task ConfirmPagamento_WithValidRequest_ShouldReturnOkResult()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var commandResult = new ConfirmPagamentoCommandResult
        {
            PagamentoId = Guid.NewGuid(),
            PedidoId = pedidoId,
            PagamentoConfirmed = true
        };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ConfirmPagamentoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(commandResult);

        // Act
        var result = await _controller.ConfirmPagamento(
            pedidoId,
            "pref_123",
            "Pagamento_456"
        );

        // Assert
        result.Should().BeOfType<OkObjectResult>();

        var okResult = result as OkObjectResult;
        okResult!.Value.Should().Be(commandResult);
    }

    [Fact]
    public async Task ConfirmPagamento_WithUnconfirmedPagamento_ShouldReturnOkResult()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var commandResult = new ConfirmPagamentoCommandResult
        {
            PagamentoId = Guid.NewGuid(),
            PedidoId = pedidoId,
            PagamentoConfirmed = false
        };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ConfirmPagamentoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(commandResult);

        // Act
        var result = await _controller.ConfirmPagamento(pedidoId);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task ConfirmPagamento_WithNotFoundException_ShouldReturnNotFound()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ConfirmPagamentoCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotFoundException("Pagamento not found"));

        // Act
        var result = await _controller.ConfirmPagamento(pedidoId);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task ConfirmPagamento_WithValidationException_ShouldReturnBadRequest()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ConfirmPagamentoCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Validation failed"));

        // Act
        var result = await _controller.ConfirmPagamento(pedidoId);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task ConfirmPagamento_WithGenericException_ShouldReturnStatusCode500()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ConfirmPagamentoCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Internal error"));

        // Act
        var result = await _controller.ConfirmPagamento(pedidoId);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetPagamentoStatus_WithExistingPagamento_ShouldReturnOkResult()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var queryResult = new GetPagamentoStatusQueryResult
        {
            Success = true,
            PagamentoId = Guid.NewGuid(),
            PedidoId = pedidoId,
            Status = "Approved"
        };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetPagamentoStatusQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(queryResult);

        // Act
        var result = await _controller.GetPagamentoStatus(pedidoId);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().Be(queryResult);
    }

    [Fact]
    public async Task GetPagamentoStatus_WithNonExistentPagamento_ShouldReturnNotFound()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var queryResult = new GetPagamentoStatusQueryResult
        {
            Success = false,
            Error = "Pagamento not found"
        };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetPagamentoStatusQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(queryResult);

        // Act
        var result = await _controller.GetPagamentoStatus(pedidoId);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = result as NotFoundObjectResult;
        notFound!.Value.Should().BeOfType<ErrorResponse>();
    }

    [Fact]
    public async Task GetPagamentoStatus_WithGenericException_ShouldReturnStatusCode500()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetPagamentoStatusQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Internal error"));

        // Act
        var result = await _controller.GetPagamentoStatus(pedidoId);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetPagamentoStatus_WhenErrorIsNull_ShouldReturnDefaultMessage()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var queryResult = new GetPagamentoStatusQueryResult
        {
            Success = false,
            Error = null
        };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetPagamentoStatusQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(queryResult);

        // Act
        var result = await _controller.GetPagamentoStatus(pedidoId);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var error = notFound.Value.Should().BeOfType<ErrorResponse>().Subject;

        // ✅ Normaliza pra não quebrar com "não" virando "não" no runner Linux
        var normalizedErrors = error.Errors.Select(Normalize).ToList();
        normalizedErrors.Should().Contain(e => e.Contains("pagamento nao encontrado"));
    }
}
