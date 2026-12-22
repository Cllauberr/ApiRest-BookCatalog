using System.ComponentModel;
using System.Reflection;

namespace api_rest.Modules.Catalog.Api;

public static class EnumExtensions
{
    public static string ToDescriptionString<TEnum>(this TEnum @enum)
    {
        var enumString = @enum?.ToString();
        if (string.IsNullOrEmpty(enumString) || @enum == null)
            return string.Empty;

        FieldInfo? info = @enum.GetType().GetField(enumString);
        if (info == null)
            return enumString;

        var attributes = (DescriptionAttribute[])info.GetCustomAttributes(typeof(DescriptionAttribute), false);

        return attributes.Length > 0 ? attributes[0].Description : enumString;
    }
}
