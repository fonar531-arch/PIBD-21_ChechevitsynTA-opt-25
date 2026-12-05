using Microsoft.Extensions.Logging;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace otp_lab_25
{
    public class ReportWordForm : Form
    {
        private readonly ReportWord _report;
        private readonly ILogger<ReportWordForm> _log;
        private CheckBox _cbCats = null!, _cbSups = null!, _cbProds = null!;

        public ReportWordForm(ReportWord report, ILogger<ReportWordForm> log)
        {
            _report = report; _log = log;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Отчет: справочники (Word)";
            Width = 480; Height = 280;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;

            var lbl = new Label
            {
                Text = "Выберите справочники для выгрузки:",
                Location = new Point(20, 20),
                AutoSize = true
            };
            _cbCats = new CheckBox { Text = "Категории", Location = new Point(20, 55), Checked = true, AutoSize = true };
            _cbSups = new CheckBox { Text = "Поставщики", Location = new Point(20, 85), Checked = true, AutoSize = true };
            _cbProds = new CheckBox { Text = "Товары", Location = new Point(20, 115), Checked = true, AutoSize = true };

            var btn = new Button
            {
                Text = "Сформировать",
                Location = new Point(20, 165),
                Width = 200,
                Height = 40
            };
            btn.Click += OnGenerate;

            Controls.AddRange(new Control[] { lbl, _cbCats, _cbSups, _cbProds, btn });
        }

        private void InitializeComponent()
        {

        }

        private void OnGenerate(object? s, EventArgs e)
        {
            if (!_cbCats.Checked && !_cbSups.Checked && !_cbProds.Checked)
            {
                MessageBox.Show("Выберите хотя бы один справочник.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Word (*.docx)|*.docx",
                DefaultExt = "docx",
                FileName = $"Справочники_{DateTime.Now:yyyyMMdd_HHmm}.docx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _report.Build(sfd.FileName, _cbCats.Checked, _cbSups.Checked, _cbProds.Checked);
                MessageBox.Show("Отчет сформирован.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Ошибка Word-отчета");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}