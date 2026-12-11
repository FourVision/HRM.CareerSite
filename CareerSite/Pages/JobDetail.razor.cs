using Hrm.CareerSite.Models;
using Hrm.CareerSite.Services;
using Microsoft.AspNetCore.Components;

namespace Hrm.CareerSite.Pages;

/// <summary>
/// Displays the detail view for a published vacancy.
/// </summary>
public partial class JobDetail
{
    [Inject]
    private JobListingsApiClient JobListingsApiClient { get; set; } = default!;

    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;

    /// <summary>
    /// Gets or sets the unique identifier of the selected job vacancy.
    /// </summary>
    [Parameter]
    public Guid JobId { get; set; }

    private JobListing? Job;
    private bool IsLoading = true;
    private string LoadError = "Unable to load this vacancy.";


    /// <summary>
    /// Loads the vacancy details for the current <see cref="JobId"/> route parameter.
    /// </summary>
    protected override async Task OnParametersSetAsync()
    {
        IsLoading = true;
        LoadError = "Unable to load this vacancy.";
        try
        {
            if (JobId == Guid.Empty)
            {
                Job = null;
                LoadError = "The vacancy identifier is invalid.";
                return;
            }

            Job = await JobListingsApiClient.GetJobAsync(JobId);
            if (Job is null)
            {
                LoadError = "The vacancy was not found or is no longer published.";
            }
        }
        catch (HttpRequestException)
        {
            Job = null;
            LoadError = "Unable to load vacancy details right now.";
        }
        catch (InvalidOperationException)
        {
            Job = null;
            LoadError = "Unable to load vacancy details right now.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void BackToOverview() => NavigationManager.NavigateTo("/");

    private void ApplyNow()
    {
        if (Job is null)
        {
            return;
        }
        NavigationManager.NavigateTo($"/apply/{Job.Id}");
    }

    private static string GetPreferredSummary(JobListing job)
    {
        return !string.IsNullOrWhiteSpace(job.Description) ? job.Description : !string.IsNullOrWhiteSpace(job.JobAdText) ? job.JobAdText : "No summary was provided for this vacancy.";
    }

    private static string GetPreferredFullDescription(JobListing job)
    {
        return !string.IsNullOrWhiteSpace(job.JobAdText) ? job.JobAdText : !string.IsNullOrWhiteSpace(job.Description) ? job.Description : "No detailed job description was provided for this vacancy.";
    }

    private static bool CanApply(JobListing job)
    {
        bool isJobClosed = job.DaysToClose.HasValue && job.DaysToClose.Value < 0;
        return !job.IsApplied && !isJobClosed;
    }
}
