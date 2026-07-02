using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using UiPath.CodedWorkflows;
using UiPath.Core;
using System.Security;

namespace SmarthisTemplatePerformerPedroC._02Framework.Config
{
    public class InitializeConfig : CodedWorkflow
    {
        [Workflow]
        public Config Execute(bool in_shouldUseConfigFromStorageBucket)
        {
            Log("Generating config from json file...");
            var outputGetProjectName = RunWorkflow("02-Framework\\Config\\GetProjectName.xaml");
            var projectName = outputGetProjectName["out_projectName"].ToString();

            var timeoutOrchestratorInteractions = 120000;
            var maxRetriesOrchestratorInteractions = 3;

            var textJsonConfig = in_shouldUseConfigFromStorageBucket
                ? readConfigFromStorageBucket(projectName, "config.json", maxRetriesOrchestratorInteractions, timeoutOrchestratorInteractions)
                : System.IO.File.ReadAllText("01-Data\\config.json");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var config = JsonSerializer.Deserialize<Config>(textJsonConfig, options);

            GetAssetsValuesFromOrchestrator(ref config, maxRetriesOrchestratorInteractions, timeoutOrchestratorInteractions);
            
            GetCredentialsFromOrchestrator(ref config, maxRetriesOrchestratorInteractions, timeoutOrchestratorInteractions);
            
            GetSecretsFromOrchestrator(ref config, maxRetriesOrchestratorInteractions, timeoutOrchestratorInteractions);

            // Add additional parameters
            config.TemplateParameters.ProjectName = projectName;
            config.TemplateParameters.TempFolderPath = Path.Combine(Path.GetTempPath(), projectName);
            config.TemplateParameters.TimeoutOrchestratorInteractions = timeoutOrchestratorInteractions;
            config.TemplateParameters.MaxRetriesOrchestratorInteractions = maxRetriesOrchestratorInteractions;
            RunWorkflow(
                "02-Framework\\Config\\GetCurrentJobInformation.xaml",
                new Dictionary<string, object>{
                    { "io_config", config }
                }
            );

            return config;
        }

        private string readConfigFromStorageBucket(string storageBucketName, string fullFilePath, int maxRetriesOrchestratorInteractions, int timeoutOrchestratorInteractions)
        {
            Log("Reading config file from Storage Bucket.");
            var textJsonConfig = Retry(() =>
                {
                    return system.ReadStorageText(fullFilePath, storageBucketName);
                }, maxRetriesOrchestratorInteractions, timeoutOrchestratorInteractions);
            return textJsonConfig;
        }
        
        private void GetAssetsValuesFromOrchestrator(ref Config config, int maxRetriesOrchestratorInteractions, int timeoutOrchestratorInteractions)
        {
            // Add assets values
            foreach (var asset in config.Assets)
            {
                try
                {
                    var assetValue = Retry(() =>
                        {
                            return system.GetAsset(
                                asset.AssetName,
                                asset.OrchestratorFolder,
                                UiPath.Core.Activities.CacheStrategyEnum.None,
                                timeoutOrchestratorInteractions
                            );
                        }, maxRetriesOrchestratorInteractions, timeoutOrchestratorInteractions);
                    asset.Value = assetValue;
                }
                catch (Exception ex)
                {
                    throw new BusinessRuleException(
                        string.Format("Could not load asset {0} during config initialization.",
                        asset.Name)
                        );
                }
            }
        }

        private void GetCredentialsFromOrchestrator(ref Config config, int maxRetriesOrchestratorInteractions, int timeoutOrchestratorInteractions)
        {
            // Add credentials usernames and passwords
            foreach (var credential in config.Credentials)
            {
                try
                {
                    var (credentialUsername, credentialPassword) = Retry(() =>
                            {
                                return system.GetCredential(
                                    credential.CredentialName,
                                    credential.OrchestratorFolder,
                                    timeoutOrchestratorInteractions
                                );
                            }, maxRetriesOrchestratorInteractions, timeoutOrchestratorInteractions);
                    credential.Username = credentialUsername;
                    credential.Password = credentialPassword;
                }
                catch (Exception ex)
                {
                    throw new BusinessRuleException(
                        string.Format("Could not load credential {0} during config initialization.",
                        credential.Name)
                        );
                }
            }
        }

        private void GetSecretsFromOrchestrator(ref Config config, int maxRetriesOrchestratorInteractions, int timeoutOrchestratorInteractions)
        {
            // Add credentials usernames and passwords
            foreach (var secret in config.Secrets)
            {
                try
                {
                    var secretWorkflowOutput = Retry(() =>
                            {
                                return RunWorkflow(
                                    "02-Framework\\Config\\GetSecretFromOrchestrator.xaml",
                                    new Dictionary<string, object>() {
                                        {"in_secretAssetName", secret.SecretName},
                                        {"in_orchestratorFolder", secret.OrchestratorFolder},
                                        {"in_timeoutOrchestratorInteractions", timeoutOrchestratorInteractions}
                                    }    
                                );
                            }, maxRetriesOrchestratorInteractions, timeoutOrchestratorInteractions);
                    secret.Value =  (SecureString)secretWorkflowOutput["out_secretValue"];
                }
                catch (Exception ex)
                {
                    throw new BusinessRuleException(
                        string.Format("Could not load secret {0} during config initialization.",
                        secret.Name)
                        );
                }
            }
        }
        
        private static T Retry<T>(Func<T> action, int maxRetries, int retryDelay)
        {
            int attempt = 0;
            while (true)
            {
                try
                {
                    attempt++;
                    return action();
                }
                catch (Exception ex)
                {
                    if (attempt >= maxRetries)
                    {
                        Console.WriteLine($"Failed after {maxRetries} attempts: {ex.Message}");
                        throw;
                    }
                    Console.WriteLine($"Attempt {attempt} failed: {ex.Message}. Retrying in {retryDelay}ms...");
                    Thread.Sleep(retryDelay);
                }
            }
        }

    }
}