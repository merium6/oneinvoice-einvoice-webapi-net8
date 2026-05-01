using Application.Common.Interfaces;
using Application.Common.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DocumentSyncJobService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DocumentSyncJobService> _logger;
        private readonly DocumentSyncSettings _documentSyncSettings;

        public DocumentSyncJobService(IServiceProvider serviceProvider, ILogger<DocumentSyncJobService> logger,IOptions<DocumentSyncSettings> documentSyncSettings)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _documentSyncSettings = documentSyncSettings.Value;
        }
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var documentService = scope.ServiceProvider.GetRequiredService<IDocumentSyncService>();
                        await documentService.CallGetDocumentDetailAsync();
                    }

                }
                catch (Exception ex)
                {

                    throw;
                }
                await Task.Delay(TimeSpan.FromMinutes(_documentSyncSettings.JobIntervalInMinutes), cancellationToken);
            }
        }
    }
}
