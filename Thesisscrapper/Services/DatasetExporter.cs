using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Thesisscrapper.Models;

namespace Thesisscrapper.Services
{

    public class DatasetExporter
    {
        public void ExportCsv(List<ThesisRecord> items, string path)
        {
            using var writer = new StreamWriter(path);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
            csv.WriteRecords(items);
        }
    }
}
