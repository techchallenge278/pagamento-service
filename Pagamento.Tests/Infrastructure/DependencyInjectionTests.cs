using Pagamento.Domain.Service;
using Pagamento.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pagamento.Infrastructure.Service;

namespace Pagamento.Tests.Infrastructure;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_WhenUseFakePagamentoTrue_ShouldResolveFakePagamentoService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:PagamentoDbConnection"] = "Server=localhost;Database=FastFood_Pagamento;User Id=sa;Password=FastFood2025;TrustServerCertificate=true",
                ["UseFakePagamento"] = "true",
                ["Services:Order:BaseUrl"] = "http://localhost:5000"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(configuration);

        var sp = services.BuildServiceProvider();
        var paymentService = sp.GetRequiredService<IPagamentoService>();

        paymentService.Should().BeOfType<FakePagamentoService>();
    }

    [Fact]
    public void AddInfrastructure_WhenUseFakePagamentoFalse_ShouldResolveMercadoPagoPagamentoService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:PagamentoDbConnection"] = "Server=localhost;Database=FastFood_Pagamento;User Id=sa;Password=FastFood2025;TrustServerCertificate=true",
                ["UseFakePagamento"] = "false",
                ["Services:Order:BaseUrl"] = "http://localhost:5000",
                ["MercadoPago:AccessToken"] = "TEST_TOKEN",
                ["MercadoPago:BaseUrl"] = "https://api.mercadopago.com/"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Debug));
        services.AddInfrastructure(configuration);

        var sp = services.BuildServiceProvider();
        var paymentService = sp.GetRequiredService<IPagamentoService>();

        paymentService.Should().BeOfType<MercadoPagoPagamentoService>();
    }
}


