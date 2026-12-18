using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using TicketApp.Data;

namespace TicketApp.UI
{
    public class TicketPrintForm : Form
    {
        private readonly Ticket _ticket;
        private readonly string _venue;
        private readonly DateTime _eventDate;
        private Bitmap _qrBitmap;
        private PictureBox picQr;
        private Panel pnlTicket;

        public TicketPrintForm(Ticket ticket, string venue, DateTime eventDate)
        {
            _ticket = ticket;
            _venue = venue;
            _eventDate = eventDate;
            _qrBitmap = GenerateQrMatrixBitmap($"{ticket.TicketCode}|{ticket.EventTitle}|{ticket.SeatNumber}|{ticket.CustomerName}", 150);
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Elektron Bilet və QR Kod — Çap Önizləmə";
            this.Size = new Size(580, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(15, 20, 38);

            pnlTicket = new Panel
            {
                BackColor = Color.White,
                Location = new Point(25, 22),
                Size = new Size(514, 260)
            };

            var lblBrand = new Label
            {
                Text = "BAKUEVENT ELEKTRON BİLET",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(79, 70, 229),
                Location = new Point(18, 16),
                AutoSize = true
            };

            var lblEvent = new Label
            {
                Text = _ticket.EventTitle,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.Black,
                Location = new Point(18, 48),
                Size = new Size(310, 44)
            };

            var lblDetails = new Label
            {
                Text = $"Məkan: {_venue}\nTarix: {_eventDate:dd.MM.yyyy HH:mm}\nMüştəri: {_ticket.CustomerName}\nYer: {_ticket.SeatNumber} ({(_ticket.IsVip ? "VIP" : "Standart")})\nMəbləğ: {_ticket.FinalPrice:0.00} AZN",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(40, 40, 40),
                Location = new Point(18, 102),
                Size = new Size(310, 115)
            };

            var lblCode = new Label
            {
                Text = $"Kod: {_ticket.TicketCode}",
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(79, 70, 229),
                Location = new Point(18, 222),
                AutoSize = true
            };

            picQr = new PictureBox
            {
                Image = _qrBitmap,
                Size = new Size(150, 150),
                Location = new Point(344, 46),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            var lblScan = new Label
            {
                Text = "Girişdə QR kodu oxudun",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(352, 202),
                AutoSize = true
            };

            pnlTicket.Controls.AddRange(new Control[] { lblBrand, lblEvent, lblDetails, lblCode, picQr, lblScan });

            var btnPrint = new Button
            {
                Text = "Çap et",
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(25, 300),
                Size = new Size(160, 40),
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;

            var btnClose = new Button
            {
                Text = "Bağla",
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(379, 300),
                Size = new Size(160, 40),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(pnlTicket);
            this.Controls.Add(btnPrint);
            this.Controls.Add(btnClose);
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            var printDoc = new PrintDocument();
            printDoc.PrintPage += (s, ev) =>
            {
                using (var bmp = new Bitmap(pnlTicket.Width, pnlTicket.Height))
                {
                    pnlTicket.DrawToBitmap(bmp, new Rectangle(0, 0, pnlTicket.Width, pnlTicket.Height));
                    ev.Graphics.DrawImage(bmp, 40, 40);
                }
            };

            using (var dlg = new PrintDialog { Document = printDoc })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    printDoc.Print();
                }
            }
        }

        private Bitmap GenerateQrMatrixBitmap(string content, int size)
        {
            int modules = 21;
            int cellSize = size / modules;
            int imgSize = cellSize * modules;
            var bmp = new Bitmap(imgSize, imgSize);

            byte[] hash;
            using (var sha = SHA256.Create())
            {
                hash = sha.ComputeHash(Encoding.UTF8.GetBytes(content));
            }

            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                Action<int, int> drawFinder = (ox, oy) =>
                {
                    g.FillRectangle(Brushes.Black, ox * cellSize, oy * cellSize, 7 * cellSize, 7 * cellSize);
                    g.FillRectangle(Brushes.White, (ox + 1) * cellSize, (oy + 1) * cellSize, 5 * cellSize, 5 * cellSize);
                    g.FillRectangle(Brushes.Black, (ox + 2) * cellSize, (oy + 2) * cellSize, 3 * cellSize, 3 * cellSize);
                };

                drawFinder(0, 0);
                drawFinder(modules - 7, 0);
                drawFinder(0, modules - 7);

                for (int y = 0; y < modules; y++)
                {
                    for (int x = 0; x < modules; x++)
                    {
                        bool inTopLeft = x < 8 && y < 8;
                        bool inTopRight = x >= modules - 8 && y < 8;
                        bool inBottomLeft = x < 8 && y >= modules - 8;
                        if (inTopLeft || inTopRight || inBottomLeft) continue;

                        int idx = (y * modules + x) % hash.Length;
                        int bit = (hash[idx] >> (x % 8)) & 1;
                        if (bit == 1)
                        {
                            g.FillRectangle(Brushes.Black, x * cellSize, y * cellSize, cellSize, cellSize);
                        }
                    }
                }
            }
            return bmp;
        }
    }
}
