# AutoShutdownApp

**AutoShutdownApp** is a lightweight Windows Forms desktop utility built with **C#** targeting **.NET Framework 4.6.1** for scheduling automated system power actions, session controls, and an audible alarm countdown.

---

## Key Features

- **Granular Countdown Timer:** Configure custom countdown durations using hours (`0–23`), minutes (`0–59`), and seconds (`0–59`) formatted as `HH:MM:SS` (`00:00:00` by default).
- **Quick Duration Presets:** One-click presets for **1 hour**, **1 hour 30 minutes**, and **2 hours** to populate the time selectors rapidly.
- **Live Timer Controls:** **Pause** (`Stop`), **Resume** (`Start`), and **Cancel/Reset** active countdowns while locking/unlocking time inputs and action buttons during an active run.
- **Multiple System & Alarm Actions:** Execute a chosen action automatically when the countdown reaches `00:00:00`:
  - **Shutdown:** Runs `shutdown -f -s -t 1` to force-close applications and shut down the system.
  - **Restart:** Runs `shutdown /r -f -t 1` to force-restart the system.
  - **Sign Out:** Runs `shutdown -l -f` to log off the current user session.
  - **Lock Workstation:** Invokes `rundll32.exe user32.dll,LockWorkStation` to lock the session.
  - **Sleep (Suspend):** Calls `Application.SetSuspendState(PowerState.Suspend, false, false)` to put the PC into sleep mode.
  - **Alarm:** Displays an alert indicator (`label4`) and sounds recurring `Console.Beep(1000, 500)` tones until cancelled/reset.
- **Input Validation Feedback:** Displays a brief warning indicator (`label5`) if a countdown action is triggered while hours, minutes, and seconds are all set to `0`.

---

## Project Structure

```text
AutoShutdownApp/
├── AutoShutdownApp.sln
└── AutoShutdownApp/
    ├── AutoShutdownApp.csproj
    ├── App.config
    ├── Program.cs
    ├── MainForm.cs
    ├── MainForm.Designer.cs
    ├── MainForm.resx
    ├── power-off-icon_f.ico
    └── Properties/
        ├── app.manifest
        ├── AssemblyInfo.cs
        ├── Resources.resx
        ├── Resources.Designer.cs
        ├── Settings.settings
        └── Settings.Designer.cs
<img width="396" height="626" alt="image" src="https://github.com/user-attachments/assets/5732a7fd-b661-4309-953d-986c7472c98a" />

