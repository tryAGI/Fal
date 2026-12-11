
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>), TypeInfoPropertyName = "AnyOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertRequestSubjectType), TypeInfoPropertyName = "CreateSpendingAlertRequestSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertRequestPeriod), TypeInfoPropertyName = "CreateSpendingAlertRequestPeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockRequestSubjectType), TypeInfoPropertyName = "CreateSpendingLockRequestSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<global::System.DateTime?, string>), TypeInfoPropertyName = "AnyOfDateTimeString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportSource), TypeInfoPropertyName = "GetFocusReportSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportExpand), TypeInfoPropertyName = "GetFocusReportExpand2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportTimeframe), TypeInfoPropertyName = "GetFocusReportTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportBoundToTimeframe), TypeInfoPropertyName = "GetFocusReportBoundToTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsSubjectType), TypeInfoPropertyName = "ListSpendingAlertsSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksSubjectType), TypeInfoPropertyName = "ListSpendingLocksSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksIsActive), TypeInfoPropertyName = "ListSpendingLocksIsActive2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponseCredits))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponseErrorType), TypeInfoPropertyName = "GetAccountBillingResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportResponseErrorType), TypeInfoPropertyName = "GetFocusReportResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetModelAccessControlsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetModelAccessControlsResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetModelAccessControlsResponseErrorType), TypeInfoPropertyName = "GetModelAccessControlsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.ListSpendingAlertsResponseAlert>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponseAlert))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponseAlertSubjectType), TypeInfoPropertyName = "ListSpendingAlertsResponseAlertSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponseAlertPeriod), TypeInfoPropertyName = "ListSpendingAlertsResponseAlertPeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponseErrorType), TypeInfoPropertyName = "ListSpendingAlertsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponseSubjectType), TypeInfoPropertyName = "CreateSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponsePeriod), TypeInfoPropertyName = "CreateSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponseErrorType), TypeInfoPropertyName = "CreateSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponseSubjectType), TypeInfoPropertyName = "GetSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponsePeriod), TypeInfoPropertyName = "GetSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponseErrorType), TypeInfoPropertyName = "GetSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponseSubjectType), TypeInfoPropertyName = "UpdateSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponsePeriod), TypeInfoPropertyName = "UpdateSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponseErrorType), TypeInfoPropertyName = "UpdateSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteSpendingAlertResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteSpendingAlertResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteSpendingAlertResponseErrorType), TypeInfoPropertyName = "DeleteSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Fal.ListSpendingLocksResponseLock>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponseLock))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponseLockSubjectType), TypeInfoPropertyName = "ListSpendingLocksResponseLockSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponseErrorType), TypeInfoPropertyName = "ListSpendingLocksResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponseSubjectType), TypeInfoPropertyName = "CreateSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponseErrorType), TypeInfoPropertyName = "CreateSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponseSubjectType), TypeInfoPropertyName = "GetSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponseErrorType), TypeInfoPropertyName = "GetSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponseSubjectType), TypeInfoPropertyName = "UpdateSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponseErrorType), TypeInfoPropertyName = "UpdateSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteSpendingLockResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteSpendingLockResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteSpendingLockResponseErrorType), TypeInfoPropertyName = "DeleteSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>?), TypeInfoPropertyName = "NullableAnyOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertRequestSubjectType?), TypeInfoPropertyName = "NullableCreateSpendingAlertRequestSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertRequestPeriod?), TypeInfoPropertyName = "NullableCreateSpendingAlertRequestPeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockRequestSubjectType?), TypeInfoPropertyName = "NullableCreateSpendingLockRequestSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<global::System.DateTime?, string>?), TypeInfoPropertyName = "NullableAnyOfDateTimeString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportSource?), TypeInfoPropertyName = "NullableGetFocusReportSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportExpand?), TypeInfoPropertyName = "NullableGetFocusReportExpand2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportTimeframe?), TypeInfoPropertyName = "NullableGetFocusReportTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportBoundToTimeframe?), TypeInfoPropertyName = "NullableGetFocusReportBoundToTimeframe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsSubjectType?), TypeInfoPropertyName = "NullableListSpendingAlertsSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksSubjectType?), TypeInfoPropertyName = "NullableListSpendingLocksSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksIsActive?), TypeInfoPropertyName = "NullableListSpendingLocksIsActive2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetAccountBillingResponseErrorType?), TypeInfoPropertyName = "NullableGetAccountBillingResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetFocusReportResponseErrorType?), TypeInfoPropertyName = "NullableGetFocusReportResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetModelAccessControlsResponseErrorType?), TypeInfoPropertyName = "NullableGetModelAccessControlsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponseAlertSubjectType?), TypeInfoPropertyName = "NullableListSpendingAlertsResponseAlertSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponseAlertPeriod?), TypeInfoPropertyName = "NullableListSpendingAlertsResponseAlertPeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingAlertsResponseErrorType?), TypeInfoPropertyName = "NullableListSpendingAlertsResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponseSubjectType?), TypeInfoPropertyName = "NullableCreateSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponsePeriod?), TypeInfoPropertyName = "NullableCreateSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingAlertResponseErrorType?), TypeInfoPropertyName = "NullableCreateSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponseSubjectType?), TypeInfoPropertyName = "NullableGetSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponsePeriod?), TypeInfoPropertyName = "NullableGetSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingAlertResponseErrorType?), TypeInfoPropertyName = "NullableGetSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponseSubjectType?), TypeInfoPropertyName = "NullableUpdateSpendingAlertResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponsePeriod?), TypeInfoPropertyName = "NullableUpdateSpendingAlertResponsePeriod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingAlertResponseErrorType?), TypeInfoPropertyName = "NullableUpdateSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteSpendingAlertResponseErrorType?), TypeInfoPropertyName = "NullableDeleteSpendingAlertResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponseLockSubjectType?), TypeInfoPropertyName = "NullableListSpendingLocksResponseLockSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.ListSpendingLocksResponseErrorType?), TypeInfoPropertyName = "NullableListSpendingLocksResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponseSubjectType?), TypeInfoPropertyName = "NullableCreateSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.CreateSpendingLockResponseErrorType?), TypeInfoPropertyName = "NullableCreateSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponseSubjectType?), TypeInfoPropertyName = "NullableGetSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.GetSpendingLockResponseErrorType?), TypeInfoPropertyName = "NullableGetSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponseSubjectType?), TypeInfoPropertyName = "NullableUpdateSpendingLockResponseSubjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.UpdateSpendingLockResponseErrorType?), TypeInfoPropertyName = "NullableUpdateSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.DeleteSpendingLockResponseErrorType?), TypeInfoPropertyName = "NullableDeleteSpendingLockResponseErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Fal.AnyOf<string, global::System.Collections.Generic.List<string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.ListSpendingAlertsResponseAlert>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Fal.ListSpendingLocksResponseLock>))]
    internal sealed partial class AccountSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AccountSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static AccountSourceGenerationContext Default { get; } = new(DefaultOptions);

        private AccountSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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
                    typeToConvert == typeof(global::Fal.CreateSpendingAlertRequestSubjectType)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertRequestSubjectType?)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertRequestPeriod)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertRequestPeriod?)

                    || typeToConvert == typeof(global::Fal.CreateSpendingLockRequestSubjectType)

                    || typeToConvert == typeof(global::Fal.CreateSpendingLockRequestSubjectType?)

                    || typeToConvert == typeof(global::Fal.GetFocusReportSource)

                    || typeToConvert == typeof(global::Fal.GetFocusReportSource?)

                    || typeToConvert == typeof(global::Fal.GetFocusReportExpand)

                    || typeToConvert == typeof(global::Fal.GetFocusReportExpand?)

                    || typeToConvert == typeof(global::Fal.GetFocusReportTimeframe)

                    || typeToConvert == typeof(global::Fal.GetFocusReportTimeframe?)

                    || typeToConvert == typeof(global::Fal.GetFocusReportBoundToTimeframe)

                    || typeToConvert == typeof(global::Fal.GetFocusReportBoundToTimeframe?)

                    || typeToConvert == typeof(global::Fal.ListSpendingAlertsSubjectType)

                    || typeToConvert == typeof(global::Fal.ListSpendingAlertsSubjectType?)

                    || typeToConvert == typeof(global::Fal.ListSpendingLocksSubjectType)

                    || typeToConvert == typeof(global::Fal.ListSpendingLocksSubjectType?)

                    || typeToConvert == typeof(global::Fal.ListSpendingLocksIsActive)

                    || typeToConvert == typeof(global::Fal.ListSpendingLocksIsActive?)

                    || typeToConvert == typeof(global::Fal.GetAccountBillingResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetAccountBillingResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.GetFocusReportResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetFocusReportResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.GetModelAccessControlsResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetModelAccessControlsResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseAlertSubjectType)

                    || typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseAlertSubjectType?)

                    || typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseAlertPeriod)

                    || typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseAlertPeriod?)

                    || typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseErrorType)

                    || typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertResponsePeriod)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertResponsePeriod?)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertResponseErrorType)

                    || typeToConvert == typeof(global::Fal.CreateSpendingAlertResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.GetSpendingAlertResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.GetSpendingAlertResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.GetSpendingAlertResponsePeriod)

                    || typeToConvert == typeof(global::Fal.GetSpendingAlertResponsePeriod?)

                    || typeToConvert == typeof(global::Fal.GetSpendingAlertResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetSpendingAlertResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponsePeriod)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponsePeriod?)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponseErrorType)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.DeleteSpendingAlertResponseErrorType)

                    || typeToConvert == typeof(global::Fal.DeleteSpendingAlertResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.ListSpendingLocksResponseLockSubjectType)

                    || typeToConvert == typeof(global::Fal.ListSpendingLocksResponseLockSubjectType?)

                    || typeToConvert == typeof(global::Fal.ListSpendingLocksResponseErrorType)

                    || typeToConvert == typeof(global::Fal.ListSpendingLocksResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.CreateSpendingLockResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.CreateSpendingLockResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.CreateSpendingLockResponseErrorType)

                    || typeToConvert == typeof(global::Fal.CreateSpendingLockResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.GetSpendingLockResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.GetSpendingLockResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.GetSpendingLockResponseErrorType)

                    || typeToConvert == typeof(global::Fal.GetSpendingLockResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingLockResponseSubjectType)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingLockResponseSubjectType?)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingLockResponseErrorType)

                    || typeToConvert == typeof(global::Fal.UpdateSpendingLockResponseErrorType?)

                    || typeToConvert == typeof(global::Fal.DeleteSpendingLockResponseErrorType)

                    || typeToConvert == typeof(global::Fal.DeleteSpendingLockResponseErrorType?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertRequestSubjectType))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertRequestSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertRequestSubjectType?))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertRequestSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertRequestPeriod))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertRequestPeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertRequestPeriod?))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertRequestPeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingLockRequestSubjectType))
                {
                    return new global::Fal.JsonConverters.CreateSpendingLockRequestSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingLockRequestSubjectType?))
                {
                    return new global::Fal.JsonConverters.CreateSpendingLockRequestSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportSource))
                {
                    return new global::Fal.JsonConverters.GetFocusReportSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportSource?))
                {
                    return new global::Fal.JsonConverters.GetFocusReportSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportExpand))
                {
                    return new global::Fal.JsonConverters.GetFocusReportExpandJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportExpand?))
                {
                    return new global::Fal.JsonConverters.GetFocusReportExpandNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportTimeframe))
                {
                    return new global::Fal.JsonConverters.GetFocusReportTimeframeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportTimeframe?))
                {
                    return new global::Fal.JsonConverters.GetFocusReportTimeframeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportBoundToTimeframe))
                {
                    return new global::Fal.JsonConverters.GetFocusReportBoundToTimeframeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportBoundToTimeframe?))
                {
                    return new global::Fal.JsonConverters.GetFocusReportBoundToTimeframeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingAlertsSubjectType))
                {
                    return new global::Fal.JsonConverters.ListSpendingAlertsSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingAlertsSubjectType?))
                {
                    return new global::Fal.JsonConverters.ListSpendingAlertsSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingLocksSubjectType))
                {
                    return new global::Fal.JsonConverters.ListSpendingLocksSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingLocksSubjectType?))
                {
                    return new global::Fal.JsonConverters.ListSpendingLocksSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingLocksIsActive))
                {
                    return new global::Fal.JsonConverters.ListSpendingLocksIsActiveJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingLocksIsActive?))
                {
                    return new global::Fal.JsonConverters.ListSpendingLocksIsActiveNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetAccountBillingResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetAccountBillingResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetAccountBillingResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetAccountBillingResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetFocusReportResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetFocusReportResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetFocusReportResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetModelAccessControlsResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetModelAccessControlsResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetModelAccessControlsResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetModelAccessControlsResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseAlertSubjectType))
                {
                    return new global::Fal.JsonConverters.ListSpendingAlertsResponseAlertSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseAlertSubjectType?))
                {
                    return new global::Fal.JsonConverters.ListSpendingAlertsResponseAlertSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseAlertPeriod))
                {
                    return new global::Fal.JsonConverters.ListSpendingAlertsResponseAlertPeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseAlertPeriod?))
                {
                    return new global::Fal.JsonConverters.ListSpendingAlertsResponseAlertPeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseErrorType))
                {
                    return new global::Fal.JsonConverters.ListSpendingAlertsResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingAlertsResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.ListSpendingAlertsResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertResponsePeriod))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertResponsePeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertResponsePeriod?))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertResponsePeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertResponseErrorType))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingAlertResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.CreateSpendingAlertResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingAlertResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.GetSpendingAlertResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingAlertResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.GetSpendingAlertResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingAlertResponsePeriod))
                {
                    return new global::Fal.JsonConverters.GetSpendingAlertResponsePeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingAlertResponsePeriod?))
                {
                    return new global::Fal.JsonConverters.GetSpendingAlertResponsePeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingAlertResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetSpendingAlertResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingAlertResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetSpendingAlertResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingAlertResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingAlertResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponsePeriod))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingAlertResponsePeriodJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponsePeriod?))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingAlertResponsePeriodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponseErrorType))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingAlertResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingAlertResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingAlertResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.DeleteSpendingAlertResponseErrorType))
                {
                    return new global::Fal.JsonConverters.DeleteSpendingAlertResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.DeleteSpendingAlertResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.DeleteSpendingAlertResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingLocksResponseLockSubjectType))
                {
                    return new global::Fal.JsonConverters.ListSpendingLocksResponseLockSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingLocksResponseLockSubjectType?))
                {
                    return new global::Fal.JsonConverters.ListSpendingLocksResponseLockSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingLocksResponseErrorType))
                {
                    return new global::Fal.JsonConverters.ListSpendingLocksResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.ListSpendingLocksResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.ListSpendingLocksResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingLockResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.CreateSpendingLockResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingLockResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.CreateSpendingLockResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingLockResponseErrorType))
                {
                    return new global::Fal.JsonConverters.CreateSpendingLockResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.CreateSpendingLockResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.CreateSpendingLockResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingLockResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.GetSpendingLockResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingLockResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.GetSpendingLockResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingLockResponseErrorType))
                {
                    return new global::Fal.JsonConverters.GetSpendingLockResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.GetSpendingLockResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.GetSpendingLockResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingLockResponseSubjectType))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingLockResponseSubjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingLockResponseSubjectType?))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingLockResponseSubjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingLockResponseErrorType))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingLockResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.UpdateSpendingLockResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.UpdateSpendingLockResponseErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.DeleteSpendingLockResponseErrorType))
                {
                    return new global::Fal.JsonConverters.DeleteSpendingLockResponseErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Fal.DeleteSpendingLockResponseErrorType?))
                {
                    return new global::Fal.JsonConverters.DeleteSpendingLockResponseErrorTypeNullableJsonConverter();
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
                    0 => new AccountSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}