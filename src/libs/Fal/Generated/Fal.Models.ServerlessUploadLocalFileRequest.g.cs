
#nullable enable

namespace Fal
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServerlessUploadLocalFileRequest
    {
        /// <summary>
        /// Binary file content
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_upload")]
        public byte[]? FileUpload { get; set; }

        /// <summary>
        /// Binary file content
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_uploadname")]
        public string? FileUploadname { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerlessUploadLocalFileRequest" /> class.
        /// </summary>
        /// <param name="fileUpload">
        /// Binary file content
        /// </param>
        /// <param name="fileUploadname">
        /// Binary file content
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServerlessUploadLocalFileRequest(
            byte[]? fileUpload,
            string? fileUploadname)
        {
            this.FileUpload = fileUpload;
            this.FileUploadname = fileUploadname;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerlessUploadLocalFileRequest" /> class.
        /// </summary>
        public ServerlessUploadLocalFileRequest()
        {
        }

    }
}