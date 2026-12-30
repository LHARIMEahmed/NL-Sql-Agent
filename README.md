# Natural Language SQL Agent

An AI-powered customer database assistant built with **ASP.NET Core**, **Entity Framework Core**, **SQL Server**, and **Ollama**. It allows users to interact with customer data through natural language instead of manually writing SQL queries or calling database operations.

The application uses a locally running LLM (Qwen3) to understand user requests, select the appropriate tools, execute database operations through C# methods, and generate responses based on actual database results.

## Overview

Natural Language SQL Agent bridges the gap between natural language and traditional database operations.

Instead of manually querying a database, users can ask questions or request operations in everyday language. The AI interprets the request and decides which predefined backend tools should be executed.

**Example:**

> "Find all orders placed by Ahmed Lharime."

The agent can:
1. Identify the customer using their first and last name.
2. Retrieve the customer's ID.
3. Call the appropriate tool to retrieve their orders.
4. Use the returned database information to formulate a response.

## Features

- **Natural Language Interaction:** Ask questions and perform database operations using natural language.
- **LLM Integration:** Uses Qwen3 through Ollama for local language model inference.
- **Tool Calling:** Allows the LLM to select and invoke predefined C# methods based on user requests.
- **Customer Management:**
  - Retrieve a customer by ID.
  - Search for a customer by name.
  - Retrieve all customers.
  - Create a new customer.
  - Update customer information.
  - Delete a customer.
- **Order Retrieval:** Retrieve orders associated with a specific customer.
- **Multi-step Tool Execution:** Supports sequential tool calls when a request requires multiple database operations.
- **Asynchronous Operations:** Uses async/await and CancellationToken for database and HTTP operations.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET Core | Web API development |
| Entity Framework Core | ORM and database access |
| SQL Server | Relational database |
| Ollama | Local LLM runtime |
| Qwen3 | Language model |
| System.Text.Json | JSON serialization and deserialization |
| Dependency Injection | Service registration and dependency management |

## Architecture

The application follows a layered organization that separates application logic, domain models, and infrastructure concerns.

```text
NaturalLanguageSqlAgent
│
├── Application
│   ├── Abstractions
│   ├── Agent
│   └── DTOs
│
├── Domain
│   ├── Interfaces
│   └── Models
│
├── Infrastructure
│   ├── AI
│   │   └── Ollama
│   ├── Persistence
│   │   └── Configurations
│   └── Tools
│
├── Controllers
│   └── ChatController.cs
│
└── Program.cs
```

### How It Works

```text
User Request
     |
     v
ChatController
     |
     v
AgentService
     |
     v
Ollama (Qwen3)
     |
     v
Tool Selection
     |
     v
CustomerTools
     |
     v
Entity Framework Core
     |
     v
SQL Server
     |
     v
Tool Execution Result
     |
     v
Ollama (Qwen3)
     |
     v
Natural Language Response
```

The `AgentService` manages the conversation and tool execution loop. The LLM determines which available tool is relevant, while the actual database operations are executed by predefined C# methods in `CustomerTools`.

The application does not allow the model to execute arbitrary SQL statements. Database access is performed through the application's predefined methods.

## Getting Started

### Prerequisites

Make sure you have installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or SQL Server LocalDB
- [Ollama](https://ollama.com/)
- [Qwen3 model](https://ollama.com/library/qwen3)

### 1. Clone the Repository

```bash
git clone https://github.com/LHARIMEahmed/NL-Sql-Agent.git
cd NaturalLanguageSqlAgent
```

### 2. Download the LLM

Pull the Qwen3 model:

```bash
ollama pull qwen3
```

Start Ollama if it is not already running:

```bash
ollama serve
```

Ollama's default API endpoint is:

```text
http://localhost:11434
```

### 3. Configure the Database

Update the connection string in `appsettings.json` according to your SQL Server configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=NaturalLanguageSqlAgentDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Make sure the database and Entity Framework Core migrations are properly configured before running the application.

### 4. Run the Application

From the project directory:

```bash
dotnet restore
dotnet build
dotnet run
```

The API will start using the configured ASP.NET Core launch settings.

## API Usage

The application exposes a chat endpoint.

**Endpoint:**

```http
POST /api/Chat
```

**Request Body:**

```json
{
  "message": "Find all customers"
}
```

**Example natural language requests:**

```text
Show me all customers.

Find customer with ID 5.

Find Ahmed L'harime.

Create a customer named John Doe with phone number
123456789 and email john@example.com.

Update customer 5's email to john.doe@example.com.

Show me all orders belonging to Ahmed Lharime.

How many customers are registered in the database?
```

The API returns a natural language response generated using the database results.

## Current Limitations

This project is a personal development project and is not intended as a production-ready database management platform.

- The available database operations are predefined rather than dynamically generated from arbitrary database schemas.
- The current implementation focuses on customer and order management.
- The LLM relies on predefined tool descriptions and system instructions.
- Destructive operations require additional server-side safeguards before production use.
- Authentication, authorization, automated testing, and production deployment configurations are not currently implemented.

## Future Improvements

Potential improvements include:

- Implementing automated unit and integration tests.
- Adding authentication and authorization.
- Introducing server-side confirmation for destructive operations.
- Improving logging and error handling.
- Supporting additional database entities and operations.
- Adding a frontend chat interface.
- Improving configuration for deployment environments.

## Author

**Ahmed L'harime**

Junior Software Engineer | .NET Backend Development | AI Integration

[GitHub](https://github.com/YOUR_USERNAME) · [LinkedIn](https://www.linkedin.com/in/ahmed-l-harime/)
