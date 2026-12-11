using Hrm.CareerSite.Models;

namespace Hrm.CareerSite.Services;

internal static class JobListingDisplayFormatter
{
    internal static string GetPostedText(JobListing job)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        int daysAgo = today.DayNumber - job.OpenDate.DayNumber;

        return job.DaysToClose.HasValue && job.DaysToClose.Value < 0
            ? $"Closed {-job.DaysToClose.Value} days ago"
            : daysAgo switch
            {
                0 => "Posted today",
                1 => "Posted 1 day ago",
                _ => $"Posted {daysAgo} days ago"
            };
    }
}