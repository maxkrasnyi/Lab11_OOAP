using System;
using System.Windows.Forms;

namespace Lab11_OOAP
{
    public partial class Form1 : Form
    {
        private WebBrowser webBrowser1;

        public Form1()
        {
            InitializeComponent();

            webBrowser1 = new WebBrowser();
            webBrowser1.Dock = DockStyle.Fill;
            panelBrowser.Controls.Add(webBrowser1);
        }

        private void btnStartSearch_Click(object sender, EventArgs e)
        {
            btnStartSearch.Enabled = false;

            ParallelSearchManager searchManager = new ParallelSearchManager();

            searchManager.RunSearch();

            string finalReport = HtmlReportBuilder.BuildReport(searchManager);

            webBrowser1.DocumentText = finalReport;

            btnStartSearch.Enabled = true;
        }
    }
}