# Fixed Income Data Validation System

Sistema de validação estatística de dados de renda fixa utilizando distância de Mahalanobis e análise por IA.

## Arquitetura

### Tecnologias Utilizadas
- **C# / .NET 10**
- **PostgreSQL** - Banco de dados
- **Entity Framework Core** - ORM
- **MediatR** - CQRS pattern
- **Scrutor** - Decorator pattern
- **Azure OpenAI** - Análise via LLM
- **Azure Communication Services** - Envio de e-mails
- **MathNet.Numerics** - Cálculos estatísticos

### Padrões de Projeto
- **CQRS** (Command Query Responsibility Segregation)
- **Chain of Responsibility** - Para fluxo de validação
- **Factory Pattern** - Para criação da cadeia de handlers
- **Decorator Pattern** - Para injeção de parâmetros
- **Repository Pattern** - Para acesso a dados

## Estrutura do Projeto

```
DataQuality.sln
├── src/
│   ├── DataQuality.Core/           # Camada de domínio
│   │   ├── Entities/                # Entidades de domínio
│   │   ├── ValueObjects/            # Objetos de valor
│   │   └── Interfaces/              # Contratos
│   ├── DataQuality.Application/     # Camada de aplicação
│   │   ├── Commands/                # Comandos CQRS
│   │   ├── Handlers/                # Handlers do MediatR
│   │   ├── ChainHandlers/           # Chain of Responsibility
│   │   ├── Factories/               # Factories
│   │   ├── Decorators/              # Decorators (Scrutor)
│   │   └── Models/                  # DTOs e contextos
│   ├── DataQuality.Infrastructure/  # Camada de infraestrutura
│   │   ├── Data/                    # DbContext e configurações
│   │   ├── Repositories/            # Implementações dos repositórios
│   │   └── Services/                # Integrações externas
│   └── DataQuality.Worker/          # Worker service
│       ├── FixedIncomeValidationWorker.cs
│       ├── Program.cs
│       └── appsettings.json
```

## Fluxo de Validação

1. **Recuperar Posições Novas** - Busca posições do dia por data
2. **Recuperar Histórico** - Busca até 20 registros históricos (±6 meses)
3. **Calcular Mahalanobis** - Calcula distância estatística
4. **Análise LLM** - Se distância > limite, analisa com IA
5. **Notificação Email** - Se LLM detectar erro, envia e-mail
6. **Salvar Divergência** - Grava no banco de dados

## Configuração

### 1. Banco de Dados PostgreSQL

Crie o banco de dados:
```sql
CREATE DATABASE data_quality;
```

### 2. Configurar appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=data_quality;Username=postgres;Password=sua-senha"
  },
  "AzureOpenAI": {
    "Endpoint": "https://seu-recurso.openai.azure.com/",
    "ApiKey": "sua-chave-api",
    "DeploymentName": "gpt-4"
  },
  "AzureCommunicationServices": {
    "ConnectionString": "endpoint=https://seu-recurso.communication.azure.com/;accesskey=sua-chave",
    "SenderAddress": "noreply@seudominio.com"
  },
  "Worker": {
    "IntervalMinutes": 60
  }
}
```

### 3. Configurar Parâmetros no Banco

Execute após a criação do banco:

```sql
INSERT INTO "ValidationParameters" ("Id", "ParameterKey", "ParameterValue") 
VALUES 
    (gen_random_uuid(), 'DistanceLimit', '3.0'),
    (gen_random_uuid(), 'EmailRecipients', 'analista1@empresa.com;analista2@empresa.com');
```

## Executando o Projeto

### Criar/Atualizar o Banco de Dados

```bash
cd src/DataQuality.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../DataQuality.Worker
dotnet ef database update --startup-project ../DataQuality.Worker
```

### Executar o Worker

```bash
cd src/DataQuality.Worker
dotnet run
```

## Fórmula de Mahalanobis

A distância de Mahalanobis é calculada como:

**D² = (x - μ)ᵀ Σ⁻¹ (x - μ)**

Onde:
- **x** = vetor de características da nova posição
- **μ** = vetor de médias do histórico
- **Σ** = matriz de covariância do histórico
- **Σ⁻¹** = inversa da matriz de covariância

### Características Analisadas
1. Preço Curva (CurvePrice)
2. Preço Mercado (MarketPrice)
3. Taxa de Juros Curva (CurveInterestRate)
4. Taxa de Juros Mercado (MarketInterestRate)

## Estrutura do Banco de Dados

### Tabelas Principais

**FixedIncomePositions** - Posições novas do dia
- Id, Date, Type, Indexer, MaturityDate
- CurvePrice, MarketPrice, CurveInterestRate, MarketInterestRate

**HistoricalPositions** - Histórico de posições
- Mesma estrutura de FixedIncomePositions + CreatedAt

**DivergenceRecords** - Divergências detectadas
- Id, PositionData (JSON), HistoricalData (JSON)
- MahalanobisDistance, LLMResponse, CreatedAt

**ValidationParameters** - Parâmetros configuráveis
- Id, ParameterKey, ParameterValue

## Testes

A serem criados conforme especificado no plano:
- Testes unitários para classes de negócio
- Testes de integração para infraestrutura
- Sem testes para entidades (apenas lógica de negócio)

## Logs

O sistema gera logs detalhados:
- Início e fim de cada execução
- Erros durante o processamento
- Informações sobre divergências detectadas

## Monitoramento

- Verifique os logs do Worker Service
- Monitore a tabela DivergenceRecords
- Configure alertas nos e-mails enviados

## Notas de Desenvolvimento

### Decorator com Scrutor
O decorator `LimitParameterDecorator` injeta automaticamente o valor de `DistanceLimit` do banco antes de executar o handler.

### Chain of Responsibility
Os 6 handlers executam em sequência, passando o contexto compartilhado.

### LLM Response Format
A LLM retorna JSON:
```json
{
  "field": "CurvePrice",
  "error": "Valor muito acima da média histórica"
}
```

Ou se não houver erro:
```json
{
  "field": null,
  "error": null
}
```

## Troubleshooting

### Erro de Conexão com PostgreSQL
- Verifique se o PostgreSQL está rodando
- Confirme as credenciais no connectionString

### Erro na Integração Azure
- Valide endpoint e chaves de API
- Verifique se o deployment do OpenAI está ativo

### Email não envia
- Verifique connection string do Azure Communication Services
- Confirme se EmailRecipients está configurado no banco

## Melhorias Futuras

- [ ] Testes automatizados
- [ ] Cache de parâmetros
- [ ] Métricas e observabilidade
- [ ] Dashboard de monitoramento
- [ ] API REST para consultar divergências
- [ ] Retry policies para integrações Azure
