# ErsatzTV Windows Tray Menu

A Windows system tray application for managing ErsatzTV. This application provides quick access to launch the UI, view logs, and manage the ErsatzTV process.

## Features

- 🖥️ **System Tray Integration**: Runs in the system tray for easy access
- 🌐 **Open UI**: Quick access to the ErsatzTV web interface
- 📋 **View Logs**: Easy access to application logs
- ⚙️ **Auto-Start**: Automatically launches ErsatzTV-Windows.exe on startup
- ❌ **Graceful Exit**: Cleanly shuts down the application

## Requirements

- Windows 7 or higher
- .NET Framework 4.5 or higher
- ErsatzTV-Windows.exe in the `ersatztv` folder

## Installation

1. Download or clone this repository
2. Place `ErsatzTV-Windows.exe` in the `ersatztv/` folder
3. Build the project using Visual Studio or msbuild
4. Run `ErsatzTVTrayMenu.exe`

## Usage

1. Launch the application
2. The ErsatzTV process will start automatically
3. Right-click the tray icon to:
   - **Open UI**: Open ErsatzTV in your default web browser
   - **View Logs**: Open the logs folder
   - **Exit**: Shut down both the tray menu and ErsatzTV

## Configuration

You can modify the following in `Program.cs`:

- `ErsatzTV_URL`: Default is `http://localhost:8409`
- `ErsatzTV_EXE_PATH`: Path to ErsatzTV-Windows.exe (default: `./ersatztv/ErsatzTV-Windows.exe`)
- `LOGS_FOLDER_PATH`: Default uses AppData\Local\ErsatzTV\logs

## License

MIT License - Feel free to use and modify as needed.

## Support

For issues with ErsatzTV itself, visit: https://github.com/jasongdove/ErsatzTV
