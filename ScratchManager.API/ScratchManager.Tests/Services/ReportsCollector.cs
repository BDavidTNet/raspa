namespace ScratchManager.Tests.Services
{
    public static class ReportsCollector
    {
        public static List<TestCaseReport> Reports { get; } = new();
        public static bool AllPassed { get; set; } = true;

    }

}
