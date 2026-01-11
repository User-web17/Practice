using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Practice.Patterns.Serialization
{
    public class JsonToCsvAdapter
    {
        private readonly CsvDataProcessor CsvProcessor;

        public JsonToCsvAdapter(CsvDataProcessor csvProcessor)
        {
            CsvProcessor = csvProcessor;
        }

        public string ProcessJson(string json)
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);

            if (dict == null || dict.Count == 0)
                return string.Empty;

            string header = CsvProcessor.ProcessCsv(dict.Keys.ToArray());

            string values = CsvProcessor.ProcessCsv(dict.Values
                .Select(v => v.ToString()!).ToArray());

            return header + values;
        }
    }
}