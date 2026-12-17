
#nullable enable

namespace Fal
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AuditEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>), TypeInfoPropertyName = "AnyOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertRequestSubjectType), TypeInfoPropertyName = "CreateOrganizationSpendingAlertRequestSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertRequestPeriod), TypeInfoPropertyName = "CreateOrganizationSpendingAlertRequestPeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockRequestSubjectType), TypeInfoPropertyName = "CreateOrganizationSpendingLockRequestSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<global::System.DateTime?, string>), TypeInfoPropertyName = "AnyOfDateTimeString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportSource), TypeInfoPropertyName = "GetOrganizationFocusReportSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportTimeframe), TypeInfoPropertyName = "GetOrganizationFocusReportTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportBoundToTimeframe), TypeInfoPropertyName = "GetOrganizationFocusReportBoundToTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageTimeframe), TypeInfoPropertyName = "GetOrganizationUsageTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageBoundToTimeframe), TypeInfoPropertyName = "GetOrganizationUsageBoundToTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsSubjectType), TypeInfoPropertyName = "ListOrganizationSpendingAlertsSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksSubjectType), TypeInfoPropertyName = "ListOrganizationSpendingLocksSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksIsActive), TypeInfoPropertyName = "ListOrganizationSpendingLocksIsActive2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.AuditEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponseErrorType), TypeInfoPropertyName = "ListOrganizationAuditEventsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.GetOrganizationBillingEventsResponseBillingEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponseBillingEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponseBillingEventAuthMethodStructured))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponseErrorType), TypeInfoPropertyName = "GetOrganizationBillingEventsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportResponseErrorType), TypeInfoPropertyName = "GetOrganizationFocusReportResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.GetOrganizationTeamsResponseTeam>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponseTeam))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponseErrorType), TypeInfoPropertyName = "GetOrganizationTeamsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.GetOrganizationUsageResponseTimeSerie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseTimeSerie))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.GetOrganizationUsageResponseTimeSerieResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseTimeSerieResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseTimeSerieResultProduct), TypeInfoPropertyName = "GetOrganizationUsageResponseTimeSerieResultProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseTimeSerieResultAuthMethodStructured))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.GetOrganizationUsageResponseSummaryItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseSummaryItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseSummaryItemProduct), TypeInfoPropertyName = "GetOrganizationUsageResponseSummaryItemProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseSummaryItemAuthMethodStructured))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseErrorType), TypeInfoPropertyName = "GetOrganizationUsageResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.ListOrganizationSpendingAlertsResponseAlert>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlert))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType), TypeInfoPropertyName = "ListOrganizationSpendingAlertsResponseAlertSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertPeriod), TypeInfoPropertyName = "ListOrganizationSpendingAlertsResponseAlertPeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponseErrorType), TypeInfoPropertyName = "ListOrganizationSpendingAlertsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponseSubjectType), TypeInfoPropertyName = "CreateOrganizationSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponsePeriod), TypeInfoPropertyName = "CreateOrganizationSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponseErrorType), TypeInfoPropertyName = "CreateOrganizationSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponseSubjectType), TypeInfoPropertyName = "UpdateOrganizationSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponsePeriod), TypeInfoPropertyName = "UpdateOrganizationSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponseErrorType), TypeInfoPropertyName = "UpdateOrganizationSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteOrganizationSpendingAlertResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteOrganizationSpendingAlertResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteOrganizationSpendingAlertResponseErrorType), TypeInfoPropertyName = "DeleteOrganizationSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.ListOrganizationSpendingLocksResponseLock>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponseLock))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType), TypeInfoPropertyName = "ListOrganizationSpendingLocksResponseLockSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponseErrorType), TypeInfoPropertyName = "ListOrganizationSpendingLocksResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponseSubjectType), TypeInfoPropertyName = "CreateOrganizationSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponseErrorType), TypeInfoPropertyName = "CreateOrganizationSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponseSubjectType), TypeInfoPropertyName = "UpdateOrganizationSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponseErrorType), TypeInfoPropertyName = "UpdateOrganizationSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteOrganizationSpendingLockResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteOrganizationSpendingLockResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteOrganizationSpendingLockResponseErrorType), TypeInfoPropertyName = "DeleteOrganizationSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>?), TypeInfoPropertyName = "NullableAnyOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertRequestSubjectType?), TypeInfoPropertyName = "NullableCreateOrganizationSpendingAlertRequestSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertRequestPeriod?), TypeInfoPropertyName = "NullableCreateOrganizationSpendingAlertRequestPeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockRequestSubjectType?), TypeInfoPropertyName = "NullableCreateOrganizationSpendingLockRequestSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<global::System.DateTime?, string>?), TypeInfoPropertyName = "NullableAnyOfDateTimeString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportSource?), TypeInfoPropertyName = "NullableGetOrganizationFocusReportSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportTimeframe?), TypeInfoPropertyName = "NullableGetOrganizationFocusReportTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportBoundToTimeframe?), TypeInfoPropertyName = "NullableGetOrganizationFocusReportBoundToTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageTimeframe?), TypeInfoPropertyName = "NullableGetOrganizationUsageTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageBoundToTimeframe?), TypeInfoPropertyName = "NullableGetOrganizationUsageBoundToTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsSubjectType?), TypeInfoPropertyName = "NullableListOrganizationSpendingAlertsSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksSubjectType?), TypeInfoPropertyName = "NullableListOrganizationSpendingLocksSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksIsActive?), TypeInfoPropertyName = "NullableListOrganizationSpendingLocksIsActive2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationAuditEventsResponseErrorType?), TypeInfoPropertyName = "NullableListOrganizationAuditEventsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationBillingEventsResponseErrorType?), TypeInfoPropertyName = "NullableGetOrganizationBillingEventsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationFocusReportResponseErrorType?), TypeInfoPropertyName = "NullableGetOrganizationFocusReportResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationTeamsResponseErrorType?), TypeInfoPropertyName = "NullableGetOrganizationTeamsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseTimeSerieResultProduct?), TypeInfoPropertyName = "NullableGetOrganizationUsageResponseTimeSerieResultProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseSummaryItemProduct?), TypeInfoPropertyName = "NullableGetOrganizationUsageResponseSummaryItemProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetOrganizationUsageResponseErrorType?), TypeInfoPropertyName = "NullableGetOrganizationUsageResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType?), TypeInfoPropertyName = "NullableListOrganizationSpendingAlertsResponseAlertSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertPeriod?), TypeInfoPropertyName = "NullableListOrganizationSpendingAlertsResponseAlertPeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingAlertsResponseErrorType?), TypeInfoPropertyName = "NullableListOrganizationSpendingAlertsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponseSubjectType?), TypeInfoPropertyName = "NullableCreateOrganizationSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponsePeriod?), TypeInfoPropertyName = "NullableCreateOrganizationSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingAlertResponseErrorType?), TypeInfoPropertyName = "NullableCreateOrganizationSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponseSubjectType?), TypeInfoPropertyName = "NullableUpdateOrganizationSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponsePeriod?), TypeInfoPropertyName = "NullableUpdateOrganizationSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingAlertResponseErrorType?), TypeInfoPropertyName = "NullableUpdateOrganizationSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteOrganizationSpendingAlertResponseErrorType?), TypeInfoPropertyName = "NullableDeleteOrganizationSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType?), TypeInfoPropertyName = "NullableListOrganizationSpendingLocksResponseLockSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListOrganizationSpendingLocksResponseErrorType?), TypeInfoPropertyName = "NullableListOrganizationSpendingLocksResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponseSubjectType?), TypeInfoPropertyName = "NullableCreateOrganizationSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateOrganizationSpendingLockResponseErrorType?), TypeInfoPropertyName = "NullableCreateOrganizationSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponseSubjectType?), TypeInfoPropertyName = "NullableUpdateOrganizationSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateOrganizationSpendingLockResponseErrorType?), TypeInfoPropertyName = "NullableUpdateOrganizationSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteOrganizationSpendingLockResponseErrorType?), TypeInfoPropertyName = "NullableDeleteOrganizationSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<string, global::System.Collections.Generic.List<string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.AuditEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.GetOrganizationBillingEventsResponseBillingEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.GetOrganizationTeamsResponseTeam>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.GetOrganizationUsageResponseTimeSerie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.GetOrganizationUsageResponseTimeSerieResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.GetOrganizationUsageResponseSummaryItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.ListOrganizationSpendingAlertsResponseAlert>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.ListOrganizationSpendingLocksResponseLock>))]
    internal sealed partial class OrganizationSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OrganizationSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static OrganizationSourceGenerationContext Default { get; } = new(DefaultOptions);

        private OrganizationSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<global::System.DateTime?, string>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Fal.JsonConverters.AnyOfJsonConverter<string, double?>());
            options.Converters.Add(new global::Fal.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertRequestSubjectType)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertRequestSubjectType?)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertRequestPeriod)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertRequestPeriod?)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockRequestSubjectType)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockRequestSubjectType?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationFocusReportSource)

                    || typeToConvert == typeof(global::Fal.GetOrganizationFocusReportSource?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationFocusReportTimeframe)

                    || typeToConvert == typeof(global::Fal.GetOrganizationFocusReportTimeframe?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationFocusReportBoundToTimeframe)

                    || typeToConvert == typeof(global::Fal.GetOrganizationFocusReportBoundToTimeframe?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageTimeframe)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageTimeframe?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageBoundToTimeframe)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageBoundToTimeframe?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsSubjectType)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsSubjectType?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksSubjectType)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksSubjectType?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksIsActive)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksIsActive?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationAuditEventsResponseErrorType)

                    || typeToConvert == typeof(global::Fal.ListOrganizationAuditEventsResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationBillingEventsResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetOrganizationBillingEventsResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationFocusReportResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetOrganizationFocusReportResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationTeamsResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetOrganizationTeamsResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseTimeSerieResultProduct)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseTimeSerieResultProduct?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseSummaryItemProduct)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseSummaryItemProduct?)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertPeriod)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertPeriod?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseErrorType)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponsePeriod)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponsePeriod?)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponseErrorType)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponsePeriod)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponsePeriod?)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponseErrorType)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.DeleteOrganizationSpendingAlertResponseErrorType)

                    || typeToConvert == typeof(global::Fal.DeleteOrganizationSpendingAlertResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType?)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksResponseErrorType)

                    || typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockResponseErrorType)

                    || typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingLockResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingLockResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingLockResponseErrorType)

                    || typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingLockResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.DeleteOrganizationSpendingLockResponseErrorType)

                    || typeToConvert == typeof(global::Fal.DeleteOrganizationSpendingLockResponseErrorType?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertRequestSubjectType))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertRequestSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertRequestSubjectType?))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertRequestSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertRequestPeriod))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertRequestPeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertRequestPeriod?))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertRequestPeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockRequestSubjectType))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingLockRequestSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockRequestSubjectType?))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingLockRequestSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationFocusReportSource))
                {
                    return new global::Fal.JsonConverters.GetOrganizationFocusReportSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationFocusReportSource?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationFocusReportSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationFocusReportTimeframe))
                {
                    return new global::Fal.JsonConverters.GetOrganizationFocusReportTimeframeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationFocusReportTimeframe?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationFocusReportTimeframeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationFocusReportBoundToTimeframe))
                {
                    return new global::Fal.JsonConverters.GetOrganizationFocusReportBoundToTimeframeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationFocusReportBoundToTimeframe?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationFocusReportBoundToTimeframeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageTimeframe))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageTimeframeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageTimeframe?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageTimeframeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageBoundToTimeframe))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageBoundToTimeframeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageBoundToTimeframe?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageBoundToTimeframeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsSubjectType))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingAlertsSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsSubjectType?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingAlertsSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksSubjectType))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingLocksSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksSubjectType?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingLocksSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksIsActive))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingLocksIsActiveJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksIsActive?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingLocksIsActiveNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationAuditEventsResponseErrorType))
                {
                    return new global::Fal.JsonConverters.ListOrganizationAuditEventsResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationAuditEventsResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationAuditEventsResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationBillingEventsResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetOrganizationBillingEventsResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationBillingEventsResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationBillingEventsResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationFocusReportResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetOrganizationFocusReportResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationFocusReportResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationFocusReportResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationTeamsResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetOrganizationTeamsResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationTeamsResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationTeamsResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseTimeSerieResultProduct))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageResponseTimeSerieResultProductJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseTimeSerieResultProduct?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageResponseTimeSerieResultProductNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseSummaryItemProduct))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageResponseSummaryItemProductJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseSummaryItemProduct?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageResponseSummaryItemProductNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetOrganizationUsageResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetOrganizationUsageResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingAlertsResponseAlertSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingAlertsResponseAlertSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertPeriod))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingAlertsResponseAlertPeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseAlertPeriod?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingAlertsResponseAlertPeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseErrorType))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingAlertsResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingAlertsResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingAlertsResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponsePeriod))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertResponsePeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponsePeriod?))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertResponsePeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponseErrorType))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingAlertResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingAlertResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingAlertResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingAlertResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponsePeriod))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingAlertResponsePeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponsePeriod?))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingAlertResponsePeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponseErrorType))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingAlertResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingAlertResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingAlertResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.DeleteOrganizationSpendingAlertResponseErrorType))
                {
                    return new global::Fal.JsonConverters.DeleteOrganizationSpendingAlertResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.DeleteOrganizationSpendingAlertResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.DeleteOrganizationSpendingAlertResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingLocksResponseLockSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingLocksResponseLockSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksResponseErrorType))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingLocksResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListOrganizationSpendingLocksResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.ListOrganizationSpendingLocksResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingLockResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingLockResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockResponseErrorType))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingLockResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateOrganizationSpendingLockResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.CreateOrganizationSpendingLockResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingLockResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingLockResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingLockResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingLockResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingLockResponseErrorType))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingLockResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateOrganizationSpendingLockResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.UpdateOrganizationSpendingLockResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.DeleteOrganizationSpendingLockResponseErrorType))
                {
                    return new global::Fal.JsonConverters.DeleteOrganizationSpendingLockResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.DeleteOrganizationSpendingLockResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.DeleteOrganizationSpendingLockResponseErrorTypeNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new OrganizationSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}