# 🚀 BlogAI — AI-Powered Blog Platform

A full-stack blog application built with **ASP.NET Core Razor Pages** (.NET 10), **MySQL**, **Supabase OAuth** (Google & Facebook), **OTP email verification** via **NodeMailer**, and **OpenAI-powered AI blog generation** — all wrapped in a stunning **Tailwind CSS** design with **3D animations and motion effects**.

---

## 📋 Table of Contents

1. [Features](#features)
2. [Tech Stack](#tech-stack)
3. [Prerequisites](#prerequisites)
4. [Step 1: Clone & Open the Project](#step-1-clone--open-the-project)
5. [Step 2: Set Up MySQL Database](#step-2-set-up-mysql-database)
6. [Step 3: Configure Supabase OAuth (Google & Facebook)](#step-3-configure-supabase-oauth-google--facebook)
7. [Step 4: Set Up NodeMailer OTP Service](#step-4-set-up-nodemailer-otp-service)
8. [Step 5: Configure OpenAI API Key](#step-5-configure-openai-api-key)
9. [Step 6: Update appsettings.json](#step-6-update-appsettingsjson)
10. [Step 7: Run the Application](#step-7-run-the-application)
11. [Project Structure](#project-structure)
12. [Authentication Flow](#authentication-flow)
13. [AI Features](#ai-features)

---

## ✨ Features

- **AI Blog Generation** — Enter a prompt, get a complete blog post (title, summary, content, tags)
- **AI Content Improvement** — Select any post and ask AI to improve, rewrite, or enhance it
- **Full CRUD** — Create, Read, Update, Delete blog posts
- **OTP Authentication** — Email OTP verification on both signup and login via NodeMailer
- **OAuth Login** — Google & Facebook authentication via Supabase
- **3D Animated UI** — Glassmorphism, floating orbs, perspective grid, particle effects
- **Tailwind CSS** — Fully responsive, dark-mode professional design
- **MySQL Database** — Persistent storage via Entity Framework Core (Pomelo)

---

## 🛠 Tech Stack

| Layer      | Technology                                  |
|------------|---------------------------------------------|
| Backend    | ASP.NET Core 10 Razor Pages, C#             |
| Database   | MySQL + EF Core (Pomelo)                     |
| Auth       | Cookie Auth + Supabase OAuth + OTP           |
| Email/OTP  | Node.js + Express + NodeMailer               |
| AI         | OpenAI API (GPT-4o-mini)                     |
| Frontend   | Tailwind CSS (CDN), Custom 3D CSS Animations |

---

## 📦 Prerequisites

Before starting, make sure you have:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/) (8.0+)
- [Node.js](https://nodejs.org/) (18+)
- A [Supabase](https://supabase.com/) account (free tier works)
- An [OpenAI API Key](https://platform.openai.com/api-keys)
- A Gmail account (or any SMTP provider) for sending OTP emails

---

## Step 1: Clone & Open the Project

```bash
git clone <your-repo-url>
cd "full-stack Angular + .NET"
```

Open the solution in Visual Studio or your preferred IDE.

---

## Step 2: Set Up MySQL Database

### 2.1 Install MySQL

Download and install MySQL from [dev.mysql.com/downloads](https://dev.mysql.com/downloads/mysql/).

### 2.2 Create the Database

Open MySQL Workbench or the CLI and run:

```sql
CREATE DATABASE blogai_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

### 2.3 Note Your Credentials

You'll need:
- **Server**: `localhost` (default)
- **Port**: `3306` (default)
- **Database**: `blogai_db`
- **User**: `root` (or your MySQL user)
- **Password**: your MySQL root password

### 2.4 Update Connection String

In `appsettings.json`, update the `ConnectionStrings:MySQL` value:

```json
"ConnectionStrings": {
    "MySQL": "Server=localhost;Port=3306;Database=blogai_db;User=root;Password=YOUR_MYSQL_PASSWORD;"
}
```

> **Note:** The app uses `EnsureCreated()` to auto-create tables on first run — no manual migrations needed.

---

## Step 3: Configure Supabase OAuth (Google & Facebook)

### 3.1 Create a Supabase Project

1. Go to [supabase.com](https://supabase.com/) and sign up / sign in
2. Click **"New Project"**, name it (e.g., `blogai`), set a database password, and pick a region
3. Wait for the project to be created

### 3.2 Get Your Supabase Credentials

1. Go to **Project Settings → API**
2. Copy:
   - **Project URL** → e.g., `https://abcdefg.supabase.co`
   - **anon public key** → the long `eyJ...` string

### 3.3 Enable Google OAuth

1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Create a new project (or select existing)
3. Navigate to **APIs & Services → Credentials**
4. Click **"Create Credentials" → "OAuth 2.0 Client ID"**
5. Set Application Type: **Web application**
6. Add **Authorized redirect URI**:
   ```
   https://YOUR_PROJECT.supabase.co/auth/v1/callback
   ```
7. Copy the **Client ID** and **Client Secret**
8. In Supabase dashboard, go to **Authentication → Providers → Google**
9. Enable it and paste the Client ID and Client Secret
10. Click **Save**

### 3.4 Enable Facebook OAuth

1. Go to [Facebook Developers](https://developers.facebook.com/)
2. Create a new app → Select **"Consumer"** type
3. Add **Facebook Login** product
4. Go to **Facebook Login → Settings**
5. Add **Valid OAuth Redirect URI**:
   ```
   https://YOUR_PROJECT.supabase.co/auth/v1/callback
   ```
6. Go to **Settings → Basic**, copy the **App ID** and **App Secret**
7. In Supabase dashboard, go to **Authentication → Providers → Facebook**
8. Enable it and paste the App ID and App Secret
9. Click **Save**

### 3.5 Configure Supabase Redirect URL

1. In Supabase, go to **Authentication → URL Configuration**
2. Set **Site URL** to: `https://localhost:7xxx` (your app's HTTPS port)
3. Add **Redirect URLs**:
   ```
   https://localhost:7xxx/Auth/OAuthCallback
   ```

### 3.6 Update appsettings.json

```json
"Supabase": {
    "Url": "https://YOUR_PROJECT.supabase.co",
    "AnonKey": "eyJ...YOUR_SUPABASE_ANON_KEY..."
}
```

---

## Step 4: Set Up NodeMailer OTP Service

The OTP email service is a lightweight Node.js/Express app in the `NodeMailer/` folder.

### 4.1 Install Dependencies

```bash
cd NodeMailer
npm install
```

### 4.2 Configure Gmail App Password

For Gmail, you need an **App Password** (not your regular password):

1. Go to [myaccount.google.com/security](https://myaccount.google.com/security)
2. Enable **2-Step Verification** if not already enabled
3. Go to **2-Step Verification → App passwords**
4. Create a new app password for "Mail" on "Other (Custom name)" → name it `BlogAI`
5. Copy the 16-character app password

### 4.3 Set Environment Variables

Create a `.env` file in `NodeMailer/` or set system env vars:

```bash
# Linux/Mac
export SMTP_HOST=smtp.gmail.com
export SMTP_PORT=587
export SMTP_USER=your-email@gmail.com
export SMTP_PASS=your-16-char-app-password

# Windows PowerShell
$env:SMTP_HOST = "smtp.gmail.com"
$env:SMTP_PORT = "587"
$env:SMTP_USER = "your-email@gmail.com"
$env:SMTP_PASS = "your-16-char-app-password"
```

Or edit `NodeMailer/server.js` directly (lines 9-14) with your credentials.

### 4.4 Start the OTP Service

```bash
cd NodeMailer
npm start
```

You should see: `OTP Mailer running on port 3001`

> **Keep this running** in a separate terminal while the .NET app is running.

---

## Step 5: Configure OpenAI API Key

### 5.1 Get an API Key

1. Go to [platform.openai.com/api-keys](https://platform.openai.com/api-keys)
2. Click **"Create new secret key"**
3. Copy the key (starts with `sk-`)

### 5.2 Update appsettings.json

```json
"OpenAI": {
    "ApiKey": "sk-YOUR_OPENAI_API_KEY",
    "Model": "gpt-4o-mini"
}
```

> You can change the model to `gpt-4o`, `gpt-3.5-turbo`, etc. based on your plan.

---

## Step 6: Update appsettings.json

Your final `appsettings.json` should look like:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",

  "ConnectionStrings": {
    "MySQL": "Server=localhost;Port=3306;Database=blogai_db;User=root;Password=YOUR_PASSWORD;"
  },

  "Supabase": {
    "Url": "https://YOUR_PROJECT.supabase.co",
    "AnonKey": "YOUR_SUPABASE_ANON_KEY"
  },

  "NodeMailer": {
    "Url": "http://localhost:3001"
  },

  "OpenAI": {
    "ApiKey": "sk-YOUR_OPENAI_API_KEY",
    "Model": "gpt-4o-mini"
  }
}
```

---

## Step 7: Run the Application

### Terminal 1 — Start NodeMailer OTP Service

```bash
cd "full-stack Angular + .NET/NodeMailer"
npm start
```

### Terminal 2 — Start ASP.NET Core App

```bash
cd "full-stack Angular + .NET"
dotnet run
```

Open the URL shown in the console (e.g., `https://localhost:7xxx`).

---

## 📁 Project Structure

```
full-stack Angular + .NET/
├── Data/
│   └── AppDbContext.cs              # EF Core DbContext for MySQL
├── Models/
│   ├── User.cs                      # User entity
│   ├── BlogPost.cs                  # Blog post entity
│   └── OtpRecord.cs                 # OTP verification records
├── Services/
│   ├── SupabaseAuthService.cs       # Supabase OAuth integration
│   ├── OtpService.cs                # OTP generation & verification
│   └── AiBlogService.cs             # OpenAI blog generation & improvement
├── Pages/
│   ├── Index.cshtml                 # Landing page (3D animated hero)
│   ├── Auth/
│   │   ├── Signup.cshtml(.cs)       # Registration + OTP send
│   │   ├── Login.cshtml(.cs)        # Login + OTP send
│   │   ├── VerifyOtp.cshtml(.cs)    # 6-digit OTP verification
│   │   ├── OAuthLogin.cshtml(.cs)   # Redirect to Google/Facebook
│   │   ├── OAuthCallback.cshtml(.cs)# Handle OAuth callback
│   │   └── Logout.cshtml(.cs)       # Sign out
│   ├── Blog/
│   │   ├── Index.cshtml(.cs)        # List all user's posts
│   │   ├── Create.cshtml(.cs)       # Manual post creation
│   │   ├── Details.cshtml(.cs)      # View post + AI improve
│   │   ├── Edit.cshtml(.cs)         # Edit post + AI assist
│   │   ├── Delete.cshtml(.cs)       # Delete confirmation
│   │   └── AiGenerate.cshtml(.cs)   # AI blog generation from prompt
│   └── Shared/
│       └── _Layout.cshtml           # Main layout (Tailwind + 3D animations)
├── NodeMailer/
│   ├── server.js                    # Express OTP email server
│   └── package.json                 # Node.js dependencies
├── appsettings.json                 # All configuration
├── Program.cs                       # App startup, DI, middleware
└── README.md                        # This file
```

---

## 🔐 Authentication Flow

### Manual Signup
1. User enters name, email, password → `POST /Auth/Signup`
2. Password is hashed, user saved to MySQL
3. OTP generated, saved to DB, sent via NodeMailer
4. User redirected to `/Auth/VerifyOtp` → enters 6-digit code
5. OTP verified → user signed in with cookie auth

### Manual Login
1. User enters email, password → `POST /Auth/Login`
2. Credentials verified against MySQL
3. OTP sent via NodeMailer
4. User verifies OTP → signed in

### OAuth (Google/Facebook)
1. User clicks Google/Facebook → redirected to Supabase OAuth URL
2. Supabase handles OAuth flow with the provider
3. Callback to `/Auth/OAuthCallback` with access token
4. App fetches user info from Supabase, creates/updates user in MySQL
5. User signed in with cookie auth

---

## 🤖 AI Features

### Generate Blog Post
- Navigate to **AI Generate** page
- Enter a descriptive prompt (e.g., "Write about the future of quantum computing")
- AI returns: title, summary, HTML content, and tags
- Review, edit, and publish

### AI Improve Content
- On any blog post **Details** or **Edit** page
- Enter an instruction (e.g., "Make it more conversational", "Add code examples")
- AI rewrites the content based on your instruction
- Changes are saved automatically

---

## 🎨 UI Design

The frontend features:
- **3D animated background** with floating gradient orbs and perspective grid
- **Particle effects** with animated rising particles
- **Glassmorphism** cards with backdrop blur and subtle borders
- **3D hover transforms** on blog cards (perspective rotation)
- **Gradient text** headings with shimmer button effects
- **Smooth page transitions** and floating animations
- **Custom OTP input** with auto-focus and paste support
- **Fully responsive** layout for all screen sizes

---

## 📝 License

MIT License — Feel free to use this project for learning or production.
