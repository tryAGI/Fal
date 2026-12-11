#nullable enable

namespace Fal.JsonConverters
{
    /// <inheritdoc />
    public sealed class ListOrganizationSpendingAlertsResponseAlertSubjectTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType?>
    {
        /// <inheritdoc />
        public override global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Fal.ListOrganizationSpendingAlertsResponseAlertSubjectTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
