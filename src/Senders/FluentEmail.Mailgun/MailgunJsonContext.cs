using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using FluentEmail.Mailgun.HttpHelpers;
using FluentEmail.Shared;

namespace FluentEmail.Mailgun
{
    [JsonSerializable(typeof(MailgunResponse))]
    [JsonSerializable(typeof(List<ApiError>))]
    internal partial class MailgunJsonContext : JsonSerializerContext
    {
        // Matches what Newtonsoft.Json sent and accepted before: unescaped text, case-insensitive property names
        internal static MailgunJsonContext Compatible { get; } = new MailgunJsonContext(new JsonSerializerOptions
        {
            Encoder = NewtonsoftCompatibleJsonEncoder.Instance,
            PropertyNameCaseInsensitive = true
        });

        private static JsonSerializerOptions _reflectionOptions;

        /// <summary>
        /// Options that serialize any object by reflection the way Newtonsoft.Json's defaults did.
        /// </summary>
        [RequiresUnreferencedCode("Serializes types by reflection.")]
        [RequiresDynamicCode("Serializes types by reflection.")]
        internal static JsonSerializerOptions GetReflectionOptions() => _reflectionOptions ??= new JsonSerializerOptions
        {
            Encoder = NewtonsoftCompatibleJsonEncoder.Instance,
            IncludeFields = true,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { OrderMembersLikeNewtonsoft } },
            Converters =
            {
                new NewtonsoftNumberConverter<double>((writer, value) => WriteFloatingPoint(writer, value, value.ToString("R", CultureInfo.InvariantCulture))),
                new NewtonsoftNumberConverter<float>((writer, value) => WriteFloatingPoint(writer, value, value.ToString("R", CultureInfo.InvariantCulture))),
                new NewtonsoftNumberConverter<decimal>((writer, value) => writer.WriteRawValue(EnsureDecimalPlace(value.ToString(CultureInfo.InvariantCulture))))
            }
        };

        // Newtonsoft writes public fields before properties, each in the order reflection returns them
        [RequiresUnreferencedCode("Reads members by reflection.")]
        private static void OrderMembersLikeNewtonsoft(JsonTypeInfo typeInfo)
        {
            if (typeInfo.Kind != JsonTypeInfoKind.Object)
            {
                return;
            }

            var members = typeInfo.Type.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Cast<MemberInfo>()
                .Concat(typeInfo.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                .ToList();

            foreach (var property in typeInfo.Properties)
            {
                if (property.AttributeProvider is MemberInfo member)
                {
                    property.Order = members.FindIndex(m => m.Name == member.Name && m.DeclaringType == member.DeclaringType);
                }
            }
        }

        // Newtonsoft writes whole floating point numbers with ".0" and non-finite ones as strings
        private static void WriteFloatingPoint(Utf8JsonWriter writer, double value, string text)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                writer.WriteStringValue(double.IsNaN(value) ? "NaN" : value > 0 ? "Infinity" : "-Infinity");
                return;
            }

            writer.WriteRawValue(EnsureDecimalPlace(text));
        }

        private static string EnsureDecimalPlace(string text)
        {
            return text.IndexOfAny(new[] { '.', 'E', 'e' }) >= 0 ? text : text + ".0";
        }

        private sealed class NewtonsoftNumberConverter<T> : JsonConverter<T>
        {
            private readonly Action<Utf8JsonWriter, T> _write;

            public NewtonsoftNumberConverter(Action<Utf8JsonWriter, T> write)
            {
                _write = write;
            }

            public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                throw new NotSupportedException();
            }

            public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            {
                _write(writer, value);
            }
        }
    }
}
