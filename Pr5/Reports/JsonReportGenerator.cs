using System;

namespace Pr5
{
    public class JsonReportGenerator : IReportGenerator
    {
        public string GenerateReport(string data)
        {
            return "{\n" +
                   "  \"report\": \"" + data.Replace("\"", "\\\"") + "\",\n" +
                   "  \"timestamp\": \"" + DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss") + "\",\n" +
                   "  \"version\": \"1.0\"\n" +
                   "}";
        }
    }
}
