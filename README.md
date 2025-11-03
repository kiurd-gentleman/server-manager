# Server Manager - SSH Credential Manager & Terminal

A Windows desktop application for securely storing SSH server credentials and connecting to servers with automatic login and command history.

## Features

### 🔐 Secure Credential Storage
- Encrypted storage of server credentials using Windows Data Protection API (DPAPI)
- Passwords are encrypted and stored securely on your local machine
- Support for both password and private key authentication

### 📋 Server Management
- Store unlimited server connections
- Easy-to-use sidebar with all saved servers
- Quick add, edit, and delete server configurations
- Server details displayed in an intuitive interface

### 🖥️ Integrated SSH Terminal
- One-click connection to any saved server
- Opens in a separate terminal window
- Full SSH terminal functionality with real-time output
- Support for all standard SSH commands

### 💡 Smart Command Suggestions
- Automatically tracks your command history per server
- Type-ahead suggestions based on previous commands
- Stores up to 50 recent commands per server
- Quick access to frequently used commands

### 🎨 Modern UI
- Clean, dark-themed interface
- Responsive design
- Color-coded terminal output
- Intuitive navigation

## System Requirements

- Windows 10 or later
- .NET 8.0 Runtime
- Internet connection for SSH access

## Installation

### Option 1: Build from Source

1. **Install Prerequisites:**
   - Download and install [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

2. **Build the Application:**
   ```bash
   cd ServerManager
   dotnet restore
   dotnet build -c Release
   ```

3. **Run the Application:**
   ```bash
   dotnet run
   ```

### Option 2: Create Executable

1. **Publish as Self-Contained Executable:**
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
   ```

2. **Find the executable:**
   - Location: `bin/Release/net8.0-windows/win-x64/publish/ServerManager.exe`
   - Copy this file anywhere you want and run it

## Usage Guide

### Adding a Server

1. Click the **"Add Server"** button in the sidebar
2. Fill in the server details:
   - **Server Name**: A friendly name to identify your server
   - **Host/IP Address**: The server hostname or IP address
   - **Port**: SSH port (default: 22)
   - **Username**: Your SSH username
   - **Authentication Method**:
     - **Password**: Enter your password (will be encrypted)
     - **Private Key**: Browse and select your private key file (.pem, .key, .ppk)
3. Click **"Save"**

### Connecting to a Server

**Method 1:** Double-click on a server in the sidebar

**Method 2:** 
1. Select a server from the list
2. Click the **"Connect"** button

A new terminal window will open and automatically log in to the selected server.

### Using the Terminal

- **Type commands** in the input box at the bottom
- **Press Enter** to execute
- **Command suggestions** appear as you type
- **Press Down Arrow** to navigate suggestions
- **Double-click** a suggestion to use it

### Managing Servers

- **Edit**: Select a server and click "Edit Server" to modify details
- **Delete**: Select a server and click "Delete Server" to remove it
- **Connect**: Select a server and click "Connect" or double-click to open terminal

## Command History

- The application automatically tracks all commands you execute on each server
- Command history is saved locally and persists between sessions
- Up to 50 most recent commands are stored per server
- Start typing any command to see matching suggestions from your history

## Data Storage

All server credentials and command history are stored securely in:
```
%APPDATA%\ServerManager\servers.dat
```

The data is encrypted using Windows DPAPI, which means:
- ✅ Only your Windows user account can decrypt the data
- ✅ Data is protected even if someone accesses your computer
- ✅ No master password needed

## Security Notes

1. **Encryption**: All passwords are encrypted using Windows DPAPI
2. **Local Storage**: All data is stored locally on your machine
3. **No Cloud Sync**: Credentials never leave your computer
4. **Private Keys**: Private key paths are stored, not the keys themselves
5. **User-Level Protection**: Data is protected per Windows user account

## Supported Authentication Methods

### Password Authentication
- Standard SSH password authentication
- Passwords are encrypted before storage
- Show/hide password toggle available

### Private Key Authentication
- Support for .pem, .key, and .ppk files
- No passphrase support (keys should be unencrypted)
- Compatible with standard SSH key formats

## Troubleshooting

### Connection Issues

**Problem**: "Connection failed" error
- **Solution**: Verify the host address, port, and credentials are correct
- Check if the SSH port is open on the target server
- Ensure network connectivity to the server

**Problem**: "Authentication failed"
- **Solution**: Verify username and password/key are correct
- For private keys, ensure the key file is accessible and in the correct format

### Terminal Issues

**Problem**: Commands not executing
- **Solution**: Ensure the SSH connection is established (check for "Connected successfully!" message)
- Try reconnecting to the server

**Problem**: No command suggestions appearing
- **Solution**: Execute some commands first - suggestions only appear after you've used commands on that server

### Application Issues

**Problem**: Application won't start
- **Solution**: Ensure .NET 8.0 Runtime is installed
- Check Windows Event Viewer for error details

**Problem**: Saved servers disappeared
- **Solution**: Check if the data file exists at `%APPDATA%\ServerManager\servers.dat`
- The file may have been deleted or Windows user profile changed

## Technologies Used

- **Framework**: .NET 8.0 Windows Forms
- **SSH Library**: SSH.NET (Renci.SshNet)
- **Data Serialization**: Newtonsoft.Json
- **Encryption**: Windows Data Protection API (DPAPI)

## Keyboard Shortcuts

- **Enter**: Execute command in terminal
- **Down Arrow**: Navigate to command suggestions (when suggestions are visible)
- **Esc**: Clear current input / close suggestions

## Limitations

- Currently supports SSH connections only (no RDP, Telnet, etc.)
- Private keys must be unencrypted (no passphrase support)
- No multi-tab terminal support (each connection opens a separate window)
- Command history limited to 50 commands per server

## Future Enhancements (Potential)

- [ ] Support for SSH key passphrases
- [ ] Multi-tab terminal interface
- [ ] Server grouping/folders
- [ ] Import/export server configurations
- [ ] Custom color themes
- [ ] Port forwarding configuration
- [ ] SFTP file browser integration
- [ ] Session recording and playback

## Contributing

This is a standalone application. Feel free to modify and extend it for your needs.

## License

This project is provided as-is for personal and commercial use.

## Support

For issues or questions:
1. Check the Troubleshooting section above
2. Verify your .NET installation
3. Check SSH server logs for connection issues

---

**Built with ❤️ for system administrators and developers**
