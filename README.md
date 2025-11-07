# 🍽️ RestaurantSystem — Sistema de Pedidos para Restaurantes

Um sistema simples, rápido e eficiente para gerenciamento de pedidos em restaurantes, desenvolvido com **ASP.NET Core MVC**, **Entity Framework Core** e **SQLite**.

O sistema permite registrar pedidos, separar automaticamente por setor (Cozinha ou Copa), acompanhar o andamento e visualizar o histórico completo.

---

## 🚀 Tecnologias Utilizadas

- **ASP.NET Core MVC 9**
- **C#**
- **Entity Framework Core**
- **SQLite**
- **Bootstrap 5**
- **Razor Views**
- **LINQ**

---

## ✅ Funcionalidades do Sistema

### 📝 Cadastro de Pedidos
- Seleção do produto
- Nome do solicitante
- Mesa
- Quantidade
- Seção atribuída automaticamente:
  - **Cozinha** → para pratos
  - **Copa** → para bebidas

---

### 🍳 Tela da Cozinha
- Exibe pedidos destinados à **Cozinha**
- Controle de status: *Em preparo*, *Pronto* e *Entregue*
- Exibição clara e organizada dos pedidos ativos

---

### ☕ Tela da Copa
- Igual à cozinha, mas filtrando apenas pedidos da **Copa**

---

### 🏠 Dashboard / Home

- Formulário para novo pedido  
- Pedidos ativos (agrupados por seção)  
- Histórico completo  
- Produtos carregados via banco de dados  
- Lista dinâmica usando LINQ

---

## 🔧 Como configurar o Banco e Rodar o Projeto

Este projeto utiliza **SQLite**, então não é necessário instalar nenhum servidor de banco de dados.

### ✅ 1. Instale as ferramentas do Entity Framework Core e os demais pacotes necessários (caso ainda não tenha)

```sh
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.AspNetCore.Identity.UI
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### ✅ 2. Restaurar dependências do projeto

```sh
dotnet restore
```

### ✅ 3. Criar as migrations (caso ainda não existam)

```sh
dotnet ef migrations add InitialCreate
```

### ✅ 4. Criar o banco de dados SQLite

```sh
dotnet ef database update
```

### Isso irá criar automaticamente o arquivo:

```sh
restaurant.db
```

### ✅ 5. Executar o sistema

```sh
dotnet run
```

### A aplicação estará disponível em:

```sh
http://localhost:5265
```

### Baixe a extensão no VS Code para visualizar o banco:

```sh
SQLite -- alexcvzz
```

---

## 👨‍💻 Desenvolvido por

<table>
  <tr>
    <td align="center">
      <a href="#">
         <img src="https://avatars.githubusercontent.com/u/89953265?v=4" width="100px;" alt="Foto de Davi Afonso no GitHub"/><br>
        <sub>
          <b>Davi Afonso</b>
        </sub>
      </a>
    </td>
</table>





