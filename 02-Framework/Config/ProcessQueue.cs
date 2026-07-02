namespace SmarthisTemplatePerformerPedroC._02Framework.Config
{
    public class ProcessQueue
    {
        public string Name {get; set; }
        public string QueueName { get; set; }
        public string OrchestratorFolder { get; set; }
        public int MaxRetryNumber { get; set; }
    }
}