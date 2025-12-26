using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

public static class EnumHelper
{
    public static List<(string Text, T Value)> GetEnumDescriptions<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
                   .Cast<T>()
                   .Select(e =>
                   {
                       var fi = typeof(T).GetField(e.ToString());
                       var descriptionAttribute = fi.GetCustomAttribute<DescriptionAttribute>();
                       string text = descriptionAttribute != null ? descriptionAttribute.Description : e.ToString();
                       return (Text: text, Value: e);
                   })
                   .ToList();
    }
}
