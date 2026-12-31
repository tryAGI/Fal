
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Fal
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Fal.AuditEvent? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<global::Fal.EstimatePricingRequestVariant1, global::Fal.EstimatePricingRequestVariant2, global::Fal.EstimatePricingRequestVariant3>? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingRequestVariant1? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.EstimatePricingRequestVariant1Item>? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingRequestVariant1Item? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingRequestVariant2? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingRequestVariant2EstimateType? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Fal.EstimatePricingRequestVariant2Endpoints2>? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingRequestVariant2Endpoints2? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingRequestVariant3? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingRequestVariant3EstimateType? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Fal.EstimatePricingRequestVariant3Endpoints2>? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingRequestVariant3Endpoints2? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowRequest? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowRequestContents? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowRequestContentsSchema? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionRequest? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionRequest? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionRequest? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionRequest? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.RemoveAssetFromCollectionRequest? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterRequest? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterRequest? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityRequest? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityRequestType? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityRequest? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagRequest? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetRequest? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagRequest? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetRequest? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetRequestType? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetRequest? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetRequest? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagRequest? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnassignAssetTagRequest? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclRequest? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclRequestDefault? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.SetStorageFileAclRequestRule>? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclRequestRule? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclRequestRuleDecision? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlRequest? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsRequest? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsRequestInitialAcl? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsRequestInitialAclDefault? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.UpdateStorageSettingsRequestInitialAclRule>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsRequestInitialAclRule? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsRequestInitialAclRuleDecision? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessUploadFromUrlRequest? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessUploadLocalFileRequest? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessLogsHistoryRequestItem>? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryRequestItem? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryRequestItemConditionType? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessLogsStreamRequestItem>? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamRequestItem? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamRequestItemConditionType? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyRequest? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyRequestPreset? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertRequest? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertRequestSubjectType? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertRequestPeriod? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertRequest? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockRequest? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockRequestSubjectType? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockRequest? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertRequest? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertRequestSubjectType? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertRequestPeriod? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertRequest? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockRequest? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockRequestSubjectType? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockRequest? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsStatus? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsSort? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<global::System.DateTime?, string>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageTimeframe? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageBoundToTimeframe? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageSource? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsTimeframe? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsBoundToTimeframe? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsSource? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointStatus? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointSortBy? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetsMediaTypeItem>? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsMediaTypeItem? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetsSourceItem>? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsSourceItem? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsSection? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsTagMode? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetCollectionAssetsMediaTypeItem>? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsMediaTypeItem? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetCollectionAssetsSourceItem>? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsSourceItem? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsSection? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsTagMode? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetEntitiesType>? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesType? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsTimeframe? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsBoundToTimeframe? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryTimeframe? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryAggregation? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<global::Fal.ServerlessListAppEventsCategory2?, global::System.Collections.Generic.IList<global::Fal.ServerlessListAppEventsCategoryItem>>? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsCategory2? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessListAppEventsCategoryItem>? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsCategoryItem? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryRunSource? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamRunSource? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointStatus? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointSortBy? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerReplaceFirst? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageTimeframe? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageBoundToTimeframe? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetFocusReportSource? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetFocusReportExpand? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetFocusReportTimeframe? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetFocusReportBoundToTimeframe? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationFocusReportSource? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationFocusReportTimeframe? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationFocusReportBoundToTimeframe? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageTimeframe? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageBoundToTimeframe? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsSubjectType? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksSubjectType? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksIsActive? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsSubjectType? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksSubjectType? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksIsActive? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponse? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetModelsResponseModel>? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModel? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelMetadata? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelMetadataStatus? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelMetadataLicenseType? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelMetadataGroup? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelMetadataKind? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<global::Fal.GetModelsResponseModelOpenapiVariant1, global::Fal.GetModelsResponseModelOpenapiVariant2>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelOpenapiVariant1? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelOpenapiVariant2? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelOpenapiVariant2Error? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<global::Fal.GetModelsResponseModelEnterpriseStatusEnum?, global::Fal.GetModelsResponseModelEnterpriseStatusEnum2>? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelEnterpriseStatusEnum? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelEnterpriseStatusEnum2? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseModelEnterpriseStatusEnumError? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseOrdering? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseOrderingSort? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponse2? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseError? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponseErrorType? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponse3? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponse4? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelsResponse5? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetPricingResponse? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetPricingResponsePrice>? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetPricingResponsePrice? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetPricingResponse2? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetPricingResponseError? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetPricingResponseErrorType? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetPricingResponse3? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetPricingResponse4? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetPricingResponse5? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<global::Fal.EstimatePricingResponseVariant1, global::Fal.EstimatePricingResponseVariant2>? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1Status? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1Confidence? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1Pricing? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.EstimatePricingResponseVariant1Item>? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1Item? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemStatus? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.EstimatePricingResponseVariant1ItemWarning>? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemWarning? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemError? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemErrorType? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.EstimatePricingResponseVariant1ItemErrorError>? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemErrorError? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.AnyOf<string, double?>>? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<string, double?>? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemPerRequest? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.EstimatePricingResponseVariant1ItemPerRequestComponent>? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemPerRequestComponent? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemPerRequestComponentBillingUnit? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<string>>? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemPerRequestComponentConfidence? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemPerRequestConfidence? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant1ItemPerRequestKnownConfidence? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant2? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseVariant2EstimateType? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponse2? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseError? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponseErrorType? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponse3? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponse4? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponse5? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.EstimatePricingResponse6? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponse? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetUsageResponseTimeSerie>? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponseTimeSerie? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetUsageResponseTimeSerieResult>? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponseTimeSerieResult? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponseTimeSerieResultAuthMethodStructured? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetUsageResponseSummaryItem>? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponseSummaryItem? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponseSummaryItemAuthMethodStructured? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponse2? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponseError? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponseErrorType? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponse3? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponse4? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetUsageResponse5? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponse? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAnalyticsResponseTimeSerie>? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponseTimeSerie? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAnalyticsResponseTimeSerieResult>? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponseTimeSerieResult? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAnalyticsResponseSummaryItem>? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponseSummaryItem? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponse2? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponseError? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponseErrorType? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponse3? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponse4? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponse5? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponse6? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAnalyticsResponse7? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponse? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetBillingEventsResponseBillingEvent>? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponseBillingEvent? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponseBillingEventAuthMethodStructured? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponse2? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponseError? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponseErrorType? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponse3? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponse4? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponse5? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetBillingEventsResponse6? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponse? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.DeleteRequestPayloadsResponseCdnDeleteResult>? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponseCdnDeleteResult? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponse2? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponseError? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponseErrorType? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponse3? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponse4? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponse5? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponse6? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteRequestPayloadsResponse7? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponse? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListRequestsByEndpointResponseItem>? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponseItem? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponse2? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponseError? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponseErrorType? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponse3? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponse4? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponse5? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponse6? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListRequestsByEndpointResponse7? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponse? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.SearchRequestsResponseResult>? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponseResult? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponse2? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponseError? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponseErrorType? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponse3? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponse4? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponse5? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SearchRequestsResponse6? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListWorkflowsResponse? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListWorkflowsResponseWorkflow>? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListWorkflowsResponseWorkflow? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListWorkflowsResponse2? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListWorkflowsResponseError? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListWorkflowsResponseErrorType? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListWorkflowsResponse3? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListWorkflowsResponse4? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListWorkflowsResponse5? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponse? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponseWorkflow? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponse2? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponseError? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponseErrorType? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponse3? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponse4? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponse5? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateWorkflowResponse6? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponse? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponseWorkflow? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponse2? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponseError? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponseErrorType? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponse3? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponse4? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponse5? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponse6? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetWorkflowResponse7? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetsResponseAsset>? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponseAsset? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponseAssetType? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetsResponseAssetTag>? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponseAssetTag? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse2? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponseError? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponseErrorType? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse3? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse4? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse5? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse6? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse7? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse8? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse9? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetsResponse10? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetCollectionsResponseCollection>? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponseCollection? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponseCollectionType? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse2? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponseError? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponseErrorType? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse3? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse4? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse5? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse6? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse7? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse8? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse9? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionsResponse10? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponseCollection? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponseCollectionType? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse2? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponseError? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponseErrorType? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse3? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse4? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse5? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse6? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse7? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse8? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse9? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCollectionResponse10? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponseCollection? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponseCollectionType? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse2? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponseError? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponseErrorType? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse3? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse4? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse5? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse6? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse7? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse8? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse9? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionResponse10? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponseCollection? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponseCollectionType? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse2? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponseError? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponseErrorType? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse3? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse4? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse5? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse6? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse7? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse8? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse9? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCollectionResponse10? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetCollectionResponse? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetCollectionResponseError? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetCollectionResponseErrorType? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchy? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyType? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItem>? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItem? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemType? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItem>? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItem? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemType? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemChildrenItem>? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemChildrenItem? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemChildrenItemType? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemChildrenItemChildrenItem>? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemChildrenItemChildrenItem? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemChildrenItemChildrenItemType? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAssetCollectionHierarchyResponseAncestor>? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseAncestor? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseAncestorType? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse2? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseError? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponseErrorType? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse3? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse4? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse5? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse6? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse7? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse8? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse9? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCollectionHierarchyResponse10? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponseCollection? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponseCollectionType? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse2? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponseError? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponseErrorType? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse3? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse4? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse5? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse6? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse7? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse8? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse9? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCollectionResponse10? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponseCollection? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponseCollectionType? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse2? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponseError? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponseErrorType? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse3? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse4? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse5? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse6? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse7? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse8? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse9? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCollectionResponse10? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponseCollection? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponseCollectionType? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse2? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponseError? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponseErrorType? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse3? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse4? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse5? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse6? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse7? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse8? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse9? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.MoveAssetCollectionResponse10? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetCollectionAssetsResponseAsset>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponseAsset? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponseAssetType? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetCollectionAssetsResponseAssetTag>? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponseAssetTag? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse2? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponseError? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponseErrorType? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse3? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse4? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse5? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse6? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse7? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse8? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse9? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCollectionAssetsResponse10? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse2? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponseError? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponseErrorType? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse3? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse4? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse5? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse6? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse7? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse8? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse9? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AddAssetToCollectionResponse10? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.RemoveAssetFromCollectionResponse? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.RemoveAssetFromCollectionResponseError? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.RemoveAssetFromCollectionResponseErrorType? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetCharactersResponseCharacter>? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponseCharacter? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponseCharacterType? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse2? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponseError? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponseErrorType? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse3? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse4? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse5? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse6? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse7? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse8? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse9? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetCharactersResponse10? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponseCharacter? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponseCharacterType? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse2? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponseError? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponseErrorType? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse3? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse4? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse5? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse6? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse7? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse8? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse9? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetCharacterResponse10? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponseCharacter? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponseCharacterType? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse2? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponseError? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponseErrorType? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse3? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse4? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse5? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse6? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse7? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse8? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse9? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetCharacterResponse10? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponseCharacter? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponseCharacterType? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse2? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponseError? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponseErrorType? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse3? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse4? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse5? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse6? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse7? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse8? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse9? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetCharacterResponse10? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetCharacterResponse? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetCharacterResponseError? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetCharacterResponseErrorType? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponseCharacter? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponseCharacterType? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse2? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponseError? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponseErrorType? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse3? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse4? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse5? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse6? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse7? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse8? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse9? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetCharacterResponse10? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponseCharacter? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponseCharacterType? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse2? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponseError? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponseErrorType? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse3? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse4? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse5? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse6? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse7? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse8? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse9? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetCharacterResponse10? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetEntitiesResponseEntitie>? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponseEntitie? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponseEntitieType? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse2? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponseError? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponseErrorType? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse3? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse4? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse5? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse6? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse7? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse8? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse9? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetEntitiesResponse10? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponseEntity? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponseEntityType? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse2? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponseError? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponseErrorType? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse3? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse4? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse5? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse6? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse7? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse8? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse9? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetEntityResponse10? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponseEntity? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponseEntityType? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse2? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponseError? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponseErrorType? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse3? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse4? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse5? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse6? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse7? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse8? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse9? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetEntityResponse10? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponseEntity? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponseEntityType? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse2? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponseError? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponseErrorType? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse3? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse4? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse5? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse6? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse7? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse8? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse9? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetEntityResponse10? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetEntityResponse? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetEntityResponseError? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetEntityResponseErrorType? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetTagsResponseTag>? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponseTag? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse2? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponseError? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponseErrorType? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse3? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse4? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse5? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse6? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse7? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse8? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse9? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsResponse10? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponseTag? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse2? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponseError? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponseErrorType? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse3? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse4? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse5? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse6? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse7? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse8? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse9? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateAssetTagResponse10? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.SetAssetTagsForAssetResponseTag>? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponseTag? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse2? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponseError? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponseErrorType? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse3? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse4? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse5? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse6? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse7? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse8? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse9? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetAssetTagsForAssetResponse10? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponseTag? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse2? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponseError? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponseErrorType? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse3? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse4? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse5? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse6? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse7? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse8? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse9? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateAssetTagResponse10? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetTagResponse? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetTagResponseError? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteAssetTagResponseErrorType? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponseAsset? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponseAssetType? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.UploadAssetResponseAssetTag>? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponseAssetTag? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse2? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponseError? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponseErrorType? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse3? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse4? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse5? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse6? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse7? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse8? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse9? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UploadAssetResponse10? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponseAsset? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponseAssetType? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAssetResponseAssetTag>? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponseAssetTag? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse2? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponseError? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponseErrorType? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse3? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse4? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse5? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse6? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse7? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse8? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse9? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetResponse10? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineage? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant1? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant1Kind? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant1Type? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant2? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant2Kind? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant3? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant3Kind? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant4? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant4Kind? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageNodeVariant4EntityType? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAssetLineageResponseLineageEdge>? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageEdge? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageEdgeKind? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageEdgeRole? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetAssetLineageResponseLineageEdgeEntitie>? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageEdgeEntitie? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseLineageEdgeEntitieEntityType? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse2? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseError? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponseErrorType? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse3? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse4? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse5? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse6? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse7? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse8? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse9? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAssetLineageResponse10? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse2? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponseError? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponseErrorType? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse3? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse4? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse5? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse6? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse7? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse8? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse9? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.FavoriteAssetResponse10? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse2? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponseError? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponseErrorType? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse3? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse4? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse5? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse6? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse7? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse8? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse9? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnfavoriteAssetResponse10? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListAssetTagsForAssetResponseTag>? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponseTag? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse2? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponseError? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponseErrorType? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse3? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse4? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse5? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse6? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse7? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse8? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse9? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListAssetTagsForAssetResponse10? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse2? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponseError? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponseErrorType? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse3? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse4? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse5? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse6? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse7? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse8? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse9? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AssignAssetTagResponse10? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnassignAssetTagResponse? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnassignAssetTagResponseError? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UnassignAssetTagResponseErrorType? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponse? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponseDefault? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetStorageFileAclResponseRule>? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponseRule? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponseRuleDecision? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponse2? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponseError? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponseErrorType? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponse3? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponse4? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponse5? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponse6? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageFileAclResponse7? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponse? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponseDefault? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.SetStorageFileAclResponseRule>? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponseRule? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponseRuleDecision? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponse2? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponseError? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponseErrorType? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponse3? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponse4? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponse5? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponse6? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SetStorageFileAclResponse7? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponse? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponse2? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponseError? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponseErrorType? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponse3? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponse4? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponse5? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponse6? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.SignStorageFileUrlResponse7? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponse? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponseInitialAcl? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponseInitialAclDefault? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetStorageSettingsResponseInitialAclRule>? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponseInitialAclRule? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponseInitialAclRuleDecision? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponse2? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponseError? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponseErrorType? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponse3? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponse4? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetStorageSettingsResponse5? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponse? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponseInitialAcl? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponseInitialAclDefault? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.UpdateStorageSettingsResponseInitialAclRule>? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponseInitialAclRule? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponseInitialAclRuleDecision? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponse2? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponseError? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponseErrorType? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponse3? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponse4? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponse5? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateStorageSettingsResponse6? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponse? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessGetAnalyticsResponseTimeSerie>? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponseTimeSerie? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessGetAnalyticsResponseTimeSerieResult>? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponseTimeSerieResult? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessGetAnalyticsResponseSummaryItem>? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponseSummaryItem? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponse2? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponseError? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponseErrorType? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponse3? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponse4? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponse5? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponse6? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAnalyticsResponse7? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponse? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessListAppsResponseApp>? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponseApp? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponseAppAuthMode? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponse2? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponseError? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponseErrorType? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponse3? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponse4? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponse5? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppsResponse6? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAppQueueInfoResponse? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAppQueueInfoResponse2? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAppQueueInfoResponseError? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAppQueueInfoResponseErrorType? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAppQueueInfoResponse3? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAppQueueInfoResponse4? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAppQueueInfoResponse5? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetAppQueueInfoResponse6? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessFlushAppQueueResponse? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessFlushAppQueueResponseError? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessFlushAppQueueResponseErrorType? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponse? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponseTimeframe? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponseAggregation? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessGetRunnerHistoryResponseHistoryItem>? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponseHistoryItem? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponse2? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponseError? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponseErrorType? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponse3? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponse4? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponse5? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponse6? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetRunnerHistoryResponse7? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponse? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessListAppEventsResponseEvent>? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponseEvent? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponseEventCategory? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponseEventPayload? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponseEventPayloadActor? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponse2? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponseError? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponseErrorType? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponse3? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponse4? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponse5? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponse6? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppEventsResponse7? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponse? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessListAppRevisionsResponseRevision>? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponseRevision? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponseRevisionStatus? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponse2? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponseError? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponseErrorType? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponse3? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponse4? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponse5? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponse6? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListAppRevisionsResponse7? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessListRootResponseItem>? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRootResponseItem? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRootResponse? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRootResponseError? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRootResponseErrorType? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessListDirectoryResponseItem>? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListDirectoryResponseItem? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListDirectoryResponse? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListDirectoryResponseError? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListDirectoryResponseErrorType? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessDownloadFileResponse2? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessDownloadFileResponseError? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessDownloadFileResponseErrorType? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessDownloadFileResponse3? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessDownloadFileResponse4? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessDownloadFileResponse5? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessDownloadFileResponse6? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessUploadFromUrlResponse? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessUploadFromUrlResponseError? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessUploadFromUrlResponseErrorType? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessUploadLocalFileResponse? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessUploadLocalFileResponseError? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessUploadLocalFileResponseErrorType? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetMetricsResponse? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetMetricsResponseError? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetMetricsResponseErrorType? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryResponse? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessLogsHistoryResponseItem>? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryResponseItem? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryResponse2? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryResponseError? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryResponseErrorType? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryResponse3? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsHistoryResponse4? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamResponse2? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamResponseError? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamResponseErrorType? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamResponse3? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamResponse4? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessLogsStreamResponse5? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponse? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessListRequestsByEndpointResponseItem>? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponseItem? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponse2? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponseError? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponseErrorType? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponse3? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponse4? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponse5? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponse6? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRequestsByEndpointResponse7? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponse? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessListRunnersResponseRunner>? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponseRunner? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponse2? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponseError? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponseErrorType? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponse3? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponse4? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponse5? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessListRunnersResponse6? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponse? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponse2? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponseError? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponseErrorType? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponse3? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponse4? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponse5? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponse6? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessStopRunnerResponse7? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponse? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessGetUsageResponseTimeSerie>? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponseTimeSerie? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessGetUsageResponseTimeSerieResult>? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponseTimeSerieResult? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ServerlessGetUsageResponseSummaryItem>? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponseSummaryItem? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponse2? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponseError? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponseErrorType? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponse3? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponse4? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponse5? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponse6? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ServerlessGetUsageResponse7? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeMetricsResponse? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeMetricsResponseError? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeMetricsResponseErrorType? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponse? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListComputeInstancesResponseInstance>? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponseInstance? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponseInstanceInstanceType? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponseInstanceRegion? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponseInstanceSector? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponseInstanceStatus? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponse2? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponseError? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponseErrorType? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponse3? Type1040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponse4? Type1041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListComputeInstancesResponse5? Type1042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponse? Type1043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponseInstanceType? Type1044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponseRegion? Type1045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponseSector? Type1046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponseStatus? Type1047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponse2? Type1048 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponseError? Type1049 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponseErrorType? Type1050 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponse3? Type1051 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponse4? Type1052 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponse5? Type1053 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetComputeInstanceResponse6? Type1054 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteComputeInstanceResponse? Type1055 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteComputeInstanceResponseError? Type1056 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteComputeInstanceResponseErrorType? Type1057 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponse? Type1058 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListApiKeysResponseKey>? Type1059 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponseKey? Type1060 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponseKeyScope? Type1061 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponseKeyMode? Type1062 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponseKeyPreset? Type1063 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponse2? Type1064 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponseError? Type1065 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponseErrorType? Type1066 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponse3? Type1067 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponse4? Type1068 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListApiKeysResponse5? Type1069 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyResponse? Type1070 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyResponse2? Type1071 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyResponseError? Type1072 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyResponseErrorType? Type1073 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyResponse3? Type1074 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyResponse4? Type1075 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyResponse5? Type1076 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateApiKeyResponse6? Type1077 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.RevokeApiKeyResponse? Type1078 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.RevokeApiKeyResponseError? Type1079 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.RevokeApiKeyResponseErrorType? Type1080 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteApiKeyResponse? Type1081 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteApiKeyResponseError? Type1082 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteApiKeyResponseErrorType? Type1083 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponse? Type1084 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponseCredits? Type1085 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponse2? Type1086 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponseError? Type1087 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponseErrorType? Type1088 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponse3? Type1089 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponse4? Type1090 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponse5? Type1091 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetAccountBillingResponse6? Type1092 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetFocusReportResponse? Type1093 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetFocusReportResponseError? Type1094 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetFocusReportResponseErrorType? Type1095 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelAccessControlsResponse? Type1096 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelAccessControlsResponseError? Type1097 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetModelAccessControlsResponseErrorType? Type1098 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponse? Type1099 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.AuditEvent>? Type1100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponse2? Type1101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponseError? Type1102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponseErrorType? Type1103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponse3? Type1104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponse4? Type1105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponse5? Type1106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponse6? Type1107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationAuditEventsResponse7? Type1108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponse? Type1109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetOrganizationBillingEventsResponseBillingEvent>? Type1110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponseBillingEvent? Type1111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponseBillingEventAuthMethodStructured? Type1112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponse2? Type1113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponseError? Type1114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponseErrorType? Type1115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponse3? Type1116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponse4? Type1117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponse5? Type1118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponse6? Type1119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationBillingEventsResponse7? Type1120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationFocusReportResponse? Type1121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationFocusReportResponseError? Type1122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationFocusReportResponseErrorType? Type1123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponse? Type1124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetOrganizationTeamsResponseTeam>? Type1125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponseTeam? Type1126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponse2? Type1127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponseError? Type1128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponseErrorType? Type1129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponse3? Type1130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponse4? Type1131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponse5? Type1132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponse6? Type1133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationTeamsResponse7? Type1134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponse? Type1135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetOrganizationUsageResponseTimeSerie>? Type1136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseTimeSerie? Type1137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetOrganizationUsageResponseTimeSerieResult>? Type1138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseTimeSerieResult? Type1139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseTimeSerieResultProduct? Type1140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseTimeSerieResultAuthMethodStructured? Type1141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.GetOrganizationUsageResponseSummaryItem>? Type1142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseSummaryItem? Type1143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseSummaryItemProduct? Type1144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseSummaryItemAuthMethodStructured? Type1145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponse2? Type1146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseError? Type1147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponseErrorType? Type1148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponse3? Type1149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponse4? Type1150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponse5? Type1151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponse6? Type1152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetOrganizationUsageResponse7? Type1153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetMetaResponse? Type1154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetMetaResponse2? Type1155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetMetaResponseError? Type1156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetMetaResponseErrorType? Type1157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetMetaResponse3? Type1158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponse? Type1159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListSpendingAlertsResponseAlert>? Type1160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponseAlert? Type1161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponseAlertSubjectType? Type1162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponseAlertPeriod? Type1163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponse2? Type1164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponseError? Type1165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponseErrorType? Type1166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponse3? Type1167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponse4? Type1168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponse5? Type1169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingAlertsResponse6? Type1170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponse? Type1171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponseSubjectType? Type1172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponsePeriod? Type1173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponse2? Type1174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponseError? Type1175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponseErrorType? Type1176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponse3? Type1177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponse4? Type1178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponse5? Type1179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponse6? Type1180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponse7? Type1181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingAlertResponse8? Type1182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponse? Type1183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponseSubjectType? Type1184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponsePeriod? Type1185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponse2? Type1186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponseError? Type1187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponseErrorType? Type1188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponse3? Type1189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponse4? Type1190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponse5? Type1191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponse6? Type1192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingAlertResponse7? Type1193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponse? Type1194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponseSubjectType? Type1195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponsePeriod? Type1196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponse2? Type1197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponseError? Type1198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponseErrorType? Type1199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponse3? Type1200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponse4? Type1201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponse5? Type1202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponse6? Type1203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponse7? Type1204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingAlertResponse8? Type1205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteSpendingAlertResponse? Type1206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteSpendingAlertResponseError? Type1207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteSpendingAlertResponseErrorType? Type1208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponse? Type1209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListSpendingLocksResponseLock>? Type1210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponseLock? Type1211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponseLockSubjectType? Type1212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponse2? Type1213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponseError? Type1214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponseErrorType? Type1215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponse3? Type1216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponse4? Type1217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponse5? Type1218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListSpendingLocksResponse6? Type1219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponse? Type1220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponseSubjectType? Type1221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponse2? Type1222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponseError? Type1223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponseErrorType? Type1224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponse3? Type1225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponse4? Type1226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponse5? Type1227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponse6? Type1228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponse7? Type1229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateSpendingLockResponse8? Type1230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponse? Type1231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponseSubjectType? Type1232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponse2? Type1233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponseError? Type1234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponseErrorType? Type1235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponse3? Type1236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponse4? Type1237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponse5? Type1238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponse6? Type1239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.GetSpendingLockResponse7? Type1240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponse? Type1241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponseSubjectType? Type1242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponse2? Type1243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponseError? Type1244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponseErrorType? Type1245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponse3? Type1246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponse4? Type1247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponse5? Type1248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponse6? Type1249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponse7? Type1250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateSpendingLockResponse8? Type1251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteSpendingLockResponse? Type1252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteSpendingLockResponseError? Type1253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteSpendingLockResponseErrorType? Type1254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponse? Type1255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListOrganizationSpendingAlertsResponseAlert>? Type1256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponseAlert? Type1257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType? Type1258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponseAlertPeriod? Type1259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponse2? Type1260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponseError? Type1261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponseErrorType? Type1262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponse3? Type1263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponse4? Type1264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponse5? Type1265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingAlertsResponse6? Type1266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponse? Type1267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponseSubjectType? Type1268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponsePeriod? Type1269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponse2? Type1270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponseError? Type1271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponseErrorType? Type1272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponse3? Type1273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponse4? Type1274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponse5? Type1275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponse6? Type1276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponse7? Type1277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingAlertResponse8? Type1278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponse? Type1279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponseSubjectType? Type1280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponsePeriod? Type1281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponse2? Type1282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponseError? Type1283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponseErrorType? Type1284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponse3? Type1285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponse4? Type1286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponse5? Type1287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponse6? Type1288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponse7? Type1289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingAlertResponse8? Type1290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteOrganizationSpendingAlertResponse? Type1291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteOrganizationSpendingAlertResponseError? Type1292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteOrganizationSpendingAlertResponseErrorType? Type1293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponse? Type1294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Fal.ListOrganizationSpendingLocksResponseLock>? Type1295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponseLock? Type1296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponseLockSubjectType? Type1297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponse2? Type1298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponseError? Type1299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponseErrorType? Type1300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponse3? Type1301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponse4? Type1302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponse5? Type1303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.ListOrganizationSpendingLocksResponse6? Type1304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponse? Type1305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponseSubjectType? Type1306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponse2? Type1307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponseError? Type1308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponseErrorType? Type1309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponse3? Type1310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponse4? Type1311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponse5? Type1312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponse6? Type1313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponse7? Type1314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.CreateOrganizationSpendingLockResponse8? Type1315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponse? Type1316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponseSubjectType? Type1317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponse2? Type1318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponseError? Type1319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponseErrorType? Type1320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponse3? Type1321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponse4? Type1322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponse5? Type1323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponse6? Type1324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponse7? Type1325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.UpdateOrganizationSpendingLockResponse8? Type1326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteOrganizationSpendingLockResponse? Type1327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteOrganizationSpendingLockResponseError? Type1328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.DeleteOrganizationSpendingLockResponseErrorType? Type1329 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.EstimatePricingRequestVariant1Item>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.SetStorageFileAclRequestRule>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.UpdateStorageSettingsRequestInitialAclRule>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessLogsHistoryRequestItem>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<string, global::System.Collections.Generic.List<string>>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessLogsStreamRequestItem>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetsMediaTypeItem>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetsSourceItem>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetCollectionAssetsMediaTypeItem>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetCollectionAssetsSourceItem>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetEntitiesType>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Fal.AnyOf<global::Fal.ServerlessListAppEventsCategory2?, global::System.Collections.Generic.List<global::Fal.ServerlessListAppEventsCategoryItem>>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessListAppEventsCategoryItem>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetModelsResponseModel>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetPricingResponsePrice>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.EstimatePricingResponseVariant1Item>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.EstimatePricingResponseVariant1ItemWarning>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.EstimatePricingResponseVariant1ItemErrorError>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.AnyOf<string, double?>>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.EstimatePricingResponseVariant1ItemPerRequestComponent>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<string>>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetUsageResponseTimeSerie>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetUsageResponseTimeSerieResult>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetUsageResponseSummaryItem>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAnalyticsResponseTimeSerie>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAnalyticsResponseTimeSerieResult>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAnalyticsResponseSummaryItem>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetBillingEventsResponseBillingEvent>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.DeleteRequestPayloadsResponseCdnDeleteResult>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListRequestsByEndpointResponseItem>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.SearchRequestsResponseResult>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListWorkflowsResponseWorkflow>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetsResponseAsset>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetsResponseAssetTag>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetCollectionsResponseCollection>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItem>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItem>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemChildrenItem>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAssetCollectionHierarchyResponseHierarchyChildrenItemChildrenItemChildrenItemChildrenItem>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAssetCollectionHierarchyResponseAncestor>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetCollectionAssetsResponseAsset>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetCollectionAssetsResponseAssetTag>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetCharactersResponseCharacter>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetEntitiesResponseEntitie>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetTagsResponseTag>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.SetAssetTagsForAssetResponseTag>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.UploadAssetResponseAssetTag>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAssetResponseAssetTag>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAssetLineageResponseLineageEdge>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetAssetLineageResponseLineageEdgeEntitie>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListAssetTagsForAssetResponseTag>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetStorageFileAclResponseRule>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.SetStorageFileAclResponseRule>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetStorageSettingsResponseInitialAclRule>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.UpdateStorageSettingsResponseInitialAclRule>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessGetAnalyticsResponseTimeSerie>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessGetAnalyticsResponseTimeSerieResult>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessGetAnalyticsResponseSummaryItem>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessListAppsResponseApp>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessGetRunnerHistoryResponseHistoryItem>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessListAppEventsResponseEvent>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessListAppRevisionsResponseRevision>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessListRootResponseItem>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessListDirectoryResponseItem>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessLogsHistoryResponseItem>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessListRequestsByEndpointResponseItem>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessListRunnersResponseRunner>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessGetUsageResponseTimeSerie>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessGetUsageResponseTimeSerieResult>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ServerlessGetUsageResponseSummaryItem>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListComputeInstancesResponseInstance>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListApiKeysResponseKey>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.AuditEvent>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetOrganizationBillingEventsResponseBillingEvent>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetOrganizationTeamsResponseTeam>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetOrganizationUsageResponseTimeSerie>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetOrganizationUsageResponseTimeSerieResult>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.GetOrganizationUsageResponseSummaryItem>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListSpendingAlertsResponseAlert>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListSpendingLocksResponseLock>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListOrganizationSpendingAlertsResponseAlert>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Fal.ListOrganizationSpendingLocksResponseLock>? ListType83 { get; set; }
    }
}