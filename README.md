# Mouse Wiggler

A lightweight Windows app that moves your mouse pointer at a regular interval. It runs as a standalone executable with simple start and stop controls.

## Getting started

1. [Download MouseWiggler.exe](https://github.com/pinguswafflez/MouseWiggler/raw/refs/heads/main/MouseWiggler.exe) and open it. No installation is needed.
2. Choose an interval and wiggle distance.
3. Optionally turn on **Random directions**, **Random curves**, or both.
4. Click **Start**. The first movement happens after the selected interval.
5. Click **Stop** or close the window to stop moving the pointer.

## Controls

- **Interval (seconds):** Time between movements, from 1 to 3,600 seconds. The default is 30 seconds.
- **Wiggle distance (pixels):** Size of each movement, from 1 to 100 pixels. The default is 1 pixel. Increase this to make curves more visible.
- **Random directions:** Picks a new direction for each movement. When off, the pointer alternates left and right.
- **Random curves:** Moves the pointer along a randomly curved path instead of a straight line.

You can adjust the settings while the app is running. Settings return to their defaults when you reopen the app.

## Requirements and limitations

- Windows with .NET Framework 4.x.
- The app must remain open while it is running; it can be minimized.
- Some games and applications may not recognize simulated mouse movement as activity, so the app cannot guarantee that it will prevent an idle disconnect.

## Building from source

The app is written in C# with Windows Forms. If you have `MouseWiggler.cs` and `mouse.ico` in the current folder, you can build it from PowerShell on Windows using the .NET Framework C# compiler:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /win32icon:mouse.ico /out:MouseWiggler.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll MouseWiggler.cs
```

