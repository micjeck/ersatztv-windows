using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace ErsatzTVTrayMenu
{
    public partial class TrayMenuForm : Form
    {
        private NotifyIcon trayIcon;
        private ContextMenu trayMenu;
        private Process ersatzTVProcess;

        // Configuration
        private readonly string ErsatzTV_URL = "http://localhost:8409";
        private readonly string ErsatzTV_EXE_PATH = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ersatztv", "ErsatzTV-Windows.exe");
        private readonly string LOGS_FOLDER_PATH = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ErsatzTV", "logs");

        public TrayMenuForm()
        {
            // Create a context menu
            trayMenu = new ContextMenu();
            trayMenu.MenuItems.Add("Open UI", OpenUI);
            trayMenu.MenuItems.Add("View Logs", ViewLogs);
            trayMenu.MenuItems.Add("-"); // Separator
            trayMenu.MenuItems.Add("Exit", Exit);

            // Create the tray icon
            trayIcon = new NotifyIcon()
            {
                Icon = SystemIcons.Application,
                ContextMenu = trayMenu,
                Visible = true,
                Text = "ErsatzTV Tray Menu"
            };

            // Set form properties
            this.ShowInTaskbar = false;
            this.WindowState = FormWindowState.Minimized;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            this.Size = new System.Drawing.Size(1, 1);
            this.Location = new System.Drawing.Point(0, 0);

            // Start ErsatzTV
            StartErsatzTV();
        }

        private void StartErsatzTV()
        {
            try
            {
                if (!File.Exists(ErsatzTV_EXE_PATH))
                {
                    MessageBox.Show($"ErsatzTV executable not found at:\n{ErsatzTV_EXE_PATH}\n\nPlease ensure ErsatzTV-Windows.exe is in the 'ersatztv' folder.",
                        "ErsatzTV Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Check if already running
                Process[] existingProcesses = Process.GetProcessesByName("ErsatzTV-Windows");
                if (existingProcesses.Length > 0)
                {
                    ersatzTVProcess = existingProcesses[0];
                    return;
                }

                // Start the process
                ersatzTVProcess = new Process()
                {
                    StartInfo = new ProcessStartInfo()
                    {
                        FileName = ErsatzTV_EXE_PATH,
                        WorkingDirectory = Path.GetDirectoryName(ErsatzTV_EXE_PATH),
                        UseShellExecute = true,
                        CreateNoWindow = false
                    }
                };

                ersatzTVProcess.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start ErsatzTV:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenUI(object sender, EventArgs e)
        {
            try
            {
                Process.Start(ErsatzTV_URL);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open UI:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ViewLogs(object sender, EventArgs e)
        {
            try
            {
                if (Directory.Exists(LOGS_FOLDER_PATH))
                {
                    Process.Start("explorer.exe", LOGS_FOLDER_PATH);
                }
                else
                {
                    MessageBox.Show($"Logs folder not found at:\n{LOGS_FOLDER_PATH}", "Logs Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open logs folder:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Exit(object sender, EventArgs e)
        {
            try
            {
                // Kill ErsatzTV process
                if (ersatzTVProcess != null && !ersatzTVProcess.HasExited)
                {
                    ersatzTVProcess.Kill();
                }
            }
            catch { }

            // Dispose tray icon
            trayIcon.Visible = false;
            trayIcon.Dispose();

            // Exit application
            Application.Exit();
        }
    }
}
