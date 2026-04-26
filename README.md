# 📌 Corporate Asset Management System (AI-Powered with MCP + Claude)

## 🧾 Overview

The **Corporate Asset Management System** is a backend solution built using **ASP.NET Core Web API** with integration of an **MCP (Model Context Protocol) Server** and **Claude AI**.

This project allows intelligent interaction with corporate asset data using AI by exposing backend tools to Claude via MCP, and making the local server publicly accessible using **Cloudflared tunneling**.

---

## ⚙️ Architecture

```
ASP.NET Core Web API (Asset Backend)
        ↓
MCP Server (Tool Layer)
        ↓
Claude AI (via MCP Client / Claude Desktop)
        ↓
Cloudflared Tunnel (Public URL for Local Server)
```

---

## 🚀 Features

* CRUD operations for corporate assets
* MCP server exposing backend tools to AI
* Claude AI integration for natural language queries
* Secure tunneling using Cloudflared
* Local development + AI-powered querying
* Scalable modular backend architecture

---

## 🧱 Tech Stack

* ASP.NET Core Web API (C#)
* MCP Server (Model Context Protocol)
* Claude AI (Anthropic)
* Cloudflared Tunnel
* SQL Server / Local DB
* Git & GitHub

---

# 🛠️ Setup Instructions

---

## 1️⃣ Clone Repository

```bash
git clone https://github.com/<your-username>/CorporateAssetFlow.git
cd CorporateAssetFlow
```

---

## 2️⃣ Run Backend API

```bash
cd CorporateAssetFlow

dotnet restore
dotnet build
dotnet run
```

👉 API will run on local host like:

```
http://localhost:5000
```

---

## 3️⃣ Run MCP Server

Open new terminal:

```bash
cd CorporateAssetFlowMCP

dotnet restore
dotnet build
dotnet run
```

👉 MCP Server runs on:

```
http://localhost:PORT (example: 7001)
```

---

## 4️⃣ Install Cloudflared

### Windows (PowerShell)

```bash
winget install Cloudflare.cloudflared
```

OR download from:
[https://developers.cloudflare.com/cloudflare-one/connections/connect-apps/install-and-setup/installation](https://developers.cloudflare.com/cloudflare-one/connections/connect-apps/install-and-setup/installation)

---

## 5️⃣ Create Public URL (Cloudflared Tunnel)

Run this command:

```bash
cloudflared tunnel --url http://localhost:PORT
```

You will get output like:

```
https://random-name.trycloudflare.com
```

👉 This is your **public MCP server URL**

---

## 6️⃣ Connect MCP Server with Claude

1. Open claude.ai
2. Go to Settings
3. Click On Connectors
4. Click On Add Custom Connector
5. Paste your public url : https://random-name.trycloudflare.com/mcp
6. Your Claude.ai is connected to your MCP Server

---

## 7️⃣ Test AI Integration

Now you can ask Claude:

* “Show all assets”
* “List of employees”
* “List of asset which is assigned”

Claude will:
➡ Call MCP Server
➡ Fetch data from ASP.NET API
➡ Return structured response

---

# 📡 Git Commands (Push to Repository)

## 1️⃣ Initialize Git (if not already)

```bash
git init
```

---

## 2️⃣ Add Remote Repo

```bash
git remote add origin https://github.com/<your-username>/CorporateAssetFlow.git
```

---

## 3️⃣ Stage Files

```bash
git add .
```

---

## 4️⃣ Commit Changes

```bash
git commit -m "Initial commit: Corporate Asset System with MCP + Claude integration"
```

---

## 5️⃣ Push to GitHub

If first push:

```bash
git branch -M main
git push -u origin main
```

For next updates:

```bash
git push origin main
```

---

# 🧠 Key Learning from Project

* MCP tool-based AI integration
* Real-world LLM function calling
* Backend API design in .NET Core
* Secure tunneling using Cloudflared
* AI + enterprise system integration

---
