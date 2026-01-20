using Pagamento.Domain.Entities;
using Pagamento.Domain.Repositories;
using Pagamento.Domain.ValueObjects;
using Pagamento.Infrastructure.Data;
using Pagamento.Infrastructure;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;

namespace Pagamento.Tests.Infrastructure.Repositories;

public class PagamentoRepositoryTests : IDisposable
{
    private readonly PagamentoDbContext _context;
    private readonly PagamentoRepository _repository;

    public PagamentoRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<PagamentoDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PagamentoDbContext(options);
        _repository = new PagamentoRepository(_context);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingPagamento_ShouldReturnPagamento()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(pagamento.Id, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(pagamento.Id);
        result.PedidoId.Should().Be(orderId);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentPagamento_ShouldReturnNull()
    {
        // Arrange
        var pagamentoId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(pagamentoId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByPedidoIdAsync_WithExistingPagamento_ShouldReturnPagamento()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByPedidoIdAsync(orderId, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.PedidoId.Should().Be(orderId);
    }

    [Fact]
    public async Task GetByPreferenceIdAsync_WithExistingPagamento_ShouldReturnPagamento()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var preferenceId = "pref_123456";
        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        pagamento.SetPreferenceId(preferenceId);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByPreferenceIdAsync(preferenceId, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.PreferenceId.Should().Be(preferenceId);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddPagamento()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var pagamento = PagamentoEntity.Create(orderId, 100.50m);

        // Act
        var result = await _repository.CreateAsync(pagamento, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        var savedPagamento = await _context.Pagamentos.FindAsync(pagamento.Id);
        savedPagamento.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdatePagamento()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        pagamento.Confirm(Guid.NewGuid().ToString());
        await _repository.UpdateAsync(pagamento, CancellationToken.None);

        // Assert
        var updatedPagamento = await _context.Pagamentos.FindAsync(pagamento.Id);
        updatedPagamento!.Status.Should().Be(PagamentoStatus.Approved);
    }

    [Fact]
    public async Task GetByStatusAsync_WithExistingPagamentos_ShouldReturnFilteredPagamentos()
    {
        // Arrange
        var orderId1 = Guid.NewGuid();
        var orderId2 = Guid.NewGuid();
        var pagamento1 = PagamentoEntity.Create(orderId1, 100.50m);
        pagamento1.Confirm(Guid.NewGuid().ToString());
        var pagamento2 = PagamentoEntity.Create(orderId2, 200.00m);
        pagamento2.Confirm(Guid.NewGuid().ToString());
        var pagamento3 = PagamentoEntity.Create(Guid.NewGuid(), 50.00m);
        // pagamento3 stays Pending

        await _context.Pagamentos.AddRangeAsync(pagamento1, pagamento2, pagamento3);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByStatusAsync(PagamentoStatus.Approved, 1, 10, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.All(p => p.Status == PagamentoStatus.Approved).Should().BeTrue();
    }

    public void Dispose()
    {
        _context?.Dispose();
        GC.SuppressFinalize(this);
    }
}
