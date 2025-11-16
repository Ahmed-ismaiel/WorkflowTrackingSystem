public class ValidationResultDto
{
    public bool IsValid { get; set; }
    public string Message { get; set; }
    public Dictionary<string, object> Data { get; set; }
}