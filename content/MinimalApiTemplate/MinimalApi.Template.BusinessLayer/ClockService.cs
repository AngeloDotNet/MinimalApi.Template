using AppEngine.Tools.OperationResults;

namespace MinimalApi.Template.BusinessLayer;

// Result<T> content must be a reference type: with a value type a failed result would be answered with the
// default value instead of the problem details.
public sealed record CurrentTime(DateTimeOffset DateTime);

/// <summary>
/// Example of business logic: it knows nothing about HTTP and reports failures through <see cref="Result{T}"/>.
/// </summary>
public class ClockService(TimeProvider timeProvider)
{
    /// <summary>
    /// Returns the current time in the given time zone, or in UTC when no time zone is requested.
    /// </summary>
    public Result<CurrentTime> GetCurrentTime(string? timeZoneId)
    {
        var now = timeProvider.GetUtcNow();

        if (string.IsNullOrWhiteSpace(timeZoneId))
        {
            return new CurrentTime(now);
        }

        if (!TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZone))
        {
            return Result.Fail(FailureReasons.ClientError, "Unable to find the time zone",
                $"The time zone '{timeZoneId}' is invalid or is not available on the system");
        }

        return new CurrentTime(TimeZoneInfo.ConvertTime(now, timeZone));
    }
}
