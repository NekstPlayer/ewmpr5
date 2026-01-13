using System;

namespace Pr5
{
    public class HtmlReportGenerator : IReportGenerator
    {
        public string GenerateReport(string data)
        {
            return "<html>\n" +
                   "<head><title>Отчет</title></head>\n" +
                   "<body>\n" +
                   "<h1>Отчет системы</h1>\n" +
                   "<p>" + data + "</p>\n" +
                   "<p>Сгенерировано: " + DateTime.Now.ToString() + "</p>\n" +
                   "</body>\n" +
                   "</html>";
        }
    }
}
