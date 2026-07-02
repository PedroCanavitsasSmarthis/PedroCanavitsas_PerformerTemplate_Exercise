namespace SmarthisTemplatePerformerPedroC._02Framework.Config
{
    public class TemplateParameter
    {
        public int MaxRetryNumberInitApplications { get; set; }
        public int MaxConsecutiveApplicationExceptions { get; set; }
        public string ExScreenshotsFolderPath { get; set; }
        public string BusinessProcessName { get; set; }
        public string TempFolderPath { get; set; }
        public string ProjectName { get; set; }
        public int TimeoutOrchestratorInteractions { get; set; }
        public int MaxRetriesOrchestratorInteractions { get; set; }
        public string JobKey {get; set; }
        public string JobUrl {get; set; }
    }
}