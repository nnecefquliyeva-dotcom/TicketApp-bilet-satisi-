BakuEvent — TicketApp v2 (Tam C# WinForms + ADO.NET Layihəsi)
==============================================================

Layihə 5 formadan və Qatlı Arxitekturadan (TicketApp.Data + TicketApp.UI) ibarətdir:
1. Form1 (Əsas Bilet Satışı Forması) — Dinamik tədbirlər, 5x6 interaktiv zal planı (VIP/Standart/Seçilmiş/Satılıb), bilet satışı və ləğvi.
2. AdminForm (Admin Paneli) — Yeni tədbir qeydiyyatı və tədbirlərin idarə olunması/silinməsi.
3. ReportForm (Hesabat Vərəqi) — Hər tədbir üzrə neçə bilet satıldığını və neçə manat gəlir olduğunu göstərən SQL GROUP BY hesabatı.
4. HourlyPaymentForm (Saata görə Ödəniş Vərəqi) — Səhər, günorta, axşam pik saat və gecə tariflərinə görə dinamik qiymət hesablayıcısı.
5. TicketPrintForm (Bilet Çapı və QR Kod) — Hər bilet üçün unikal kodlu QR matris generasiyası və PrintDialog ilə çap imkanı.

İşə salma qaydası:
1. SSMS-də `TicketDB.sql` faylını açın və icra edin (F5).
2. `TicketApp.sln` faylını Visual Studio-da açın.
3. `TicketApp.UI` layihəsinin Startup Project olduğuna əmin olun və F5 basın.
