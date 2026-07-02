# Config Guide

This **Config Guide** provides comprehensive documentation for configuring and integrating this project, it details the structure and usage of the core `Config` class and its related components.

Here, you’ll find clear explanations of configuration properties, methods, and supporting classes, along with practical usage examples and a reference configuration file.

Use this guide to quickly get started, customize your process, and ensure robust, maintainable configuration management. All information is kept current with the latest version of the template.

## Table of Contents

- [Overview](#overview)
- [Config Class](#config-class)
  - [Properties](#properties)
  - [Methods](#methods)
- [Related Classes](#related-classes)
  - [ProcessQueue](#processqueue)
  - [TemplateParameter](#templateparameter)
  - [Asset](#asset)
  - [Credential](#credential)
  - [Secret](#secret)
- [Example Usage](#example-usage)
- [Sample Configuration File](#sample-configuration-file)
- [Serialization & Deserialization](#serialization--deserialization)


## Overview

The `Config` class serves as the central configuration for the process. It encapsulates process queues, template parameters, process parameters, assets, and credentials, providing methods for accessing and managing these resources.

## Config Class

### Properties

| Name                | Type                        | Description                                                                                  |
|---------------------|-----------------------------|----------------------------------------------------------------------------------------------|
| `ProcessQueues`     | `ProcessQueue[]`            | Array of process queue objects used for workflow orchestration.                              |
| `TemplateParameters`| `TemplateParameter`         | Parameters that define template-specific settings and behaviors.                             |
| `ProcessParameters` | `Dictionary<string, object>` | Dynamic parameters for process execution, loaded from configuration.                         |
| `Assets`            | `Asset[]`                   | Array of asset objects representing external resources.                           |
| `Credentials`       | `Credential[]`              | Array of credential objects for secure authentication and authorization.                     |
| `Secrets`       | `Secret[]`              | Array of secret objects for secure authentication and authorization. It differs from credentials by the lack of username.                    |

### Methods

#### `GetDefaultQueue()`

```csharp
ProcessQueue GetDefaultQueue()
```
- **Description:** Retrieves the default process queue from the collection.
- **Returns:** The first available `ProcessQueue` object.
- **Exceptions:** Throws `SystemException` if no process queue is available.

#### `GetQueueByName(string name)`

```csharp
ProcessQueue GetQueueByName(string name)
```
- **Description:** Retrieves a process queue by its name.
- **Parameters:**  
  - `name` (`string`): The name of the queue to retrieve.
- **Returns:** The matching `ProcessQueue` object.
- **Exceptions:** Throws `SystemException` if the queue is not found; throws `ArgumentException` if the name is null or empty.

#### `GetCredentialByName(string credentialName)`

```csharp
Credential GetCredentialByName(string credentialName)
```
- **Description:** Retrieves a credential object by its name.
- **Parameters:**  
  - `credentialName` (`string`): The name of the credential to retrieve.
- **Returns:** The matching `Credential` object.
- **Exceptions:** Throws `SystemException` if the credential is not found; throws `ArgumentException` if the name is null or empty.

#### `GetAssetByName(string assetName)`

```csharp
Asset GetAssetByName(string assetName)
```
- **Description:** Retrieves an asset object by its name.
- **Parameters:**  
  - `assetName` (`string`): The name of the asset to retrieve.
- **Returns:** The matching `Asset` object.
- **Exceptions:** Throws `SystemException` if the asset is not found; throws `ArgumentException` if the name is null or empty.

#### `GetSecretByName(string secretName)`

```csharp
Secret GetSecretByName(string secretName)
```
- **Description:** Retrieves an secret object by its name.
- **Parameters:**  
  - `secretName` (`string`): The name of the secret to retrieve.
- **Returns:** The matching `Secret` object.
- **Exceptions:** Throws `SystemException` if the asset is not found; throws `ArgumentException` if the name is null or empty.

## Related Classes

### ProcessQueue

| Property         | Type     | Description                                 |
|------------------|----------|---------------------------------------------|
| `Name`           | `string` | The identifier for the process queue.       |
| `QueueName`      | `string` | The name of the queue in the orchestrator.  |
| `OrchestratorFolder` | `string` | The folder location in the orchestrator. |

### TemplateParameter

| Property                          | Type     | Description                                 |
|------------------------------------|----------|---------------------------------------------|
| `MaxRetryNumberInitApplications`   | `int`    | Maximum retries for initializing applications. |
| `MaxConsecutiveApplicationExceptions` | `int` | Maximum allowed consecutive errors of a queue item due to application exceptions. |
| `ExScreenshotsFolderPath`          | `string` | Path for screenshots folder.                |
| `BusinessProcessName`              | `string` | Name of the business process.               |

### Asset

| Property           | Type     | Description                                 |
|--------------------|----------|---------------------------------------------|
| `Name`             | `string` | The logical name of the asset.              |
| `AssetName`        | `string` | The actual name of the asset in the orchestrator. |
| `OrchestratorFolder` | `string` | The folder location in the orchestrator.   |
| `Value`            | `string` | The value of the asset.                     |

### Credential

| Property           | Type     | Description                                 |
|--------------------|----------|---------------------------------------------|
| `Name`             | `string` | The logical name of the credential.              |
| `CredentialName`   | `string` | The actual name of the credential in the orquestrator.                 |
| `OrchestratorFolder` | `string` | The folder location in the orchestrator.   |
| `Username`         | `string` | The username for authentication.            |
| `Password`         | `SecureString` | The password for authentication.            |

### Secret

| Property           | Type     | Description                                 |
|--------------------|----------|---------------------------------------------|
| `Name`             | `string` | The logical name of the secret.              |
| `SecretName`        | `string` | The actual name of the secret in the orchestrator. |
| `OrchestratorFolder` | `string` | The folder location in the orchestrator.   |
| `Value`            | `SecureString` | The value of the secret.                     |

## Example Usage

### Naming Logic: Orchestrator vs. Process Reference

For assets, credentials, and queues, configuration objects often include both a general `Name` property and another property representing the actual name as it appears in the orchestrator (such as `AssetName` or `QueueName`).

- The **orchestrator name** (`QueueName`, `AssetName` and `CredentialName`) is the identifier used in the orchestrator platform to locate and interact with the resource.
- The **reference name** (`Name`) is used within the process or configuration to refer to the resource in a way that is meaningful for the workflow, code, or business logic.

This separation allows you to:
- Map internal process references to external orchestrator resources.
- Change orchestrator resource names without affecting process logic.
- Use more descriptive or context-specific names within your process, while maintaining a link to the actual orchestrator resource.

For example, you might have a queue with `name: "MainQueue"` (used in your process logic) and `queueName: "0001.COMPANY.AREA.NameProcess"` (the actual name in the orchestrator). This approach provides flexibility and clarity when managing resources across different environments or workflows.

Below are example variable assignments using the `Config` class. These examples demonstrate how to access configuration data after deserializing `config.json` into a `Config` object.

```csharp
// Retrieve the name of the default process queue
var queueName = config.GetDefaultQueue().QueueName;

// Retrieve the orchestrator folder of the default process queue
var queueFolder = config.GetDefaultQueue().OrchestratorFolder;

// Access the shared folder path from process parameters
var sharedFolderPath = config.ProcessParameters["sharedFolderPath"].ToString();

// Access the APP environment from process parameters
var appEnvironment = config.ProcessParameters["appEnvironment"].ToString();

// Retrieve the username for the APP credential
var appCredentialUsername = config.GetCredentialByName("appCredential").Username;

// Retrieve the password for the APP credential
var appCredentialPassword = config.GetCredentialByName("appCredential").Password;

// Access the temp folder path from template parameters
var tempFolderPath = config.TemplateParameters.TempFolderPath;

// Retrieve the value of the SMTP configuration asset
var configSmmtp = config.GetAssetByName("configSmtp").Value;

// Retrieve the value of an API Secret Key
var office365ApiKey = config.GetSecretByName("office365APIKey").Value;
```

**Explanation:**
- Each example demonstrates how to access a specific configuration value from the `Config` object.
- The code assumes that `config` is an instance of the `Config` class, populated by deserializing `config.json`.
- These examples cover process queues, process parameters, credentials, template parameters, and assets.

## Sample config.json 

Below is an example of a `config.json` file, which is deserialized into a `Config` object.

```json
{
		"processQueues": [
			{
				"name":"MainQueue",
				"queueName":"0001.COMPANY.AREA.NameProcess", 
				"orchestratorFolder":""
			}
		],
		"templateParameters": {
		    "maxRetryNumberInitApplications":3,
            "maxConsecutiveApplicationExceptions":3,
            "exScreenshotsFolderPath":"",
            "businessProcessName":""
		},
		"processParameters":  {
        "appEnvironment":"dev",
		    "sharedFolderPath":"\\\\Share\\RPA\\Company\\Area\\FolderName"
		},
        "assets":[
				{
				"name":"configSmtp",
                "assetName":"ConfigSMTP",
                "orchestratorFolder":"Shared"
        }
		],
        "credentials":[
			{
				"name":"appCredential",
                "credentialName":"APP_Credential",
                "orchestratorFolder":""
            }
		],
		"secrets":[
			{
				"name":"office365ApiKey",
                "secretName":"office365APIKey",
                "orchestratorFolder":"Shared"
            }
		]
}
```

**Note:**
- This configuration file is designed to be deserialized directly into a `Config` object, this is automatically done in the file `InitializeConfig.cs`.
- All keys and structures should match the properties and types defined in the `Config` class and its related classes.
- It should be noted that the `processQueues` property is an array, allowing the configuration to include more than one process queue for a project. This enables workflows that require multiple queues to be managed within the same configuration.

## Serialization & Deserialization

The `Config` class is designed for seamless serialization and deserialization using `System.Text.Json`. Dynamic properties such as `ProcessParameters` are handled via `Dictionary<string, object>`, allowing flexible configuration loading.

---
