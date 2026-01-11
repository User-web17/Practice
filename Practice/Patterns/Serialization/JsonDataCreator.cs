using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Practice.Patterns.Serialization
{
    public class JsonDataCreator
    {
        public string CreateJson(string json)
        {
            var jsonstr = JsonSerializer.Serialize(json);
            return jsonstr;
        }
    }
}
