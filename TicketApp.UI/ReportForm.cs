using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TicketApp.Data;

namespace TicketApp.UI
{
    public class ReportForm : Form
    {
        private readonly ITicketRepository _repo;
        private DataGridView dgvReport;
        private Label lblTotalTickets;
        private Label lblTotalRevenue;
        private Button btnRefresh;

        public ReportForm(ITicketRepository repo)
        {
            _repo = repo;
            BuildUI();
            LoadReport();
        }

        private void BuildUI()
        {
            this.Text = "Hesabat Vərəqi — Tədbirlər üzrə Satış və Gəlir";
            this.Size = new Size(920, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(15, 20, 38);

            var lblHeader = new Label
            {
                Text = "HESABAT VƏRƏQİ — HƏR TƏDBİR ÜZRƏ SATIŞ VƏ GƏLİR",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(24, 18),
                AutoSize = true
            };

            var pnlStats = new Panel
            {
                BackColor = Color.FromArgb(30, 39, 68),
                Location = new Point(24, 58),
                Size = new Size(856, 66)
            };

            lblTotalTickets = new Label
            {
                Text = "Ümumi Satılmış Bilet: 0 ədəd",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(129, 140, 248),
                Location = new Point(22, 20),
                AutoSize = true
            };

            lblTotalRevenue = new Label
            {
                Text = "Ümumi Gəlir: 0.00 AZN",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 211, 153),
                Location = new Point(360, 20),
                AutoSize = true
            };

            btnRefresh = new Button
            {
                Text = "Yenilə",
                BackColor = Color.FromArgb(14, 165, 233),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(710, 15),
                Size = new Size(125, 36),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadReport();

            pnlStats.Controls.Add(lblTotalTickets);
            pnlStats.Controls.Add(lblTotalRevenue);
            pnlStats.Controls.Add(btnRefresh);

            dgvReport = new DataGridView
            {
                Location = new Point(24, 142),
                Size = new Size(856, 315),
                BackgroundColor = Color.FromArgb(24, 30, 54),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 95);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvReport.ColumnHeadersHeight = 34;
            dgvReport.DefaultCellStyle.BackColor = Color.FromArgb(24, 30, 54);
            dgvReport.DefaultCellStyle.ForeColor = Color.White;
            dgvReport.DefaultCellStyle.SelectionBackColor = Color.FromArgb(79, 70, 229);
            dgvReport.RowTemplate.Height = 30;

            this.Controls.Add(lblHeader);
            this.Controls.Add(pnlStats);
            this.Controls.Add(dgvReport);
        }

        private void LoadReport()
        {
            var data = _repo.GetEventReports();
            dgvReport.DataSource = null;
            dgvReport.DataSource = data;

            if (dgvReport.Columns["EventId"] != null) dgvReport.Columns["EventId"].Visible = false;
            if (dgvReport.Columns["Title"] != null) dgvReport.Columns["Title"].HeaderText = "Tədbir";
            if (dgvReport.Columns["Venue"] != null) dgvReport.Columns["Venue"].HeaderText = "Məkan";
            if (dgvReport.Columns["EventDate"] != null) dgvReport.Columns["EventDate"].HeaderText = "Tarix / Saat";
            if (dgvReport.Columns["BasePrice"] != null) dgvReport.Columns["BasePrice"].HeaderText = "Baza Qiymət";
            if (dgvReport.Columns["SoldTickets"] != null) dgvReport.Columns["SoldTickets"].HeaderText = "Satılmış Bilet (əd.)";
            if (dgvReport.Columns["TotalRevenue"] != null) dgvReport.Columns["TotalRevenue"].HeaderText = "Gəlir (AZN)";

            lblTotalTickets.Text = $"Ümumi Satılmış Bilet: {data.Sum(x => x.SoldTickets)} ədəd";
            lblTotalRevenue.Text = $"Ümumi Gəlir: {data.Sum(x => x.TotalRevenue):0.00} AZN";
        }
    }
}
