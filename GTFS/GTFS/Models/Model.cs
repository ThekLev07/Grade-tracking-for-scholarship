using Microsoft.Maui.Controls.Compatibility;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace Grade_tracking_for_scholarship
{
    public class Parser
    {
        public static bool TryParseWithError<T>(string value, ref string createError, Func<string, T, bool> parseFunc, out T retval) where T : new()
        {
            retval = new();
            if (parseFunc(value, retval))
            {
                createError = "";
                return true;
            }

            return false;

        }
        public static bool TryParseGuid(string value, string fieldName, out Guid id, out string errorMessage)
        {
            errorMessage = $"{fieldName} must be a valid GUID.";
            return TryParseWithError<Guid>(value, ref errorMessage, (string a, Guid id) => Guid.TryParse(a, out id), out id);

        }
        public static bool TryParseGuid(string value, string fieldName, out Guid id) => TryParseGuid(value, fieldName, out id, out _);


        public static bool TryParseInt(string value, string fieldName, out int result, out string errorMessage)
        {

            errorMessage = $"{fieldName} must be a whole number.";
            return TryParseWithError(value, ref errorMessage, (string a, int result) => int.TryParse(a, out result), out result);

        }
        public static bool TryParseInt(string value, string fieldName, out int result) => TryParseInt(value, fieldName, out result, out _);
        public static bool TryParseNatural(string value, string fieldName, out int result, out string errorMessage)
        {

            errorMessage = $"{fieldName} must be a positive whole number.";
            return TryParseWithError(value, ref errorMessage, (string a, int result) => int.TryParse(a, out result) && result >= 0, out result);

        }
        public static bool TryParseNatural(string value, string fieldName, out int result) => TryParseNatural(value, fieldName, out result, out _);


        public static bool TryParseFloat(string value, string fieldName, out float result, out string errorMessage)
        {

            errorMessage = $"{fieldName} must be a number.";
            return TryParseWithError(value, ref errorMessage, (string a, float result) => float.TryParse(a, out result) && result >= 0, out result);

        }
        public static bool TryParseFloat(string value, string fieldName, out float result) => TryParseFloat(value, fieldName, out result, out _);


        public static bool TryParseEnum<TEnum>(string value, string fieldName, out TEnum result, out string errorMessage) where TEnum : struct, Enum
        {

            errorMessage = $"{fieldName} is invalid.";
            return TryParseWithError(value, ref errorMessage, (string a, TEnum result) => Enum.TryParse(a, true, out result), out result);

        }
        public static bool TryParseEnum<TEnum>(string value, string fieldName, out TEnum result) where TEnum : struct, Enum => TryParseEnum<TEnum>(value, fieldName, out result, out _);
    
        public static bool IsNullOrWhiteSpace(string? value, string fieldName, out string errorMessage)
        {
            bool res = string.IsNullOrWhiteSpace(value);
            errorMessage = res ? fieldName + " is required." : "";

            return res;

        }
    }
}

