using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesDemo.Models
{
    public abstract class Report
    {
        public string Title { get; set; }
        public abstract string GetContent();
    }
}
