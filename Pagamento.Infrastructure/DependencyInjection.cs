using Pagamento.Domain.Repositories;
using Pagamento.Domain.Service;
using Pagamento.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pagamento.Infrastructure.Service;
using Pagamento.Application.Services;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using System.Net.Http;
using Pagamento.Infrastructure.Services;

namespace Pagamento.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configurar DbContext com connection string específica do Payment Service
        services.AddDbContext<PagamentoDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("PagamentoDbConnection")));
            
        // Registrar repositórios
        services.AddScoped<IPagamentoRepository, PagamentoRepository>();

        // Configurar serviço de pagamento baseado na configuração
        var useFakePayment = configuration.GetValue<bool?>("UseFakePagamento") ?? true;
        if (useFakePayment)
        {
            services.AddScoped<IPagamentoService, FakePagamentoService>();
        }
        else
        {
            // MercadoPago via HTTP (sem SDK) - também exposto diretamente para o WebhookController
            services.AddHttpClient(nameof(MercadoPagoPagamentoService));
            services.AddScoped<MercadoPagoPagamentoService>(sp =>
            {
                var httpClientFactory = sp.GetRequiredService<System.Net.Http.IHttpClientFactory>();
                var httpClient = httpClientFactory.CreateClient(nameof(MercadoPagoPagamentoService));
                return new MercadoPagoPagamentoService(httpClient, configuration, sp.GetRequiredService<ILogger<MercadoPagoPagamentoService>>());
            });
            services.AddScoped<IPagamentoService>(sp => sp.GetRequiredService<MercadoPagoPagamentoService>());
        }

        // Registrar HttpClient para comunicação com Order Service
        services.AddHttpClient<IPedidoServiceClient, PedidoServiceClient>();

        return services;
    }
}

