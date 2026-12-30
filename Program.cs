using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CatalogParserCSharp
{
    class Product
    {
        public string Title { get; set; } = "";
        public string Price { get; set; } = "";
        public string Availability { get; set; } = "";
    }

    class Program
    {
        static async Task Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("  C# CATALOG PARSER -> EXCEL (.CSV) EXPORTER     "); 
            Console.WriteLine("__________________________________________________\n");
            Console.ResetColor();

            string url = "https://books" + ".toscrape.com";

            Console.WriteLine($"[1/3] Загрузка страницы: {url} ...");

            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X)");
            string html = await client.GetStringAsync(url);

            Console.WriteLine("[2/3] Извлечение товаров, цен и наличия...\n");

            var products = new List<Product>();
            var articleMatches = Regex.Matches(html, @"<article class=""product_pod"">(.*?)</article>", RegexOptions.Singleline);

            foreach (Match m in articleMatches)
            {
                string block = m.Groups[1].Value;
                string title = Regex.Match(block, @"title=""(.*?)""").Groups[1].Value;
                string price = Regex.Match(block, @"<p class=""price_color"">(.*?)</p>").Groups[1].Value;
                string stock = Regex.Match(block, @"<p class=""instock availability"">(.*?)</p>", RegexOptions.Singleline).Groups[1].Value;
                stock = Regex.Replace(stock, @"<.*?>", "").Trim();

                products.Add(new Product
                {
                    Title = System.Net.WebUtility.HtmlDecode(title),
                    Price = price.Trim(),
                    Availability = stock
                });
            }

            // Вывод первых 10 позиций в консоль
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Найдено товаров: {products.Count}. Первые 10 позиций:\n");
            Console.ResetColor();

            for (int i = 0; i < Math.Min(10, products.Count); i++)
            {
                var p = products[i];
                Console.WriteLine($"{i + 1,2}. {p.Title,-48} | {p.Price,-8} | {p.Availability}");
            }

            // Сохранение в CSV для Excel
            string fileName = "books_catalog.csv";
            var csvLines = new List<string> { "Название товара;Цена;Наличие" };
            foreach (var p in products)
            {
                csvLines.Add($"\"{p.Title.Replace("\"", "\"\"")}\";\"{p.Price}\";\"{p.Availability}\"");
            }

            await File.WriteAllLinesAsync(fileName, csvLines, new UTF8Encoding(true));

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n[3/3] Готово! Файл сохранён: {Path.GetFullPath(fileName)}");
            Console.ResetColor();
        }
    }
}
