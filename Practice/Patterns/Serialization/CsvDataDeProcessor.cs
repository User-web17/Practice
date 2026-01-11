using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.Serialization
{
    public class CsvDataDeProcessor
    {
        public string[] DeProcessCsv(string csvLine)
        {
            return csvLine.Trim().Split(',');
        }
    }
}

