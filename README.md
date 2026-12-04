# EcoTrack ESG API - Gestão de Resíduos e Coleta Seletiva (.NET Core 8 MVVM) ♻️

Web Service RESTful corporativo desenvolvido em **ASP.NET Core 8** (C#) com arquitetura **MVVM (Model - View - ViewModel)**, **Entity Framework Core Migrations** (compatível com **Oracle Database FIAP**, **SQL Server LocalDB** e **SQLite**), **Otimização de Consultas e Paginação (`AsNoTracking`, Índices e `PagedViewModel<T>`)**, **Validações Avançadas (`DataAnnotations` + `IValidatableObject`)**, **Tratamento Global de Exceções (`IExceptionHandler` / RFC 7807 `ProblemDetails`)**, **Segurança JWT Bearer & RBAC** e **Testes Automatizados com xUnit**.

---

## 👥 Integrantes do Grupo
* **Kendra Aparecida Albertina da Cruz Riquena** – RM: 566849
* **Leticia de Lima Araujo** – RM: 567639
* **Daniel Dias Arruda** – RM: 568149
* **Renatta Schunemann Moreira** – RM: 567110

---

## 🎯 Objetivo e Alinhamento com ESG (Reciclagem e Coleta Seletiva)
1. **Rastreamento da coleta seletiva e descarte correto**: validação automática se o resíduo descartado corresponde ao tipo aceito pelo ecoponto.
2. **Alertas automáticos para coleta de recicláveis**: quando o contêiner atinge `LimiteAlertaKg`, o status passa automaticamente para `CHEIO`, uma notificação é gerada e uma ordem de serviço de coleta seletiva (`TB_COLETA`) é aberta imediatamente.
3. **Notificações educativas aos usuários**: ao realizar um descarte incorreto, o usuário recebe feedback imediato (`MensagemOrientacao`) com a destinação sustentável correta recomendada.
4. **Ciclo de vida sustentável**: ao concluir a coleta (`PATCH /api/coletas/{id}/concluir`), o contêiner é esvaziado (`VolumeAtualKg = 0`), o volume recolhido é contabilizado nas métricas ESG e o ecoponto é reativado automaticamente para `ATIVO`.

---

## 🏛️ Arquitetura MVVM e Critérios Técnicos (.NET Core 8)

* **Models (`EcoTrack.Esg.Api/Models`)**: Mapeamento das tabelas corporativas `TB_TIPO_RESIDUO`, `TB_PONTO_COLETA`, `TB_DESCARTE`, `TB_COLETA`, `TB_NOTIFICACAO` e `TB_USUARIO`.
* **ViewModels (`EcoTrack.Esg.Api/ViewModels`)**: Separação entre a camada de apresentação e a lógica de negócios, com cálculo de `PercentualOcupacao`, paginação via `PagedViewModel<T>` e validação customizada (`IValidatableObject`).
* **AutoMapper (`EcoTrack.Esg.Api/Mappings/MappingProfile.cs`)**: Conversão entre `Models` e `ViewModels`.
* **Banco de Dados e Migrations (`EcoTrack.Esg.Api/Data/Migrations`)**:
  * Migrações geradas via **EF Core Migrations** (`InitialCreateEsgSchema`) contendo criação de tabelas, chaves estrangeiras, **índices de performance** (`IDX_TB_*`) e **Seed Data** completo.
  * Scripts SQL de migração também incluídos em `EcoTrack.Esg.Api/Data/Migrations/SqlScripts/` (Oracle / SQL).
  * Suporte configurável em `appsettings.json` (`DatabaseProvider`: `"Sqlite"`, `"Oracle"`, `"SqlServer"` ou `"InMemory"`).
* **Otimização de Consultas**: Uso de `.AsNoTracking()` em todas as consultas de leitura, índices nas colunas de filtro (`status`, `id_ponto`, `descarte_correto`, `data_descarte`) e paginação no banco via `.Skip(page * size).Take(size)`.
* **Segurança JWT Bearer e RBAC**: Autenticação stateless com perfis `ADMIN`, `OPERADOR` e `CIDADAO` protegendo endpoints críticos (`[Authorize(Roles = "ADMIN")]` e `[Authorize(Roles = "ADMIN,OPERADOR")]`).

---

## 📬 Endpoints RESTful Implementados

| Recurso | Método & Rota | Descrição | Segurança |
| :--- | :--- | :--- | :--- |
| **1. Autenticação** | `POST /api/auth/login` | Autentica usuário e retorna token Bearer JWT | Público |
| **1. Autenticação** | `POST /api/auth/register` | Registra novo usuário e retorna token JWT | Público |
| **2. Tipos de Resíduos** | `GET /api/tipos-residuos?page=0&size=10` | Lista paginada do catálogo de resíduos | Público |
| **2. Tipos de Resíduos** | `GET /api/tipos-residuos/{id}` | Detalhes e orientação de destinação correta | Público |
| **2. Tipos de Resíduos** | `POST /api/tipos-residuos` | Cadastra novo tipo de resíduo | `ADMIN` |
| **2. Tipos de Resíduos** | `PUT /api/tipos-residuos/{id}` | Atualiza diretrizes de resíduo | `ADMIN` |
| **2. Tipos de Resíduos** | `DELETE /api/tipos-residuos/{id}` | Remove tipo de resíduo sem vínculo | `ADMIN` |
| **3. Pontos de Coleta** | `GET /api/pontos-coleta?status=ATIVO&page=0&size=10` | Lista paginada de ecopontos com ocupação (%) | Público |
| **3. Pontos de Coleta** | `GET /api/pontos-coleta/{id}` | Detalhes do ecoponto | Público |
| **3. Pontos de Coleta** | `POST /api/pontos-coleta` | Cadastra novo ecoponto inteligente | `ADMIN`, `OPERADOR` |
| **3. Pontos de Coleta** | `PUT /api/pontos-coleta/{id}` | Atualiza capacidade e limites do ecoponto | `ADMIN`, `OPERADOR` |
| **3. Pontos de Coleta** | `PATCH /api/pontos-coleta/{id}/status` | Altera status operacional (`ATIVO`, `CHEIO`, `INATIVO`) | `ADMIN`, `OPERADOR` |
| **3. Pontos de Coleta** | `DELETE /api/pontos-coleta/{id}` | Exclui ecoponto sem histórico | `ADMIN` |
| **4. Descartes ESG** | `GET /api/descartes?correto=S&page=0&size=10` | Histórico paginado de descartes | Público |
| **4. Descartes ESG** | `GET /api/descartes/{id}` | Detalhes de um descarte | Público |
| **4. Descartes ESG** | `POST /api/descartes` | Registra descarte, valida conformidade e aciona coleta automática | Público |
| **5. Coletas Seletivas** | `GET /api/coletas?status=SOLICITADA&page=0&size=10` | Lista paginada de ordens de coleta | Público |
| **5. Coletas Seletivas** | `GET /api/coletas/{id}` | Detalhes da ordem de coleta | Público |
| **5. Coletas Seletivas** | `POST /api/coletas/solicitar` | Solicitação manual de coleta seletiva | `ADMIN`, `OPERADOR` |
| **5. Coletas Seletivas** | `PATCH /api/coletas/{id}/concluir` | Conclui coleta, esvazia contêiner e reativa ecoponto | `ADMIN`, `OPERADOR` |
| **5. Coletas Seletivas** | `PATCH /api/coletas/{id}/cancelar` | Cancela ordem de coleta pendente | `ADMIN`, `OPERADOR` |
| **6. Notificações** | `GET /api/notificacoes?page=0&size=10` | Lista paginada de notificações e alertas | Público |
| **6. Notificações** | `GET /api/notificacoes/pendentes?page=0&size=10` | Fila paginada de alertas pendentes | Público |
| **6. Notificações** | `PATCH /api/notificacoes/{id}/marcar-enviada` | Marca notificação como `ENVIADO` | `ADMIN`, `OPERADOR` |
| **7. Dashboard ESG** | `GET /api/dashboard/indicadores` | Indicadores consolidados e taxa de conformidade ESG (%) | Público |

---

## 🧪 Testes Unitários e de Integração com xUnit

Todos os 7 Controllers possuem testes automatizados utilizando **xUnit** e `WebApplicationFactory<Program>`, validando o retorno de **HTTP Status Code 200 OK** (`response.EnsureSuccessStatusCode()`), paginação, regras ESG, validações e segurança JWT:

```bash
dotnet test
```

---

## 🐳 Execução via Docker ou Local

### Opção 1: Docker / Docker Compose
Configure as variáveis `ORACLE_CONNECTION_STRING` e `JWT_KEY` em um arquivo `.env` local (não versionado) antes de iniciar. A chave JWT deve ter pelo menos 32 caracteres.
```bash
docker compose up --build
```
A API estará disponível em `http://localhost:8080/swagger`.

### Opção 2: Execução Local no VS Code (.NET 8 CLI)
O ambiente `Development` usa um banco em memória com dados de demonstração. Os dados são reiniciados quando a API é encerrada.
```bash
dotnet run --project EcoTrack.Esg.Api --urls "http://localhost:8080"
```
* **Swagger UI**: `http://localhost:8080/swagger`
* **Insomnia / Postman**: Importe os arquivos das pastas `insomnia/` ou `postman/` (ou do pacote `EcoTrack_ESG_API_Postman_Insomnia.zip`).

### Fluxo das coleções Insomnia e Postman
1. Envie `Login (Admin)` primeiro. Insomnia referencia a resposta do login; Postman salva o token em `tokenJwt`. O login de cidadão não substitui o token administrativo.
2. Envie as requisições na ordem exibida na coleção. As exclusões referenciam os IDs retornados pelas respectivas criações; a exclusão do ecoponto criado é possível porque ele ainda não possui histórico.
3. `Registrar Novo Usuário` e `Cadastrar Novo Tipo de Resíduo` usam valores únicos para permitir repetir a coleção.
4. `Cancelar Ordem de Coleta` cancela a solicitação criada por `Solicitar Coleta Manual`, enquanto a conclusão atua sobre a ordem de demonstração `1`.

