namespace Lab11_OOAP
{
    public class HtmlReportBuilder
    {
        public static string BuildReport(ParallelSearchManager manager)
        {
            string html = "<html><head><style>";
            html += "body { font-family: 'Segoe UI', Arial; background: #f4f7f6; padding: 20px; }";
            html += "h1 { color: #2c3e50; text-align: center; }";
            html += ".category-title { background: #3498db; color: white; padding: 10px; margin-top: 30px; border-radius: 5px; }";
            html += "table { width: 100%; border-collapse: collapse; background: white; margin-bottom: 20px; box-shadow: 0 2px 5px rgba(0,0,0,0.1); }";
            html += "th { background: #ecf0f1; color: #2c3e50; text-align: left; padding: 12px; border-bottom: 2px solid #3498db; }";
            html += "td { padding: 10px; border-bottom: 1px solid #eee; font-size: 14px; }";
            html += "tr:hover { background: #f9f9f9; }";
            html += ".salary { color: #27ae60; font-weight: bold; }";
            html += ".location { color: #7f8c8d; font-style: italic; }";
            html += "</style></head><body>";

            html += "<h1>Паралельний пошук вакансій</h1>";

            html += GenerateTable("IT", manager.ItParser);
            html += GenerateTable("Маркетинг", manager.MarketingParser);
            html += GenerateTable("Аналітика даних", manager.AnalyticsParser);
            html += GenerateTable("Дизайн", manager.DesignParser);

            html += "</body></html>";
            return html;
        }

        private static string GenerateTable(string title, JobParser p)
        {
            string res = "<div class='category-title'>Рубрика: " + title + "</div>";

            if (p.IsSuccess == false)
            {
                return res + "<p style='color:red;'>Помилка: " + p.ErrorMessage + "</p>";
            }

            res += "<table><tr><th>Посада</th><th>Компанія</th><th>Зарплата</th><th>Локація</th></tr>";

            foreach (Vacancy v in p.Vacancies)
            {
                res += "<tr>";
                res += "<td><b>" + v.Title + "</b></td>";
                res += "<td>" + v.Company + "</td>";
                res += "<td class='salary'>" + v.Salary + "</td>";
                res += "<td class='location'>" + v.Location + "</td>";
                res += "</tr>";
            }
            res += "</table>";

            return res;
        }
    }
}