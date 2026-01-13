namespace Pr5
{
    public class ReportGenerator
    {
        private readonly IReportGenerator _reportGenerator;

        public ReportGenerator(IReportGenerator reportGenerator)
        {
            _reportGenerator = reportGenerator;
        }

        public string Generate(string data)
        {
            return _reportGenerator.GenerateReport(data);
        }
    }
}
