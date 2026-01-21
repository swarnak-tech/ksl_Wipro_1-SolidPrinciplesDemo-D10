using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemo.Formatting
{
    public class ExcelFormatter : IReportFormatter
    {
        public string Format(string content)
        {
            return "[Excel] " + content;
        }
    }
}
