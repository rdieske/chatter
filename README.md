# Chatter - Microservices AI Playground

## 🧪 Purpose
This project serves as an **experimental playground** to explore and integrate cutting-edge technologies in the modern .NET ecosystem. It is designed to be a sandbox for implementing and testing architectures involving:
- **Artificial Intelligence** (Semantic Kernel, Agents)
- **Microservices Architecture**
- **Event-Driven Systems** (Redis Pub/Sub)
- **Real-Time Communication** (Server-Sent Events)
- **Modern Data Access** (Entity Framework Core)

The (artificial) goal is to build a "Thinking" Chatbot system that interacts with IoT sensors and external data (Weather) through a decoupled, scalable architecture.

## 🚀 Tech Stack
- **.NET 10 Preview**: Leveraging the latest SDK features.
- **ASP.NET Core**: For high-performance Web APIs and Gateways.
- **Microsoft Semantic Kernel**: Orchestrating AI agents and plugins.
- **Redis**: As a lightweight Event Bus for inter-service communication.
- **Entity Framework Core (Sqlite)**: For structured data persistence.
- **Docker & Docker Compose**: For container orchestration and easy local development.
- **Vanilla JS / HTML**: For a lightweight, dependency-free frontend to test streaming protocols.

## 🏗️ Architecture & SOLID Design
The project follows a **Clean Architecture** approach, ensuring separation of concerns and adherence to SOLID principles.

### 1. Gateway (BFF - Backend for Frontend)
- **Responsibility**: Acts as the single entry point for the client. It handles the "Chat Protocol" (SSE), manages the simulated "Thinking" UI state, and routes requests to backend services.
- **SOLID Principle**: **Interface Segregation**. The Client doesn't need to know about 5 different microservices; it only relies on the Gateway's specific contract.

### 2. Microservices
Each service handles a specific **Bounded Context**:

- **🤖 AI Service (The Brain)**
    - **Responsibility**: Pure intelligence and orchestration. It receives a prompt and decides which tools (Plugins) to call.
    - **Design**: It does not know *how* to get weather or save data; it just invokes the *interface* of a Plugin.

- **🌦️ Weather Service (The Tool)**
    - **Responsibility**: Provides data. Accessible via HTTP. 
    - **Design**: **Single Responsibility**. It does one thing: serves weather data.

- **📡 Sensor Service (The Producer)**
    - **Responsibility**: Ingests IoT data (POST requests) and **Publishes** events to Redis.
    - **Design**: **Open/Closed**. New sensor types can be added without modifying the consumer logic.

- **💾 Telemetry Service (The Consumer)**
    - **Responsibility**: Listens to Redis events and **Persists** them to the Database.
    - **Design**: Decoupled from the Producer. If the Sensor Service goes down, the Telemetry Service just waits.

### 3. Shared Layer
- **Responsibility**: Defines the **Contracts** (DTOs) and Shared Logic.
- **SOLID Principle**: **Dependency Inversion**. High-level modules (Services) depend on abstractions/contracts defined here, not on concrete implementations of other services.

### 4. Database Layer
- **Responsibility**: Encapsulates data access logic (DbContext).
- **Design**: Kept as a separate Class Library (`Chatter.Database`) to allow multiple services (e.g., Telemetry Saver and future AI History Reader) to share the same data definitions without code duplication.

## 🏃 Getting Started
Run the entire stack with Docker Compose:

```bash
docker-compose up -d --build
```

Access the Chat UI at: `http://localhost:8080`
