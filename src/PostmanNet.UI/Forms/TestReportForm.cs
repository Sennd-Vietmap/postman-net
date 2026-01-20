using PostmanNet.Core.Models;

namespace PostmanNet.UI.Forms;

public class TestReportForm : Form
{
    private readonly TestRunReport _report;
    
    public TestReportForm(TestRunReport report)
    {
        _report = report;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = $"Test Report - {_report.CollectionName}";
        Size = new Size(1000, 700);
        StartPosition = FormStartPosition.CenterParent;

        var mainScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };
        
        var title = new Label { 
            Text = "Collection Run Summary", 
            Font = new Font(FontFamily.GenericSansSerif, 18, FontStyle.Bold), 
            AutoSize = true,
            Location = new Point(20, 20)
        };
        
        var summaryText = $"Collection: {_report.CollectionName}\n" +
                          $"Ran at: {_report.StartedAt.ToLocalTime()}\n" +
                          $"Duration: {_report.Duration.TotalSeconds:F2} seconds\n\n" +
                          $"Total Requests: {_report.Results.Count}\n" +
                          $"Total Tests: {_report.TotalTests}\n" +
                          $"Passed Tests: {_report.PassedTests}\n" +
                          $"Failed Tests: {_report.FailedTests}";
        
        var summaryLabel = new Label {
            Text = summaryText,
            Font = new Font(FontFamily.GenericSansSerif, 10),
            AutoSize = true,
            Location = new Point(20, 60),
            BackColor = _report.FailedTests == 0 ? Color.Honeydew : Color.MistyRose,
            Padding = new Padding(10),
            BorderStyle = BorderStyle.FixedSingle
        };

        var resultsLabel = new Label {
            Text = "All Results",
            Font = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 240)
        };

        var lastY = 270;
        foreach (var res in _report.Results)
        {
            var resPanel = new Panel { 
                Location = new Point(20, lastY), 
                Width = 920, 
                Height = 80 + (res.TestResults.Count * 25),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = res.Success ? Color.White : Color.FromArgb(255, 245, 245)
            };

            var nameLabel = new Label { 
                Text = $"{res.Method} {res.Name} - {res.StatusCode} ({res.ResponseTime} ms)", 
                Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true,
                ForeColor = res.Success ? Color.DarkGreen : Color.DarkRed
            };
            resPanel.Controls.Add(nameLabel);

            var urlLabel = new Label { 
                Text = res.Url, 
                Font = new Font(FontFamily.GenericSansSerif, 8, FontStyle.Italic),
                Location = new Point(10, 30),
                AutoSize = true,
                ForeColor = Color.Gray
            };
            resPanel.Controls.Add(urlLabel);

            int ty = 55;
            foreach (var test in res.TestResults)
            {
                var testIcon = new Label { 
                    Text = test.Passed ? "✓" : "✗", 
                    ForeColor = test.Passed ? Color.Green : Color.Red,
                    Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                    Location = new Point(30, ty),
                    Width = 20
                };
                var testLabel = new Label { 
                    Text = test.Name + (test.Passed ? "" : $" - {test.ErrorMessage}"), 
                    Location = new Point(55, ty),
                    AutoSize = true
                };
                resPanel.Controls.Add(testIcon);
                resPanel.Controls.Add(testLabel);
                ty += 25;
            }

            mainScroll.Controls.Add(resPanel);
            lastY += resPanel.Height + 10;
        }

        mainScroll.Controls.Add(title);
        mainScroll.Controls.Add(summaryLabel);
        mainScroll.Controls.Add(resultsLabel);

        Controls.Add(mainScroll);
    }
}
