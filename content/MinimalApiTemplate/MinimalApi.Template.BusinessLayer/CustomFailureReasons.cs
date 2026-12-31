using AppEngine.Tools.OperationResults;

namespace MinimalApi.Template.BusinessLayer;

/// <summary>
/// Failure reasons specific to this application. Map each of them to an HTTP status code in <c>AddOperationResult</c>.
/// </summary>
public static class CustomFailureReasons
{
    public const int NotAvailable = FailureReasons.GenericError + 1;
}
