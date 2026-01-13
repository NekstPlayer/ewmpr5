using System;

namespace Pr5
{
    public class CsvReportGenerator : IReportGenerator
    {
        public string GenerateReport(string data)
        {
            return "\"Report\",\"" + data.Replace("\"", "\"\"") + "\",\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\"";
        }
    }
}
