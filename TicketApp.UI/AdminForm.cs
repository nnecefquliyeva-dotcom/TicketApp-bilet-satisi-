using System;
using System.Drawing;
using System.Windows.Forms;
using TicketApp.Data;

namespace TicketApp.UI
{
    public class AdminForm : Form
    {
        private readonly ITicketRepository _repo;
        private TextBox txtTitle;
        private TextBox txtVenue;
        private DateTimePicker dtpDate;
        private TextBox txtPrice;
        private Button btnAddEvent;
        private Button btnDeleteEvent;
        private DataGridView dgvEvents;

        public AdminForm(ITicketRepository repo)
        {
            _repo = repo;
            BuildUI();
            LoadEvents();
        }

        private void BuildUI()
        {
            this.Text = "Admin Paneli — Tədbir Qeydiyyatı və İdarəetmə";
            this.Size = new Size(880, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(15, 20, 38);

            var lblHeader = new Label
            {
                Text = "ADMIN PANELİ — YENİ TƏDBİR QEYDİYYATI",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(24, 18),
                AutoSize = true
            };

            var grpNew = new GroupBox
            {
                Text = " Yeni Tədbir Əlavə Et ",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(165, 180, 252),
                Location = new Point(24, 58),
                Size = new Size(816, 150)
            };

            var lblTitle = new Label { Text = "Tədbir adı:", ForeColor = Color.LightGray, Location = new Point(20, 35), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtTitle = new TextBox { Location = new Point(115, 32), Size = new Size(270, 26), Font = new Font("Segoe UI", 9.5F) };

            var lblVenue = new Label { Text = "Məkan:", ForeColor = Color.LightGray, Location = new Point(415, 35), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtVenue = new TextBox { Location = new Point(505, 32), Size = new Size(285, 26), Font = new Font("Segoe UI", 9.5F) };

            var lblDate = new Label { Text = "Tarix / Saat:", ForeColor = Color.LightGray, Location = new Point(20, 82), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            dtpDate = new DateTimePicker
            {
                Location = new Point(115, 79),
                Size = new Size(270, 26),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Font = new Font("Segoe UI", 9.5F)
            };

            var lblPrice = new Label { Text = "Baza Qiymət:", ForeColor = Color.LightGray, Location = new Point(415, 82), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtPrice = new TextBox { Location = new Point(505, 79), Size = new Size(125, 26), Font = new Font("Segoe UI", 9.5F) };

            btnAddEvent = new Button
            {
                Text = "+ Tədbir Əlavə Et",
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(645, 74),
                Size = new Size(145, 36),
                Cursor = Cursors.Hand
            };
            btnAddEvent.FlatAppearance.BorderSize = 0;
            btnAddEvent.Click += BtnAddEvent_Click;

            grpNew.Controls.AddRange(new Control[] { lblTitle, txtTitle, lblVenue, txtVenue, lblDate, dtpDate, lblPrice, txtPrice, btnAddEvent });

            dgvEvents = new DataGridView
            {
                Location = new Point(24, 226),
                Size = new Size(816, 235),
                BackgroundColor = Color.FromArgb(24, 30, 54),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            dgvEvents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 95);
            dgvEvents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEvents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvEvents.DefaultCellStyle.BackColor = Color.FromArgb(24, 30, 54);
            dgvEvents.DefaultCellStyle.ForeColor = Color.White;
            dgvEvents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(79, 70, 229);

            btnDeleteEvent = new Button
            {
                Text = "Seçilmiş Tədbiri Sil",
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(630, 472),
                Size = new Size(210, 36),
                Cursor = Cursors.Hand
            };
            btnDeleteEvent.FlatAppearance.BorderSize = 0;
            btnDeleteEvent.Click += BtnDeleteEvent_Click;

            this.Controls.Add(lblHeader);
            this.Controls.Add(grpNew);
            this.Controls.Add(dgvEvents);
            this.Controls.Add(btnDeleteEvent);
        }

        private void LoadEvents()
        {
            var list = _repo.GetEvents();
            dgvEvents.DataSource = null;
            dgvEvents.DataSource = list;

            if (dgvEvents.Columns["DisplayText"] != null) dgvEvents.Columns["DisplayText"].Visible = false;
            if (dgvEvents.Columns["EventId"] != null) dgvEvents.Columns["EventId"].HeaderText = "ID";
            if (dgvEvents.Columns["Title"] != null) dgvEvents.Columns["Title"].HeaderText = "Tədbir Adı";
            if (dgvEvents.Columns["Venue"] != null) dgvEvents.Columns["Venue"].HeaderText = "Məkan";
            if (dgvEvents.Columns["EventDate"] != null) dgvEvents.Columns["EventDate"].HeaderText = "Tarix / Saat";
            if (dgvEvents.Columns["BasePrice"] != null) dgvEvents.Columns["BasePrice"].HeaderText = "Baza Qiymət (AZN)";
        }

        private void BtnAddEvent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtVenue.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Bütün xanaları doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Baza qiyməti 0-dan böyük düzgün ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ev = new EventItem
            {
                Title = txtTitle.Text.Trim(),
                Venue = txtVenue.Text.Trim(),
                EventDate = dtpDate.Value,
                BasePrice = price
            };

            _repo.AddEvent(ev);
            MessageBox.Show("Yeni tədbir uğurla qeydiyyata alındı!", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtTitle.Clear();
            txtVenue.Clear();
            txtPrice.Clear();
            LoadEvents();
        }

        private void BtnDeleteEvent_Click(object sender, EventArgs e)
        {
            if (dgvEvents.CurrentRow == null || !(dgvEvents.CurrentRow.DataBoundItem is EventItem ev))
            {
                MessageBox.Show("Silmək üçün siyahıdan tədbir seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = MessageBox.Show($"'{ev.Title}' tədbirini və ona aid biletləri silmək istədiyinizə əminsiniz?",
                                      "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _repo.DeleteEvent(ev.EventId);
                MessageBox.Show("Tədbir silindi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEvents();
            }
        }
    }
}
