using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TicketApp.Data;

namespace TicketApp.UI
{
    public class Form1 : Form
    {
        private readonly ITicketRepository _repo = new TicketRepository();
        private string _selectedSeat = null;
        private bool _selectedIsVip = false;
        private decimal _calculatedPrice = 0;

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblRevenue;
        private Button btnOpenAdmin;
        private Button btnOpenReport;
        private Button btnOpenHourly;

        private Panel pnlLeft;
        private Label lblSelectEvent;
        private ComboBox cmbEvents;
        private Label lblStage;
        private FlowLayoutPanel flpSeats;

        private Panel pnlRight;
        private GroupBox grpBooking;
        private Label lblSelectedSeatInfo;
        private Label lblCustomer;
        private TextBox txtCustomerName;
        private Label lblPriceDisplay;
        private Button btnBuy;

        private Label lblSoldList;
        private DataGridView dgvTickets;
        private Button btnPrintTicket;
        private Button btnCancelTicket;

        private ReportForm _reportForm;
        private AdminForm _adminForm;
        private HourlyPaymentForm _hourlyForm;

        public Form1()
        {
            BuildUI();
            this.Load += Form1_Load;
            cmbEvents.SelectedIndexChanged += cmbEvents_SelectedIndexChanged;
            btnBuy.Click += btnBuy_Click;
            btnCancelTicket.Click += btnCancelTicket_Click;
            btnPrintTicket.Click += btnPrintTicket_Click;
            btnOpenAdmin.Click += btnOpenAdmin_Click;
            btnOpenReport.Click += btnOpenReport_Click;
            btnOpenHourly.Click += btnOpenHourly_Click;
        }

        private void BuildUI()
        {
            this.Text = "BakuEvent — Bilet Satışı Sistemi";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(15, 20, 38);

            // Header
            pnlHeader = new Panel
            {
                BackColor = Color.FromArgb(24, 30, 54),
                Dock = DockStyle.Top,
                Height = 76
            };

            lblHeaderTitle = new Label
            {
                Text = "BAKUEVENT — BİLET SATIŞI",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 12),
                AutoSize = true
            };

            lblRevenue = new Label
            {
                Text = "Ümumi Satış: 0.00 AZN",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 211, 153),
                Location = new Point(24, 42),
                AutoSize = true
            };

