using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace ServerManager
{
    public class ServerDataManager
    {
        private readonly string dataFilePath;
        private readonly byte[] entropy = Encoding.UTF8.GetBytes("ServerManagerEntropy2024");

        public ServerDataManager()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(appData, "ServerManager");
            Directory.CreateDirectory(appFolder);
            dataFilePath = Path.Combine(appFolder, "servers.dat");
        }

        public List<Server> LoadServers()
        {
            try
            {
                if (!File.Exists(dataFilePath))
                    return new List<Server>();

                string encryptedData = File.ReadAllText(dataFilePath);
                byte[] encryptedBytes = Convert.FromBase64String(encryptedData);
                byte[] decryptedBytes = ProtectedData.Unprotect(encryptedBytes, entropy, DataProtectionScope.CurrentUser);
                string json = Encoding.UTF8.GetString(decryptedBytes);
                return JsonConvert.DeserializeObject<List<Server>>(json) ?? new List<Server>();
            }
            catch
            {
                return new List<Server>();
            }
        }

        public void SaveServers(List<Server> servers)
        {
            try
            {
                string json = JsonConvert.SerializeObject(servers, Formatting.Indented);
                byte[] jsonBytes = Encoding.UTF8.GetBytes(json);
                byte[] encryptedBytes = ProtectedData.Protect(jsonBytes, entropy, DataProtectionScope.CurrentUser);
                string encryptedData = Convert.ToBase64String(encryptedBytes);
                File.WriteAllText(dataFilePath, encryptedData);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save servers: {ex.Message}");
            }
        }
    }
}
