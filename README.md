# 🖥️ Pocket Server

**A lightweight, modern local web server for instantly previewing HTML projects – especially 3D & WebGL applications.**

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.7.2-green)
![C#](https://img.shields.io/badge/C%23-7.3-purple)
[![License](https://img.shields.io/badge/license-MIT-brightgreen)](LICENSE)

Pocket Server wraps any HTML file (and its entire folder) into a local `http://localhost:8000` web server and displays it in a Chromium-powered **WebView2** control. It features a sleek, dark-themed borderless window with custom controls, full‑screen mode, and one‑click refresh – all without touching a single line of code inside your project.

<p align="center">
  <img src="docs/screenshot.png" alt="Pocket Server Screenshot" width="800"/>
</p>

---

## ✨ Features

- **📁 Instant File Picker** – Choose any HTML file; the app automatically serves the entire folder as a static website.
- **🌐 Built-in Web Server** – Uses [EmbedIO](https://github.com/unosquare/embedio) to create `http://localhost:8000` – all relative paths, CSS, JS, and assets work perfectly.
- **🧩 Modern Borderless UI** – Custom semi‑transparent black title bar with:
  - Folder chooser icon
  - Refresh button
  - Window controls (minimize, maximize, close)
  - Drag‑to‑move
- **🖥️ True Full‑Screen (F11)** – Press `F11` to hide the title bar and cover the entire screen (including the taskbar) for maximum immersion.
- **🪟 Smart Maximize** – Normal maximize respects the Windows taskbar (no overlapping), just like a standard window.
- **🔄 One‑Click Refresh** – Reload the current page instantly without re‑selecting the file.
- **🕶️ Dark Theme** – A clean `#1E1E1E` background with rounded corners, styled buttons, and subtle transparency.
- **📌 Minimal Dependencies** – Only .NET Framework 4.7.2, WebView2 Runtime, and EmbedIO NuGet package.
- **🛠️ Developer‑Friendly** – Perfect for previewing 3D WebGL/Three.js projects, HTML5 prototypes, or local dashboards without setting up a full web server.

---

## 🔧 Technologies

| Component                | Technology                                   |
|--------------------------|----------------------------------------------|
| Application framework    | WPF (.NET Framework 4.7.2)                   |
| Language                 | C# 7.3                                       |
| Browser engine           | Microsoft Edge WebView2                      |
| Embedded web server      | EmbedIO (FileModule)                         |
| Window chrome management | `WindowChrome` + `WM_GETMINMAXINFO` hook     |
| UI theme                 | Custom dark style with rounded borders       |

---

## 📦 Prerequisites

Before building or running Pocket Server, make sure you have:

- **Windows 10 / 11**
- **.NET Framework 4.7.2** (included in Windows 10 October 2018 Update and later)
- **Microsoft Edge WebView2 Runtime**  
  - *Evergreen*: Automatically installed on Windows 11; for Windows 10, [download the Evergreen Standalone Installer](https://developer.microsoft.com/en-us/microsoft-edge/webview2/#download-section).  
  - *Fixed Version*: Can be bundled with the app (the code is ready to use a local runtime if needed).

---

## 🚀 Getting Started

### 1. Clone the repository
```bash
git clone https://github.com/rezacypher/PocketServer.git
cd PocketServer
```

### 2. Open in Visual Studio
Open `ModernBrowser.sln` in Visual Studio 2019 or later (the project name is `ModernBrowser`, but the app runs as **Pocket Server**).  
Make sure the `.NET desktop development` workload is installed.

### 3. Restore NuGet packages
Build the solution – Visual Studio will automatically restore:
- `Microsoft.Web.WebView2`
- `EmbedIO`

### 4. Run
Press `F5` – a file dialog will appear immediately. Select any HTML file, and Pocket Server will start serving its folder and display the page.

---

## 🎮 Usage

| Action                           | How                                     |
|----------------------------------|-----------------------------------------|
| **Open a new HTML file**         | Click the 📁 folder icon in the title bar |
| **Refresh the current page**     | Click the 🔄 refresh button              |
| **Minimize window**              | Click the ─ button                       |
| **Maximize (respect taskbar)**   | Click the □ button                       |
| **Close app**                    | Click the ✕ button                       |
| **True full‑screen (hide bar)**  | Press `F11` – covers the whole screen    |
| **Exit full‑screen**            | Press `F11` again                        |
| **Move the window**             | Drag anywhere on the dark title bar      |

When you load a new file, the old server is gracefully shut down and a new one starts on port `8000`. The entire folder becomes the server root, so all links, scripts, and resources work exactly as in a production environment.

---

## 📸 Screenshots

- **Startup file picker**  
  ![file dialog](docs/file-picker.png)

- **Main window with loaded 3D app**  
  ![main window](docs/main-window.png)

---

## ⚙️ Customization

You can easily tweak:

- **Port number**: Change `WithUrlPrefix("http://localhost:8000")` in `StartServerForFolder()`.
- **Title bar colors**: Adjust `Background="#B22D2D2D"` and window background in `MainWindow.xaml`.
- **Window title**: Modify `Title="Pocket Server"` in the XAML.
- **WebView2 settings**: Add handlers to `WebView.CoreWebView2` for custom behaviour (e.g., dev tools).

---

## 🧪 Example Use Cases

- **3D/WebGL demos**: Serve Three.js, Babylon.js, or Unity WebGL builds locally with zero configuration.
- **HTML5 prototypes**: Instant preview of single‑page apps or static websites.
- **Local dashboards**: Run monitoring dashboards that expect a server context.
- **Educational tools**: Showcase interactive HTML projects without node.js or Python servers.

---

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!  
Feel free to open a pull request or submit an issue on [GitHub](https://github.com/rezacypher/PocketServer).

---

## 📄 License

This project is licensed under the MIT License – see the [LICENSE](LICENSE) file for details.

---

## 💡 Acknowledgements

- [EmbedIO](https://github.com/unosquare/embedio) – Tiny, cross‑platform web server.
- [Microsoft.Web.WebView2](https://www.nuget.org/packages/Microsoft.Web.WebView2) – Modern Edge browser control.
- WPF and .NET Framework teams at Microsoft.

---

**Made with ❤️ by [rezacypher](https://github.com/rezacypher)**
