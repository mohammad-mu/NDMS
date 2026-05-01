using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace NDMS
{
    public class FileService
    {
        private string filePath = "devices.json";

        public void SaveToFile(List<Device> devices)
        {
            string json = JsonSerializer.Serialize(devices, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public List<Device> LoadFromFile()
        {
            if (!File.Exists(filePath))
            {
                return new List<Device>();
            }
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Device>>(json) ?? new List<Device>();
        }
    }
}