using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;

namespace Lab11_OOAP
{
    public class JobParser
    {
        public string Url;
        public bool IsSuccess;
        public string ErrorMessage;
        public List<Vacancy> Vacancies = new List<Vacancy>();

        public void DownloadData()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
                    string html = client.GetStringAsync(Url).Result;
                    IsSuccess = true;

                    string cardPattern = @"<div[^>]*class=""[^""]*card[^""]*job-link[^""]*""[^>]*>(.*?)</div>\s*</div>";
                    MatchCollection cards = Regex.Matches(html, cardPattern, RegexOptions.Singleline);

                    foreach (Match card in cards)
                    {
                        string content = card.Groups[1].Value;
                        Vacancy v = new Vacancy();

                        //Посада
                        Match titleMatch = Regex.Match(content, @"<h2[^>]*>\s*<a[^>]*>(.*?)</a>", RegexOptions.Singleline);
                        if (titleMatch.Success)
                        {
                            v.Title = Clean(titleMatch.Groups[1].Value);
                        }
                        else
                        {
                            v.Title = "Не вказано";
                        }

                        //Зарплата
                        Match salaryMatch = Regex.Match(content, @"<span[^>]*class=""strong-600""[^>]*>([^<]*(?:грн|[$€])[^<]*)</span>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
                        if (salaryMatch.Success)
                        {
                            v.Salary = Clean(salaryMatch.Groups[1].Value);
                        }
                        else
                        {
                            v.Salary = "—";
                        }

                        //Компанія
                        Match companyMatch = Regex.Match(content, @"<span class=""mr-xs"">\s*<span class=""strong-600"">(.*?)</span>", RegexOptions.Singleline);
                        if (companyMatch.Success)
                        {
                            v.Company = Clean(companyMatch.Groups[1].Value);
                        }
                        else
                        {
                            v.Company = "Приватна особа";
                        }

                        //Локація
                        Match locMatch = Regex.Match(content, @"</ul>\s*<span class="""">(.*?)</span>", RegexOptions.Singleline);
                        if (locMatch.Success)
                        {
                            v.Location = Clean(locMatch.Groups[1].Value);
                            v.Location = v.Location.TrimEnd(',');
                        }
                        else
                        {
                            v.Location = "Місто не вказано";
                        }

                        Vacancies.Add(v);
                        if (Vacancies.Count >= 10)
                        {
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                IsSuccess = false;
            }
        }

        private string Clean(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return "";
            }

            string result = Regex.Replace(input, "<.*?>", string.Empty);
            result = result.Replace("&nbsp;", " ").Replace("&amp;", "&");
            return result.Trim();
        }
    }
}