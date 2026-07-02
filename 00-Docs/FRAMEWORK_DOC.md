
# Framework documentation 

## Overview
This document describes the most important workflows found in the `02-Framework` folder of the project. Each workflow has a specific purpose within the UiPath framework, and it is detailed in which state machines or workflows they are used.

## Workflows

### InitAllApplications
- **Purpose:** Initializes all applications required for the process. Each application must have its own initialization and closing workflow, which should be included here. These workflows guarantee that every system is properly launched and ready for use.

***All workflows for the applications needed in the process must be included in this section to ensure smooth execution.***

- **Usage:** This workflow is used in the state machine `Initialize All Applications`.

### GetNextTransactionItem
- **Purpose:** This workflow retrieves the next transaction from the default Queue. Retrying is handled by Orchestrator.

- **Usage:** This workflow is used in the state machine `Get Next Transaction Item`.

### SetTransactionStatus
- **Purpose:** Updates the status of the current transaction (success, failure, retry, etc.).
- **Usage:** This workflow is used in the state machine `Process Transaction`.

#### Possible Status

- **Success**: The queue item completed successfully. 
The status is set to "Successful", then the status is updated in `dtReport` (by invoking `UpdateReport`).
After that, the `transactionNumber` is incremented.
The consecutive system exception counter is reset.

- **Business Exception**: A business-related error occurred during the execution of the queue item.
If the error is associated with a queue item, the process will skip to the next item in the queue.
The status is set to "Failed" with error type "Business", then the status is updated in dtReport (by invoking `UpdateReport`).
After that, the `transactionNumber` is incremented.
The consecutive system exception counter is reset.

- **System Exception**: An unexpected failure occurred during the execution of the queue item. 
First, a full-screen screenshot is attempted to capture any visible information at the time of the error.

The status is set to "Failed" with error type "Application", then the status is updated in dtReport (by invoking `UpdateReport`). The process will move on to the next item and increment the count of consecutive application exceptions. The retry counter is reset and the consecutive system exception counter is incremented by 1.

> For example, if maxConsecutiveApplicationExceptions = 3, only two additional application-level failures will be tolerated. If three items fail consecutively and there are still items left to process, the bot will stop execution and trigger a notification.

### UpdateReport
- **Purpose:** Updates the process report with relevant information about the processed transactions.

At the beginning of the workflow, the activity `Delete Rows...` checks whether the item already exists in the datatable `io_dtReport`. If it does, the item is removed before being added again. This ensures that only the latest status of the item is kept. The activity responsible for removing the item can be modified if necessary.

> For example, if during the first execution the item fails due to an unexpected exception, its status is saved in `io_dtReport`. When the item is retried and successfully executed in the second attempt, the previous status is deleted and replaced with the new one.
The datatable always retains the most recent status recorded for the item.

- **Usage:** Used in the workflow `SetTransactionStatus`.