            btnOpenAdmin = CreateHeaderButton("Admin Panel", 570, Color.FromArgb(79, 70, 229));
            btnOpenReport = CreateHeaderButton("Hesabat", 740, Color.FromArgb(14, 165, 233));
            btnOpenHourly = CreateHeaderButton("Saata görə ödəniş", 900, Color.FromArgb(217, 119, 6));
            btnOpenHourly.Width = 165;

            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblRevenue);
            pnlHeader.Controls.Add(btnOpenAdmin);
            pnlHeader.Controls.Add(btnOpenReport);
            pnlHeader.Controls.Add(btnOpenHourly);

            // Left Panel (Seat Map)
            pnlLeft = new Panel
            {
                BackColor = Color.FromArgb(30, 39, 68),
                Location = new Point(22, 96),
                Size = new Size(470, 525)
            };

            lblSelectEvent = new Label
            {
                Text = "1. Tədbiri seçin:",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };

            cmbEvents = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(20, 44),
                Size = new Size(430, 28)
            };

            lblStage = new Label
            {
                Text = "=========== SƏHNƏ / EKRAN ===========",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(129, 140, 248),
                BackColor = Color.FromArgb(20, 25, 45),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 88),
                Size = new Size(430, 32)
            };

            flpSeats = new FlowLayoutPanel
            {
                Location = new Point(28, 134),
                Size = new Size(415, 325),
                BackColor = Color.FromArgb(24, 30, 54),
                Padding = new Padding(12)
            };

            pnlLeft.Controls.Add(lblSelectEvent);
            pnlLeft.Controls.Add(cmbEvents);
            pnlLeft.Controls.Add(lblStage);
            pnlLeft.Controls.Add(flpSeats);
            pnlLeft.Controls.Add(CreateLegendBox(35, 476, Color.FromArgb(51, 65, 85), "Standart"));
            pnlLeft.Controls.Add(CreateLegendBox(155, 476, Color.FromArgb(180, 120, 20), "VIP"));
            pnlLeft.Controls.Add(CreateLegendBox(245, 476, Color.FromArgb(79, 70, 229), "Seçilmiş"));
            pnlLeft.Controls.Add(CreateLegendBox(345, 476, Color.FromArgb(185, 28, 28), "Satılıb"));

            // Right Panel (Booking + Sold List)
            pnlRight = new Panel
            {
                BackColor = Color.FromArgb(30, 39, 68),
                Location = new Point(512, 96),
                Size = new Size(552, 525)
            };

            grpBooking = new GroupBox
            {
                Text = " 2. Bilet Rəsmiləşdirmə ",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(165, 180, 252),
                Location = new Point(18, 14),
                Size = new Size(516, 165)
            };

            lblSelectedSeatInfo = new Label
            {
                Text = "Seçilmiş yer: Yoxdur (Soldakı plandan yer seçin)",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.White,
                Location = new Point(16, 30),
                AutoSize = true
            };

            lblCustomer = new Label
            {
                Text = "Müştəri Adı Soyadı:",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.LightGray,
                Location = new Point(16, 64),
                AutoSize = true
            };

            txtCustomerName = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(160, 60),
                Size = new Size(335, 26)
            };

            lblPriceDisplay = new Label
            {
                Text = "Ödəniləcək məbləğ: 0.00 AZN",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(251, 191, 36),
                Location = new Point(16, 112),
                AutoSize = true
            };

            btnBuy = new Button
            {
                Text = "Bileti Sat və Çap Et",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(79, 70, 229),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(315, 104),
                Size = new Size(180, 40)
            };
            btnBuy.FlatAppearance.BorderSize = 0;

            grpBooking.Controls.Add(lblSelectedSeatInfo);
            grpBooking.Controls.Add(lblCustomer);
            grpBooking.Controls.Add(txtCustomerName);
            grpBooking.Controls.Add(lblPriceDisplay);
            grpBooking.Controls.Add(btnBuy);

            lblSoldList = new Label
            {
                Text = "Satılmış Biletlər Siyahısı:",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 192),
                AutoSize = true
            };

            dgvTickets = new DataGridView
            {
                Location = new Point(18, 220),
                Size = new Size(516, 240),
                BackgroundColor = Color.FromArgb(24, 30, 54),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            btnPrintTicket = new Button
            {
                Text = "Bilet Çapı / QR",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(18, 472),
                Size = new Size(195, 38)
            };
            btnPrintTicket.FlatAppearance.BorderSize = 0;

            btnCancelTicket = new Button
            {
                Text = "Seçilmiş Bileti Ləğv Et",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(324, 472),
                Size = new Size(210, 38)
            };
            btnCancelTicket.FlatAppearance.BorderSize = 0;

            pnlRight.Controls.Add(grpBooking);
            pnlRight.Controls.Add(lblSoldList);
            pnlRight.Controls.Add(dgvTickets);
            pnlRight.Controls.Add(btnPrintTicket);
            pnlRight.Controls.Add(btnCancelTicket);

            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlLeft);
            this.Controls.Add(pnlRight);
        }

        private Button CreateHeaderButton(string text, int x, Color backColor)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(x, 19),
                Size = new Size(155, 38)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private Panel CreateLegendBox(int x, int y, Color color, string text)
        {
            var wrapper = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(85, 22)
            };
            var sq = new Panel
            {
                BackColor = color,
                Location = new Point(0, 3),
                Size = new Size(15, 15)
            };
            var lbl = new Label
            {
                Text = text,
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(20, 2),
                AutoSize = true
            };
            wrapper.Controls.Add(sq);
            wrapper.Controls.Add(lbl);
            return wrapper;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                StyleDataGridView();
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verilənlər bazası xətası: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshAllData()
        {
            int selectedEventId = 0;
            if (cmbEvents.SelectedItem is EventItem current)
                selectedEventId = current.EventId;

            var events = _repo.GetEvents();
            cmbEvents.DataSource = null;
            cmbEvents.DataSource = events;
            cmbEvents.DisplayMember = "DisplayText";
            cmbEvents.ValueMember = "EventId";

            if (selectedEventId > 0)
            {
                var found = events.FirstOrDefault(ev => ev.EventId == selectedEventId);
                if (found != null)
                    cmbEvents.SelectedItem = found;
            }

            LoadTicketsGrid();
            BuildSeatMap();
        }

        private void StyleDataGridView()
        {
            dgvTickets.EnableHeadersVisualStyles = false;
            dgvTickets.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 95);
            dgvTickets.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTickets.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvTickets.ColumnHeadersHeight = 32;

            dgvTickets.DefaultCellStyle.BackColor = Color.FromArgb(24, 30, 54);
            dgvTickets.DefaultCellStyle.ForeColor = Color.White;
            dgvTickets.DefaultCellStyle.SelectionBackColor = Color.FromArgb(79, 70, 229);
            dgvTickets.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvTickets.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvTickets.RowTemplate.Height = 28;
        }

        private void cmbEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetSeatSelection();
            BuildSeatMap();
        }

        private void BuildSeatMap()
        {
            flpSeats.Controls.Clear();
            if (!(cmbEvents.SelectedItem is EventItem currentEvent)) return;

            List<string> occupied = _repo.GetOccupiedSeats(currentEvent.EventId);
            string[] rows = { "A", "B", "C", "D", "E" };

            for (int r = 0; r < rows.Length; r++)
            {
                bool isVipRow = r < 2;
                for (int col = 1; col <= 6; col++)
                {
                    string seatCode = $"{rows[r]}{col}";
                    bool isOccupied = occupied.Contains(seatCode);

                    Button btnSeat = new Button
                    {
                        Text = seatCode,
                        Size = new Size(56, 48),
                        Margin = new Padding(4),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                        Tag = isVipRow
                    };
                    btnSeat.FlatAppearance.BorderSize = 1;

                    if (isOccupied)
                    {
                        btnSeat.BackColor = Color.FromArgb(185, 28, 28);
                        btnSeat.ForeColor = Color.WhiteSmoke;
                        btnSeat.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
                        btnSeat.Enabled = false;
                    }
                    else if (isVipRow)
                    {
                        btnSeat.BackColor = Color.FromArgb(180, 120, 20);
                        btnSeat.ForeColor = Color.White;
                        btnSeat.FlatAppearance.BorderColor = Color.FromArgb(251, 191, 36);
                        btnSeat.Cursor = Cursors.Hand;
                        btnSeat.Click += SeatButton_Click;
                    }
                    else
                    {
                        btnSeat.BackColor = Color.FromArgb(51, 65, 85);
                        btnSeat.ForeColor = Color.White;
                        btnSeat.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
                        btnSeat.Cursor = Cursors.Hand;
                        btnSeat.Click += SeatButton_Click;
                    }

                    flpSeats.Controls.Add(btnSeat);
                }
            }
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button clickedBtn) || !(cmbEvents.SelectedItem is EventItem currentEvent)) return;

            foreach (Control ctrl in flpSeats.Controls)
            {
                if (ctrl is Button b && b.Enabled)
                {
                    bool vip = (bool)b.Tag;
                    b.BackColor = vip ? Color.FromArgb(180, 120, 20) : Color.FromArgb(51, 65, 85);
                }
            }

            clickedBtn.BackColor = Color.FromArgb(79, 70, 229);
            _selectedSeat = clickedBtn.Text;
            _selectedIsVip = (bool)clickedBtn.Tag;
            _calculatedPrice = _selectedIsVip ? Math.Round(currentEvent.BasePrice * 1.5m, 2) : currentEvent.BasePrice;

            string seatType = _selectedIsVip ? "VIP" : "Standart";
            lblSelectedSeatInfo.Text = $"Seçilmiş yer: {_selectedSeat} — {seatType}";
            lblPriceDisplay.Text = $"Ödəniləcək məbləğ: {_calculatedPrice:0.00} AZN";
        }

        private void ResetSeatSelection()
        {
            _selectedSeat = null;
            _selectedIsVip = false;
            _calculatedPrice = 0;
            lblSelectedSeatInfo.Text = "Seçilmiş yer: Yoxdur (Soldakı plandan yer seçin)";
            lblPriceDisplay.Text = "Ödəniləcək məbləğ: 0.00 AZN";
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            if (!(cmbEvents.SelectedItem is EventItem currentEvent))
            {
                MessageBox.Show("Zəhmət olmasa tədbir seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(_selectedSeat))
            {
                MessageBox.Show("Zəhmət olmasa zal planından boş yer seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Müştərinin adını və soyadını daxil edin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string ticketCode = "BK-" + new Random().Next(100000, 999999);
                var ticket = new Ticket
                {
                    EventId = currentEvent.EventId,
                    EventTitle = currentEvent.Title,
                    SeatNumber = _selectedSeat,
                    CustomerName = txtCustomerName.Text.Trim(),
                    IsVip = _selectedIsVip,
                    FinalPrice = _calculatedPrice,
                    PurchaseDate = DateTime.Now,
                    TicketCode = ticketCode
                };

                _repo.BuyTicket(ticket);

                txtCustomerName.Clear();
                ResetSeatSelection();
                BuildSeatMap();
                LoadTicketsGrid();

                // Yeni bilet ucun QR kodlu cap penceresini ac
                using (var printForm = new TicketPrintForm(ticket, currentEvent.Venue, currentEvent.EventDate))
                {
                    printForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış zamanı xəta: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTicketsGrid()
        {
            var tickets = _repo.GetAllTickets();
            dgvTickets.DataSource = null;
            dgvTickets.DataSource = tickets;

            if (dgvTickets.Columns["TicketId"] != null) dgvTickets.Columns["TicketId"].Visible = false;
            if (dgvTickets.Columns["EventId"] != null) dgvTickets.Columns["EventId"].Visible = false;
            if (dgvTickets.Columns["PurchaseDate"] != null) dgvTickets.Columns["PurchaseDate"].Visible = false;

            if (dgvTickets.Columns["EventTitle"] != null) dgvTickets.Columns["EventTitle"].HeaderText = "Tədbir";
            if (dgvTickets.Columns["SeatNumber"] != null) dgvTickets.Columns["SeatNumber"].HeaderText = "Yer";
            if (dgvTickets.Columns["CustomerName"] != null) dgvTickets.Columns["CustomerName"].HeaderText = "Müştəri";
            if (dgvTickets.Columns["IsVip"] != null) dgvTickets.Columns["IsVip"].HeaderText = "VIP";
            if (dgvTickets.Columns["FinalPrice"] != null) dgvTickets.Columns["FinalPrice"].HeaderText = "Qiymət";
            if (dgvTickets.Columns["TicketCode"] != null) dgvTickets.Columns["TicketCode"].HeaderText = "Bilet Kodu";

            decimal totalRevenue = tickets.Sum(t => t.FinalPrice);
            lblRevenue.Text = $"Ümumi Satış: {totalRevenue:0.00} AZN";
        }

        private void btnPrintTicket_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null || !(dgvTickets.CurrentRow.DataBoundItem is Ticket selectedTicket))
            {
                MessageBox.Show("Çap etmək üçün siyahıdan bilet seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ev = _repo.GetEvents().FirstOrDefault(x => x.EventId == selectedTicket.EventId);
            string venue = ev != null ? ev.Venue : "BakuEvent Məkanı";
            DateTime evDate = ev != null ? ev.EventDate : selectedTicket.PurchaseDate;

            using (var printForm = new TicketPrintForm(selectedTicket, venue, evDate))
            {
                printForm.ShowDialog(this);
            }
        }

        private void btnCancelTicket_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow == null || !(dgvTickets.CurrentRow.DataBoundItem is Ticket selectedTicket))
            {
                MessageBox.Show("Ləğv etmək üçün siyahıdan bilet seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"{selectedTicket.CustomerName} adına olan {selectedTicket.SeatNumber} yerli bileti ləğv etmək istəyirsiniz?",
                                          "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _repo.CancelTicket(selectedTicket.TicketId);
                MessageBox.Show("Bilet ləğv olundu və yer yenidən satışa açıldı!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BuildSeatMap();
                LoadTicketsGrid();
            }
        }

        private void btnOpenAdmin_Click(object sender, EventArgs e)
        {
            if (_adminForm == null || _adminForm.IsDisposed)
            {
                _adminForm = new AdminForm(_repo);
                // Admin panelində tədbir əlavə olunub/silinib bağlananda Form1-i yeniləmək üçün:
                _adminForm.FormClosed += (s, args) => RefreshAllData();
                _adminForm.Show();
            }
            else
            {
                _adminForm.BringToFront();
                _adminForm.Focus();
            }
        }

        private void btnOpenHourly_Click(object sender, EventArgs e)
        {
            if (_hourlyForm == null || _hourlyForm.IsDisposed)
            {
                _hourlyForm = new HourlyPaymentForm(_repo);
                _hourlyForm.Show();
            }
            else
            {
                _hourlyForm.BringToFront();
                _hourlyForm.Focus();
            }
        }

        private void btnOpenReport_Click(object sender, EventArgs e)
        {
            if (_reportForm == null || _reportForm.IsDisposed)
            {
                _reportForm = new ReportForm(_repo);
                _reportForm.Show();
            }
            else
            {
                _reportForm.BringToFront();
                _reportForm.Focus();
            }
        }

    }
}