<!-- Generated file — do not edit; regenerated with the SDK. -->

# ScheduleGroups — operations

Accessor: `client.ScheduleGroups` · Source: `src/AmazonEventbridgeScheduler/Api/ScheduleGroups.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateScheduleGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateScheduleGroup(CreateScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `CreateScheduleGroupOutput`
- **Result**: `Task<ApiResult<CreateScheduleGroupOutput, CreateScheduleGroupError>> CreateScheduleGroupAsResult(CreateScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduleGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduleGroupRequest` | `src/AmazonEventbridgeScheduler/Requests/ScheduleGroups/CreateScheduleGroupRequest.cs` |
| `ScheduleGroupsRequest` | `src/AmazonEventbridgeScheduler/Models/ScheduleGroupsRequest.cs` |
| `CreateScheduleGroupOutput` | `src/AmazonEventbridgeScheduler/Models/CreateScheduleGroupOutput.cs` |
| `CreateScheduleGroupError` | `src/AmazonEventbridgeScheduler/Errors/CreateScheduleGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonEventbridgeScheduler/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonEventbridgeScheduler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### DeleteScheduleGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScheduleGroup(DeleteScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `clientToken` ← `ClientToken`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteScheduleGroupError>> DeleteScheduleGroupAsResult(DeleteScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteScheduleGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScheduleGroupRequest` | `src/AmazonEventbridgeScheduler/Requests/ScheduleGroups/DeleteScheduleGroupRequest.cs` |
| `DeleteScheduleGroupError` | `src/AmazonEventbridgeScheduler/Errors/DeleteScheduleGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgeScheduler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### GetScheduleGroup

- **Auth**: `options.Sigv4`
- **Signature**: `GetScheduleGroup(GetScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetScheduleGroupOutput`
- **Result**: `Task<ApiResult<GetScheduleGroupOutput, GetScheduleGroupError>> GetScheduleGroupAsResult(GetScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetScheduleGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScheduleGroupRequest` | `src/AmazonEventbridgeScheduler/Requests/ScheduleGroups/GetScheduleGroupRequest.cs` |
| `GetScheduleGroupOutput` | `src/AmazonEventbridgeScheduler/Models/GetScheduleGroupOutput.cs` |
| `GetScheduleGroupError` | `src/AmazonEventbridgeScheduler/Errors/GetScheduleGroupError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### ListScheduleGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListScheduleGroups(ListScheduleGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NamePrefix` ← `NamePrefix`, `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `ListScheduleGroupsOutput`
- **Result**: `Task<ApiResult<ListScheduleGroupsOutput, ListScheduleGroupsError>> ListScheduleGroupsAsResult(ListScheduleGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListScheduleGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScheduleGroupsRequest` | `src/AmazonEventbridgeScheduler/Requests/ScheduleGroups/ListScheduleGroupsRequest.cs` |
| `ListScheduleGroupsOutput` | `src/AmazonEventbridgeScheduler/Models/ListScheduleGroupsOutput.cs` |
| `ListScheduleGroupsError` | `src/AmazonEventbridgeScheduler/Errors/ListScheduleGroupsError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

