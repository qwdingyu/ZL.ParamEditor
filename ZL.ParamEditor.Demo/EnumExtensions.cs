using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ZL.ParamEditor.Demo
{

    public static class EnumExtensions
    {
        public static string GetDescription(this Enum value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            Type type = value.GetType();
            string name = Enum.GetName(type, value);
            if (string.IsNullOrEmpty(name))
            {
                return value.ToString();
            }

            FieldInfo field = type.GetField(name);
            if (field == null)
            {
                return value.ToString();
            }

            return ((Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute descriptionAttribute) ? descriptionAttribute.Description : null) ?? value.ToString();
        }

        public static T GetEnumFromDescription<T>(this string description) where T : Enum
        {
            foreach (T value in Enum.GetValues(typeof(T)))
            {
                if (value.GetDescription() == description)
                {
                    return value;
                }
            }

            throw new ArgumentException("未找到描述为 '" + description + "' 的 " + typeof(T).Name + " 枚举值");
        }

        public static Dictionary<T, string> GetEnumDescriptions<T>() where T : Enum
        {
            Dictionary<T, string> dictionary = new Dictionary<T, string>();
            foreach (T value in Enum.GetValues(typeof(T)))
            {
                dictionary[value] = value.GetDescription();
            }

            return dictionary;
        }
    }
}
