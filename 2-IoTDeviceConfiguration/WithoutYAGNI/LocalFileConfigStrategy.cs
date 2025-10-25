namespace YAGNIExamples.IoTConfiguration.WithoutYAGNI
{
    public class LocalFileConfigStrategy : IConfigurationStrategy
    {
        public void ApplyConfiguration(DeviceConfig config)
        {
            // Implementation for local file storage
            var json = System.Text.Json.JsonSerializer.Serialize(config.Settings);
            System.IO.File.WriteAllText($"device_{config.DeviceId}.json", json);
        }
    }
}
