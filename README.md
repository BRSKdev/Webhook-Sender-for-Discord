# Discord Webhook Sender

> Send messages to Discord like a pro. No bot required.

A sleek, modern Windows desktop application for sending Discord webhook messages.  
Built with **WPF (.NET)** and **MaterialDesignInXAML**.

---

## 🔥 Features

- Send Discord webhook messages
- Custom username
- Custom avatar URL
- Manage multiple webhooks effortlessly:
  - Add named webhooks
  - Remove webhooks
  - Auto-saved between restarts
- Dropdown selection for quick webhook choice
- Clean, modern UI with custom title bar
- No Discord bot token required — full control, zero hassle

---

## ⚡ Requirements

- Windows 10 / 11
- .NET Desktop Runtime (matching the target framework)
- Visual Studio 2022 (recommended) or .NET SDK for CLI

---

## 🚀 Build & Run

Option A: Visual Studio

1. Clone the repository:
```bash
git clone https://github.com/BRSKdev/Webhook-Sender-for-Discord.git
```
2. Open Visual Studio
3. Choose the `.csproj` file in the project folder
4. Visual Studio will create a temporary Solution automatically
5. Press Run

Option B: Command Line / .NET CLI

1. Clone the repository:
```
git clone https://github.com/BRSKdev/Webhook-Sender-for-Discord.git
```
2. Open terminal and navigate to the project folder:
```bash
cd Webhook-Sender-for-Discord
```
3. Build and run:
```bash
dotnet build
dotnet run
```

---

## 💡 Usage

Main View:

1. Select a webhook from the dropdown  
2. (Optional) Enter a username and avatar URL  
3. Type your message  
4. Click "Send Message"

Edit View:

- Add new webhooks by name and URL  
- Remove existing webhooks  
- Changes are saved automatically

---

## 💾 Data Storage

Webhook configurations are stored locally in:

```bash
C:\Users\...\AppData\Roaming\BRSK\WebhookSender\webhooks.json
```

---

## 🛠 Tech Stack

- C# (.NET / WPF)  
- MaterialDesignInXAML  
- Newtonsoft.Json

---

## 🔒 Security Note

Discord webhooks grant direct access to a channel.  
Never share webhook URLs publicly.

---

![Alt-Text](Assets/Screenshot.png "Screenshot")

---

## 📜 License

MIT License — free to use, modify, and distribute.

---

## 👤 Author

BRSK Developer