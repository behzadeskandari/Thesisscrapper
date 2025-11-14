using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CsvHelper;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Threading;
using Thesisscrapper;
using Thesisscrapper.Scrapers;
using Thesisscrapper.Services;


class Program
{
    static async Task Main(string[] args)
    {
        var irandoc = new IranDocScraper();
        var exporter = new DatasetExporter();

        string searchUrl = "https://ganj.irandoc.ac.ir/search?q=مهندسی+نرم‌افزار";

        Console.WriteLine("Scraping…");
        var theses = await irandoc.ScrapeSearchPage(searchUrl);

        Console.WriteLine($"Collected: {theses.Count}");

        exporter.ExportCsv(theses, "iran_theses_sample.csv");

        Console.WriteLine("Done!");
    }
}