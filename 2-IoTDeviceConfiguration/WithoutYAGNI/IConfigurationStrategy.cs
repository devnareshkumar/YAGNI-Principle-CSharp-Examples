using System.Threading.Tasks;

namespace YAGNIExamples.IoTConfiguration.WithoutYAGNI
{
    // Creating abstractions for storage methods we don't use
    public interface IConfigurationStrategy
    {
        void ApplyConfiguration(DeviceConfig config);
    }

    public class DeviceConfig
    {
        public string DeviceId { get; set; }
        public Dictionary<string, string> Settings { get; set; }
    }
}
