using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thesisscrapper.Models
{
    public class ThesisRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public string Author { get; set; }
        public string University { get; set; }
        public string Year { get; set; }
        public string Abstract { get; set; }
        public string Keywords { get; set; }
        public string PdfLink { get; set; }
        public string SourceUrl { get; set; }
        public DateTime ScrapeDate { get; set; } = DateTime.UtcNow;
    }
}
