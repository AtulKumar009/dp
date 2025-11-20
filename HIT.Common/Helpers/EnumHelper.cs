using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace HIT.Common.Helpers
{
    public static class EnumHelper
    {
        public static string GetDisplayName(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attr = (DisplayAttribute)Attribute.GetCustomAttribute(field, typeof(DisplayAttribute));
            return attr?.Name ?? value.ToString();
        }
    }
}
