-- Mini CRM - criação do banco de dados e das tabelas
-- Compatível com MySQL 8.0+ (e MariaDB 10.5+).
-- Alternativa às migrations do Entity Framework Core: use um ou outro, nunca os dois no mesmo banco.

CREATE DATABASE IF NOT EXISTS minicrm
    CHARACTER SET utf8mb4;

USE minicrm;

CREATE TABLE Clientes (
    Id            INT          NOT NULL AUTO_INCREMENT,
    NomeCompleto  VARCHAR(150) NOT NULL,
    Email         VARCHAR(150) NOT NULL,
    Telefone      VARCHAR(20)  NOT NULL,
    Empresa       VARCHAR(100) NULL,
    Status        VARCHAR(10)  NOT NULL,
    DataCadastro  DATETIME(6)  NOT NULL,
    CONSTRAINT PK_Clientes PRIMARY KEY (Id),
    CONSTRAINT CK_Clientes_Status CHECK (Status IN ('Ativo', 'Inativo'))
) CHARACTER SET utf8mb4;

CREATE UNIQUE INDEX IX_Clientes_Email ON Clientes (Email);

CREATE TABLE Atendimentos (
    Id           INT           NOT NULL AUTO_INCREMENT,
    ClienteId    INT           NOT NULL,
    Descricao    VARCHAR(500)  NOT NULL,
    DataContato  DATETIME(6)   NOT NULL,
    TipoContato  VARCHAR(20)   NOT NULL,
    Observacoes  VARCHAR(1000) NULL,
    CONSTRAINT PK_Atendimentos PRIMARY KEY (Id),
    CONSTRAINT CK_Atendimentos_TipoContato CHECK (TipoContato IN ('Telefone', 'Email', 'Presencial')),
    CONSTRAINT FK_Atendimentos_Clientes_ClienteId FOREIGN KEY (ClienteId)
        REFERENCES Clientes (Id) ON DELETE RESTRICT
) CHARACTER SET utf8mb4;

CREATE INDEX IX_Atendimentos_ClienteId ON Atendimentos (ClienteId);
