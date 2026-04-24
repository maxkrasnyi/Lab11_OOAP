using System.Threading.Tasks;

namespace Lab11_OOAP
{
    public class ParallelSearchManager
    {
        public JobParser ItParser;
        public JobParser MarketingParser;
        public JobParser AnalyticsParser;
        public JobParser DesignParser;

        public void RunSearch()
        {
            ItParser = new JobParser();
            ItParser.Url = "https://work.ua/jobs-it/";

            MarketingParser = new JobParser();
            MarketingParser.Url = "https://work.ua/jobs-marketing/";

            AnalyticsParser = new JobParser();
            AnalyticsParser.Url = "https://work.ua/jobs-data+analyst/";

            DesignParser = new JobParser();
            DesignParser.Url = "https://work.ua/jobs-design/";

            Parallel.Invoke(
                ItParser.DownloadData,
                MarketingParser.DownloadData,
                AnalyticsParser.DownloadData,
                DesignParser.DownloadData
            );
        }
    }
}