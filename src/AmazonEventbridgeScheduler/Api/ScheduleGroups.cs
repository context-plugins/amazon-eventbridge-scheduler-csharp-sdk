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
using AmazonEventbridgeScheduler.Requests.ScheduleGroups;

namespace AmazonEventbridgeScheduler.Api;

public sealed class ScheduleGroups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ScheduleGroups(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Schedule Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateScheduleGroupOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateScheduleGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates the specified schedule group.
    /// </remarks>
    public Task<CreateScheduleGroupOutput> CreateScheduleGroup(CreateScheduleGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedule-groups/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateScheduleGroupOutput>(),
            CreateScheduleGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Schedule Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateScheduleGroupOutput"/> of <see cref="CreateScheduleGroupError"/> instance.</returns>
    /// <remarks>
    /// Creates the specified schedule group.
    /// </remarks>
    public Task<ApiResult<CreateScheduleGroupOutput, CreateScheduleGroupError>> CreateScheduleGroupAsResult(CreateScheduleGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedule-groups/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateScheduleGroupOutput>(),
            CreateScheduleGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Schedule Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteScheduleGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified schedule group. Deleting a schedule group results in EventBridge Scheduler deleting all schedules associated with the group. When you delete a group, it remains in a DELETING state until all of its associated schedules are deleted. Schedules associated with the group that are set to run while the schedule group is in the process of being deleted might continue to invoke their targets until the schedule group and its associated schedules are deleted. This operation is eventually consistent.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteScheduleGroup(DeleteScheduleGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedule-groups/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteScheduleGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Schedule Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteScheduleGroupError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified schedule group. Deleting a schedule group results in EventBridge Scheduler deleting all schedules associated with the group. When you delete a group, it remains in a DELETING state until all of its associated schedules are deleted. Schedules associated with the group that are set to run while the schedule group is in the process of being deleted might continue to invoke their targets until the schedule group and its associated schedules are deleted. This operation is eventually consistent.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteScheduleGroupError>> DeleteScheduleGroupAsResult(DeleteScheduleGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedule-groups/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [new Param("clientToken", request.ClientToken)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteScheduleGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schedule Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetScheduleGroupOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetScheduleGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the specified schedule group.
    /// </remarks>
    public Task<GetScheduleGroupOutput> GetScheduleGroup(GetScheduleGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedule-groups/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetScheduleGroupOutput>(),
            GetScheduleGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schedule Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetScheduleGroupOutput"/> of <see cref="GetScheduleGroupError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the specified schedule group.
    /// </remarks>
    public Task<ApiResult<GetScheduleGroupOutput, GetScheduleGroupError>> GetScheduleGroupAsResult(GetScheduleGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedule-groups/{Name}"),
            [new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetScheduleGroupOutput>(),
            GetScheduleGroupError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schedule Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListScheduleGroupsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListScheduleGroupsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of your schedule groups.
    /// </remarks>
    public Task<ListScheduleGroupsOutput> ListScheduleGroups(ListScheduleGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/schedule-groups"),
            [],
            [
                new Param("NamePrefix", request.NamePrefix),
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListScheduleGroupsOutput>(),
            ListScheduleGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schedule Groups
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListScheduleGroupsOutput"/> of <see cref="ListScheduleGroupsError"/> instance.</returns>
    /// <remarks>
    /// Returns a paginated list of your schedule groups.
    /// </remarks>
    public Task<ApiResult<ListScheduleGroupsOutput, ListScheduleGroupsError>> ListScheduleGroupsAsResult(ListScheduleGroupsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/schedule-groups"),
            [],
            [
                new Param("NamePrefix", request.NamePrefix),
                new Param("NextToken", request.NextToken),
                new Param("MaxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListScheduleGroupsOutput>(),
            ListScheduleGroupsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
