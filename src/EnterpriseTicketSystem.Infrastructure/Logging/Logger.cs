using Microsoft.Extensions.Logging;

namespace EnterpriseTicketSystem.Infrastructure.Logging
{
    public class AppLogger<T>
    {
        private readonly ILogger<T> _logger;

        public AppLogger(ILogger<T> logger)
        {
            _logger = logger;
        }

        public void Info(string message) => _logger.LogInformation(message);
        public void Warn(string message) => _logger.LogWarning(message);
        public void Error(string message, Exception ex) => _logger.LogError(ex, message);
    }
}
