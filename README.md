# 💳 Microsserviço Pagamento

## Descrição
O microsserviço **Pagamento** é responsável por **operacionalizar a cobrança dos pedidos**, garantindo a integração com o processador de pagamento e a atualização do status financeiro do pedido.

Ele atua de forma independente, comunicando-se com os microsserviços **Pedido** e **Produção** por meio de eventos e/ou chamadas HTTP


## Observações
CI/CD configurado via GitHub Actions
Branch main protegida  
Commits apenas via Pull Request  
Testes unitários com cobertura mínima de ≥80%  
<img width="965" height="197" alt="image" src="https://github.com/user-attachments/assets/b34d7c0e-8784-4792-bcf4-bccb360bfc98" />







### Responsabilidades
- Iniciar o processo de pagamento de um pedido
- Gerar QR Code para pagamento
- Receber confirmação do processador de pagamento (webhook)
- Atualizar o status do pedido após confirmação
- Garantir consistência do fluxo financeiro

---

## Tecnologias
- .NET 7
- C#
- Banco de Dados **NoSQL** (persistência do fluxo de pagamento)
- Integração com gateway de pagamento (ex: Mercado Pago)
- GitHub Actions para CI/CD
- Docker para containerização

---

## Funcionalidades
- Criar solicitação de pagamento
- Gerar QR Code para pagamento
- Receber confirmação de pagamento (webhook)
- Atualizar status do pedido
- Tratamento de falhas e pagamentos pendentes
- Testes unitários com cobertura **≥ 80%**

---

## Como executar

### Local

1. Clone o repositório
```bash
git clone <URL_DO_REPOSITORIO>
cd pagamento
```

2. Restore e build
```bash
dotnet restore
dotnet build
```

3. Executar os testes
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Docker

4. Build da imagem
```bash
docker build -t pagamento-service:latest .
```

5. Executar o container
```bash
docker run -d -p 5002:5000 --name pagamento-service pagamento-service:latest
```

## Endpoints
POST /api/pagamento/{pedidoId}/checkout
POST /api/pagamento/{pedidoId}/confirm
POST /api/pagamento/webhook

## Integração com Pedido
Atualiza o status do pedido após pagamento confirmado
### Estados comuns:
 -  Awaiting
 -  Paid
 -  Cancelled


