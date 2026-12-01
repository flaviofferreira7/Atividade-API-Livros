-- Cria um novo banco de dados chamado 'Chapter'
CREATE DATABASE Chapter;

-- Seleciona o banco de dados 'Chapter' para que os próximos comandos sejam executados nele
USE Chapter;

-- Cria a tabela 'Livros' para armazenar os registros
CREATE TABLE Livros (
    -- Identificador único de cada livro; é a chave primária (PRIMARY KEY) e seu valor aumenta automaticamente (AUTO_INCREMENT)
    Id INT PRIMARY KEY AUTO_INCREMENT,
    
    -- Armazena o título com limite de até 150 caracteres; o 'NOT NULL' torna o preenchimento obrigatório
    Titulo VARCHAR(150) NOT NULL,
    
    -- Armazena o número de páginas como um número inteiro (aceita valores nulos)
    QuantidadePaginas INT,
    
    -- Armazena um valor booleano (verdadeiro/falso) para indicar se o livro está disponível
    Disponivel BOOLEAN
);

-- Insere o primeiro livro na tabela (não é preciso informar o 'Id', pois ele é gerado automaticamente)
-- O valor '1' no campo Disponivel equivale a Verdadeiro (True)
INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo A', 120, 1);

-- Insere o segundo livro na tabela
-- O valor '0' no campo Disponivel equivale a Falso (False)
INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo B', 220, 0);

-- Consulta e exibe todas as colunas (*) e registros cadastrados na tabela 'Livros'
SELECT * FROM Livros;
