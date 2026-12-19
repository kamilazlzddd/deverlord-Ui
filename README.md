# deverlord-Ui
C++ terminal UI prototype for system diagnostics, network helpers, and lab menu experiments.

> **WARNING: DO NOT RUN `Deverlord.exe` DIRECTLY — DOWNLOAD THE FULL `.ZIP` ARCHIVE FIRST AND RUN AS ADMINISTRATOR.**
> Always extract the release `.zip` archive so `Deverlord.exe` stays together with its accompanying files, then right-click it and select **Run as administrator**. Running a standalone `.exe` directly outside the archive or without elevated privileges is not supported and increases SmartScreen / AV friction.

## Security & First Run Notice

- **VirusTotal Check:** Scanned on VirusTotal (`0 / 69` detections at check time; SHA-256 hash is listed in the release notes).
- <img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/dc411188-9bb0-4da4-80c3-ca0c0433fdc4" />
- **Windows SmartScreen:** Because this binary is unsigned, Windows may show *"Windows protected your PC"* (`Unknown publisher`).

### How to run safely
1. Download `Deverlord.exe` from **Releases** and verify its SHA-256 hash against VirusTotal.
2. If SmartScreen appears, click **More info** → **Run anyway**.
3. Prefer reviewing the source code or building locally from source if you do not trust prebuilt binaries.
4. <img width="667" height="620" alt="image" src="https://github.com/user-attachments/assets/8543ab8b-30cd-4d77-856e-f0c5ef2d62eb" />
5. <img width="666" height="635" alt="image" src="https://github.com/user-attachments/assets/332b7e72-0869-4356-b12f-d3d856430eb6" />

## CMD Modules Reference

> Note: Some items below are UI prototypes, stubs, or depend on local permissions/environment. Real-world OS/browser isolation limits what a console app can do.

| # | Module | What it does | Exit / How to leave |
|---|---|---|---|
| 1 | LIVE DASHBOARD | 5s live HTML report concept (GPU, SSD, network) | Close the terminal or press `Ctrl + C` |
| 2 | DEEP RADAR | Local device lookup concept (iPhone, Samsung, Redmi) | Returns to main menu after output |
| 3 | LIVE SNIFFER | Local traffic monitoring concept | `Ctrl + C` (if running a loop) or menu return |
| 4 | WIFI MASTER | Saved Wi-Fi export concept to HTML | Returns to menu / check output path |
| 5 | IP RECOVERY | Renews/refreshes network IP (`release`/`renew` flow) | Returns to menu after command completes |
| 6 | HARDWARE X-RAY | Detailed GPU, CPU, RAM, and SSD report | Returns to menu |
| 7 | THERMAL VISION | Temp/fan status check (requires hardware/driver access) | Returns to menu |
| 8 | GAMING OVERDRIVE | Memory/FPS boost toggle or script wrapper | Returns to menu |
| 9 | APP EXPLORER | Lists and launches apps | Exit prompt or return to menu |
| 10 | BATTERY HEALTH | Battery cycle/health summary | Returns to menu |
| 11 | CHROME GHOST | Browser title/tab capture concept (limited by isolation) | Returns to menu |
| 12 | SITE GUARDIAN | Malicious site filter / AV-style check concept | Returns to menu |
| 13 | SYSTEM PURGE | Deep history/temp cleanup concept | Confirm prompt or return to menu |
| 14 | RECENT TRACKER | Lists last 100 opened files | Returns to menu |
| 15 | USB SHADOW DUMP | System copy/backup concept (heavy & permission-bound) | Cancel or return to menu |
| 16 | SCARE MODE v5.5 | Matrix & glitch terminal effect | `Ctrl + C` / key prompt back to menu |
| 17 | CMD CUSTOMIZER | Changes terminal colors/style | Saved/applied, returns to menu |
| 0 | SISTEMI KAPAT | Exits the tool / closes session | Immediate exit |

## Roadmap (If Attention Grows)
- Replace stub modules with real, documented diagnostics (or mark them clearly as `[UI Only]`).
- Add a clean `build` / `dotnet` or `g++` section matching the actual repo files.
- Publish checksums (`SHA-256`) for every release binary.


<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/33baf9ad-d24a-481d-af3f-8976b7491751" />





