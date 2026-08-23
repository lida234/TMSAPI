using Microsoft.Extensions.Logging;
using TmsApi.Application.Notifications;

namespace TmsApi.Infrastructure.Notifications;

public class TranscriptNotificationService(
    ILogger<TranscriptNotificationService> logger)
    : ITranscriptNotificationService
{
    public Task NotifyTranscriptReadyAsync(
        int studentId,
        string reportId,
        string downloadUrl)
    {
        logger.LogInformation(
            "Transcript ready for student {StudentId}. ReportId: {ReportId}, DownloadUrl: {DownloadUrl}",
            studentId,
            reportId,
            downloadUrl);

        return Task.CompletedTask;
    }
}