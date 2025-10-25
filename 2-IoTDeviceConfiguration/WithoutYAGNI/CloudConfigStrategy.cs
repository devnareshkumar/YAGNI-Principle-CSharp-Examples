namespace YAGNIExamples.IoTConfiguration.WithoutYAGNI
{
    // Cloud storage strategy we don't currently need
    public class CloudConfigStrategy : IConfigurationStrategy
    {
        public void ApplyConfiguration(DeviceConfig config)
        {
            // TODO: Implement cloud storage
            // This feature is not needed yet but we built it anyway
            throw new NotImplementedException("Cloud storage not implemented");
        }
    }
}
