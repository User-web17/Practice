using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.Serialization
{
    public class CsvDataProcessor
    {
        public string ProcessCsv(params string[] values)
        {
            return string.Join(",", values) + "\n";
        }
    }
}

