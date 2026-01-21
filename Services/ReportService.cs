using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SolidPrinciplesDemo.Formatting;
using SolidPrinciplesDemo.Models;
using SolidPrinciplesDemo.Saving;

namespace SolidPrinciplesDemo.Services
{
    public class ReportService
    {
        private readonly IReportFormatter _formatter;
        private readonly IReportSaver _saver;

        public ReportService(IReportFormatter formatter, IReportSaver saver)
        {
            _formatter = formatter;
            _saver = saver;
        }

        public void ProcessReport(Report report)
        {
            string content = report.GetContent();
            string formatted = _formatter.Format(content);
            _saver.Save(formatted);
        }
    }
}
