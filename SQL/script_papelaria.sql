DROP DATABASE IF EXISTS papelaria_db;
CREATE DATABASE papelaria_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
  

USE papelaria_db;

-- 1. Usuários do sistema
CREATE TABLE usuarios (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(120) NOT NULL,
    login VARCHAR(60) NOT NULL UNIQUE,
    senha VARCHAR(255) NOT NULL,
    perfil VARCHAR(30) NOT NULL DEFAULT 'ATENDENTE',
    ativo TINYINT(1) NOT NULL DEFAULT 1,
    criado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 2. Clientes
CREATE TABLE clientes (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(140) NOT NULL,
    cpf_cnpj VARCHAR(20) UNIQUE,
    telefone VARCHAR(25),
    email VARCHAR(120),
    endereco VARCHAR(200),
    ativo TINYINT(1) NOT NULL DEFAULT 1
);

-- 3. Categorias de produtos
CREATE TABLE categorias (
    id_categoria INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(80) NOT NULL UNIQUE,
    descricao VARCHAR(200)
);

-- 4. Fornecedores
CREATE TABLE fornecedores (
    id_fornecedor INT AUTO_INCREMENT PRIMARY KEY,
    razao_social VARCHAR(150) NOT NULL,
    cnpj VARCHAR(20) NOT NULL UNIQUE,
    telefone VARCHAR(25),
    email VARCHAR(120),
    ativo TINYINT(1) NOT NULL DEFAULT 1
);

-- 5. Produtos
CREATE TABLE produtos (
    id_produto INT AUTO_INCREMENT PRIMARY KEY,
    codigo_barras VARCHAR(50) UNIQUE,
    nome VARCHAR(150) NOT NULL,
    descricao VARCHAR(255),
    preco_venda DECIMAL(10, 2) NOT NULL CHECK (preco_venda >= 0),
    estoque_minimo INT NOT NULL DEFAULT 5 CHECK (estoque_minimo >= 0),
    id_categoria INT NOT NULL,
    ativo TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT fk_produto_categoria FOREIGN KEY (id_categoria) REFERENCES categorias(id_categoria)
);

-- 6. Controle de estoque atual (1:1 com produto para facilitar bloqueios e consultas)
CREATE TABLE estoque (
    id_produto INT PRIMARY KEY,
    quantidade_atual INT NOT NULL DEFAULT 0 CHECK (quantidade_atual >= 0),
    atualizado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_estoque_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto)
);

-- 7. Histórico de movimentações de estoque (entrada, saída, ajuste)
CREATE TABLE movimentacoes_estoque (
    id_movimentacao INT AUTO_INCREMENT PRIMARY KEY,
    id_produto INT NOT NULL,
    id_usuario INT NOT NULL,
    tipo_movimentacao ENUM('ENTRADA', 'SAIDA', 'AJUSTE') NOT NULL,
    quantidade INT NOT NULL CHECK (quantidade > 0),
    motivo VARCHAR(200),
    data_movimentacao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_mov_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto),
    CONSTRAINT fk_mov_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
);

-- 8. Vendas
CREATE TABLE vendas (
    id_venda INT AUTO_INCREMENT PRIMARY KEY,
    id_cliente INT NULL,
    id_usuario INT NOT NULL,
    data_venda DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    valor_total DECIMAL(10, 2) NOT NULL DEFAULT 0.00 CHECK (valor_total >= 0),
    forma_pagamento VARCHAR(40) NOT NULL,
    status_venda VARCHAR(20) NOT NULL DEFAULT 'CONCLUIDA',
    CONSTRAINT fk_venda_cliente FOREIGN KEY (id_cliente) REFERENCES clientes(id_cliente),
    CONSTRAINT fk_venda_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
);

-- 9. Itens da venda (N:N entre vendas e produtos)
CREATE TABLE itens_venda (
    id_item_venda INT AUTO_INCREMENT PRIMARY KEY,
    id_venda INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL CHECK (quantidade > 0),
    preco_unitario DECIMAL(10, 2) NOT NULL CHECK (preco_unitario >= 0),
    subtotal DECIMAL(10, 2) NOT NULL CHECK (subtotal >= 0),
    CONSTRAINT fk_item_venda FOREIGN KEY (id_venda) REFERENCES vendas(id_venda),
    CONSTRAINT fk_item_venda_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto)
);

-- 10. Pedidos de compra
CREATE TABLE pedidos_compra (
    id_pedido_compra INT AUTO_INCREMENT PRIMARY KEY,
    id_fornecedor INT NOT NULL,
    id_usuario INT NOT NULL,
    data_pedido DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    valor_total DECIMAL(10, 2) NOT NULL DEFAULT 0.00 CHECK (valor_total >= 0),
    status_pedido VARCHAR(20) NOT NULL DEFAULT 'PENDENTE',
    CONSTRAINT fk_pedido_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES fornecedores(id_fornecedor),
    CONSTRAINT fk_pedido_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
);

