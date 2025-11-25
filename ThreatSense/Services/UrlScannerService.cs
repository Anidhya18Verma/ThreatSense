using System;
using System.Text.RegularExpressions;

namespace ThreatSense.Services
{
    public class UrlScannerService
    {
        public (string Verdict, string Reason) ScanUrl(string url)
        {
            url = url.ToLower();

            // Heuristic 1: IP-based URL
            if (Regex.IsMatch(url, @"http[s]?:\/\/(\d{1,3}\.){3}\d{1,3}"))
                return ("High Risk", "Uses raw IP address instead of domain");

            // Heuristic 2: Too many subdomains
            if (url.Split('.').Length > 4)
                return ("High Risk", "Suspicious number of subdomains");

            // Heuristic 3: @ symbol tricking login redirect
            if (url.Contains("@"))
                return ("High Risk", "Contains @ symbol (phishing technique)");

            // BAD TLDs
            string[] badTlds = {
    ".zip", ".review", ".click", ".work", ".country",
    ".xyz", ".top", ".gq", ".tk", ".ml", ".cf", ".ru"
};
            foreach (var tld in badTlds)
            {
                if (url.EndsWith(tld))
                    return ("Medium Risk", $"Suspicious domain TLD: {tld}");
            }

            // PHISHING KEYWORDS
            string[] phishingKeywords = {
    "login", "secure", "verify", "bank", "payment", "support", "update"
};
            foreach (var word in phishingKeywords)
            {
                if (url.Contains(word))
                    return ("High Risk", $"Suspicious phishing keyword detected: {word}");
            }

            // BRAND IMPERSONATION
            if (Regex.IsMatch(url, @"(p[a@]ypa[l1]|g00gle|faceb00k|micros0ft|am[a@]zon)"))
                return ("High Risk", "Brand impersonation detected");

            // SUPER long URL
            if (url.Length > 120)
                return ("Medium Risk", "URL extremely long (possible obfuscation)");

            return ("Safe", "No obvious malicious indicators");

        }
    }
}
