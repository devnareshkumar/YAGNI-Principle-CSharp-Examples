namespace YAGNIExamples.IoTConfiguration.WithoutYAGNI
{
    // Database storage strategy we don't currently need
    public class DatabaseConfigStrategy : IConfigurationStrategy
    {
        public void ApplyConfiguration(DeviceConfig config)
        {
            // TODO: Implement database storage
            // This feature is not needed yet but we built it anyway
            throw new NotImplementedException("Database storage not implemented");
        }
    }
}