-- 11. Itens do pedido de compra (N:N entre pedidos_compra e produtos)
CREATE TABLE itens_pedido_compra (
    id_item_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido_compra INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL CHECK (quantidade > 0),
    custo_unitario DECIMAL(10, 2) NOT NULL CHECK (custo_unitario >= 0),
    subtotal DECIMAL(10, 2) NOT NULL CHECK (subtotal >= 0),
    CONSTRAINT fk_item_pedido FOREIGN KEY (id_pedido_compra) REFERENCES pedidos_compra(id_pedido_compra),
    CONSTRAINT fk_item_pedido_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto)
);

-- 12. Relacionamento N:N entre fornecedores e produtos
CREATE TABLE fornecedor_produto (
    id_fornecedor INT NOT NULL,
    id_produto INT NOT NULL,
    preco_custo_referencia DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    PRIMARY KEY (id_fornecedor, id_produto),
    CONSTRAINT fk_fp_fornecedor FOREIGN KEY (id_fornecedor) REFERENCES fornecedores(id_fornecedor),
    CONSTRAINT fk_fp_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto)
);

-- 13. Promoções e relacionamento N:N com produtos
CREATE TABLE promocoes (
    id_promocao INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(120) NOT NULL,
    percentual_desconto DECIMAL(5, 2) NOT NULL CHECK (percentual_desconto > 0 AND percentual_desconto <= 100),
    data_inicio DATE NOT NULL,
    data_fim DATE NOT NULL,
    ativa TINYINT(1) NOT NULL DEFAULT 1
);

CREATE TABLE promocao_produto (
    id_promocao INT NOT NULL,
    id_produto INT NOT NULL,
    PRIMARY KEY (id_promocao, id_produto),
    CONSTRAINT fk_pp_promocao FOREIGN KEY (id_promocao) REFERENCES promocoes(id_promocao),
    CONSTRAINT fk_pp_produto FOREIGN KEY (id_produto) REFERENCES produtos(id_produto)
);

INSERT INTO usuarios (nome, login, senha, perfil) VALUES
('Administrador do Sistema', 'admin', '123456', 'ADMIN'),
('Atendente Caixa', 'caixa1', '123456', 'ATENDENTE');

INSERT INTO clientes (nome, cpf_cnpj, telefone, email, endereco) VALUES
('Consumidor Final', NULL, NULL, NULL, NULL),
('Mariana Silva', '111.222.333-44', '(11) 98888-1111', 'mariana@email.com', 'Rua das Flores, 120'),
('Colegio Horizonte LTDA', '12.345.678/0001-90', '(11) 4160-2020', 'compras@colegiohorizonte.com.br', 'Av. Principal, 500');

INSERT INTO categorias (nome, descricao) VALUES
('Material Escolar', 'Cadernos, lapis, canetas, borrachas e mochilas'),
('Escritorio', 'Resmas de papel, pastas, grampeadores e etiquetas'),
('Informatica', 'Cabos, mouses, pendrives e acessorios'),
('Livros', 'Literatura, didaticos e paradidaticos'),
('Impressao', 'Cartuchos, toners e tintas para impressora');

INSERT INTO fornecedores (razao_social, cnpj, telefone, email) VALUES
('Distribuidora Papel & Cia LTDA', '22.333.444/0001-55', '(11) 3344-5566', 'vendas@papelecia.com.br'),
('TechSuprimentos Brasil S.A.', '33.444.555/0001-66', '(11) 3000-7070', 'comercial@techsuprimentos.com.br');

INSERT INTO produtos (codigo_barras, nome, descricao, preco_venda, estoque_minimo, id_categoria) VALUES
('7891001', 'Caderno Universitario 10 Materias 200 Folhas', 'Capa dura estampada', 24.90, 10, 1),
('7891002', 'Caneta Esferografica Azul', 'Ponta media 1.0mm', 2.50, 30, 1),
('7891003', 'Resma Papel Sulfite A4 500 Folhas', '75g/m2 branco', 29.90, 15, 2),
('7891004', 'Mouse Sem Fio USB', '1600 DPI ergonomico', 49.90, 5, 3),
('7891005', 'Cartucho de Tinta Preto', 'Compatível jato de tinta', 69.90, 4, 5),
('7891006', 'Livro Didatico Matematica Basica', 'Edicao revisada', 79.00, 6, 4);

INSERT INTO estoque (id_produto, quantidade_atual) VALUES
(1, 25),
(2, 12), -- estoque baixo para testar consulta de estoque baixo
(3, 40),
(4, 3),  -- estoque baixo
(5, 8),
(6, 15);

INSERT INTO fornecedor_produto (id_fornecedor, id_produto, preco_custo_referencia) VALUES
(1, 1, 14.50),
(1, 2, 1.10),
(1, 3, 18.00),
(1, 6, 45.00),
(2, 4, 26.00),
(2, 5, 38.00);

INSERT INTO promocoes (nome, percentual_desconto, data_inicio, data_fim) VALUES
('Volta as Aulas', 15.00, '2026-01-01', '2026-12-31');

INSERT INTO promocao_produto (id_promocao, id_produto) VALUES
(1, 1),
(1, 2);