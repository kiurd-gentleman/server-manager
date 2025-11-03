using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ServerManager
{
    public class ServerDialog : Form
    {
        private TextBox nameTextBox;
        private TextBox hostTextBox;
        private NumericUpDown portNumeric;
        private TextBox usernameTextBox;
        private TextBox passwordTextBox;
        private TextBox privateKeyTextBox;
        private Button browseButton;
        private Button saveButton;
        private Button cancelButton;
        private CheckBox showPasswordCheckBox;
        private RadioButton passwordRadio;
        private RadioButton privateKeyRadio;

        public Server Server { get; private set; }

        public ServerDialog(Server? existingServer = null)
        {
            Server = existingServer ?? new Server();
            InitializeComponents();
            LoadServerData();
        }

        private void InitializeComponents()
        {
            this.Text = Server.Id != Guid.Empty.ToString() ? "Edit Server" : "Add Server";
            this.Size = new Size(500, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int labelWidth = 120;
            int controlLeft = labelWidth + 20;
            int controlWidth = 320;
            int currentY = 20;
            int rowHeight = 40;

            // Server Name
            AddLabel("Server Name:", 10, currentY);
            nameTextBox = AddTextBox(controlLeft, currentY, controlWidth);
            currentY += rowHeight;

            // Host
            AddLabel("Host/IP Address:", 10, currentY);
            hostTextBox = AddTextBox(controlLeft, currentY, controlWidth);
            currentY += rowHeight;

            // Port
            AddLabel("Port:", 10, currentY);
            portNumeric = new NumericUpDown
            {
                Left = controlLeft,
                Top = currentY,
                Width = 100,
                Minimum = 1,
                Maximum = 65535,
                Value = 22
            };
            this.Controls.Add(portNumeric);
            currentY += rowHeight;

            // Username
            AddLabel("Username:", 10, currentY);
            usernameTextBox = AddTextBox(controlLeft, currentY, controlWidth);
            currentY += rowHeight;

            // Authentication Method
            AddLabel("Authentication:", 10, currentY);
            
            Panel authPanel = new Panel
            {
                Left = controlLeft,
                Top = currentY,
                Width = controlWidth,
                Height = 30
            };

            passwordRadio = new RadioButton
            {
                Text = "Password",
                Left = 0,
                Top = 5,
                Checked = true,
                AutoSize = true
            };
            passwordRadio.CheckedChanged += AuthMethod_Changed;

            privateKeyRadio = new RadioButton
            {
                Text = "Private Key",
                Left = 120,
                Top = 5,
                AutoSize = true
            };
            privateKeyRadio.CheckedChanged += AuthMethod_Changed;

            authPanel.Controls.AddRange(new Control[] { passwordRadio, privateKeyRadio });
            this.Controls.Add(authPanel);
            currentY += rowHeight;

            // Password
            AddLabel("Password:", 10, currentY);
            passwordTextBox = new TextBox
            {
                Left = controlLeft,
                Top = currentY,
                Width = controlWidth - 30,
                UseSystemPasswordChar = true
            };
            this.Controls.Add(passwordTextBox);

            showPasswordCheckBox = new CheckBox
            {
                Left = controlLeft + controlWidth - 25,
                Top = currentY + 3,
                Width = 20,
                Height = 20,
                Text = ""
            };
            showPasswordCheckBox.CheckedChanged += (s, e) =>
            {
                passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
            };
            this.Controls.Add(showPasswordCheckBox);

            // Password visibility icon label
            Label eyeLabel = new Label
            {
                Text = "👁",
                Left = controlLeft + controlWidth - 24,
                Top = currentY,
                Width = 20,
                Height = 20,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            eyeLabel.Click += (s, e) => showPasswordCheckBox.Checked = !showPasswordCheckBox.Checked;
            this.Controls.Add(eyeLabel);

            currentY += rowHeight;

            // Private Key
            AddLabel("Private Key Path:", 10, currentY);
            privateKeyTextBox = AddTextBox(controlLeft, currentY, controlWidth - 80);
            privateKeyTextBox.Enabled = false;

            browseButton = new Button
            {
                Text = "Browse",
                Left = controlLeft + controlWidth - 75,
                Top = currentY - 2,
                Width = 75,
                Height = 25,
                Enabled = false
            };
            browseButton.Click += BrowseButton_Click;
            this.Controls.Add(browseButton);
            currentY += rowHeight + 20;

            // Buttons
            saveButton = new Button
            {
                Text = "Save",
                Left = controlLeft + controlWidth - 160,
                Top = currentY,
                Width = 75,
                Height = 35,
                DialogResult = DialogResult.OK
            };
            saveButton.Click += SaveButton_Click;

            cancelButton = new Button
            {
                Text = "Cancel",
                Left = controlLeft + controlWidth - 75,
                Top = currentY,
                Width = 75,
                Height = 35,
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[] { saveButton, cancelButton });
            this.AcceptButton = saveButton;
            this.CancelButton = cancelButton;
        }

        private Label AddLabel(string text, int left, int top)
        {
            Label label = new Label
            {
                Text = text,
                Left = left,
                Top = top + 3,
                Width = 110,
                TextAlign = ContentAlignment.MiddleRight
            };
            this.Controls.Add(label);
            return label;
        }

        private TextBox AddTextBox(int left, int top, int width)
        {
            TextBox textBox = new TextBox
            {
                Left = left,
                Top = top,
                Width = width
            };
            this.Controls.Add(textBox);
            return textBox;
        }

        private void AuthMethod_Changed(object? sender, EventArgs e)
        {
            bool usePassword = passwordRadio.Checked;
            passwordTextBox.Enabled = usePassword;
            showPasswordCheckBox.Enabled = usePassword;
            privateKeyTextBox.Enabled = !usePassword;
            browseButton.Enabled = !usePassword;
        }

        private void BrowseButton_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select Private Key File";
                dialog.Filter = "Private Key Files (*.pem;*.key;*.ppk)|*.pem;*.key;*.ppk|All Files (*.*)|*.*";
                
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    privateKeyTextBox.Text = dialog.FileName;
                }
            }
        }

        private void LoadServerData()
        {
            nameTextBox.Text = Server.Name;
            hostTextBox.Text = Server.Host;
            portNumeric.Value = Server.Port;
            usernameTextBox.Text = Server.Username;
            passwordTextBox.Text = Server.Password;
            privateKeyTextBox.Text = Server.PrivateKeyPath;

            if (!string.IsNullOrEmpty(Server.PrivateKeyPath))
            {
                privateKeyRadio.Checked = true;
            }
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Please enter a server name.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameTextBox.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(hostTextBox.Text))
            {
                MessageBox.Show("Please enter a host address.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                hostTextBox.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (string.IsNullOrWhiteSpace(usernameTextBox.Text))
            {
                MessageBox.Show("Please enter a username.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernameTextBox.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (passwordRadio.Checked && string.IsNullOrWhiteSpace(passwordTextBox.Text))
            {
                MessageBox.Show("Please enter a password.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            if (privateKeyRadio.Checked && string.IsNullOrWhiteSpace(privateKeyTextBox.Text))
            {
                MessageBox.Show("Please select a private key file.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                browseButton.Focus();
                this.DialogResult = DialogResult.None;
                return;
            }

            // Save data
            Server.Name = nameTextBox.Text.Trim();
            Server.Host = hostTextBox.Text.Trim();
            Server.Port = (int)portNumeric.Value;
            Server.Username = usernameTextBox.Text.Trim();
            Server.Password = passwordRadio.Checked ? passwordTextBox.Text : "";
            Server.PrivateKeyPath = privateKeyRadio.Checked ? privateKeyTextBox.Text.Trim() : "";
        }
    }
}
