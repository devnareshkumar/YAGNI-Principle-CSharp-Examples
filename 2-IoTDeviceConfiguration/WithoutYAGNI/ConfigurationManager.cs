using System;
using System.Threading.Tasks;

namespace YAGNIExamples.IoTConfiguration.WithoutYAGNI
{
    public class ConfigurationManager
    {
        private readonly IConfigurationStrategy _strategy;
        private readonly IConfigurationCache _cache;
        private readonly IConfigurationValidator _validator;
        private readonly IConfigurationLogger _logger;

        public ConfigurationManager(
            IConfigurationStrategy strategy,
            IConfigurationCache cache,
            IConfigurationValidator validator,
            IConfigurationLogger logger)
        {
            _strategy = strategy;
            _cache = cache;
            _validator = validator;
            _logger = logger;
        }

        public async Task<ConfigResult> ApplyConfigurationAsync(
            DeviceConfig config, 
            bool useCache = true,
            int retryCount = 3)
        {
            if (useCache && _cache.HasConfig(config.DeviceId))
            {
                return _cache.GetConfig(config.DeviceId);
            }

            if (!_validator.Validate(config))
            {
                _logger.LogError("Invalid configuration");
                return ConfigResult.Invalid;
            }

            var result = await RetryPolicy.ExecuteAsync(
                () => _strategy.ApplyConfiguration(config), 
                retryCount);

            _cache.StoreConfig(config.DeviceId, result);
            return result;
        }
    }

    // Supporting interfaces
    public interface IConfigurationCache
    {
        bool HasConfig(string deviceId);
        ConfigResult GetConfig(string deviceId);
        void StoreConfig(string deviceId, ConfigResult result);
    }

    public interface IConfigurationValidator
    {
        bool Validate(DeviceConfig config);
    }

    public interface IConfigurationLogger
    {
        void LogError(string message);
    }

    public enum ConfigResult
    {
        Success,
        Invalid,
        Failed
    }

    public static class RetryPolicy
    {
        public static async Task<ConfigResult> ExecuteAsync(Action action, int retryCount)
        {
            // Retry logic implementation
            for (int i = 0; i < retryCount; i++)
            {
                try
                {
                    action();
                    return ConfigResult.Success;
                }
                catch
                {
                    if (i == retryCount - 1) throw;
                    await Task.Delay(1000);
                }
            }
            return ConfigResult.Failed;
        }
    }
}
