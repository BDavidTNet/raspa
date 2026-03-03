namespace ScratchManager.Tests.Services
{

    public class TestCaseReport
    {
        
        public string? TestName { get; set; }
        public string? Url { get; set; }
        public string? HttpMethod { get; set; }
        public object? Input { get; set; }
        public int StatusCode { get; set; }
        public object? Output { get; set; }
        public bool AllAssertionsPassed { get; set; }
        public string? Description { get; set; }

    }

}
