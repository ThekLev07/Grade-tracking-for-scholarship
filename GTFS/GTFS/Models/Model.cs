using Grade_tracking_for_scholarship.Services;
using Microsoft.Maui.Controls.Compatibility;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace Grade_tracking_for_scholarship
{
    public static class Parser
    {
        public static event Action<string>? OnError;

        public static bool TryParseWithError<T>(string value, ref string createError, Func<string, bool> tryParseFunc, Func<string, T> parseFunc, out T retval) where T : new()
        {
            retval = new();
            if (tryParseFunc(value))
            {
                createError = "";
                retval = parseFunc(value);
                return true;
            }
            OnError?.Invoke(createError);
            return false;

        }
        public static bool TryParseGuid(string value, string fieldName, out Guid id, out string errorMessage)
        {
            errorMessage = $"{fieldName} must be a valid GUID.";

            return TryParseWithError<Guid>(value, ref errorMessage, (string a) => Guid.TryParse(a, out _), (string a) => Guid.Parse(a), out id);

        }
        public static bool TryParseGuid(string value, string fieldName, out Guid id) => TryParseGuid(value, fieldName, out id, out _);


        public static bool TryParseInt(string value, string fieldName, out int result, out string errorMessage)
        {

            errorMessage = $"{fieldName} must be a whole number.";

            return TryParseWithError(value, ref errorMessage, (string a) => int.TryParse(a, out _), (string a) => int.Parse(a), out result);

        }
        public static bool TryParseInt(string value, string fieldName, out int result) => TryParseInt(value, fieldName, out result, out _);
        public static bool TryParseNatural(string value, string fieldName, out int result, out string errorMessage)
        {

            errorMessage = $"{fieldName} must be a positive whole number.";

            return TryParseWithError(value, ref errorMessage, (string a) => int.TryParse(a, out int result) && result >= 0, (string a) => int.Parse(a), out result);

        }
        public static bool TryParseNatural(string value, string fieldName, out int result) => TryParseNatural(value, fieldName, out result, out _);
        public static bool TryParseIntClamp(string value, string fieldName, int min, int max, out int result, out string errorMessage)
        {

            errorMessage = $"{fieldName} must be a number between " + min + " and " + max + ".";

            return TryParseWithError(value, ref errorMessage, (string a) => int.TryParse(a, out int result) && result >= min && result <= max, (string a) => int.Parse(a), out result);

        }
        public static bool TryParseIntClamp(string value, string fieldName, int min, int max, out int result) => TryParseIntClamp(value, fieldName, min,max, out result, out _);


        public static bool TryParseFloat(string value, string fieldName, out float result, out string errorMessage)
        {

            errorMessage = $"{fieldName} must be a number.";

            return TryParseWithError(value, ref errorMessage, (string a) => float.TryParse(a, out _), (string a) => float.Parse(a), out result);

        }
        public static bool TryParseFloat(string value, string fieldName, out float result) => TryParseFloat(value, fieldName, out result, out _);


        public static bool TryParseEnum<TEnum>(string value, string fieldName, out TEnum result, out string errorMessage) where TEnum : struct, Enum
        {

            errorMessage = $"{fieldName} is invalid.";

            return TryParseWithError(value, ref errorMessage, (string a) => Enum.TryParse<TEnum>(a, true, out _), (string a) => Enum.Parse<TEnum>(a, true), out result);

        }
        public static bool TryParseEnum<TEnum>(string value, string fieldName, out TEnum result) where TEnum : struct, Enum => TryParseEnum<TEnum>(value, fieldName, out result, out _);

        public static bool IsNullOrWhiteSpace(string? value, string fieldName, bool throwMessage = true)
        {
            bool res = string.IsNullOrWhiteSpace(value);
            if (res && throwMessage)
            {
                OnError?.Invoke(fieldName + " is required.");
            }
            return res;

        }
    }
}

