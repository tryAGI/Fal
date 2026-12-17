#nullable enable

namespace Fal
{
    public partial interface IOrganizationClient
    {
        /// <summary>
        /// List Organization Audit Events<br/>
        /// Returns the organization's audit log, newest first. It holds security-relevant changes such as API key creation, billing changes and log drain changes.<br/>
        /// Your organization admin settings control if the response also includes the events of member teams. The key must also hold the read permission of each event type it asks for.<br/>
        /// Pass `next_cursor` back as `cursor`, with the same filters, to page through older events until it is null. The cursor keeps the first page's `start`, so `start` and `end` are ignored when `cursor` is set. Pages never repeat an event, but events that share the exact timestamp of a page's last event can be missing from the next page. To get them, read that timestamp again. Set `start` to it and `end` one microsecond later, because `end` is exclusive.<br/>
        /// Without `start`, a short page ends with a null `next_cursor` even when older events exist. If full pages go back past about 29 days, paging reads the slower archive, which can time out with narrow filters. Pass `start` to set the oldest event time you want.<br/>
        /// A `503` response means the event store is busy or unavailable. Retry the request later.<br/>
        /// Call this endpoint with a key that belongs to the organization and holds the permissions below. See the [Audit Log guide](https://fal.ai/docs/documentation/organizations/audit-log) for each event type and field.<br/>
        /// **Required permissions:** `events:read`, `account:users:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="start">
        /// Oldest event time to return, ISO 8601 with an offset. Without it, a short page ends paging even when older events exist.<br/>
        /// Example: 2026-12-01T00:00:00Z
        /// </param>
        /// <param name="end">
        /// Return only events before this time, ISO 8601 with an offset. The bound is exclusive. Defaults to now.<br/>
        /// Example: 2026-12-16T00:00:00Z
        /// </param>
        /// <param name="eventType">
        /// Return only this event type.<br/>
        /// Example: api_key.created
        /// </param>
        /// <param name="outcome">
        /// Return only events with this outcome.<br/>
        /// Example: denied
        /// </param>
        /// <param name="authType">
        /// Return only events by this kind of actor.<br/>
        /// Example: api_key
        /// </param>
        /// <param name="authId">
        /// Return only events by this actor, for example an API key ID or a sign-in subject.<br/>
        /// Example: google-oauth2|104857600123
        /// </param>
        /// <param name="targetType">
        /// Return only events on this kind of object.<br/>
        /// Example: api_key
        /// </param>
        /// <param name="targetId">
        /// Return only events on this object.<br/>
        /// Example: key_example_id
        /// </param>
        /// <param name="limit">
        /// Maximum number of events to return, 1 to 1000.<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="cursor">
        /// The `next_cursor` of the previous page. Send it with the same filters to get older events.<br/>
        /// Example: eyJzIjoiMjAyNi0xMC0wMVQwMDowMDowMFoiLCJ1IjoiMjAyNi0xMC0yMlQxNDowMzoxMS40ODI5MTNaIn0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.ListOrganizationAuditEventsResponse> ListOrganizationAuditEventsAsync(
            global::System.DateTime? start = default,
            global::System.DateTime? end = default,
            string? eventType = default,
            string? outcome = default,
            string? authType = default,
            string? authId = default,
            string? targetType = default,
            string? targetId = default,
            int? limit = default,
            string? cursor = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Organization Audit Events<br/>
        /// Returns the organization's audit log, newest first. It holds security-relevant changes such as API key creation, billing changes and log drain changes.<br/>
        /// Your organization admin settings control if the response also includes the events of member teams. The key must also hold the read permission of each event type it asks for.<br/>
        /// Pass `next_cursor` back as `cursor`, with the same filters, to page through older events until it is null. The cursor keeps the first page's `start`, so `start` and `end` are ignored when `cursor` is set. Pages never repeat an event, but events that share the exact timestamp of a page's last event can be missing from the next page. To get them, read that timestamp again. Set `start` to it and `end` one microsecond later, because `end` is exclusive.<br/>
        /// Without `start`, a short page ends with a null `next_cursor` even when older events exist. If full pages go back past about 29 days, paging reads the slower archive, which can time out with narrow filters. Pass `start` to set the oldest event time you want.<br/>
        /// A `503` response means the event store is busy or unavailable. Retry the request later.<br/>
        /// Call this endpoint with a key that belongs to the organization and holds the permissions below. See the [Audit Log guide](https://fal.ai/docs/documentation/organizations/audit-log) for each event type and field.<br/>
        /// **Required permissions:** `events:read`, `account:users:write`. Key presets that include them: `FULL`. See [key permissions](https://fal.ai/docs/documentation/model-apis/authentication/key-based#permissions).
        /// </summary>
        /// <param name="start">
        /// Oldest event time to return, ISO 8601 with an offset. Without it, a short page ends paging even when older events exist.<br/>
        /// Example: 2026-12-01T00:00:00Z
        /// </param>
        /// <param name="end">
        /// Return only events before this time, ISO 8601 with an offset. The bound is exclusive. Defaults to now.<br/>
        /// Example: 2026-12-16T00:00:00Z
        /// </param>
        /// <param name="eventType">
        /// Return only this event type.<br/>
        /// Example: api_key.created
        /// </param>
        /// <param name="outcome">
        /// Return only events with this outcome.<br/>
        /// Example: denied
        /// </param>
        /// <param name="authType">
        /// Return only events by this kind of actor.<br/>
        /// Example: api_key
        /// </param>
        /// <param name="authId">
        /// Return only events by this actor, for example an API key ID or a sign-in subject.<br/>
        /// Example: google-oauth2|104857600123
        /// </param>
        /// <param name="targetType">
        /// Return only events on this kind of object.<br/>
        /// Example: api_key
        /// </param>
        /// <param name="targetId">
        /// Return only events on this object.<br/>
        /// Example: key_example_id
        /// </param>
        /// <param name="limit">
        /// Maximum number of events to return, 1 to 1000.<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="cursor">
        /// The `next_cursor` of the previous page. Send it with the same filters to get older events.<br/>
        /// Example: eyJzIjoiMjAyNi0xMC0wMVQwMDowMDowMFoiLCJ1IjoiMjAyNi0xMC0yMlQxNDowMzoxMS40ODI5MTNaIn0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Fal.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Fal.AutoSDKHttpResponse<global::Fal.ListOrganizationAuditEventsResponse>> ListOrganizationAuditEventsAsResponseAsync(
            global::System.DateTime? start = default,
            global::System.DateTime? end = default,
            string? eventType = default,
            string? outcome = default,
            string? authType = default,
            string? authId = default,
            string? targetType = default,
            string? targetId = default,
            int? limit = default,
            string? cursor = default,
            global::Fal.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}