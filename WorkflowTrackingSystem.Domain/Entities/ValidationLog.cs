public class ValidationLog
{
    public int Id { get; set; }
    public int ProcessId { get; set; }
    public string StepName { get; set; }
    public bool ValidationPassed { get; set; }
    public string ValidationResponse { get; set; }
    public string ValidationEndpoint { get; set; }
    public DateTime ValidatedAt { get; set; }
    public string ErrorMessage { get; set; }

    public ValidationLog()
    {
        ValidatedAt = DateTime.UtcNow;
    }
}