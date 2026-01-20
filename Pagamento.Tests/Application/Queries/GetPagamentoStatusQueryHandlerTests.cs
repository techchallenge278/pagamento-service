using Pagamento.Application.Queries;
using Pagamento.Domain.Entities;
using Pagamento.Domain.Repositories;
using Pagamento.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;

namespace Pagamento.Tests.Application.Queries;

public class GetPagamentoStatusQueryHandlerTests
{
    private readonly Mock<IPagamentoRepository> _pagamentoRepositoryMock;
    private readonly GetPagamentoStatusQueryHandler _handler;

    public GetPagamentoStatusQueryHandlerTests()
    {
        _pagamentoRepositoryMock = new Mock<IPagamentoRepository>();
        _handler = new GetPagamentoStatusQueryHandler(
            _pagamentoRepositoryMock.Object,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<GetPagamentoStatusQueryHandler>.Instance);
    }

    [Fact]
    public async Task Handle_WithExistingPagamento_ShouldReturnPagamentoStatus()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var pagamentoId = Guid.NewGuid();
        var query = new GetPagamentoStatusQuery { PedidoId = pedidoId };

        var pagamento = PagamentoEntity.Create(pedidoId, 100.50m);
        pagamento.SetQrCode("https://qr-code.com");
        pagamento.SetPreferenceId("pref_123456");

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagamento);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.PedidoId.Should().Be(pedidoId);
        result.PagamentoId.Should().Be(pagamento.Id);
        result.Status.Should().Be(PagamentoStatus.Pending.ToString());
        result.Amount.Should().Be(100.50m);
        result.QrCode.Should().Be("https://qr-code.com");
        result.PreferenceId.Should().Be("pref_123456");
    }

    [Fact]
    public async Task Handle_WithNonExistentPagamento_ShouldReturnError()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var query = new GetPagamentoStatusQuery { PedidoId = pedidoId };

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagamentoEntity?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Error.Should().Contain($"Pagamento não encontrado para o pedido {pedidoId}");
        result.PedidoId.Should().Be(pedidoId);
    }

    [Fact]
    public async Task Handle_WithApprovedPagamento_ShouldReturnApprovedStatus()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var query = new GetPagamentoStatusQuery { PedidoId = pedidoId };

        var pagamento = PagamentoEntity.Create(pedidoId, 100.50m);
        pagamento.Confirm(Guid.NewGuid().ToString());

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagamento);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Status.Should().Be(PagamentoStatus.Approved.ToString());
        result.PaidAt.Should().NotBeNull();
    }
}
