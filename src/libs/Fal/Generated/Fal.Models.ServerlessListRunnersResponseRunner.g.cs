
#nullable enable

namespace Fal
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServerlessListRunnersResponseRunner
    {
        /// <summary>
        /// Runner ID accepted by the stop endpoint
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runner_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RunnerId { get; set; }

        /// <summary>
        /// Application name, if available
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("application")]
        public string? Application { get; set; }

        /// <summary>
        /// Application revision ID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision_id")]
        public string? RevisionId { get; set; }

        /// <summary>
        /// Last known runner state. Known states include PENDING, CRASH_BACKOFF, SETUP, DOCKER_PULL, IDLE, RUNNING, DRAINING, TERMINATING, TERMINATED and FAILED.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string State { get; set; }

        /// <summary>
        /// Requested machine type
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("machine_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MachineType { get; set; }

        /// <summary>
        /// Number of GPUs
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gpu_count")]
        public int? GpuCount { get; set; }

        /// <summary>
        /// Region where the runner runs
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// Time the runner was requested
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// Time execution started
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        public string? StartedAt { get; set; }

        /// <summary>
        /// Time execution ended
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_at")]
        public string? FinishedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerlessListRunnersResponseRunner" /> class.
        /// </summary>
        /// <param name="runnerId">
        /// Runner ID accepted by the stop endpoint
        /// </param>
        /// <param name="state">
        /// Last known runner state. Known states include PENDING, CRASH_BACKOFF, SETUP, DOCKER_PULL, IDLE, RUNNING, DRAINING, TERMINATING, TERMINATED and FAILED.
        /// </param>
        /// <param name="machineType">
        /// Requested machine type
        /// </param>
        /// <param name="region">
        /// Region where the runner runs
        /// </param>
        /// <param name="application">
        /// Application name, if available
        /// </param>
        /// <param name="revisionId">
        /// Application revision ID
        /// </param>
        /// <param name="gpuCount">
        /// Number of GPUs
        /// </param>
        /// <param name="createdAt">
        /// Time the runner was requested
        /// </param>
        /// <param name="startedAt">
        /// Time execution started
        /// </param>
        /// <param name="finishedAt">
        /// Time execution ended
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServerlessListRunnersResponseRunner(
            string runnerId,
            string state,
            string machineType,
            string region,
            string? application,
            string? revisionId,
            int? gpuCount,
            string? createdAt,
            string? startedAt,
            string? finishedAt)
        {
            this.RunnerId = runnerId ?? throw new global::System.ArgumentNullException(nameof(runnerId));
            this.Application = application;
            this.RevisionId = revisionId;
            this.State = state ?? throw new global::System.ArgumentNullException(nameof(state));
            this.MachineType = machineType ?? throw new global::System.ArgumentNullException(nameof(machineType));
            this.GpuCount = gpuCount;
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.CreatedAt = createdAt;
            this.StartedAt = startedAt;
            this.FinishedAt = finishedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerlessListRunnersResponseRunner" /> class.
        /// </summary>
        public ServerlessListRunnersResponseRunner()
        {
        }

    }
}