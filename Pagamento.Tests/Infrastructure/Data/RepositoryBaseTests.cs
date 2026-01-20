using Pagamento.Domain.Entities;
using Pagamento.Domain.ValueObjects;
using Pagamento.Domain.Shared.Entities;
using Pagamento.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;
using Xunit;

namespace Pagamento.Tests.Infrastructure.Data;

public class RepositoryBaseTests : IDisposable
{
    private readonly PagamentoDbContext _context;
    private readonly TestPagamentoRepository _repository;

    public RepositoryBaseTests()
    {
        var options = new DbContextOptionsBuilder<PagamentoDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PagamentoDbContext(options);
        _repository = new TestPagamentoRepository(_context);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingEntity_ShouldReturnEntity()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(pagamento.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(pagamento.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentEntity_ShouldReturnNull()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(id);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_WithCancellationToken_ShouldReturnEntity()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(pagamento.Id, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(pagamento.Id);
    }

    [Fact]
    public async Task GetAllAsync_WithExistingEntities_ShouldReturnAllEntities()
    {
        // Arrange
        var pagamento1 = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        var pagamento2 = PagamentoEntity.Create(Guid.NewGuid(), 200.00m);
        await _context.Pagamentos.AddRangeAsync(pagamento1, pagamento2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_WithPagination_ShouldReturnPagedEntities()
    {
        // Arrange
        for (int i = 0; i < 20; i++)
        {
            await _context.Pagamentos.AddAsync(PagamentoEntity.Create(Guid.NewGuid(), 10m * (i + 1)));
        }
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync(2, 10);

        // Assert
        result.Should().HaveCount(10);
    }

    [Fact]
    public async Task GetAllAsync_WithCancellationToken_ShouldReturnEntities()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync(1, 10, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddEntity()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);

        // Act
        var result = await _repository.CreateAsync(pagamento);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        var savedPagamento = await _context.Pagamentos.FindAsync(pagamento.Id);
        savedPagamento.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateAsync_WithCancellationToken_ShouldAddEntity()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);

        // Act
        var result = await _repository.CreateAsync(pagamento, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateEntity()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        pagamento.Confirm("transaction_123");
        await _repository.UpdateAsync(pagamento);

        // Assert
        var updatedPagamento = await _context.Pagamentos.FindAsync(pagamento.Id);
        updatedPagamento!.Status.Should().Be(PagamentoStatus.Approved);
    }

    [Fact]
    public async Task UpdateAsync_WithCancellationToken_ShouldUpdateEntity()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        pagamento.Confirm("transaction_123");
        await _repository.UpdateAsync(pagamento, CancellationToken.None);

        // Assert
        var updatedPagamento = await _context.Pagamentos.FindAsync(pagamento.Id);
        updatedPagamento!.Status.Should().Be(PagamentoStatus.Approved);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveEntity()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(pagamento);

        // Assert
        var deletedPagamento = await _context.Pagamentos.FindAsync(pagamento.Id);
        deletedPagamento.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_WithCancellationToken_ShouldRemoveEntity()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(pagamento, CancellationToken.None);

        // Assert
        var deletedPagamento = await _context.Pagamentos.FindAsync(pagamento.Id);
        deletedPagamento.Should().BeNull();
    }

    public void Dispose()
    {
        _context?.Dispose();
        GC.SuppressFinalize(this);
    }

    // Helper repository for testing RepositoryBase
    private class TestPagamentoRepository : RepositoryBase<PagamentoEntity>
    {
        public TestPagamentoRepository(PagamentoDbContext context) : base(context)
        {
        }
    }
}
