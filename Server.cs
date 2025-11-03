using System;
using System.Collections.Generic;

namespace ServerManager
{
    public class Server
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public string Host { get; set; } = "";
        public int Port { get; set; } = 22;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string PrivateKeyPath { get; set; } = "";
        public List<string> CommandHistory { get; set; } = new List<string>();
        
        public override string ToString()
        {
            return Name;
        }
    }
}
