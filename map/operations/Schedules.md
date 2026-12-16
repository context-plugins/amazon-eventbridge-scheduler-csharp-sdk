<!-- Generated file — do not edit; regenerated with the SDK. -->

# Schedules — operations

Accessor: `client.Schedules` · Source: `src/AmazonEventbridgeScheduler/Api/Schedules.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSchedule(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `CreateScheduleOutput`
- **Result**: `Task<ApiResult<CreateScheduleOutput, CreateScheduleError>> CreateScheduleAsResult(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduleRequest` | `src/AmazonEventbridgeScheduler/Requests/Schedules/CreateScheduleRequest.cs` |
| `SchedulesRequest` | `src/AmazonEventbridgeScheduler/Models/SchedulesRequest.cs` |
| `CreateScheduleOutput` | `src/AmazonEventbridgeScheduler/Models/CreateScheduleOutput.cs` |
| `CreateScheduleError` | `src/AmazonEventbridgeScheduler/Errors/CreateScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonEventbridgeScheduler/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgeScheduler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### DeleteSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSchedule(DeleteScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `groupName` ← `GroupName`, `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteScheduleError>> DeleteScheduleAsResult(DeleteScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScheduleRequest` | `src/AmazonEventbridgeScheduler/Requests/Schedules/DeleteScheduleRequest.cs` |
| `DeleteScheduleError` | `src/AmazonEventbridgeScheduler/Errors/DeleteScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgeScheduler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### GetSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `GetSchedule(GetScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `groupName` ← `GroupName`
- **Returns**: `GetScheduleOutput`
- **Result**: `Task<ApiResult<GetScheduleOutput, GetScheduleError>> GetScheduleAsResult(GetScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScheduleRequest` | `src/AmazonEventbridgeScheduler/Requests/Schedules/GetScheduleRequest.cs` |
| `GetScheduleOutput` | `src/AmazonEventbridgeScheduler/Models/GetScheduleOutput.cs` |
| `GetScheduleError` | `src/AmazonEventbridgeScheduler/Errors/GetScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### ListSchedules

- **Auth**: `options.Sigv4`
- **Signature**: `ListSchedules(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `ScheduleGroup` ← `ScheduleGroup`, `NamePrefix` ← `NamePrefix`, `State` ← `State`, `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListSchedulesOutput`
- **Result**: `Task<ApiResult<ListSchedulesOutput, ListSchedulesError>> ListSchedulesAsResult(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSchedulesRequest` | `src/AmazonEventbridgeScheduler/Requests/Schedules/ListSchedulesRequest.cs` |
| `ListSchedulesOutput` | `src/AmazonEventbridgeScheduler/Models/ListSchedulesOutput.cs` |
| `ListSchedulesError` | `src/AmazonEventbridgeScheduler/Errors/ListSchedulesError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### UpdateSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSchedule(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateScheduleOutput`
- **Result**: `Task<ApiResult<UpdateScheduleOutput, UpdateScheduleError>> UpdateScheduleAsResult(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduleRequest` | `src/AmazonEventbridgeScheduler/Requests/Schedules/UpdateScheduleRequest.cs` |
| `SchedulesRequestUpdateSchedule` | `src/AmazonEventbridgeScheduler/Models/SchedulesRequestUpdateSchedule.cs` |
| `UpdateScheduleOutput` | `src/AmazonEventbridgeScheduler/Models/UpdateScheduleOutput.cs` |
| `UpdateScheduleError` | `src/AmazonEventbridgeScheduler/Errors/UpdateScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgeScheduler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

