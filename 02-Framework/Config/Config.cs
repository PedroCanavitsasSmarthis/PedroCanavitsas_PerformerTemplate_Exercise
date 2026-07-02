using System;
using System.Collections.Generic;
using System.Linq;

namespace SmarthisTemplatePerformerPedroC._02Framework.Config
{
   public class Config
    {
        public ProcessQueue[] ProcessQueues { get; set; }
        public TemplateParameter TemplateParameters { get; set; }
        public Dictionary<string, object> ProcessParameters { get; set; }
        public Asset[] Assets { get; set; }
        public Credential[] Credentials { get; set; }
        public Secret[] Secrets {get;set; }

        /// <summary>
        /// Retrieves the default process queue.
        /// </summary>
        /// <returns>
        /// The first available <see cref="ProcessQueue"/> from the collection.
        /// </returns>
        /// <exception cref="SystemException">
        /// Thrown when no process queue is available.
        /// </exception>
        public ProcessQueue GetDefaultQueue()
        {
            var queue = this.ProcessQueues.FirstOrDefault();
            if (queue != null)
            {
                return queue;
            }
            else
            {
                throw new SystemException($"Error getting default queue.");
            }
        }

        /// <summary>
        /// Retrieves a process queue by its name.
        /// </summary>
        /// <param name="name">The name of the queue.</param>
        /// <returns>
        /// The <see cref="ProcessQueue"/> object that matches the specified name.
        /// </returns>
        /// <exception cref="SystemException">
        /// Thrown when the queue is not found.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the queue name is null or empty.
        /// </exception>
        public ProcessQueue GetQueueByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Queue name cannot be null or empty.");
            }
            var queue = this.ProcessQueues.FirstOrDefault(q => q.Name == name);
            if (queue != null)
            {
                return queue;
            }
            else
            {
                throw new SystemException($"Queue {name} not found.");
            }
        }

        /// <summary>
        /// Retrieves an asset by its name.
        /// </summary>
        /// <param name="name">The name of the asset.</param>
        /// <returns>
        /// The <see cref="Asset"/> object that matches the specified name.
        /// </returns>
        /// <exception cref="SystemException">
        /// Thrown when the asset is not found.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the asset name is null or empty.
        /// </exception>
        public Asset GetAssetByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Asset name cannot be null or empty.");
            }
            var asset = this.Assets.FirstOrDefault(q => q.Name == name);
            if (asset != null)
            {
                return asset;
            }
            else
            {
                throw new SystemException($"Asset {name} not found.");
            }
        }

        /// <summary>
        /// Retrieves a credential by its name.
        /// </summary>
        /// <param name="name">The name of the credential.</param>
        /// <returns>
        /// The <see cref="Credential"/> object that matches the specified name.
        /// </returns>
        /// <exception cref="SystemException">
        /// Thrown when the credential is not found.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the credential name is null or empty.
        /// </exception>
        public Credential GetCredentialByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Credential name cannot be null or empty.");
            }
            var credential = this.Credentials.FirstOrDefault(q => q.Name == name);
            if (credential != null)
            {
                return credential;
            }
            else
            {
                throw new SystemException($"Credential {name} not found.");
            }
        }
        /// <summary>
        /// Retrieves a secret by its name.
        /// </summary>
        /// <param name="name">The name of the secret.</param>
        /// <returns>
        /// The <see cref="Secret"/> object that matches the specified name.
        /// </returns>
        /// <exception cref="SystemException">
        /// Thrown when the Secret is not found.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the Secret name is null or empty.
       
        public Secret GetSecretByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
               throw new ArgumentException("Secret name cannot be null or empty.");
            }
            var secret = this.Secrets.FirstOrDefault(q => q.Name == name);
            if (secret != null)
            {
                return secret;
            }
            else
           {
                throw new SystemException($"Secret {name} not found.");
           }
        }
    }
}