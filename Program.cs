using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_38
{
    internal class ShortUrl
    {
        private static Dictionary<string, string> urlDatabase = new Dictionary<string, string>();
        private static int hitCount = 0;

        public string GenerateShortCode(string originalUrl)
        {
            string shortCode = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Substring(0, 6);
            urlDatabase[shortCode] = originalUrl;
            return shortCode;
        }

        public string ResolveUrl(string shortCode)
        {
            if (urlDatabase.ContainsKey(shortCode))
            {
                hitCount++;
                return urlDatabase[shortCode];
            }
            return null;
        }
        public int GetHitCount()
        {
            return hitCount;
        }

        static void Main(string[] args)
        {
            ShortUrl shortUrl = new ShortUrl();
            string originalUrl = "https://www.example.com";
            string shortCode = shortUrl.GenerateShortCode(originalUrl);

            Console.WriteLine($"Short code for {originalUrl} is {shortCode}");
            Console.WriteLine($"Resolved URL: {shortUrl.ResolveUrl(shortCode)}");
            Console.WriteLine($"Total hits: {shortUrl.GetHitCount()}");
        }

    }
}