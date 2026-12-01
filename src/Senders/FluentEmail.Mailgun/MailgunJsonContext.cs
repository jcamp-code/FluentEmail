using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using FluentEmail.Mailgun.HttpHelpers;

namespace FluentEmail.Mailgun
{
    [JsonSerializable(typeof(MailgunResponse))]
    [JsonSerializable(typeof(List<ApiError>))]
    internal partial class MailgunJsonContext : JsonSerializerContext
    {
        // Reads responses as Newtonsoft.Json did, with case-insensitive property names
        internal static MailgunJsonContext Compatible { get; } = new MailgunJsonContext(new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNameCaseInsensitive = true
        });

        private static JsonSerializerOptions _reflectionOptions;

        /// <summary>
        /// Options that serialize any object by reflection to the JSON Newtonsoft.Json's defaults produced.
        /// </summary>
        [RequiresUnreferencedCode("Serializes types by reflection.")]
        [RequiresDynamicCode("Serializes types by reflection.")]
        internal static JsonSerializerOptions GetReflectionOptions() => _reflectionOptions ??= new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            IncludeFields = true,
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };
    }
}
