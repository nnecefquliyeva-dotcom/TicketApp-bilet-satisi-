using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TicketApp.Data;

namespace TicketApp.UI
{
    public class HourlyPaymentForm : Form
    {
        private readonly ITicketRepository _repo;
        private ComboBox cmbEvents;
        private ComboBox cmbHour;
        private CheckBox chkVip;
        private Label lblResult;
        private DataGridView dgvSchedule;

        public HourlyPaymentForm(ITicketRepository repo)
        {
            _repo = repo;
            BuildUI();
            LoadEvents();
        }

        private void BuildUI()
        {
            this.Text = "Saata Görə Ödəniş Vərəqi (Dinamik Tariflər)";
            this.Size = new Size(800, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(15, 20, 38);

            var lblHeader = new Label
            {
                Text = "SAATA GÖRƏ ÖDƏNİŞ VƏRƏQİ",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(24, 18),
                AutoSize = true
            };

            var grpCalc = new GroupBox
            {
                Text = " Dinamik Qiymət Hesablayıcı ",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(251, 191, 36),
                Location = new Point(24, 58),
                Size = new Size(736, 115)
            };

            var lblEv = new Label { Text = "Tədbir:", ForeColor = Color.LightGray, Location = new Point(18, 34), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            cmbEvents = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(80, 30), Size = new Size(340, 26), Font = new Font("Segoe UI", 9.5F) };
            cmbEvents.SelectedIndexChanged += (s, e) => Recalculate();

            var lblHour = new Label { Text = "Saat:", ForeColor = Color.LightGray, Location = new Point(440, 34), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            cmbHour = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(485, 30),
                Size = new Size(78, 26),
                Font = new Font("Segoe UI", 9.5F)
            };
            for (int i = 0; i < 24; i++)
            {
                cmbHour.Items.Add($"{i:00}:00");
            }
            cmbHour.SelectedIndex = 19; // Default: 19:00
            cmbHour.SelectedIndexChanged += (s, e) => Recalculate();

            chkVip = new CheckBox { Text = "VIP yer (1.5x)", ForeColor = Color.White, Location = new Point(575, 32), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            chkVip.CheckedChanged += (s, e) => Recalculate();

            lblResult = new Label
            {
                Text = "Hesablanmış ödəniş: 0.00 AZN",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 211, 153),
                Location = new Point(18, 72),
                AutoSize = true
            };

            grpCalc.Controls.AddRange(new Control[] { lblEv, cmbEvents, lblHour, cmbHour, chkVip, lblResult });

            dgvSchedule = new DataGridView
            {
                Location = new Point(24, 190),
                Size = new Size(736, 270),
                BackgroundColor = Color.FromArgb(24, 30, 54),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            dgvSchedule.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 95);
            dgvSchedule.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSchedule.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvSchedule.DefaultCellStyle.BackColor = Color.FromArgb(24, 30, 54);
            dgvSchedule.DefaultCellStyle.ForeColor = Color.White;
            dgvSchedule.RowTemplate.Height = 28;

            this.Controls.Add(lblHeader);
            this.Controls.Add(grpCalc);
            this.Controls.Add(dgvSchedule);
        }

        private void LoadEvents()
        {
            cmbEvents.DataSource = _repo.GetEvents();
            cmbEvents.DisplayMember = "DisplayText";
            cmbEvents.ValueMember = "EventId";
            Recalculate();
        }

        private decimal GetHourMultiplier(int hour, out string zoneName)
        {
            if (hour >= 9 && hour < 14)
            {
                zoneName = "Səhər / Gündüz (20% endirim)";
                return 0.8m;
            }
            if (hour >= 14 && hour < 18)
            {
                zoneName = "Standart Günorta Tarifi";
                return 1.0m;
            }
            if (hour >= 18 && hour < 22)
            {
                zoneName = "Axşam Pik Saat (+20%)";
                return 1.2m;
            }
            zoneName = "Gecə Seansı (+10%)";
            return 1.1m;
        }

        private void Recalculate()
        {
            if (!(cmbEvents.SelectedItem is EventItem ev)) return;

            int hour = cmbHour.SelectedIndex >= 0 ? cmbHour.SelectedIndex : 0;
            decimal hourMult = GetHourMultiplier(hour, out string zone);
            decimal vipMult = chkVip.Checked ? 1.5m : 1.0m;
            decimal finalPrice = Math.Round(ev.BasePrice * hourMult * vipMult, 2);

            lblResult.Text = $"Hesablanmış ödəniş ({zone}): {finalPrice:0.00} AZN";

            var rows = new List<HourlyTariffRow>
            {
                new HourlyTariffRow { TimeRange = "09:00 - 13:59", Tariff = "Səhər / Gündüz (0.8x)", StandardPrice = $"{ev.BasePrice * 0.8m:0.00} AZN", VipPrice = $"{ev.BasePrice * 0.8m * 1.5m:0.00} AZN" },
                new HourlyTariffRow { TimeRange = "14:00 - 17:59", Tariff = "Standart Günorta (1.0x)", StandardPrice = $"{ev.BasePrice:0.00} AZN", VipPrice = $"{ev.BasePrice * 1.5m:0.00} AZN" },
                new HourlyTariffRow { TimeRange = "18:00 - 21:59", Tariff = "Axşam Pik Saat (1.2x)", StandardPrice = $"{ev.BasePrice * 1.2m:0.00} AZN", VipPrice = $"{ev.BasePrice * 1.2m * 1.5m:0.00} AZN" },
                new HourlyTariffRow { TimeRange = "22:00 - 08:59", Tariff = "Gecə Seansı (1.1x)", StandardPrice = $"{ev.BasePrice * 1.1m:0.00} AZN", VipPrice = $"{ev.BasePrice * 1.1m * 1.5m:0.00} AZN" }
            };

            dgvSchedule.DataSource = null;
            dgvSchedule.DataSource = rows;
            if (dgvSchedule.Columns["TimeRange"] != null) dgvSchedule.Columns["TimeRange"].HeaderText = "Saat Aralığı";
            if (dgvSchedule.Columns["Tariff"] != null) dgvSchedule.Columns["Tariff"].HeaderText = "Tarif";
            if (dgvSchedule.Columns["StandardPrice"] != null) dgvSchedule.Columns["StandardPrice"].HeaderText = "Standart Qiymət";
            if (dgvSchedule.Columns["VipPrice"] != null) dgvSchedule.Columns["VipPrice"].HeaderText = "VIP Qiymət";
        }

        private class HourlyTariffRow
        {
            public string TimeRange { get; set; }
            public string Tariff { get; set; }
            public string StandardPrice { get; set; }
            public string VipPrice { get; set; }
        }
    }
}
