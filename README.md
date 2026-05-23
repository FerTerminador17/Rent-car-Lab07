# 🚗 RentACar — Sistema de Locação de Veículos com Azure

Projeto desenvolvido como parte do **LAB07** da DIO — Microsoft Application Platform.

Sistema completo de locação de veículos integrado com os principais serviços da Microsoft Azure, utilizando arquitetura orientada a eventos com mensageria assíncrona.

---

## 🏗️ Arquitetura

```text
HTTP Request
    ↓
  DNS Azure
    ↓
Front RentACar (Frontend)
    ↓
BFF RentACar (Node.js API)
    ↓
fila-locacao-auto (Azure Service Bus)
    ↓
fnSBRentProcess (Azure Function)
    ↓
SQL Database ←→ payment-queue (Service Bus)
                      ↓
              fnPaymanet (Azure Function)
                      ↓
              Cosmos DB (PaymentsStatus)
                      ↓
              notification-queue (Service Bus)
                      ↓
              Logic App (EmailNotification)
                      ↓
                Send Email ✅
```

---

## 🛠️ Tecnologias Utilizadas

| Serviço | Descrição |
|---|---|
| **Azure Service Bus** | Mensageria assíncrona entre os componentes |
| **Azure Functions (.NET 8)** | Processamento de locações e pagamentos |
| **Azure SQL Database** | Armazenamento dos dados de locação |
| **Azure Cosmos DB** | Armazenamento do status de pagamentos |
| **Azure Logic Apps** | Automação do envio de e-mail |
| **Azure Container Apps** | Hospedagem do BFF Node.js |
| **Azure Container Registry** | Registro de imagens Docker |
| **Azure Key Vault** | Gerenciamento de segredos e credenciais |
| **Azure Application Insights** | Monitoramento e telemetria |

---

## 📁 Estrutura do Projeto

```text
📁 RentACar
├── 📁 BFF-RentACar          # API Node.js (Backend For Frontend)
├── 📁 fnSBRentProcess       # Azure Function — Processa locações
├── 📁 fnPaymanet            # Azure Function — Processa pagamentos
├── 📁 frontend              # Site HTML/CSS/JS para locação
│   ├── index.html
│   ├── style.css
│   └── script.js
└── 📁 screenshots           # Imagens do projeto
    ├── arquitetura.png
    ├── frontend.png
    ├── cosmosdb.png
    ├── logicapp.png
    ├── emails.png
    └── email_body.png
```

---

## 🔄 Fluxo Completo

1. **Usuário** preenche o formulário no frontend com os dados do aluguel
2. **BFF API** recebe a requisição e envia para a fila `fila-locacao-auto` no Service Bus
3. **fnSBRentProcess** consome a mensagem, salva no SQL Database e envia para `payment-queue`
4. **fnPaymanet** processa o pagamento (Aprovado/Reprovado/Em análise), salva no Cosmos DB e envia para `notification-queue` se aprovado
5. **Logic App** consome a `notification-queue` e envia e-mail de confirmação para o cliente

---

## ⚙️ Configuração das Variáveis de Ambiente

### fnSBRentProcess
```ini
ServiceBusConnection   = Endpoint=sb://...
ServiceBusQueue        = payment-queue
SqlConnectionString    = Server=tcp:...
AzureWebJobsStorage    = DefaultEndpointsProtocol=https;...
```

### fnPaymanet
```ini
ServiceBusConnection   = Endpoint=sb://...
NotificationQueue      = notification-queue
CosmosDBConnection     = AccountEndpoint=https://...
CosmosDb               = paymantDB
CosmosContainer        = paymantcontainer
AzureWebJobsStorage    = DefaultEndpointsProtocol=https;...
```

---

## 🚀 Como Executar Localmente

### BFF (Node.js)
```bash
cd BFF-RentACar
npm install
npm start
```

### Azure Functions
```bash
cd fnSBRentProcess
func start
```
```bash
cd fnPaymanet
func start
```

### Frontend
Abra o arquivo `frontend/index.html` diretamente no navegador ou utilize a extensão **Live Server** no VS Code.

---

## 📸 Screenshots do Projeto

### 1. Diagrama da Arquitetura do Projeto
![Arquitetura](./screenshots/arquitetura.png)

### 2. Frontend — Formulário de Locação
![Frontend](./screenshots/frontend.png)

### 3. Azure Cosmos DB — Dados de Pagamento
![CosmosDB](./screenshots/cosmosdb.png)

### 4. Azure Logic Apps — Fluxo de E-mail
![LogicApp](./screenshots/logicapp.png)

### 5. Caixa de Entrada — E-mails Recebidos
![Emails](./screenshots/emails.png)

### 6. Corpo do E-mail de Confirmação
![Email Body](./screenshots/email_body.png)

---

## 📧 E-mail de Confirmação

O cliente recebe uma notificação automática e formatada por e-mail contendo:

- Nome completo
- E-mail
- Modelo do veículo
- Tempo de aluguel selecionado
- Status do pagamento consolidado
- 🔑 ID exclusivo da reserva

---

## 📚 Aprendizados

- Arquitetura orientada a eventos (Event-Driven Architecture) com Azure Service Bus
- Criação de Azure Functions com triggers associados a filas de mensageria
- Integração e persistência relacional e NoSQL utilizando Azure SQL e Cosmos DB
- Automação sem código (Low-Code/No-Code) para notificações utilizando Azure Logic Apps
- Gerenciamento de containers escaláveis através do Azure Container Apps

---

## 👨‍💻 Autor

Desenvolvido por **Erlan Fernando Aysa Rosado** durante o **LAB07 — Microsoft Application Platform** da [DIO](https://www.dio.me)

[![GitHub](https://img.shields.io/badge/GitHub-digitalinnovationone-blue)](https://github.com/digitalinnovationone/Microsoft_Application_Platform)
