CREATE DATABASE GestaoCaixasPostais
GO

USE GestaoCaixasPostais
GO 

CREATE TABLE CaixasPostaisStatus(
	Id		TINYINT IDENTITY, 
	Nome	VARCHAR(100) NOT NULL, 

	CONSTRAINT PK_CaixasPostaisStatus PRIMARY KEY(Id)
);

CREATE TABLE Clientes(
	Id			INTEGER IDENTITY,
	Nome		VARCHAR(100)	NOT NULL, 
	RazaoSocial VARCHAR(100)	NOT NULL, 
	Cpf_Cnpj		VARCHAR(14)		NOT NULL, 
	Telefone	VARCHAR(20)		NOT NULL, 
	Email		VARCHAR(320)	NOT NULL, 

	CONSTRAINT Pk_Clientes PRIMARY KEY(Id)
);

CREATE TABLE CaixasPostais(
	Id				INTEGER IDENTITY, 
	IdStatus		TINYINT		NOT NULL, 
	Identificador	VARCHAR(30)	NOT NULL, 

	CONSTRAINT PK_CaixasPostais PRIMARY KEY(Id),
	CONSTRAINT FK_CaixasPostais_CaixasPostaisStatus FOREIGN KEY(IdStatus) REFERENCES CaixasPostaisStatus(Id)
); 

CREATE TABLE CaixasValoresHistoricos(
	Id				INTEGER IDENTITY, 
	IdCaixa			INTEGER			NOT NULL, 
	ValorMensal		DECIMAL(10,2)	NOT NULL, 
	DataInicioValor DATE			NOT NULL, 
	DataFimValor	DATE			NOT NULL,

	CONSTRAINT PK_CaixasValoresHistoricos PRIMARY KEY(Id), 
	CONSTRAINT FK_CaixasValoresHistoricos FOREIGN KEY(IdCaixa) REFERENCES CaixasPostais(Id)
); 

CREATE TABLE AlugueisStatus(
	Id		TINYINT IDENTITY, 
	Nome	VARCHAR(100) NOT NULL, 

	CONSTRAINT PK_AlugueisStatus PRIMARY KEY(Id)
);

CREATE TABLE Responsaveis(	
	Id			INTEGER IDENTITY, 
	Nome		VARCHAR(100)	NOT NULL, 
	Telefone	VARCHAR(20)		NOT NULL,
	Email		VARCHAR(320)	NOT NULL

	CONSTRAINT PK_Responsaveis PRIMARY KEY(Id)
);

CREATE TABLE FormasPagamentos(
	Id		TINYINT IDENTITY, 
	Nome	VARCHAR(100) NOT NULL, 

	CONSTRAINT PK_FormasPagamentos PRIMARY KEY(Id)
);

CREATE TABLE PagamentosStatus(
	Id		TINYINT IDENTITY, 
	Nome	VARCHAR(100) NOT NULL, 

	CONSTRAINT PK_PagamentoStatus PRIMARY KEY(Id)
);

CREATE TABLE Alugueis(
	Id				INTEGER IDENTITY, 
	IdCaixa			INTEGER NOT NULL, 
	IdCliente		INTEGER NOT NULL, 
	IdResponsavel	INTEGER NOT NULL, 
	IdStatus		TINYINT NOT NULL,
	DataInicio		DATE NOT NULL, 
	DataFim			DATE, 

	CONSTRAINT PK_Alugueis PRIMARY KEY(Id),
	CONSTRAINT FK_Alugueis_CaixasPostais FOREIGN KEY(IdCaixa) REFERENCES CaixasPostais(Id), 
	CONSTRAINT FK_Alugueis_Clientes FOREIGN KEY(IdCliente) REFERENCES Clientes(Id), 
	CONSTRAINT FK_Alugueis_Responsavel FOREIGN KEY(IdResponsavel) REFERENCES Responsaveis(Id), 
	CONSTRAINT FK_Alugueis_Status FOREIGN KEY(IdStatus) REFERENCES AlugueisStatus(Id)
);

CREATE TABLE Pagamentos(
	Id					INTEGER IDENTITY, 
	IdAluguel			INTEGER			NOT NULL, 
	IdFormaPagamento	TINYINT			NOT NULL, 
	IdStatusPagamento	TINYINT			NOT NULL, 
	Valor				DECIMAL(10,2)	NOT NULL, 
	DataLancamento		DATE			NOT NULL, 
	DataVencimento		DATE			NOT NULL, 

	CONSTRAINT PK_Pagamentos PRIMARY KEY(Id), 
	CONSTRAINT FK_Pagamentos_Alugueis FOREIGN KEY(IdAluguel) REFERENCES Alugueis(Id),
	CONSTRAINT FK_Pagamentos_FormasPagamentos FOREIGN KEY(IdFormapagamento) REFERENCES FormasPagamentos(Id),
	CONSTRAINT FK_Pagamentos_StatusPagamentos FOREIGN KEY(IdStatusPagamento) REFERENCES PagamentosStatus(Id)
);
