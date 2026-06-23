# 📘 LogAgent – MCP Log Analysis Agent  
**A .NET 10 Production‑Ready Intelligent Log Analysis Agent using MCP Architecture**

این پروژه شامل دو بخش اصلی است:

- **LogAgent.McpServer** → یک Web API حرفه‌ای که ابزار GetLogs را از طریق MCP‑Style API ارائه می‌دهد  
- **LogAgent.AgentClient** → یک Agent هوشمند که سؤال کاربر را تحلیل می‌کند، ابزار مناسب را انتخاب می‌کند، از MCP Server لاگ می‌گیرد و علت خطا را استخراج می‌کند  

این سیستم شبیه یک **مهندس DevOps ارشد** عمل می‌کند و می‌تواند خطاهای سرویس‌ها را از روی لاگ‌ها تحلیل کند.

---

## 🏗️ معماری کلی پروژه

```
User Question
      │
      ▼
Agent Client (Console App)
      │
      ├── Agent Model (Mock / Replaceable)
      ├── Tool Selection
      ├── Parameter Extraction
      ▼
MCP Client (HTTP)
      │
      ▼
MCP Server (Web API)
      │
      ▼
GetLogs Tool
      │
      ▼
Simulated Elasticsearch Logs
```

---

## 📂 ساختار Solution

```
solutions/
└── csharp/<username>/
    ├── src/
    │   ├── LogAgent.McpServer/        → Web API + Health Check + Docker
    │   ├── LogAgent.AgentClient/      → Intelligent Agent Console App
    │   └── LogAgent.Contracts/        → Shared DTOs
    ├── tests/
    │   └── LogAgent.AgentClient.Tests → Unit Tests + MockHttpHandler
    ├── README.md
    └── LogAgent.slnx
```

---

## 🚀 ویژگی‌های کلیدی

### 🔹 LogAgent.McpServer (Web API)
- ASP.NET Core Minimal API  
- Endpointهای MCP‑Style:
  - `GET /tools`
  - `POST /tools/GetLogs`
  - `GET /health`
- Health Check استاندارد  
- Fake Elasticsearch Log Provider  
- Dockerfile آماده اجرا  
- Logging استاندارد  

### 🔹 LogAgent.AgentClient (Console App)
- تحلیل فارسی سؤال کاربر  
- استخراج سرویس و بازه زمانی  
- انتخاب ابزار مناسب (GetLogs)  
- ساخت ToolCall استاندارد  
- ارتباط HTTP با MCP Server  
- تحلیل لاگ و تولید گزارش انسانی  
- معماری لایه‌مند و قابل تست  

### 🔹 تست‌ها
- تست AgentModel  
- تست LogAnalyzer  
- تست MCP Client با MockHttpMessageHandler  
- تست سناریوهای واقعی  

---

## 🧠 جریان کامل اجرای Agent

### ورودی کاربر:
```
چرا سرویس پرداخت در ۱۵ دقیقه گذشته خطای ۵۰۰ می‌دهد؟
```

### تصمیم Agent:
```json
{
  "name": "GetLogs",
  "arguments": {
    "serviceName": "PaymentService",
    "minutesAgo": 15
  }
}
```

### خروجی MCP Server:
```
[ERROR] - PaymentService - Database connection timeout after 30000ms on SQL-Server-01
```

### خروجی نهایی Agent:
```
بررسی لاگ‌های ۱۵ دقیقه گذشته نشان می‌دهد سرویس پرداخت به دلیل Timeout در اتصال به دیتابیس SQL-Server-01 دچار خطای ۵۰۰ شده است. سرور دیتابیس پس از ۳۰ ثانیه به درخواست پاسخ نداده است.
```

---

## 🛠️ نحوه اجرا

### ۱. Build پروژه

```bash
dotnet restore
dotnet build
```

---

### ۲. اجرای MCP Server

#### اجرای مستقیم:

```bash
dotnet run --project src/LogAgent.McpServer
```

#### اجرای Docker:

```bash
docker build -t logagent-mcpserver ./src/LogAgent.McpServer
docker run -p 8080:8080 logagent-mcpserver
```

---

### ۳. اجرای Agent Client

```bash
dotnet run --project src/LogAgent.AgentClient
```

سپس سؤال خود را وارد کنید:

```
چرا سرویس پرداخت در ۱۵ دقیقه گذشته خطای ۵۰۰ می‌دهد؟
```

---

## 🧪 اجرای تست‌ها

```bash
dotnet test
```

تست‌ها شامل:

- استخراج سرویس و دقیقه  
- ساخت ToolCall  
- تحلیل لاگ  
- ارتباط MCP Client با MockHttpHandler  

---

## 🔄 جایگزینی MockAgentModel با LLM واقعی

معماری AgentClient طوری طراحی شده که مدل Agent پشت یک Interface قرار دارد:

```csharp
public interface IAgentModel
{
    Task<AgentDecision> DecideAsync(...);
}
```

برای اتصال LLM واقعی:

1. یک کلاس جدید مثل `OpenAiAgentModel` بسازید  
2. آن را در DI جایگزین کنید:

```csharp
services.AddSingleton<IAgentModel, OpenAiAgentModel>();
```

بدون تغییر در منطق اصلی برنامه.

---

## 📌 محدودیت‌ها و فرضیات

- اتصال واقعی به Elasticsearch وجود ندارد  
- لاگ‌ها شبیه‌سازی شده‌اند  
- AgentModel فعلی Mock است  
- MCP Server از طریق HTTP شبیه‌سازی شده است  
- پروژه با .NET 10 نوشته شده است  

---

## 🎯 نتیجه

این پروژه یک **پیاده‌سازی کامل، حرفه‌ای و استاندارد** از یک MCP‑Based Intelligent Log Analysis Agent است که:

- ابزارها را کشف می‌کند  
- ToolCall می‌سازد  
- لاگ‌ها را از MCP Server می‌گیرد  
- خطا را تحلیل می‌کند  
- گزارش انسانی تولید می‌کند  


