# Version Notes
This document records the history of relevant changes made on Smarthis UiPath Development Template. You may reach the desired version through the links in the summary below.
## Versions Summary
  - [1.1.2](#1.1.2-Version-Notes)
  - [1.1.1](#1.1.1-Version-Notes)
  - [1.1.0](#1.1.0-Version-Notes)

---

## Best Practices for Version Control
- **Use Semantic Versioning (Major.Minor.Patch)**  
  - **Major**: Breaking changes or large redesigns.  
  - **Minor**: New features or improvements.  
  - **Patch**: Bug fixes or small adjustments.  

- **Keep a clear changelog**  
  Each version must include a concise description of what was added, updated, or fixed.

- **Link versions consistently**  
  Ensure that every entry in the summary points to a valid section with details.

- **Add metadata (date and author)**  
  Improves traceability of changes.

- **Use consistent language**  
  Document changes in English to maintain clarity across teams.

  ---

## Versions

### 1.1.2 Version Notes

**Date:** 2026-02-04
**Author:** Augusto González

| Change Target                  | Change Type   | Changes Description                                                                 |
|--------------------------------|---------------|-------------------------------------------------------------------------------------|
| `project.json`       | `Update` | Removed default project description.

### 1.1.1 Version Notes

**Date:** 2026-01-29
**Author:** Lygia Mota

| Change Target                  | Change Type   | Changes Description                                                                 |
|--------------------------------|---------------|-------------------------------------------------------------------------------------|
| `Report` (State Machine)       | `Update` | Adjustment to the fatal error log in the `Report` (State Machine), for business exceptions that occur during `Initialize All Applications` (State Machine).   

### 1.1.0 Version Notes
**Date:** 2026-01-14
**Author:** Flavio Castro; Leonardo Rodrigues

| Change Target           | Change Type               | Changes Description                                 |
|--------------------|----------|---------------------------------------------|
| `GetSecretFromOrchestrator.xaml`             | `New File` | Retrives Secret from Orchestrator.              |
| `Secret.cs`   | `New File` | Defines the `Secret` Class and its properties.                 |
| `Asset.cs`   | `Updated property` | Updated type of property `Value` from `string` to `object`. This adjustment allows easier handling for assets of type `int` and `bool`              |
| `Config.cs` | `New property`       | Added property `Secrets` of type `Secret[]`. |
| `Config.cs` | `New method` | Added method `GetSecretByName`. The method aims to locate a secret that matches a given string within a Config's Secrets Property. |
| `InitializeConfig.cs`         | `New method` | Added method `GetSecretsFromOrchestrator`. This method initializes Secrets for the Config.          |
| `InitializeConfig.cs`         | `Updated method` | Updated `GetAssetsFromOrchestrator` to NOT convert asset values retrieved from orchestrator to `string`.          |
| `Config.json`         | `Content Revision` | Included "Secrets" key to config template.            |
| `CONFIG_GUIDE.md`         | `Content Revision` | Included "Secrets" to documentation.            |
