using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace YAGNIExamples.IoTConfiguration.WithYAGNI
{
    // Simple solution for current file-based requirement
    public class DeviceConfigManager
    {
        public void ApplyConfiguration(string deviceId, Dictionary<string, string> settings)
        {
            var configFile = $"device_{deviceId}.json";
            var json = JsonSerializer.Serialize(settings);
            File.WriteAllText(configFile, json);
        }

        public Dictionary<string, string> GetConfiguration(string deviceId)
        {
            var configFile = $"device_{deviceId}.json";
            if (!File.Exists(configFile))
                return new Dictionary<string, string>();

            var json = File.ReadAllText(configFile);
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        }
    }
}
