using System.Text.RegularExpressions;

namespace ThreatSense.Services
{
    public class EmailAnalyzerService
    {
        public (string verdict, string reason) Analyze(string subject, string body)
        {
            string text = (subject + " " + body).ToLower();

            int flags = 0;
            string reasons = "";

            // 1️⃣ Urgency + Threats
            if (text.Contains("urgent") || text.Contains("immediately") || text.Contains("suspended"))
            {
                flags++;
                reasons += "Uses urgency to pressure you. ";
            }

            // 2️⃣ Requests for credentials
            if (text.Contains("verify") || text.Contains("password") || text.Contains("account locked"))
            {
                flags++;
                reasons += "Asks for login credentials or sensitive data. ";
            }

            // 3️⃣ Phishy links
            if (Regex.IsMatch(text, @"http[s]?:\/\/"))
            {
                flags++;
                reasons += "Contains suspicious links. ";
            }

            // 4️⃣ Financial bait
            if (text.Contains("win") || text.Contains("lottery") || text.Contains("prize"))
            {
                flags++;
                reasons += "Promising unrealistic rewards. ";
            }

            // Verdicts
            if (flags >= 3)
                return ("Likely Phishing", reasons);
            else if (flags == 1 || flags == 2)
                return ("Suspicious", reasons);
            else
                return ("Safe", "No major phishing patterns detected");
        }
    }
}
