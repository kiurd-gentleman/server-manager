using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ServerManager
{
    public class MainForm : Form
    {
        private ListBox serverListBox;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
        private Button connectButton;
        private Label titleLabel;
        private ServerDataManager dataManager;
        private List<Server> servers;

        public MainForm()
        {
            dataManager = new ServerDataManager();
            servers = dataManager.LoadServers();
            InitializeComponents();
            LoadServerList();
        }

        private void InitializeComponents()
        {
            this.Text = "Server Manager";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(600, 400);

            // Sidebar Panel
            Panel sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(45, 45, 48),
                Padding = new Padding(10)
            };

            // Title Label
            titleLabel = new Label
            {
                Text = "Saved Servers",
                Dock = DockStyle.Top,
                Height = 40,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Server ListBox
            serverListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10),
                ItemHeight = 30,
                DrawMode = DrawMode.OwnerDrawFixed
            };
            serverListBox.DrawItem += ServerListBox_DrawItem;
            serverListBox.DoubleClick += (s, e) => ConnectToSelectedServer();
            serverListBox.SelectedIndexChanged += (s, e) => UpdateButtonStates();

            // Button Panel
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 150,
                BackColor = Color.FromArgb(45, 45, 48),
                Padding = new Padding(5)
            };

            addButton = CreateButton("Add Server", 0);
            editButton = CreateButton("Edit Server", 40);
            deleteButton = CreateButton("Delete Server", 80);
            connectButton = CreateButton("Connect", 120);

            addButton.Click += AddButton_Click;
            editButton.Click += EditButton_Click;
            deleteButton.Click += DeleteButton_Click;
            connectButton.Click += (s, e) => ConnectToSelectedServer();

            buttonPanel.Controls.AddRange(new Control[] { connectButton, deleteButton, editButton, addButton });

            sidebarPanel.Controls.Add(serverListBox);
            sidebarPanel.Controls.Add(titleLabel);
            sidebarPanel.Controls.Add(buttonPanel);

            // Main Content Panel
            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(20)
            };

            Label welcomeLabel = new Label
            {
                Text = "Server Manager",
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 60,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label instructionLabel = new Label
            {
                Text = "Select a server from the sidebar to connect\nor click 'Add Server' to create a new connection.",
                AutoSize = false,
                Dock = DockStyle.Fill,
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 12),
                TextAlign = ContentAlignment.MiddleCenter
            };

            contentPanel.Controls.Add(instructionLabel);
            contentPanel.Controls.Add(welcomeLabel);

            this.Controls.Add(contentPanel);
            this.Controls.Add(sidebarPanel);

            UpdateButtonStates();
        }

        private Button CreateButton(string text, int topOffset)
        {
            return new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 0, 0)
            };
        }

        private void ServerListBox_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bgColor = isSelected ? Color.FromArgb(0, 122, 204) : Color.FromArgb(37, 37, 38);
            Color textColor = Color.White;

            using (SolidBrush bgBrush = new SolidBrush(bgColor))
            using (SolidBrush textBrush = new SolidBrush(textColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
                
                Server server = (Server)serverListBox.Items[e.Index];
                string displayText = $"{server.Name}\n{server.Username}@{server.Host}";
                
                StringFormat sf = new StringFormat
                {
                    LineAlignment = StringAlignment.Center,
                    Alignment = StringAlignment.Near
                };
                
                e.Graphics.DrawString(displayText, e.Font!, textBrush, 
                    new RectangleF(e.Bounds.X + 5, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height), sf);
            }

            e.DrawFocusRectangle();
        }

        private void LoadServerList()
        {
            serverListBox.Items.Clear();
            foreach (var server in servers)
            {
                serverListBox.Items.Add(server);
            }
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = serverListBox.SelectedIndex >= 0;
            editButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
            connectButton.Enabled = hasSelection;
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            using (var dialog = new ServerDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    servers.Add(dialog.Server);
                    dataManager.SaveServers(servers);
                    LoadServerList();
                }
            }
        }

        private void EditButton_Click(object? sender, EventArgs e)
        {
            if (serverListBox.SelectedItem is Server selectedServer)
            {
                using (var dialog = new ServerDialog(selectedServer))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        dataManager.SaveServers(servers);
                        LoadServerList();
                    }
                }
            }
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            if (serverListBox.SelectedItem is Server selectedServer)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete '{selectedServer.Name}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    servers.Remove(selectedServer);
                    dataManager.SaveServers(servers);
                    LoadServerList();
                }
            }
        }

        private void ConnectToSelectedServer()
        {
            if (serverListBox.SelectedItem is Server selectedServer)
            {
                try
                {
                    var terminalForm = new SSHTerminalForm(selectedServer, dataManager);
                    terminalForm.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open terminal: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
