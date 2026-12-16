# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonEventbridgeSchedulerClient](src/AmazonEventbridgeScheduler/AmazonEventbridgeSchedulerClient.cs)

## ScheduleGroups

> Source: [ScheduleGroups](src/AmazonEventbridgeScheduler/Api/ScheduleGroups.cs)

<details>
<summary><code>Task&lt;CreateScheduleGroupOutput&gt; CreateScheduleGroup(CreateScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the specified schedule group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ScheduleGroups.CreateScheduleGroup(new CreateScheduleGroupRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type CreateScheduleGroupOutput
}
catch (ApiException<CreateScheduleGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduleGroups.CreateScheduleGroupAsResult(new CreateScheduleGroupRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateScheduleGroupOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScheduleGroupRequest](src/AmazonEventbridgeScheduler/Requests/ScheduleGroups/CreateScheduleGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateScheduleGroupOutput](src/AmazonEventbridgeScheduler/Models/CreateScheduleGroupOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[CreateScheduleGroupError](src/AmazonEventbridgeScheduler/Errors/CreateScheduleGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateScheduleGroupOutput, CreateScheduleGroupError&gt;&gt; CreateScheduleGroupAsResult(CreateScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteScheduleGroup(DeleteScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified schedule group. Deleting a schedule group results in EventBridge Scheduler deleting all schedules associated with the group. When you delete a group, it remains in a DELETING state until all of its associated schedules are deleted. Schedules associated with the group that are set to run while the schedule group is in the process of being deleted might continue to invoke their targets until the schedule group and its associated schedules are deleted. This operation is eventually consistent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ScheduleGroups.DeleteScheduleGroup(new DeleteScheduleGroupRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteScheduleGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduleGroups.DeleteScheduleGroupAsResult(new DeleteScheduleGroupRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScheduleGroupRequest](src/AmazonEventbridgeScheduler/Requests/ScheduleGroups/DeleteScheduleGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[DeleteScheduleGroupError](src/AmazonEventbridgeScheduler/Errors/DeleteScheduleGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteScheduleGroupError&gt;&gt; DeleteScheduleGroupAsResult(DeleteScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetScheduleGroupOutput&gt; GetScheduleGroup(GetScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the specified schedule group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ScheduleGroups.GetScheduleGroup(new GetScheduleGroupRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetScheduleGroupOutput
}
catch (ApiException<GetScheduleGroupError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduleGroups.GetScheduleGroupAsResult(new GetScheduleGroupRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetScheduleGroupOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScheduleGroupRequest](src/AmazonEventbridgeScheduler/Requests/ScheduleGroups/GetScheduleGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetScheduleGroupOutput](src/AmazonEventbridgeScheduler/Models/GetScheduleGroupOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[GetScheduleGroupError](src/AmazonEventbridgeScheduler/Errors/GetScheduleGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetScheduleGroupOutput, GetScheduleGroupError&gt;&gt; GetScheduleGroupAsResult(GetScheduleGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListScheduleGroupsOutput&gt; ListScheduleGroups(ListScheduleGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of your schedule groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ScheduleGroups.ListScheduleGroups(new ListScheduleGroupsRequest());
    // TODO: Handle 'response' of type ListScheduleGroupsOutput
}
catch (ApiException<ListScheduleGroupsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduleGroups.ListScheduleGroupsAsResult(new ListScheduleGroupsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListScheduleGroupsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListScheduleGroupsRequest](src/AmazonEventbridgeScheduler/Requests/ScheduleGroups/ListScheduleGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListScheduleGroupsOutput](src/AmazonEventbridgeScheduler/Models/ListScheduleGroupsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[ListScheduleGroupsError](src/AmazonEventbridgeScheduler/Errors/ListScheduleGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListScheduleGroupsOutput, ListScheduleGroupsError&gt;&gt; ListScheduleGroupsAsResult(ListScheduleGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Schedules

> Source: [Schedules](src/AmazonEventbridgeScheduler/Api/Schedules.cs)

<details>
<summary><code>Task&lt;CreateScheduleOutput&gt; CreateSchedule(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the specified schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.CreateSchedule(new CreateScheduleRequest { Name = "some example string" });
    // TODO: Handle 'response' of type CreateScheduleOutput
}
catch (ApiException<CreateScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.CreateScheduleAsResult(new CreateScheduleRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateScheduleOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScheduleRequest](src/AmazonEventbridgeScheduler/Requests/Schedules/CreateScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateScheduleOutput](src/AmazonEventbridgeScheduler/Models/CreateScheduleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[CreateScheduleError](src/AmazonEventbridgeScheduler/Errors/CreateScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateScheduleOutput, CreateScheduleError&gt;&gt; CreateScheduleAsResult(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSchedule(DeleteScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.DeleteSchedule(new DeleteScheduleRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.DeleteScheduleAsResult(new DeleteScheduleRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScheduleRequest](src/AmazonEventbridgeScheduler/Requests/Schedules/DeleteScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[DeleteScheduleError](src/AmazonEventbridgeScheduler/Errors/DeleteScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteScheduleError&gt;&gt; DeleteScheduleAsResult(DeleteScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetScheduleOutput&gt; GetSchedule(GetScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the specified schedule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.GetSchedule(new GetScheduleRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetScheduleOutput
}
catch (ApiException<GetScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.GetScheduleAsResult(new GetScheduleRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetScheduleOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScheduleRequest](src/AmazonEventbridgeScheduler/Requests/Schedules/GetScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetScheduleOutput](src/AmazonEventbridgeScheduler/Models/GetScheduleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[GetScheduleError](src/AmazonEventbridgeScheduler/Errors/GetScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetScheduleOutput, GetScheduleError&gt;&gt; GetScheduleAsResult(GetScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSchedulesOutput&gt; ListSchedules(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of your EventBridge Scheduler schedules.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.ListSchedules(new ListSchedulesRequest());
    // TODO: Handle 'response' of type ListSchedulesOutput
}
catch (ApiException<ListSchedulesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.ListSchedulesAsResult(new ListSchedulesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSchedulesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSchedulesRequest](src/AmazonEventbridgeScheduler/Requests/Schedules/ListSchedulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSchedulesOutput](src/AmazonEventbridgeScheduler/Models/ListSchedulesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[ListSchedulesError](src/AmazonEventbridgeScheduler/Errors/ListSchedulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSchedulesOutput, ListSchedulesError&gt;&gt; ListSchedulesAsResult(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateScheduleOutput&gt; UpdateSchedule(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified schedule. When you call UpdateSchedule, EventBridge Scheduler uses all values, including empty values, specified in the request and overrides the existing schedule. This is by design. This means that if you do not set an optional field in your request, that field will be set to its system-default value after the update. Before calling this operation, we recommend that you call the GetSchedule API operation and make a note of all optional parameters for your UpdateSchedule call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Schedules.UpdateSchedule(new UpdateScheduleRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateScheduleOutput
}
catch (ApiException<UpdateScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Schedules.UpdateScheduleAsResult(new UpdateScheduleRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateScheduleOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScheduleRequest](src/AmazonEventbridgeScheduler/Requests/Schedules/UpdateScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateScheduleOutput](src/AmazonEventbridgeScheduler/Models/UpdateScheduleOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[UpdateScheduleError](src/AmazonEventbridgeScheduler/Errors/UpdateScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateScheduleOutput, UpdateScheduleError&gt;&gt; UpdateScheduleAsResult(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonEventbridgeScheduler/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceOutput&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags associated with the Scheduler resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonEventbridgeScheduler/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceOutput](src/AmazonEventbridgeScheduler/Models/ListTagsForResourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonEventbridgeScheduler/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceOutput, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns one or more tags (key-value pairs) to the specified EventBridge Scheduler resource. You can only assign tags to schedule groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonEventbridgeScheduler/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonEventbridgeScheduler/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified EventBridge Scheduler schedule group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonEventbridgeScheduler/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonEventbridgeScheduler/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonEventbridgeScheduler/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

