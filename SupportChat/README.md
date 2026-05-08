# 🎧 Real-Time Support Chat System
**ASP.NET Core MVC + SignalR + Entity Framework + SQL Server**

---

## 🚀 Features
- ✅ User & Admin authentication (ASP.NET Identity)
- ✅ Real-time messaging via SignalR (no page refresh)
- ✅ Admin dashboard with live notifications
- ✅ Message history stored in SQL Server
- ✅ Online/Offline status indicators
- ✅ Typing indicator ("Admin is typing...")
- ✅ Unread message badges
- ✅ Session management (Open/Close chats)
- ✅ Auto-seeded Admin account

---

## 🛠️ Tech Stack
| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 8 MVC |
| Real-Time | SignalR |
| ORM | Entity Framework Core 8 |
| Database | SQL Server (LocalDB) |
| Auth | ASP.NET Core Identity |
| UI | Bootstrap 5 + Font Awesome |

---

## ⚡ Quick Setup

### 1. Prerequisites
- Visual Studio 2022 / VS Code
- .NET 8 SDK
- SQL Server / LocalDB (included with Visual Studio)

### 2. Clone / Open Project
Open `SupportChat.sln` (or open the folder in Visual Studio)

### 3. Configure Connection String
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SupportChatDb;Trusted_Connection=True;"
}
```
For full SQL Server, replace with:
```
Server=YOUR_SERVER;Database=SupportChatDb;User Id=sa;Password=YourPass;TrustServerCertificate=True;
```

### 4. Apply Migrations
Open **Package Manager Console** (Tools → NuGet → PMC):
```powershell
Add-Migration InitialCreate
Update-Database
```
OR via CLI:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Run the App
Press **F5** in Visual Studio or:
```bash
dotnet run
```

---

## 🔑 Default Credentials

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@support.com | Admin123 |
| User | Register new account | Your choice |

---

## 📁 Project Structure
```
SupportChat/
├── Controllers/
│   ├── AccountController.cs   # Login, Register, Logout
│   ├── ChatController.cs      # User chat (sessions)
│   ├── AdminController.cs     # Admin dashboard
│   └── HomeController.cs      # Landing page
├── Hubs/
│   └── ChatHub.cs             # SignalR hub (real-time logic)
├── Models/
│   └── Models.cs              # ApplicationUser, ChatSession, Message
├── Data/
│   └── ApplicationDbContext.cs
├── ViewModels/
│   └── ViewModels.cs
├── Views/
│   ├── Account/               # Login, Register
│   ├── Chat/                  # User chat UI
│   ├── Admin/                 # Dashboard, Session, Users
│   ├── Home/                  # Landing page
│   └── Shared/_Layout.cshtml
├── wwwroot/css/site.css
├── Program.cs                 # App config + seeding
└── appsettings.json
```

---

## 🔄 How It Works

### SignalR Flow
```
User types → ChatHub.SendMessage() → saves to DB
                                   → pushes to User's connection
                                   → pushes to Admin's connection
                                   → sends NewMessageNotification to all admins
```

### User Flow
1. Register → Login → My Chats
2. Click "New Chat" → enter subject
3. Chat session opens → type messages in real time
4. See typing indicator when admin replies

### Admin Flow
1. Login (admin@support.com / Admin123)
2. Dashboard → see all sessions with unread badges
3. Toast notification when new message arrives
4. Click "Reply" → live chat with user
5. Close session when resolved

---

## 💡 LinkedIn/CV Highlights
- **SignalR** for real-time bidirectional communication
- **ASP.NET Core Identity** with role-based authorization
- **Entity Framework Core** with code-first migrations
- **Clean MVC architecture** with proper separation of concerns
- **Responsive Bootstrap 5** UI with modern design
