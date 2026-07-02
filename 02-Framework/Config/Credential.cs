using System.Security;

namespace SmarthisTemplatePerformerPedroC._02Framework.Config
{
    public class Credential
    {
        public string Name { get; set; }
        public string CredentialName { get; set; }
        public string OrchestratorFolder { get; set; }
        public string Username { get; set; }
        public SecureString Password { get; set; }
    }
}