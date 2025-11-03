using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;
using Renci.SshNet;
using System.Text;

namespace ServerManager
{
    public class SSHTerminalForm : Form
    {
        private Server server;
        private RichTextBox terminalOutput;
        private TextBox commandInput;
        private ListBox commandSuggestions;
        private SshClient? sshClient;
        private ShellStream? shellStream;
        private ServerDataManager dataManager;

        public SSHTerminalForm(Server server, ServerDataManager dataManager)
        {
            this.server = server;
            this.dataManager = dataManager;
            InitializeComponents();
            ConnectToServer();
        }

        private void InitializeComponents()
        {
            this.Text = $"SSH Terminal - {server.Name}";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Terminal Output
            terminalOutput = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black,
                ForeColor = Color.LightGreen,
                Font = new Font("Consolas", 10),
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            // Command Suggestions ListBox
            commandSuggestions = new ListBox
            {
                Dock = DockStyle.Bottom,
                Height = 100,
                Visible = false,
                Font = new Font("Consolas", 9)
            };
            commandSuggestions.DoubleClick += (s, e) =>
            {
                if (commandSuggestions.SelectedItem != null)
                {
                    commandInput.Text = commandSuggestions.SelectedItem.ToString();
                    commandSuggestions.Visible = false;
                    commandInput.Focus();
                }
            };

            // Command Input
            commandInput = new TextBox
            {
                Dock = DockStyle.Bottom,
                Font = new Font("Consolas", 10),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White
            };
            commandInput.KeyDown += CommandInput_KeyDown;
            commandInput.TextChanged += CommandInput_TextChanged;

            // Panel for input and suggestions
            Panel bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 130
            };
            bottomPanel.Controls.Add(commandSuggestions);
            bottomPanel.Controls.Add(commandInput);

            this.Controls.Add(terminalOutput);
            this.Controls.Add(bottomPanel);

            this.FormClosing += (s, e) =>
            {
                shellStream?.Dispose();
                sshClient?.Dispose();
            };
        }

        private void CommandInput_TextChanged(object? sender, EventArgs e)
        {
            string input = commandInput.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                commandSuggestions.Visible = false;
                return;
            }

            var suggestions = server.CommandHistory
                .Where(cmd => cmd.StartsWith(input, StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .Take(5)
                .ToList();

            if (suggestions.Any())
            {
                commandSuggestions.Items.Clear();
                foreach (var suggestion in suggestions)
                {
                    commandSuggestions.Items.Add(suggestion);
                }
                commandSuggestions.Visible = true;
            }
            else
            {
                commandSuggestions.Visible = false;
            }
        }

        private void CommandInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string command = commandInput.Text.Trim();
                if (!string.IsNullOrEmpty(command))
                {
                    ExecuteCommand(command);
                    commandInput.Clear();
                    commandSuggestions.Visible = false;
                }
            }
            else if (e.KeyCode == Keys.Down && commandSuggestions.Visible)
            {
                commandSuggestions.Focus();
                if (commandSuggestions.Items.Count > 0)
                    commandSuggestions.SelectedIndex = 0;
            }
        }

        private async void ConnectToServer()
        {
            await Task.Run(() =>
            {
                try
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        terminalOutput.AppendText($"Connecting to {server.Host}:{server.Port}...\n");
                    });

                    ConnectionInfo connectionInfo;
                    
                    if (!string.IsNullOrEmpty(server.PrivateKeyPath) && File.Exists(server.PrivateKeyPath))
                    {
                        var keyFile = new PrivateKeyFile(server.PrivateKeyPath);
                        connectionInfo = new ConnectionInfo(server.Host, server.Port, server.Username,
                            new PrivateKeyAuthenticationMethod(server.Username, keyFile));
                    }
                    else
                    {
                        connectionInfo = new ConnectionInfo(server.Host, server.Port, server.Username,
                            new PasswordAuthenticationMethod(server.Username, server.Password));
                    }

                    sshClient = new SshClient(connectionInfo);
                    sshClient.Connect();

                    this.Invoke((MethodInvoker)delegate
                    {
                        terminalOutput.AppendText($"Connected successfully!\n\n");
                    });

                    shellStream = sshClient.CreateShellStream("terminal", 80, 24, 800, 600, 1024);
                    
                    // Read initial output
                    Task.Run(() => ReadOutput());
                }
                catch (Exception ex)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        terminalOutput.AppendText($"Connection failed: {ex.Message}\n");
                    });
                }
            });
        }

        private async void ReadOutput()
        {
            try
            {
                byte[] buffer = new byte[4096];
                while (shellStream != null && shellStream.CanRead)
                {
                    if (shellStream.DataAvailable)
                    {
                        int bytesRead = await shellStream.ReadAsync(buffer, 0, buffer.Length);
                        string output = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        
                        this.Invoke((MethodInvoker)delegate
                        {
                            terminalOutput.AppendText(output);
                            terminalOutput.SelectionStart = terminalOutput.Text.Length;
                            terminalOutput.ScrollToCaret();
                        });
                    }
                    await Task.Delay(50);
                }
            }
            catch (Exception ex)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    terminalOutput.AppendText($"\nError reading output: {ex.Message}\n");
                });
            }
        }

        private void ExecuteCommand(string command)
        {
            try
            {
                if (shellStream != null && shellStream.CanWrite)
                {
                    shellStream.WriteLine(command);
                    
                    // Add to command history
                    if (!server.CommandHistory.Contains(command))
                    {
                        server.CommandHistory.Insert(0, command);
                        if (server.CommandHistory.Count > 50)
                        {
                            server.CommandHistory.RemoveAt(server.CommandHistory.Count - 1);
                        }
                        
                        // Save to disk
                        Task.Run(() =>
                        {
                            try
                            {
                                var servers = dataManager.LoadServers();
                                var existingServer = servers.FirstOrDefault(s => s.Id == server.Id);
                                if (existingServer != null)
                                {
                                    existingServer.CommandHistory = server.CommandHistory;
                                    dataManager.SaveServers(servers);
                                }
                            }
                            catch { }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                terminalOutput.AppendText($"\nError executing command: {ex.Message}\n");
            }
        }
    }
}
