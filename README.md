# Cdb - Cálculo CDB (Projeto de Avaliação – Middle e Back Office)

Solução única para o desafio do cálculo do CDB: Web API .NET 10 (ASP.NET Core), testes xUnit e frontend Angular CLI. Um único repositório contém a solução Visual Studio (Cdb.sln) e o projeto Angular (src/Cdb.Web). Cálculo com fórmula mensal (juros compostos), IR por faixa de prazo, SOLID, testes unitários e performance conforme DOD. Recomenda-se o uso da extensão SonarLint na IDE para análise estática.

## Estrutura

- **Cdb.Domain** (net10.0): constantes (CDI, TB, MaxMonths), ErrorMessage, ErrorMessages
- **Cdb.Application** (net10.0): CdbCalculator (função pura), CdbCalculateService, CommandResultResponse, validações
- **Cdb.Api** (net10.0): ASP.NET Core, POST /api/v1/cdb/calculate, Swagger, CORS
- **Cdb.Tests** (net10.0): xUnit + coverlet, testes da camada Application (90%+)
- **Cdb.Web** (Angular): em `src/Cdb.Web` — formulário initialValue/months, exibe gross/net em BRL

## Requisitos

- .NET 10 SDK
- Node.js 18+ e npm (para o frontend)

## Build e testes da API

```bash
dotnet build Cdb.sln
dotnet test Cdb.sln
```

Cobertura (camada lógica):

```bash
dotnet test Cdb.sln --collect:"XPlat Code Coverage"
```

## Executar a API

```bash
dotnet run --project src/Cdb.Api
```

- API: http://localhost:5155  
- Swagger: http://localhost:5155/swagger  

## Executar o frontend

Com a API rodando:

```bash
cd src/Cdb.Web
npm install
npm start
```

Acesse http://localhost:4200. O proxy envia `/api` para a API. Ao alterar meses ou valor e clicar em Calcular, a aplicação sempre chama a API de novo (sem reaproveitar resultado anterior).

## Contrato da API

**POST** `/api/v1/cdb/calculate`

Request:

```json
{ "initialValue": 1000.00, "months": 12 }
```

Response (sucesso):

```json
{
  "success": true,
  "errors": [],
  "result": {
    "grossValue": 1056.12,
    "netValue": 1044.90,
    "taxRate": 0.20
  }
}
```

Response (erro):

```json
{
  "success": false,
  "errors": [{ "key": "INVALID_INITIAL_VALUE", "message": "O valor inicial deve ser positivo." }],
  "result": null
}
```

Validações: `initialValue` > 0; `months` > 1; `months` ≤ 600.

## Regras de negócio

- CDI = 0,9% a.m., TB = 108% → taxa mensal = CDI × TB, fator = 1 + taxa mensal
- Bruto: mês a mês `gross = gross * factor` (juros compostos)
- Lucro = bruto − valor inicial
- IR sobre o lucro: até 6m 22,5%; até 12m 20%; até 24m 17,5%; acima 24m 15%
- Líquido = bruto − imposto
- Cálculo é função pura: (initialValue, months) → (gross, net, taxRate), sem estado/cache

## Arredondamento

- Cálculos internos em `decimal` sem arredondar a cada mês.
- Arredondamento **somente na saída** para 2 casas decimais, com **MidpointRounding.AwayFromZero** (meio arredonda para longe de zero), aplicado de forma consistente em valor bruto e líquido retornados pela API.

## Docker

Para subir API e frontend com Docker:

```bash
docker compose up --build
```

- Frontend: http://localhost:4200 (o proxy envia `/api` para a API)
- API direta: http://localhost:5155 (Swagger em /swagger)

Para rodar em segundo plano: `docker compose up -d --build`.

## Conformidade com o desafio

- Tela web: valor monetário positivo, prazo em meses > 1, exibição de resultado bruto e líquido.
- Web API recebendo os mesmos dados; fórmula VF = VI × [1 + (CDI × TB)] mês a mês; TB = 108%, CDI = 0,9%; tabela de IR conforme enunciado.
- Cobertura de testes > 90% na camada lógica; princípios SOLID e performance considerados (ver `Docs/RESUMO_RACIOCINIO.md` e `Docs/REVISAO_DESAFIO.md`).
- **Nota**: a API foi desenvolvida em .NET 10 (ASP.NET Core) em vez de .NET Framework 4.7.2, interpretando “ou superior” como stack moderna.

## Licença

Uso interno / avaliação.
