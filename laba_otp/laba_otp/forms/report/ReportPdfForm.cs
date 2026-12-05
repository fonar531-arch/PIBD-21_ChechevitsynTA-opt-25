using Microsoft.Extensions.Logging;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace otp_lab_25
{
    public class ReportPdfForm : Form
    {
        private readonly ReportPdf _report;
        private readonly ILogger<ReportPdfForm> _log;
        private DateTimePicker _date = null!;

        public ReportPdfForm(ReportPdf report, ILogger<ReportPdfForm> log)
        {
            _report = report; _log = log;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Отчет: диаграмма (PDF)";
            Width = 420; Height = 200;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;

            Controls.Add(new Label { Text = "Дата продаж:", Location = new Point(20, 25), AutoSize = true });
            _date = new DateTimePicker
            {
                Location = new Point(160, 22),
                Width = 180,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.UtcNow
            };
            Controls.Add(_date);

            var btn = new Button
            {
                Text = "Сформировать",
                Location = new Point(20, 80),
                Width = 200,
                Height = 40
            };
            btn.Click += OnGenerate;
            Controls.Add(btn);
        }

        private void OnGenerate(object? s, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                FileName = $"Диаграмма_{_date.Value:yyyyMMdd}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _report.Build(sfd.FileName, _date.Value.Date.ToUniversalTime());
                MessageBox.Show("Отчет сформирован.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Ошибка PDF-отчета");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}