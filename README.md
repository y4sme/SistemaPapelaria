# Sistema de Gerenciamento de Papelaria

## Descrição da Aplicação
Aplicação desktop desenvolvida em **C# (.NET Framework WinForms)** integrada ao **MySQL** para apoiar a rotina operacional de uma papelaria, centralizando cadastros, vendas com cálculo promocional, controle de estoque e movimentações, compras a fornecedores e gestão de promoções.

## Objetivo do Sistema
Automatizar e organizar os processos de atendimento, venda e reposição de produtos em uma papelaria, garantindo integridade referencial no banco de dados, controle de estoque atualizado e aplicação consistente de descontos promocionais durante o fluxo de venda.

## Tecnologias Utilizadas
- **Linguagem e Interface:** C#, .NET Framework (Windows Forms)
- **Banco de Dados:** MySQL (`papelaria_db`)
- **Acesso a Dados e Arquitetura:** Padrão DAO, consultas parametrizadas e conector `MySql.Data`
- **Ferramentas de Desenvolvimento e Versionamento:** Visual Studio, MySQL Workbench, Git e GitHub

## Integrantes
- Yasmin Fernandes Martins - 924200061
- Karina Molon Alcanti - 924205236
- Eduarda da Silva Salvador - 924205233

## Modelo do Banco de Dados
O banco de dados **`papelaria_db`** é composto por 14 tabelas relacionais estruturadas com chaves primárias, chaves estrangeiras e restrições de integridade:

- **Cadastros base e acesso:** `usuarios`, `clientes`, `categorias`, `fornecedores`, `produtos`
- **Estoque e compras:** `estoque`, `movimentacoes_estoque`, `pedidos_compra`, `itens_pedido_compra`, `fornecedor_produto`
- **Vendas e promoções:** `vendas`, `itens_venda`, `promocoes`, `promocao_produto`

**A documentação da modelagem do banco de dados, incluindo o diagrama e sua estrutura, está disponível na pasta Documentacao do repositório.**

## Passo a Passo para Instalação

### 1. Pré-requisitos

Antes de iniciar, certifique-se de ter os seguintes programas instalados:

- **Visual Studio:** com suporte ao desenvolvimento de aplicações Windows Forms utilizando .NET Framework.
- **MySQL Server:** responsável pelo gerenciamento do banco de dados.
- **MySQL Workbench:** utilizado para acessar e executar scripts no banco de dados.

### 2. Baixar o projeto

1. Acesse o repositório do projeto no GitHub: https://github.com/y4sme/SistemaPapelaria
2. Clique no botão verde **Code**.
3. Selecione a opção **Download ZIP**.
4. Após o download, extraia o conteúdo do arquivo para uma pasta de sua preferência.

Não é necessário ter o Git instalado para realizar o download.

## Passo a Passo para Criação do Banco de Dados

1. Abra o **MySQL Workbench**.
2. Conecte-se ao servidor MySQL local.
3. Na pasta do projeto extraído, localize a pasta que contém o script SQL.
4. Abra o arquivo `script_papelaria.sql`.
5. Execute o script completo para criar o banco de dados `papelaria_db`, incluindo suas 14 tabelas, relacionamentos e dados iniciais de demonstração.

## Passo a Passo para Execução

### 1. Configurar a conexão com o banco de dados

1. Abra a pasta do projeto no Visual Studio.
2. Localize o arquivo responsável pela conexão com o MySQL.
3. Confira as informações de conexão:
   - **Server:** endereço do servidor MySQL.
   - **Port:** porta utilizada pelo MySQL (geralmente 3306).
   - **Database:** `papelaria_db`.
   - **UID:** usuário do banco de dados.
   - **PWD:** senha do usuário.
4. Caso necessário, ajuste essas informações conforme a configuração do seu ambiente.

### 2. Executar a aplicação

1. Abra o arquivo da solução (`.sln` ou `.slnx`) no Visual Studio.
2. Aguarde o carregamento do projeto.
3. Certifique-se de que o serviço do MySQL esteja iniciado.
4. Pressione **F5** ou clique em **Iniciar** para compilar e executar a aplicação Windows Forms.

### 3. Usuários para acesso

Após a abertura da tela de login, utilize uma das contas cadastradas nos dados iniciais de demonstração:

- **Administrador:** login `admin` | senha `123456`
- **Atendente:** login `caixa1` | senha `123456`

## Screenshots do Sistema

### Tela de Login
<img width="526" height="369" alt="LoginUsuario" src="https://github.com/user-attachments/assets/efccaacc-4a4c-4143-ad86-3d315b04d7f8" />

### Menu Principal
<img width="897" height="582" alt="MenuPrincipal" src="https://github.com/user-attachments/assets/ded58c8c-5b85-45e2-b927-11186ded5ee6" />

### CRUD Clientes
<img width="854" height="573" alt="CRUDClientes" src="https://github.com/user-attachments/assets/8249ab03-95b2-4a37-9133-9aa532100e91" />

### CRUD Categorias
<img width="798" height="528" alt="CRUDCategorias" src="https://github.com/user-attachments/assets/9935231d-af91-40fc-9d10-023574fff1ab" />

### CRUD Produtos
<img width="943" height="581" alt="CRUDProdutos" src="https://github.com/user-attachments/assets/3ff55315-6c46-4e8c-aed8-4c02a53a8e23" />

### CRUD Fornecedores
<img width="875" height="573" alt="CRUDFornecedores" src="https://github.com/user-attachments/assets/2f3982d2-d049-4be6-b921-e314a58bf7e3" />

### CRUD Usuários
<img width="867" height="570" alt="CRUDUsuários" src="https://github.com/user-attachments/assets/95305228-6169-43fc-b8e9-3f34897c12d2" />

### Controle de Estoque
<img width="973" height="624" alt="ControleEstoque" src="https://github.com/user-attachments/assets/428d1976-660e-49a5-83cd-b40abfde2a4e" />

### Registro de Vendas
<img width="955" height="561" alt="RegistroVendas" src="https://github.com/user-attachments/assets/9180b100-c7cd-4ab7-b177-7625db321b9e" />

### Histórico e Relatório de Vendas
<img width="980" height="631" alt="RelatórioVendas" src="https://github.com/user-attachments/assets/027f19ea-674d-455d-aab0-29dc5e7f42be" />
