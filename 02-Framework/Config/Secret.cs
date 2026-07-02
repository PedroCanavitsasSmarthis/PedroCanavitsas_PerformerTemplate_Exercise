using System.Security;

namespace SmarthisTemplatePerformerPedroC._02Framework.Config
{
    public class Secret
    {
        public string Name { get; set; }
        public string SecretName { get; set; }
        public string OrchestratorFolder { get; set; }
        public SecureString Value { get; set; }
    }
}