<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonEventbridgeScheduler/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceOutput`
- **Result**: `Task<ApiResult<ListTagsForResourceOutput, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonEventbridgeScheduler/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceOutput` | `src/AmazonEventbridgeScheduler/Models/ListTagsForResourceOutput.cs` |
| `ListTagsForResourceError` | `src/AmazonEventbridgeScheduler/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonEventbridgeScheduler/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonEventbridgeScheduler/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonEventbridgeScheduler/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgeScheduler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `TagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonEventbridgeScheduler/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonEventbridgeScheduler/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonEventbridgeScheduler/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonEventbridgeScheduler/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEventbridgeScheduler/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonEventbridgeScheduler/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonEventbridgeScheduler/Models/InternalServerException.cs` |

