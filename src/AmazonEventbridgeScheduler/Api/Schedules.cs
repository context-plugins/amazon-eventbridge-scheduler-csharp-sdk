using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonEventbridgeScheduler.Core;
using AmazonEventbridgeScheduler.Core.Exceptions;
using AmazonEventbridgeScheduler.Core.Models;
using AmazonEventbridgeScheduler.Core.Request;
using AmazonEventbridgeScheduler.Core.Response;
using AmazonEventbridgeScheduler.Errors;
using AmazonEventbridgeScheduler.Models;
using AmazonEventbridgeScheduler.Requests.Schedules;

namespace AmazonEventbridgeScheduler.Api;

public sealed class Schedules
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Schedules(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateScheduleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates the specified schedule.
    /// </remarks>
    public Task<CreateScheduleOutput> CreateSchedule(CreateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateScheduleOutput>(),
            CreateScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateScheduleOutput"/> of <see cref="CreateScheduleError"/> instance.</returns>
    /// <remarks>
    /// Creates the specified schedule.
    /// </remarks>
    public Task<ApiResult<CreateScheduleOutput, CreateScheduleError>> CreateScheduleAsResult(CreateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateScheduleOutput>(),
            CreateScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified schedule.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteSchedule(DeleteScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [new Param("groupName", request.GroupName), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteScheduleError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified schedule.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteScheduleError>> DeleteScheduleAsResult(DeleteScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [new Param("groupName", request.GroupName), new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetScheduleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the specified schedule.
    /// </remarks>
    public Task<GetScheduleOutput> GetSchedule(GetScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [new Param("groupName", request.GroupName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetScheduleOutput>(),
            GetScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetScheduleOutput"/> of <see cref="GetScheduleError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the specified schedule.
    /// </remarks>
    public Task<ApiResult<GetScheduleOutput, GetScheduleError>> GetScheduleAsResult(GetScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [new Param("groupName", request.GroupName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetScheduleOutput>(),
            GetScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSchedulesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of your EventBridge Scheduler schedules.
    /// </remarks>
    public Task<ListSchedulesOutput> ListSchedules(ListSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules"),
            [],
            [
                new Param("ScheduleGroup", request.ScheduleGroup),
                new Param("NamePrefix", request.NamePrefix),
                new Param("State", request.State),
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSchedulesOutput>(),
            ListSchedulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSchedulesOutput"/> of <see cref="ListSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Returns a paginated list of your EventBridge Scheduler schedules.
    /// </remarks>
    public Task<ApiResult<ListSchedulesOutput, ListSchedulesError>> ListSchedulesAsResult(ListSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules"),
            [],
            [
                new Param("ScheduleGroup", request.ScheduleGroup),
                new Param("NamePrefix", request.NamePrefix),
                new Param("State", request.State),
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSchedulesOutput>(),
            ListSchedulesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateScheduleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the specified schedule. When you call UpdateSchedule, EventBridge Scheduler uses all values, including empty values, specified in the request and overrides the existing schedule. This is by design. This means that if you do not set an optional field in your request, that field will be set to its system-default value after the update. Before calling this operation, we recommend that you call the GetSchedule API operation and make a note of all optional parameters for your UpdateSchedule call.
    /// </remarks>
    public Task<UpdateScheduleOutput> UpdateSchedule(UpdateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateScheduleOutput>(),
            UpdateScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateScheduleOutput"/> of <see cref="UpdateScheduleError"/> instance.</returns>
    /// <remarks>
    /// Updates the specified schedule. When you call UpdateSchedule, EventBridge Scheduler uses all values, including empty values, specified in the request and overrides the existing schedule. This is by design. This means that if you do not set an optional field in your request, that field will be set to its system-default value after the update. Before calling this operation, we recommend that you call the GetSchedule API operation and make a note of all optional parameters for your UpdateSchedule call.
    /// </remarks>
    public Task<ApiResult<UpdateScheduleOutput, UpdateScheduleError>> UpdateScheduleAsResult(UpdateScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedules/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateScheduleOutput>(),
            UpdateScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
