using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SolidPrinciplesDemo.Saving
{
    public class FileReportSaver : IReportSaver
    {
        public void Save(string content)
        {
            Console.WriteLine("Saved: " + content);
        }
    }
}

