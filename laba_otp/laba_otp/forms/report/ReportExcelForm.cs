using Microsoft.Extensions.Logging;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace otp_lab_25
{
    public class ReportExcelForm : Form
    {
        private readonly ReportExcel _report;
        private readonly IProductRepository _productRepo;
        private readonly ILogger<ReportExcelForm> _log;
        private ComboBox _cb = null!;
        private DateTimePicker _from = null!, _to = null!;

        public ReportExcelForm(ReportExcel report, IProductRepository productRepo, ILogger<ReportExcelForm> log)
        {
            _report = report; _productRepo = productRepo; _log = log;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Отчет: операции по товару (Excel)";
            Width = 520; Height = 300;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;

            Controls.Add(new Label { Text = "Товар:", Location = new Point(20, 25), AutoSize = true });
            _cb = new ComboBox
            {
                Location = new Point(160, 22),
                Width = 320,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cb.DataSource = _productRepo.GetAll().OrderBy(p => p.Name).ToList();
            _cb.DisplayMember = "Name";
            _cb.ValueMember = "Id";
            Controls.Add(_cb);

            Controls.Add(new Label { Text = "С даты:", Location = new Point(20, 70), AutoSize = true });
            _from = new DateTimePicker
            {
                Location = new Point(160, 67),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.UtcNow.AddMonths(-1)
            };
            Controls.Add(_from);

            Controls.Add(new Label { Text = "По дату:", Location = new Point(20, 110), AutoSize = true });
            _to = new DateTimePicker
            {
                Location = new Point(160, 107),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.UtcNow
            };
            Controls.Add(_to);

            var btn = new Button
            {
                Text = "Сформировать",
                Location = new Point(20, 165),
                Width = 200,
                Height = 40
            };
            btn.Click += OnGenerate;
            Controls.Add(btn);
        }

        private void OnGenerate(object? s, EventArgs e)
        {
            if (_cb.SelectedItem is not Product product)
            {
                MessageBox.Show("Выберите товар.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_from.Value.Date.ToUniversalTime() > _to.Value.Date.ToUniversalTime())
            {
                MessageBox.Show("Начальная дата больше конечной.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                FileName = $"Операции_{product.Name}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _report.Build(sfd.FileName, product.Id, _from.Value.Date.ToUniversalTime(), _to.Value.Date.ToUniversalTime().AddDays(1).AddSeconds(-1));
                MessageBox.Show("Отчет сформирован.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Ошибка Excel-отчета");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}