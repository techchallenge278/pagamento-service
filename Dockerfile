# Etapa 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar os projetos
COPY Pagamento.Api/ Pagamento.Api/
COPY Pagamento.Application/ Pagamento.Application/
COPY Pagamento.Domain/ Pagamento.Domain/
COPY Pagamento.Infrastructure/ Pagamento.Infrastructure/
COPY Pagamento.sln .

# Restore
RUN dotnet restore Pagamento.Api/Pagamento.Api.csproj

# Build + publish
WORKDIR /src/Pagamento.Api
RUN dotnet publish Pagamento.Api.csproj -c Release -o /app/publish

# Etapa 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

EXPOSE 5001

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Pagamento.Api.dll"]
