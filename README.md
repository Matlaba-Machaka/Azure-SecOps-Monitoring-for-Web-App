# Azure SecOps & Monitoring Lab

A cloud monitoring and observability lab built on Microsoft Azure. This project demonstrates how to instrument an ASP.NET Core web application, store sensitive credentials securely, and centralize application, database, and platform logs into a single Log Analytics Workspace for KQL analysis.

## Architecture

```text
[ASP.NET Web App] ──▶ [Application Insights] ──┐
[Azure SQL DB]    ─────────────────────────────┼──▶ [Log Analytics Workspace]
[Activity Logs]   ─────────────────────────────┘             │
                                                             ▼
                                                  [KQL Queries & Alerts]
```

## Tech Stack
* **Application:** C# / ASP.NET Core Razor Pages
* **Hosting:** Azure App Service (Web App)
* **Database:** Azure SQL Database
* **Storage:** Azure Storage Account
* **Monitoring & Logging:** Application Insights, Azure Monitor, Log Analytics Workspace, Kusto Query Language (KQL)

## Key Features Implemented

### 1. Application Instrumentation & Security
* **Custom Telemetry:** Configured `ILogger` and Application Insights SDK (`AddApplicationInsightsTelemetry`) to track custom page access traces, HTTP requests, and performance metrics.
* **Secure Configuration:** Stored the Azure SQL connection string (`DefaultConnection`) in App Service Environment Variables rather than hardcoding secrets in source control.
* **Database Setup:** Provisioned an Azure SQL database with sample customer records to generate realistic query and performance telemetry.

### 2. Centralized Logging
* **Web App Diagnostics:** Routed `AppServiceHTTPLogs`, `AppServiceConsoleLogs`, `AppServiceAppLogs`, and `AppServicePlatformLogs` to Log Analytics.
* **Database Diagnostics:** Enabled `SQLInsights`, `Errors`, `Timeouts`, `Blocks`, and `Deadlocks` logging for query performance visibility.
* **Platform Activity:** Configured Azure Activity Log exports to track administrative actions, security events, and resource changes.

## Sample KQL Queries

Used to verify log ingestion and monitor application health inside Log Analytics:

```kusto
// Check custom application trace logs
AppTraces
| where Message contains "Monitoring Lab home page accessed"
| order by TimeGenerated desc
| take 20

// Monitor incoming web requests and latency
AppRequests
| order by TimeGenerated desc
| take 20

// Audit workspace log ingestion by table
search *
| where TimeGenerated > ago(30m)
| summarize Count = count() by Type
| order by Count desc
```

## Screenshots & Proof of Work

### Centralized Log Ingestion (Log Analytics)
<img width="1910" height="1046" alt="image" src="https://github.com/user-attachments/assets/36888458-daac-4967-aed7-77bb9e1591d7" />

<details>
<summary><strong>Click to view more deployment & configuration screenshots</strong></summary>
<br>

**Running Web App**
<img width="1910" height="1142" alt="image" src="https://github.com/user-attachments/assets/22559103-92d6-48dc-b99b-23bde9ff2ed4" />

**Secure Connection String Configuration**
<img width="1910" height="1095" alt="image" src="https://github.com/user-attachments/assets/3cdc70af-939d-4649-857c-d09d7884e064" />


**Application Insights Live Metrics**
<img width="1910" height="1095" alt="image" src="https://github.com/user-attachments/assets/eef4f574-b1d6-430b-94f7-751a369156cb" />


**Diagnostic Settings Routing**
<img width="1910" height="891" alt="activitylog-to-law" src="https://github.com/user-attachments/assets/85a11fb4-e4cf-485c-b500-b0179870e167" />

<img width="1910" height="1045" alt="db-to-law" src="https://github.com/user-attachments/assets/a69c7e74-0dff-4b1c-84d4-b6fe8ae1b8c1" />

**Workbooks**
<img width="1910" height="902" alt="image" src="https://github.com/user-attachments/assets/8667ad46-9501-41f1-8f30-301d3ae4710c" />

**Publishing Web App**
<img width="1907" height="1193" alt="image" src="https://github.com/user-attachments/assets/829f6940-8b9f-47a9-b44a-5ca09d553e63" />


</details>


## Roadmap
* [x] **Phase 1 & 2:** Deploy Web App, Azure SQL, Storage Account, and Application Insights telemetry.
* [x] **Phase 2:** Centralize Web App, SQL, and Activity logs into Log Analytics Workspace.
* [x] **Phase 3:** Configure proactive Azure Monitor alerts (availability, exceptions, high latency, resource deletions).

