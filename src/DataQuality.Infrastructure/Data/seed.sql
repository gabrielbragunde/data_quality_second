-- Seed Script para Parâmetros de Validação
-- Execute este script após criar o banco de dados

-- Inserir parâmetros de configuração
INSERT INTO "ValidationParameters" ("Id", "ParameterKey", "ParameterValue") 
VALUES 
    (gen_random_uuid(), 'DistanceLimit', '3.0'),
    (gen_random_uuid(), 'EmailRecipients', 'analista1@empresa.com;analista2@empresa.com')
ON CONFLICT ("ParameterKey") DO UPDATE 
SET "ParameterValue" = EXCLUDED."ParameterValue";

-- Dados de exemplo para teste (opcional)

-- Inserir posições históricas de exemplo
INSERT INTO "HistoricalPositions" 
    ("Id", "Date", "Type", "Indexer", "MaturityDate", "CurvePrice", "MarketPrice", "CurveInterestRate", "MarketInterestRate", "CreatedAt")
VALUES
    (gen_random_uuid(), '2024-11-01', 'NTN-B', 'IPCA', '2035-05-15', 2850.50, 2855.00, 6.25, 6.30, '2024-11-01 10:00:00'),
    (gen_random_uuid(), '2024-11-02', 'NTN-B', 'IPCA', '2035-05-15', 2852.30, 2857.20, 6.26, 6.31, '2024-11-02 10:00:00'),
    (gen_random_uuid(), '2024-11-03', 'NTN-B', 'IPCA', '2035-05-15', 2849.80, 2854.50, 6.24, 6.29, '2024-11-03 10:00:00'),
    (gen_random_uuid(), '2024-11-04', 'NTN-B', 'IPCA', '2035-05-15', 2851.00, 2856.00, 6.25, 6.30, '2024-11-04 10:00:00'),
    (gen_random_uuid(), '2024-11-05', 'NTN-B', 'IPCA', '2035-05-15', 2853.50, 2858.30, 6.27, 6.32, '2024-11-05 10:00:00'),
    (gen_random_uuid(), '2024-11-06', 'NTN-B', 'IPCA', '2035-05-15', 2850.20, 2855.10, 6.25, 6.30, '2024-11-06 10:00:00');

-- Inserir posição do dia de exemplo
INSERT INTO "FixedIncomePositions"
    ("Id", "Date", "Type", "Indexer", "MaturityDate", "CurvePrice", "MarketPrice", "CurveInterestRate", "MarketInterestRate")
VALUES
    (gen_random_uuid(), CURRENT_DATE, 'NTN-B', 'IPCA', '2035-05-15', 2851.50, 2856.50, 6.26, 6.31);

-- Verificar parâmetros inseridos
SELECT * FROM "ValidationParameters";

-- Verificar dados de exemplo
SELECT COUNT(*) as "HistoricalCount" FROM "HistoricalPositions";
SELECT COUNT(*) as "NewPositionsCount" FROM "FixedIncomePositions";
