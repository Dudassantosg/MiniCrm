-- Mini CRM - dados de demonstração
-- ATENÇÃO: todos os registros abaixo são FICTÍCIOS e servem apenas como exemplo.
-- Os e-mails usam o domínio reservado example.com e os telefones não existem.

USE minicrm;

INSERT INTO Clientes (NomeCompleto, Email, Telefone, Empresa, Status, DataCadastro) VALUES
    ('Ana Exemplo',    'ana.exemplo@example.com',    '(61) 90000-0001', 'Empresa Exemplo A', 'Ativo',   UTC_TIMESTAMP(6)),
    ('Bruno Exemplo',  'bruno.exemplo@example.com',  '(61) 90000-0002', 'Empresa Exemplo B', 'Ativo',   UTC_TIMESTAMP(6)),
    ('Carla Exemplo',  'carla.exemplo@example.com',  '(61) 90000-0003', NULL,                'Ativo',   UTC_TIMESTAMP(6)),
    ('Diego Exemplo',  'diego.exemplo@example.com',  '(61) 90000-0004', 'Empresa Exemplo C', 'Inativo', UTC_TIMESTAMP(6));

INSERT INTO Atendimentos (ClienteId, Descricao, DataContato, TipoContato, Observacoes)
SELECT c.Id, a.Descricao, DATE_SUB(UTC_TIMESTAMP(6), INTERVAL a.DiasAtras DAY), a.TipoContato, a.Observacoes
FROM (
    SELECT 'ana.exemplo@example.com'   AS Email, 'Apresentação inicial dos serviços.'      AS Descricao,  2 AS DiasAtras, 'Telefone'   AS TipoContato, 'Pediu proposta por e-mail.' AS Observacoes
    UNION ALL
    SELECT 'ana.exemplo@example.com',            'Envio da proposta comercial.',                         1,             'Email',                      NULL
    UNION ALL
    SELECT 'bruno.exemplo@example.com',          'Reunião de alinhamento sobre prazos.',                45,             'Presencial',                 'Retornar em até 30 dias.'
    UNION ALL
    SELECT 'diego.exemplo@example.com',          'Cancelamento do contrato.',                          120,             'Telefone',                   NULL
) AS a
JOIN Clientes c ON c.Email = a.Email;
