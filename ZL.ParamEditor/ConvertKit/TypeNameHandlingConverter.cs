using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZL.ParamEditor.ConvertKit
{
    // 需要一个辅助的JsonConverter来处理Type类型的序列化
    public class TypeNameHandlingConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(Type);

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                return Type.GetType((string)reader.Value, true);
            }
            return null;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is Type type)
            {
                writer.WriteValue(type.AssemblyQualifiedName);
            }
        }
    }
}
