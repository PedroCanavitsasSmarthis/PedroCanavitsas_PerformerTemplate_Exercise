# Main.xaml Template Documentation

## Overview
The `Main.xaml` file is the main entry point and orchestrator of the automation template. It uses a state machine to coordinate environment setup, data acquisition, transaction processing, reporting, and cleanup. Each major step is encapsulated in a dedicated state, ensuring modularity and clarity.

---

## Main Arguments
- **Main**: The root workflow class for the automation. Contains the main state machine and manages the global flow of the process.
  - **Key Properties:**
    - `in_shouldUseConfigFromStorageBucket` (InArgument<bool>): Determines if configuration should be loaded from a storage bucket. We strongly recommend using this option.
    - `in_shouldReport` (InArgument<bool>): Indicates if reporting is enabled.
    - `out_stopSignal` (OutArgument<bool>): Used to receive a signal from orchestrator if the process should stop.

---

## State Machines and Transitions

### 1. Initialize Environment
**Purpose:**
Minimize all applications, read the configuration file locally or from the storage bucket, initialize the configuration class, clean temp folder and build datatable dtReport that should be used to register items status. If an exception occurs, logs the error and throws a fatal exception, ending the process.

**Transitions:**
- **Successful:** If initialization completes without errors (`fatalError == null`), transitions to **Initialize All Applications**.

### 2. Initialize All Applications
**Purpose:**
Kills processes involved in the automation to clear the environment and initializes all applications required by the automation. Each application must have its own initialization. This state machine guarantees that every system is properly launched and ready for use.

***All workflows for the applications needed in the process must be included in this section to ensure smooth execution.***

**Transitions:**
- **First Run:** If there are no errors and the variable `inputFilesDownloaded` is false, transitions to **Get Process Data**.
- **Retry Init All Applications:** If a fatal error occurs and the retry count is less than the maximum allowed (`fatalError != null && initApplicationsRetryCount < config.TemplateParameters.MaxRetryNumberInitApplications`), increments the retry counter and retries initialization.
- **Error Recovery:** If input data was downloaded, and initialization succeeds after retrying (`fatalError == null && businessException == null && inputFilesDownloaded`), resets the retry counter and moves to **Get Next Transaction**.
- **fatalError (Initialize All Applications):** If the maximum retry count is reached (`fatalError != null && initApplicationsRetryCount >= config.TemplateParameters.MaxRetryNumberInitApplications`), logs the error, moves to **Report** and ends the process.
- **Business Exception:** If a business exception occurs, logs the error, moves to **Report** and ends the process.

### 3. Get Process Data
**Purpose:**
Downloads all auxiliary input files, and formats the data according to process standards.

**Transitions:**
- **Data acquired:** If data is successfully acquired, sets the value of the variable `inputFilesDownloaded` to true and moves to **Get Next Transaction**.
- **fatalError (Process Data):** If a fatal error occurs, logs the error, moves to **Report** and ends the process.

### 4. Get Next Transaction
**Purpose:**
Retrieves the next transaction item that needs to be processed and initializes the queue item.

**Transitions:**
- **New Transaction:** If a new transaction is available, moves to **Process**.
- **No more data:** If there are no more transactions, moves to **Report** and ends the process..
- **fatalError (Get Next Transaction):** If a fatal error occurs, logs the error, moves to **Report** and ends the process.

### 5. Process
**Purpose:**
Processes the current transaction item. Handles business and application exceptions, and determines whether to retry or terminate based on the type of error.

**Transitions:**
- **Success:** If processing is successful, moves to **Get Next Transaction**.
- **businessException:** If a business exception occurs, moves to **Get Next Transaction**.
- **fatalError (Process Transaction):** If a fatal error occurs, logs the error, moves to **Report** and ends the process.
-  **retryableError(*):** If a retryable error occurs, moves to **Initialize All Applications**.

### (*) How does "retryableError" work?
This transition is taken when the process encountered an unexpected exception while processing the current transaction.

 If an unexpected error occurred but there is no business rule violation (`businessException == null`) and no fatal error (`fatalError == null`), the state machine triggers the retry mechanism.

  What happens next:
  - The workflow transitions to **Initialize All Applications**, which closes and re-initializes the applications used by the process. This is intended to recover from transient application-level issues (for example, an application hang, UI element not available due to temporary state, or other transient automation failures).
  - After a successful re-initialization the flow follows the **Error Recovery** transition back to **Get Next Transaction**. The next transaction item is taken from the queue, and the failed item will be re-attempted by the **Process** state later.

  Purpose and benefits:
  - Allows the robot to recover automatically from transient, recoverable failures.

### 6. Report
**Purpose:**
Reports the processed items' status to business users and COE members.

**Transitions:**
- **End:** After reporting, moves to **End Process**.

### 7. End Process
**Purpose:**
Closes all applications used by the automation and performs the final cleanup and finalization tasks. In addition to environment cleanup, this state contains logic that ensures the transaction and job are left in a consistent status when the process ends unexpectedly.

**Behavior and detailed actions:**
- If the workflow detects that a transaction exists, is currently marked as "In Progress", and a fatal application error occurred during processing, the state sets the corresponding transaction item to the status `Application Exception`. This ensures the transaction is marked appropriately for post-mortem analysis or for any further recovery steps. The activity `Set Transaction Status` is typically invoked here to persist that status.
- Before finalizing, the state performs standard cleanup actions: calls `CloseOrKillAllApplications` to close open applications.
- If sending the report fails, the workflow mark the Job as Faulted. In this implementation, certain report-send failures cause an exception to be raised so the Orchestrator marks the Job as Faulted.
- Common causes for report/email sending failures are:
  - Misconfigured SMTP/notification settings (wrong host/port, auth failure).
  - Missing or invalid credentials for the mail server.
  - Invalid or malformed arguments used to build the message (e.g., null or incorrectly formatted email addresses, attachment paths that don't exist).
  - Network connectivity issues or transient mail server errors.

**Transitions:**
- This is the final state of the main state machine.