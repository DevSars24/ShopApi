# 🛒 ShopApi — ASP.NET Core 8 Demo with DebugProbe

> A fully functional e-commerce REST API built with **ASP.NET Core 8**, purpose-built to showcase real-time HTTP diagnostics using **DebugProbe.AspNetCore** — a zero-proxy debugging middleware that gives you a live request inspector right inside your app.

---

## 📚 Table of Contents

- [Overview](#overview)
- [Libraries Used](#libraries-used)
- [How DebugProbe Works](#how-debugprobe-works)
- [DebugProbe Configuration In This Project](#debugprobe-configuration-in-this-project)
- [Request Flow — Mermaid Diagram](#request-flow--mermaid-diagram)
- [DebugProbe Middleware Pipeline](#debugprobe-middleware-pipeline)
- [Environment Comparison Flow](#environment-comparison-flow)
- [Project Structure](#project-structure)
- [API Endpoints](#api-endpoints)
- [Getting Started](#getting-started)
- [🐞 Real Debugging Scenario — Planted Bug Walkthrough](#-real-debugging-scenario--planted-bug-walkthrough)
- [🚀 Proposed Roadmap Features](#-proposed-roadmap-features)
- [📣 Marketing Angle — Before vs After](#-marketing-angle--before-vs-after)

---

## 🧭 Overview

**ShopApi** is a sample ASP.NET Core 8 Web API that simulates a real-world shopping backend with three domains: **Products**, **Orders**, and **Payments**. It ships with seeded in-memory data and intentional edge-case scenarios (simulated lag, staging errors) that make it an ideal playground for debugging with **DebugProbe**.

---

## 📦 Libraries Used

### 1. 🔬 `DebugProbe.AspNetCore` — v1.6.6

> **NuGet:** [`DebugProbe.AspNetCore`](https://www.nuget.org/packages/DebugProbe.AspNetCore)
> **Website:** [debugprobe.dev](https://debugprobe.dev)

The star of this project. DebugProbe is a **zero-proxy HTTP diagnostic middleware** for ASP.NET Core. It intercepts every request and response inside the pipeline and exposes them through a built-in browser dashboard at `/debug`.

| Feature | Description |
|---|---|
| 🔍 Request Inspector | View method, route, headers, query params, body, and duration |
| 📊 Response Capture | Inspect status codes, response headers, and body payloads |
| ⚡ Performance Timing | See exact millisecond duration for every request |
| 🌍 Environment Comparison | Compare local vs staging vs production traces side by side |
| ❌ Error Inspection | View failed requests with exception details in-context |
| 🎨 JSON Pretty-Print | Formatted JSON payloads for easy readability |
| 🔐 Production Support | Configurable auth, redaction, and access restrictions |
| 📡 Outgoing HTTP Capture | Monitor HttpClient calls made from your API |

**How it is registered in this project (`Program.cs`):**

```csharp
// Register DebugProbe services
builder.Services.AddDebugProbe(options =>
{
    options.MaxEntries              = 50;        // Keep last 50 requests in memory
    options.MaxBodyCaptureSizeKb    = 256;       // Capture up to 256KB of body
    options.AllowLocalCompareTargets = true;     // Enable cross-env comparison
    options.CaptureOutgoingHttpClientRequests = true; // Also capture HttpClient calls
    options.AllowUiInProduction     = true;      // Allow /debug UI in production
});

// Activate middleware — must be FIRST in the pipeline
app.UseDebugProbe();
```

> [!IMPORTANT]
> `app.UseDebugProbe()` must be registered **before all other middleware** so it can intercept every request, including those that may short-circuit the pipeline (e.g., auth failures).

---

### 2. 📄 `Swashbuckle.AspNetCore` — v6.6.2

> **NuGet:** [`Swashbuckle.AspNetCore`](https://www.nuget.org/packages/Swashbuckle.AspNetCore)

Provides the **Swagger / OpenAPI** documentation UI. Automatically generates an interactive API specification from controller annotations (`[ProducesResponseType]`, route attributes, etc.).

| Component | Purpose |
|---|---|
| `Swashbuckle.AspNetCore.Swagger` | Core OpenAPI document generation |
| `Swashbuckle.AspNetCore.SwaggerGen` | Reflects over controllers to build the schema |
| `Swashbuckle.AspNetCore.SwaggerUI` | Serves the interactive Swagger UI at `/swagger` |

**Registration in `Program.cs`:**

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title   = "ShopApi - DebugProbe Demo",
        Version = "v1"
    });
});

app.UseSwagger();
app.UseSwaggerUI();
```

**Access:** Navigate to `http://localhost:{port}/swagger` when the app is running.

---

### 3. 🏗️ `Microsoft.AspNetCore` (Built-in — .NET 8 SDK)

The core ASP.NET Core framework. Key built-in features used:

| API | Usage |
|---|---|
| `WebApplication.CreateBuilder` | Bootstraps the host and DI container |
| `AddControllers()` | Registers MVC controller routing |
| `AddSingleton<T>()` | Registers in-memory services (no database) |
| `AddEndpointsApiExplorer()` | Enables minimal API endpoint discovery for Swagger |
| `IConfiguration` | Reads `appsettings.json` (e.g. `IsStaging` flag) |
| `[ApiController]` | Enables automatic model validation & 400 responses |
| `[ProducesResponseType]` | Declarative response metadata for OpenAPI |

---

## 🔍 How DebugProbe Works

DebugProbe works as **ASP.NET Core middleware** — it wraps every incoming request and captures the full HTTP conversation (request + response) before storing it in a circular in-memory buffer.

```mermaid
sequenceDiagram
    participant Client as 🌐 HTTP Client
    participant DP as 🔬 DebugProbe Middleware
    participant Pipeline as ⚙️ ASP.NET Pipeline
    participant Controller as 🎮 Controller
    participant Dashboard as 📊 /debug Dashboard

    Client->>DP: HTTP Request arrives
    DP->>DP: Capture: method, route, headers,<br/>query params, body, timestamp
    DP->>Pipeline: Forward to next middleware
    Pipeline->>Controller: Route to Controller Action
    Controller-->>Pipeline: ActionResult (200, 404, 500...)
    Pipeline-->>DP: Response flows back
    DP->>DP: Capture: status code, headers,<br/>body, duration (ms)
    DP->>DP: Store entry in circular buffer<br/>(MaxEntries = 50)
    DP-->>Client: Return original response (unchanged)

    Dashboard->>DP: Browser polls /debug
    DP-->>Dashboard: Stream captured entries as JSON
```

> **Zero overhead to the client** — DebugProbe captures data transparently and returns the original response without modification.

---

## ⚙️ DebugProbe Configuration In This Project

| Option | Value | Purpose |
|---|---|---|
| `MaxEntries` | `50` | Circular buffer size — oldest entries are dropped |
| `MaxBodyCaptureSizeKb` | `256` | Prevents memory bloat on large payloads |
| `AllowLocalCompareTargets` | `true` | Enables cross-environment diff comparison |
| `CaptureOutgoingHttpClientRequests` | `true` | Also traces outbound `HttpClient` calls |
| `AllowUiInProduction` | `true` | Enables `/debug` dashboard even in prod mode |

**Dashboard URL:** `http://localhost:{port}/debug`

---

## 🗂️ Request Flow — Mermaid Diagram

Full end-to-end flow from client through libraries to response:

```mermaid
flowchart TD
    A[🌐 HTTP Client<br/>Postman / Browser / Swagger UI] -->|HTTP Request| B

    subgraph Middleware_Pipeline ["⚙️ ASP.NET Core Middleware Pipeline"]
        B["🔬 DebugProbe.AspNetCore<br/><i>Captures request + response</i>"]
        C["🔀 HTTPS Redirection"]
        D["🔑 Authorization"]
        E["🗺️ Controller Routing<br/><i>MapControllers()</i>"]
    end

    B --> C --> D --> E

    subgraph Controllers ["🎮 API Controllers"]
        F["📦 ProductsController<br/>GET/POST/PUT/DELETE /api/products"]
        G["📋 OrdersController<br/>GET/POST /api/orders<br/>GET /api/orders/performance-demo"]
        H["💳 PaymentsController<br/>POST /api/payments/process"]
    end

    E --> F & G & H

    subgraph Services ["🧩 Service Layer (Singleton)"]
        I["IProductService → ProductService"]
        J["IOrderService → OrderService"]
        K["IPaymentService → PaymentService"]
    end

    F --> I
    G --> J
    H --> K

    subgraph Data ["💾 In-Memory Data"]
        L["List&lt;Product&gt;<br/>5 seeded products"]
        M["List&lt;Order&gt;"]
        N["List&lt;Payment&gt;"]
    end

    I --> L
    J --> M
    K --> N

    B -->|Captured entries| O["📊 /debug Dashboard<br/><i>DebugProbe UI</i>"]
    P["📄 /swagger<br/><i>Swashbuckle UI</i>"] -.->|API Docs| A
```

---

## 🔄 DebugProbe Middleware Pipeline

Shows where `UseDebugProbe()` sits relative to other middleware and why order matters:

```mermaid
flowchart LR
    REQ["📨 Incoming Request"] --> MW1

    subgraph pipeline ["Middleware Execution Order"]
        direction TB
        MW1["1️⃣ UseDebugProbe()\n🔬 MUST be first\nCaptures everything"]
        MW2["2️⃣ UseSwagger()\n📄 Serves OpenAPI JSON"]
        MW3["3️⃣ UseSwaggerUI()\n🖥️ Serves /swagger HTML"]
        MW4["4️⃣ UseHttpsRedirection()\n🔒 HTTP → HTTPS"]
        MW5["5️⃣ UseAuthorization()\n🔑 Auth checks"]
        MW6["6️⃣ MapControllers()\n🗺️ Route to action"]
    end

    MW1 --> MW2 --> MW3 --> MW4 --> MW5 --> MW6
    MW6 --> RES["📤 Response"]
    RES -->|"Response bubbles back\nthrough all middleware"| MW1
    MW1 -->|"Stores captured entry\nin circular buffer"| BUF["🗃️ Buffer (MaxEntries=50)"]
```

> [!TIP]
> Because `UseDebugProbe()` is first, it sees **every request and every response** — even those short-circuited by auth middleware or Swagger. This gives you 100% traffic visibility.

---

## 🌍 Environment Comparison Flow

This project includes an `IsStaging` flag in `appsettings.json` and a performance-demo endpoint that makes it easy to compare environments in DebugProbe:

```mermaid
stateDiagram-v2
    [*] --> Request : Client sends request

    state "DebugProbe Capture" as DP {
        Request --> Captured : Middleware intercepts
    }

    Captured --> Router

    state "Environment Check" as ENV {
        Router --> IsStaging : Read appsettings.json
        IsStaging --> StagingError : IsStaging = true
        IsStaging --> NormalFlow : IsStaging = false
    }

    StagingError --> Response500 : 500 Payment Gateway Error
    NormalFlow --> PaymentProcessed : Payment OK

    Response500 --> DebugDashboard : Appears as ❌ in /debug
    PaymentProcessed --> DebugDashboard : Appears as ✅ in /debug

    state "DebugProbe Dashboard" as DebugDashboard {
        CompareLocal : Local trace (fast, 200 OK)
        CompareStaging : Staging trace (slow/error)
        Diff : Side-by-side diff view
    }

    DebugDashboard --> [*]
```

> **Try it:** Set `"IsStaging": true` in `appsettings.json`, call `POST /api/payments/process`, and watch the 500 error appear in the `/debug` dashboard. Then compare it against a successful local trace using the **Environment Comparison** feature.

---

## 📁 Project Structure

```
ShopApi/
├── Constants/
│   └── AppConstants.cs          # Shared error message strings
├── Controllers/
│   ├── ProductsController.cs    # CRUD for products
│   ├── OrdersController.cs      # Orders + performance-demo endpoint
│   └── PaymentsController.cs    # Payment processing with staging sim
├── DTOs/
│   ├── CreateProductDto.cs
│   ├── UpdateProductDto.cs
│   ├── CreateOrderDto.cs
│   ├── OrderItemDto.cs
│   └── ProcessPaymentDto.cs
├── Models/
│   ├── Product.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── Payment.cs
├── Services/
│   ├── IProductService.cs  →  ProductService.cs
│   ├── IOrderService.cs    →  OrderService.cs
│   └── IPaymentService.cs  →  PaymentService.cs
├── Program.cs               # Startup: DI, middleware, seed data
├── appsettings.json         # Config (IsStaging flag)
└── ShopApi.csproj           # Package references
```

---

## 🌐 API Endpoints

### Products — `/api/products`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/products` | Get all products |
| `GET` | `/api/products/{id}` | Get product by GUID |
| `POST` | `/api/products` | Create a new product |
| `PUT` | `/api/products/{id}` | Update a product |
| `DELETE` | `/api/products/{id}` | Delete a product |

### Orders — `/api/orders`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/orders` | Get all orders |
| `GET` | `/api/orders/{id}` | Get order by GUID |
| `POST` | `/api/orders` | Create an order (validates stock) |
| `GET` | `/api/orders/performance-demo` | Simulates slow response (`?simulateLag=true`) |

### Payments — `/api/payments`

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/payments/process` | Process payment (returns 500 when IsStaging=true) |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the API

```bash
git clone https://github.com/DevSars24/ShopApi.git
cd ShopApi/ShopApi
dotnet run
```

### Access the Tools

| Tool | URL | Purpose |
|---|---|---|
| 🔬 **DebugProbe** | `http://localhost:{port}/debug` | Live HTTP request inspector |
| 📄 **Swagger UI** | `http://localhost:{port}/swagger` | Interactive API docs |

### Debug Scenarios to Try

```bash
# 1. Call any endpoint and watch it appear in /debug
GET /api/products

# 2. Simulate a slow request (2.5s delay) — visible in DebugProbe timing
GET /api/orders/performance-demo?simulateLag=true

# 3. Trigger a staging error — set IsStaging=true in appsettings.json
POST /api/payments/process
# Returns 500 → visible as error in DebugProbe with full body capture

# 4. Compare environments using DebugProbe's comparison feature
# Run two instances with different IsStaging values and use /debug to diff
```

> [!NOTE]
> The API uses **in-memory singleton services** — no database setup required. Data resets on each restart. 5 products are seeded automatically on startup.

---

## 🐞 Real Debugging Scenario — Planted Bug Walkthrough

To move this project beyond a feature showcase, the plan is to plant a **real, intentional bug** in ShopApi and use DebugProbe to actually find it — not just demonstrate the tool in isolation.

### The core selling point: Trace Compare

DebugProbe's strongest differentiator is **side-by-side trace comparison** — taking the exact same request from local vs staging (vs production) and instantly showing where the response, headers, or timing diverge. Most debugging tools just dump logs and leave correlation up to you; DebugProbe gives an actual visual diff.

**Demo scenario:**

| Environment | Request | Result |
|---|---|---|
| Local | `POST /api/payments/process` | `200 OK` — payment processed |
| Staging | Same exact request | `500 Internal Server Error` |

The two traces are pulled into the `/debug` compare view, and the divergence (headers, body, timing, or config-driven branch) is visible side by side instead of being inferred from separate log files.

### Candidate bugs to plant

1. **Race condition in order creation** — stock check and stock deduction implemented as two separate, non-atomic calls in `OrderService`, so concurrent requests can oversell stock.
2. **Staging-only payment failure** — extending the existing `IsStaging` flag behavior in `PaymentsController` into a more realistic failure (e.g. a misconfigured downstream dependency) rather than a hardcoded 500.

### Investigation workflow

1. **Plant the bug** in a real endpoint (not a toy example).
2. **Capture & inspect** using DebugProbe's existing Outgoing HTTP Capture and Redaction features to see the full request lifecycle.
3. **Compare & diagnose** using Trace Compare to pinpoint exactly where local and staging diverge.

This becomes the core, recorded demo — and the roadmap features below extend this exact workflow.

---

## 🚀 Proposed Roadmap Features

Three feature ideas for DebugProbe itself, each grounded in an existing pattern from other tools:

### 1. Waterfall / Timeline View
**Inspired by:** Browser DevTools' Network tab

DebugProbe already captures outgoing `HttpClient` calls, but currently only lists them. A waterfall view would plot them visually against time, so a slow downstream call is obvious at a glance instead of something that has to be calculated manually from timestamps. This makes the existing Outgoing HTTP Capture feature actually usable for performance debugging, not just visibility.

### 2. Auto N+1 / Repeated Call Detector
**Inspired by:** New Relic / Application Insights duplicate-query flagging

If the same outgoing call fires multiple times within one trace, the dashboard would auto-flag it as a performance smell. This turns DebugProbe from a passive recorder into a tool that proactively points at the bug — a stronger pitch than "look at this data yourself."

### 3. Shareable Trace Links
**Inspired by:** Postman's shared collections / Sentry's shareable error links

Export a specific trace as a link or JSON snapshot so a teammate can review it without needing access to the same environment. This solves a real collaboration gap — right now debugging is stuck to whoever's machine has the dashboard open.

> **Why these matter:** the waterfall view and N+1 detector shift DebugProbe from *"a recorder of what happened"* to *"a tool that tells you what's wrong"* — the gap between a nice-to-have and something teams actually adopt. Shareable links solve the team-collaboration problem, which matters for traction beyond solo developers.

---

## 📣 Marketing Angle — Before vs After

| Without DebugProbe | With DebugProbe |
|---|---|
| Manually scan logs, add breakpoints, guess at timing — minutes to hours to isolate a staging-only failure. | Open `/debug`, compare local vs staging trace, root cause visible side-by-side in seconds. |

A short video or GIF demonstrating this exact contrast on the planted bug above. This is relatable to developers and shows the dashboard's value visually instead of through a feature list — visual proof converts better than text.
