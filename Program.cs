using SolidPrinciplesDemo.Models;
using SolidPrinciplesDemo.Formatting;
using SolidPrinciplesDemo.Saving;
using SolidPrinciplesDemo.Services;

class Program
{
    static void Main()
    {
        Report report = new SalesReport { Title = "Q1 Sales" };

        IReportFormatter formatter = new PdfFormatter();
        IReportSaver saver = new FileReportSaver();

        ReportService service = new ReportService(formatter, saver);
        service.ProcessReport(report);
    }
}
