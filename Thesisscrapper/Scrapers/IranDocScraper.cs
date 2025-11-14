using AngleSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Thesisscrapper.Models;
using Thesisscrapper.Services;

namespace Thesisscrapper.Scrapers
{
    public class IranDocScraper
    {
        private readonly HtmlFetcher _fetcher;
        private readonly IBrowsingContext _context;

        public IranDocScraper()
        {
            _fetcher = new HtmlFetcher();
            _context = BrowsingContext.New(Configuration.Default);
        }

        public async Task<List<ThesisRecord>> ScrapeSearchPage(string url)
        {
            var html = await _fetcher.GetAsync(url);
            var doc = await _context.OpenAsync(req => req.Content(html));

            var links = doc.QuerySelectorAll("a.title")
                           .Select(a => a.GetAttribute("href"))
                           .Where(h => h != null)
                           .ToList();

            var results = new List<ThesisRecord>();

            foreach (var link in links)
                results.Add(await ScrapeThesisPage(link));

            return results;
        }

        private async Task<ThesisRecord> ScrapeThesisPage(string url)
        {
            var html = await _fetcher.GetAsync(url);
            var doc = await _context.OpenAsync(req => req.Content(html));

            var thesis = new ThesisRecord
            {
                SourceUrl = url,
                Title = doc.QuerySelector("h1.title")?.TextContent?.Trim(),
                Author = doc.QuerySelector(".creator")?.TextContent,
                University = doc.QuerySelector(".publisher")?.TextContent,
                Year = doc.QuerySelector(".year")?.TextContent,
                Abstract = doc.QuerySelector(".abstract")?.TextContent,
                Keywords = string.Join(",",
                    doc.QuerySelectorAll(".keywords li").Select(x => x.TextContent)),
                PdfLink = doc.QuerySelector("a[href$='.pdf']")?.GetAttribute("href")
            };

            return thesis;
        }
    }
}
