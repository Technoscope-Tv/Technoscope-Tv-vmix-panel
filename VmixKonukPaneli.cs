// Technoscope vMix Panel
// by Kamil Özgen · Technoscope — MIT License
// 1–6 konuklu vMix yayın grafiği (Web Browser girişi) için kontrol programı (Windows, .NET Framework 4.x)
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Technoscope vMix Panel")]
[assembly: AssemblyProduct("Technoscope vMix Panel")]
[assembly: AssemblyCompany("Kamil Özgen · Technoscope")]
[assembly: AssemblyCopyright("© 2026 Kamil Özgen · Technoscope")]
[assembly: AssemblyDescription("1-6 konuklu vMix yayın grafiği kontrol programı")]
[assembly: AssemblyVersion("13.0.0.0")]
[assembly: AssemblyFileVersion("13.0.0.0")]

namespace Technoscope
{
    static class Dil
    {
        public static int K;
        public static readonly string[] Kodlar = { "tr", "en", "de" };
        public static readonly string[] Adlar = { "Türkçe", "English", "Deutsch" };
        public static string T(string tr, string en, string de) { return K == 1 ? en : K == 2 ? de : tr; }
        public static System.Globalization.CultureInfo Kultur { get { return new System.Globalization.CultureInfo(K == 1 ? "en-US" : K == 2 ? "de-DE" : "tr-TR"); } }

        // Kayıtlı dil; yoksa Windows'un dili
        public static void Yukle(string dosya)
        {
            string w = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            K = w == "tr" ? 0 : w == "de" ? 2 : 1;
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                        if (s.StartsWith("AYAR|dil|")) { int i = Array.IndexOf(Kodlar, s.Substring(9)); if (i >= 0) K = i; }
            }
            catch { }
        }
    }


    // Koyu / açık tema. İlk açılışta Windows'un temasına uyar, sonra seçim hatırlanır.
    static class Tema
    {
        public static bool Koyu;

        public static Color Zemin { get { return Koyu ? Color.FromArgb(28, 30, 34) : Color.FromArgb(244, 247, 251); } }
        public static Color Yuzey { get { return Koyu ? Color.FromArgb(38, 41, 46) : Color.White; } }
        public static Color Giris { get { return Koyu ? Color.FromArgb(22, 24, 28) : Color.White; } }
        public static Color Dugme { get { return Koyu ? Color.FromArgb(54, 58, 66) : SystemColors.Control; } }
        public static Color Kenar { get { return Koyu ? Color.FromArgb(78, 84, 94) : Color.FromArgb(200, 205, 212); } }
        public static Color Metin { get { return Koyu ? Color.FromArgb(228, 232, 238) : Color.FromArgb(40, 50, 65); } }
        public static Color Ikincil { get { return Koyu ? Color.FromArgb(160, 170, 185) : Color.FromArgb(60, 70, 85); } }
        public static Color Yesil { get { return Koyu ? Color.FromArgb(95, 210, 135) : Color.FromArgb(20, 130, 70); } }
        public static Color Kirmizi { get { return Koyu ? Color.FromArgb(255, 120, 120) : Color.FromArgb(200, 40, 40); } }
        public static Color SatirDolu { get { return Koyu ? Color.FromArgb(82, 40, 42) : Color.FromArgb(253, 228, 225); } }
        public static Color SatirBos { get { return Koyu ? Color.FromArgb(30, 66, 46) : Color.FromArgb(226, 245, 233); } }
        public static readonly Color Mavi = Color.FromArgb(30, 144, 255);
        public static readonly Color Baslik = Color.FromArgb(8, 16, 32);

        // Kayıtlı tema; yoksa Windows'un "uygulama modu"
        public static void Yukle(string dosya)
        {
            Koyu = false;
            try
            {
                using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var v = k == null ? null : k.GetValue("AppsUseLightTheme");
                    if (v is int) Koyu = (int)v == 0;
                }
            }
            catch { }
            try
            {
                if (File.Exists(dosya))
                    foreach (var s in File.ReadAllLines(dosya, Encoding.UTF8))
                    {
                        if (s.StartsWith("AYAR|tema|")) Koyu = s.Substring(10) == "koyu";
                        if (s == "AYAR|tuspencere|1") TusAcikti = true;
                        if (s == "AYAR|tepsi|1") Tepsi = true;
                        if (s == "AYAR|acilistepsi|1") AcilisTepsi = true;
                        int o; if (s.StartsWith("AYAR|olcek|") && int.TryParse(s.Substring(11), out o)) Olcek = Math.Max(70, Math.Min(300, o));
                    }
            }
            catch { }
        }

        public static string AyarSatiri() { return "AYAR|tema|" + (Koyu ? "koyu" : "acik"); }
        // v5.1: ana pencerenin boyutu (%; kenardan çekince her şey orantılı büyür / küçülür)
        public static int Olcek = 100;
        public static bool TusAcikti;   // program kapanırken tuş penceresi açıktı
        public static bool Tepsi;       // v8.0: çarpı programı kapatmaz, saatin yanında çalışır
        public static bool AcilisTepsi; // v8.0: Windows açılışında ana pencere görünmez

        // Başlıktaki ☾ / ☀ düğmesi
        public static Button Dugmesi(Point konum, Action degisti)
        {
            var b = new Button
            {
                Text = Koyu ? "☀" : "☾", Location = konum, Size = new Size(30, 24), Tag = "sabit",
                FlatStyle = FlatStyle.Flat, BackColor = Baslik, ForeColor = Color.White, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Symbol", 10f), TabStop = false
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120);
            new ToolTip().SetToolTip(b, Koyu ? Dil.T("Açık tema", "Light theme", "Helles Design") : Dil.T("Koyu tema", "Dark theme", "Dunkles Design"));
            b.Click += (o, e) => { Koyu = !Koyu; degisti(); };
            return b;
        }

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);

        static void TutamactaCalistir(Control c, Action<Control> is_)
        {
            if (c.IsHandleCreated) { try { is_(c); } catch { } }
            else c.HandleCreated += (o, e) => { try { is_(c); } catch { } };
        }

        // Pencereyi ve içindeki her şeyi seçili temaya boya
        public static void Uygula(Form f)
        {
            f.BackColor = Zemin; f.ForeColor = Metin;
            if (Koyu)
                TutamactaCalistir(f, c =>
                {
                    int v = 1;
                    if (DwmSetWindowAttribute(c.Handle, 20, ref v, 4) != 0) DwmSetWindowAttribute(c.Handle, 19, ref v, 4);
                });
            foreach (Control c in f.Controls) Boya(c);
        }

        static void KoyuKaydirma(Control c)
        {
            if (Koyu) TutamactaCalistir(c, k => SetWindowTheme(k.Handle, "DarkMode_Explorer", null));
        }

        static void Boya(Control c)
        {
            if ("baslik".Equals(c.Tag) || "sabit".Equals(c.Tag)) return;
            if (c is Button)
            {
                var b = (Button)c;
                if (Koyu) { b.FlatStyle = FlatStyle.Flat; b.BackColor = Dugme; b.ForeColor = Metin; b.FlatAppearance.BorderColor = Kenar; }
            }
            else if (c is TextBox)
            {
                c.BackColor = Giris; c.ForeColor = Metin;
                if (Koyu) ((TextBox)c).BorderStyle = BorderStyle.FixedSingle;
                KoyuKaydirma(c);
            }
            else if (c is ComboBox)
            {
                c.BackColor = Giris; c.ForeColor = Metin;
                if (Koyu) ((ComboBox)c).FlatStyle = FlatStyle.Flat;
            }
            else if (c is ListBox) { c.BackColor = Giris; c.ForeColor = Metin; if (Koyu) ((ListBox)c).BorderStyle = BorderStyle.FixedSingle; KoyuKaydirma(c); }
            else if (c is ListView) { c.BackColor = Giris; c.ForeColor = Metin; ListeBasligi((ListView)c); KoyuKaydirma(c); }
            else if (c is GroupBox) { c.ForeColor = Metin; if (Koyu) ((GroupBox)c).FlatStyle = FlatStyle.Flat; }
            else if (c is CheckBox || c is RadioButton) c.ForeColor = Metin;
            else if (c is LinkLabel) { }
            else if (c is Label) c.ForeColor = c.ForeColor.ToArgb() == Color.FromArgb(60, 70, 85).ToArgb() ? Ikincil : Metin;
            else if (c is NumericUpDown) { c.BackColor = Giris; c.ForeColor = Metin; if (Koyu) ((NumericUpDown)c).BorderStyle = BorderStyle.FixedSingle; }
            else if (c is UserControl || c is Panel) c.BackColor = Yuzey;
            foreach (Control k in c.Controls) Boya(k);
        }

        // Koyu temada liste başlıklarını da koyu çiz
        static void ListeBasligi(ListView lv)
        {
            if (!Koyu) return;
            bool kendiCizer = lv.OwnerDraw;   // EmojiCizim.Listeye hücreleri zaten çiziyor
            lv.OwnerDraw = true;
            lv.DrawColumnHeader += (o, e) =>
            {
                using (var b = new SolidBrush(Dugme)) e.Graphics.FillRectangle(b, e.Bounds);
                using (var p = new Pen(Kenar)) e.Graphics.DrawLine(p, e.Bounds.Right - 1, e.Bounds.Top + 3, e.Bounds.Right - 1, e.Bounds.Bottom - 4);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, lv.Font, new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height), Metin,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            };
            if (!kendiCizer)
            {
                lv.DrawItem += (o, e) => e.DrawDefault = true;
                lv.DrawSubItem += (o, e) => e.DrawDefault = true;
            }
            // Son sütun listenin sonuna kadar uzar: başlığın sağında boyanmamış beyaz kutu kalmaz
            EventHandler doldur = (o, e) =>
            {
                if (lv.Columns.Count == 0 || lv.View != View.Details) return;
                int dolu = 0;
                for (int i = 0; i < lv.Columns.Count - 1; i++) dolu += lv.Columns[i].Width;
                int w = lv.ClientSize.Width - dolu;
                var son = lv.Columns[lv.Columns.Count - 1];
                if (w > 40 && son.Width != w) son.Width = w;
            };
            lv.ClientSizeChanged += doldur;
            lv.HandleCreated += doldur;
            if (lv.IsHandleCreated) doldur(lv, EventArgs.Empty);
        }
    }


    // ================= Ayarlar =================
    class Konuk
    {
        public string Ad = "", Unvan = "";
        public bool Goster = true;
    }

    class Yorum
    {
        public string Id = "", Ad = "", Metin = "", Tutar = "";
        public DateTime Zaman;
        public Yorum Kopya() { return (Yorum)MemberwiseClone(); }
    }

    class Ayar
    {
        public const int EnFazla = 6;
        public static readonly string[] RenkAnahtar = { "vurgu", "cerceve", "bant", "kj", "kjSerit", "isim", "unvan", "kayan", "canli", "pencere" };
        public static readonly string[] RenkVarsayilan = { "#00F0FF", "#00A8FF", "#0B1A34", "#0C1C36", "#00F0FF", "#FFFFFF", "#00F0FF", "#9EC5E8", "#FF2A4B", "#00A8FF" };

        public Konuk[] K = Enumerable.Range(0, EnFazla).Select(i => new Konuk()).ToArray();
        public int Sayi = 3;
        public string Duzen = "3";    // sıra başına konuk: "3", "3,2", "3,3,3" …
        public int Oran = 1;          // eski ayar; pencereler artık her zaman 16:9
        public string GundemEtiketi = "GÜNDEM", Baslik = "", Kayan = "";
        public bool BaslikOrtada;   // v4.5: gündem başlığı ortada (etiket solda kalır)
        public int KayanSure = 28;
        public string UstEtiket = "TECHNOSCOPE • CANLI YAYIN STÜDYOSU";
        public bool UstGoster = true;
        public string CanliEtiketi = "CANLI";
        public bool CanliGoster = true, SaatGoster = true;
        public int SaatDilimi;   // v5.3 (eski): 0 bu bilgisayar, 1 Türkiye, 2 Almanya, 3 ikisi; v5.4'te Saat1/Saat2'ye çevrilir
        // v5.4: 1. ve 2. saat: ülke kodu (SaatUlke.Kod), "" = 1. saatte bu bilgisayar / 2. saatte yok, "elle" = ad + GMT farkı (dakika)
        public string Saat1 = "", Saat2 = "", Saat1Ad = "", Saat2Ad = "";
        public int Saat1Fark, Saat2Fark;
        public string Yer = "";
        public bool YerGoster = true;
        public int Logo;              // 0 yuvarlak, 1 banner, 2 kendi logom
        public string OzelLogo = "";  // kaynak dosyanın tam yolu
        // Ek logo (v3.0): Technoscope logosuna ek olarak, seçilen köşeye göre serbest konumda (1080p ölçeğinde px)
        public string EkLogo = ""; public bool EkLogoGoster; public int EkLogoKonum = 1, EkLogoX = 40, EkLogoY = 100, EkLogoW = 220;
        public int OzelSekil;         // 0 yuvarlak, 1 yatay
        public int Cozunurluk;        // 0 2160p, 1 1080p
        public string[] Renk = (string[])RenkVarsayilan.Clone();
        public string[] Kamera = Enumerable.Range(0, EnFazla).Select(i => "1920x1080").ToArray(); // vMix'teki kamera girişlerinin çözünürlüğü
        public string IsimFont = "Chakra Petch", UnvanFont = "Inter", BilgiFont = "Chakra Petch";
        // v5.9: abone videosu (yeşil perdeli mp4 / webm) saatin yerinde, her AboneAralik dakikada bir baştan sona oynar
        public bool AboneGoster; public string AboneVideo = ""; public int AboneAralik = 5;
        // v5.11: videonun kutu içindeki büyüklüğü (%) ve kayması (kutunun %'si, artı sağa / yukarı); AboneSimdi = "Yayına ver" basılma anı (kaydedilmez)
        public int AboneBoyut = 100, AboneX, AboneY; public long AboneSimdi;
        public bool AboneSes = true;   // v5.15: videonun sesi yayına gider
        public bool AboneDongu;   // v5.13: video saatin yerinde sürekli döner
        public int IsimBoyutu = 100;  // %
        public int UnvanBoyutu = 100; // %
        public int UnvanYeri;          // 0 ismin altında, 1 ismin sağında
        public int ArkaPlan;           // 0 şeffaf, 1 düz renk, 2 iki renkli geçiş, 3 resim
        public string ArkaRenk1 = "#0B1424", ArkaRenk2 = "#1E4A8A", ArkaResim = "";
        public int KayanBoyutu = 100; // %  (100 = 22 px yazı)
        public bool KayanGoster = true;
        // Soru kartı (kaydedilmez; sadece KartSure kalıcı)
        public bool KartGoster, KartYoutube;
        public string KartAd = "", KartMetin = "";
        public long KartBitis;        // Unix ms; 0 = süresiz
        public int SoruBoyutu = 100;  // v3.10: soru kartı yazı boyutu (%60–200); sığmazsa küçülür
        public int KartSure = 15;     // sn; 0 = kaldırana kadar
        // Stream Deck / Companion kontrol adresi
        public int DsfDuzen;                 // v3.1'den beri kullanılmıyor (videolu çıkışın tek düzeni var); eski dosyalar için okunur
        public int[] VideoBicim = (int[])Dsf.VarsayilanBicim.Clone();   // v3.1: videolu çıkışta 4, 5, 6 konuk için pencere biçimi
        public int BosYer;                   // v3.1: videolu çıkışta tek sayıda boş kalan yer: 0 soru kartı, 1 döviz, 2 RSS, 3 logo, 4 boş
        // vMix'te normal düzen ↔ video düzeni geçişi: vMix'in adresi ve iki Web Browser girişi (anahtar = vMix input key, ad = görünen ad)
        public string VmixAdres = "127.0.0.1:8088";
        public string NormalGirisAnahtar = "", NormalGirisAd = "", VideoGirisAnahtar = "", VideoGirisAd = "";
        public bool KontrolAcik = true, KontrolAg = true;   // ağdan erişim her zaman açık
        public int KontrolPort = 8090;       // 8088 ve 8099 vMix'in kendi API portları: kullanılmaz
        public bool PortTasindi;
        public bool CompanionAcik;                           // durumu Companion değişkenlerine bildir (tuş renkleri; Companion kuruluysa açılır)
        public string CompanionAdres = "http://127.0.0.1:8000";             // eski ayardaki 8099 / 8088 bu açılışta 8090'a taşındı (dosyaya yazılmaz)
        public static bool VmixPortu(int p) { return p == 8088 || p == 8099; }
        public int CerceveKalinlik = 2, CerceveRadius = 14;   // pencere çerçevesi (px, 1080p ölçeğinde)
        public bool KoseVurgu = true, Parlama = true;
        public string Klasor = "";
        public bool Otomatik;
        public string SonHazir = "";   // son yüklenen hazır ayar; açılışta o seçili gelir (hazır ayarların içine girmez)
        public List<Konuk> Liste = new List<Konuk>();
        public TusAyar Tus = new TusAyar();   // v6.3: vMix tuşları (T| satırları); hazır ayarların içine girmez
        // YouTube canlı yorumları
        public string YtAdres = "", YtAnahtar = "";
        public int IsimlikYeri;              // 0 pencerenin altında, 1 çerçevenin içinde, 2 otomatik (5+ konukta içeride)
        public int GundemBoyutu = 100;       // %  gündem yazısı (v3.0: etiket ayrı, EtiketBoyutu)
        public List<Hazir> Hazirlar = new List<Hazir>();   // hazır yayın ayarları
        // Rozet yerleri (v3.0): 0 sol üst, 1 sağ üst, 2 sol alt, 3 sağ alt, 4 kendi yeri (saat: alt bant, yer: saatin altı)
        // Hazır çıkışların yerleşimi (3, 4, 5, 6 konuk): normalde Secenekler sırası, videoluda Dsf düzeni
        public int[] SabitDuzen = new int[6], SabitVideo = new int[6];   // v5.8: Yerlesim.Ni(n) sırası: 3,4,5,6,1,2
        // v4.7: hazır çıkışlara ayrı isim / unvan boyutu (%): 0–3 konuklu 3–6, 4–7 videolu 3–6
        // v5.8: 8–9 konuklu 1–2, 10–11 videolu 1–2 (Yerlesim.Idx)
        public int[] SabitIsim = Enumerable.Repeat(100, 12).ToArray(), SabitUnvan = Enumerable.Repeat(100, 12).ToArray();
        // v4.8: hazır çıkışlara ayrı isimlik yeri (0 altta, 1 içeride; yalnızca videosuz 3–6) ve unvan yeri (0 altta, 1 sağda; 8 çıkış)
        public int[] SabitIsimlik = new int[6], SabitUnvanYeri = new int[12];
        public bool VideoTekIcerde, VideoTekCercevesiz;   // v6.0: 1 konuk + video: isimlik çerçevenin içinde / çerçeve yok
        // v5.1: unvan ismin altındayken (piksel, 1080p, çıkışa göre): isim ↕, unvan ↕ (artı aşağı), aralık (isim yukarı + unvan aşağı, yarı yarıya), soldan boşluk
        public int[] SabitIsimKaydir = new int[12], SabitUnvanKaydir = new int[12], SabitAralik = new int[12], SabitSol = new int[12];
        public int CanliKonum = 0, UstKonum = 1, SaatKonum = 4, YerKonum = 4;
        public bool KaynakRss, KaynakDoviz;   // kayan yazıya dış kaynak: RSS başlıkları, TCMB döviz kurları
        public string RssAdres = "";
        public int EtiketBoyutu = 100;       // %  GÜNDEM etiketi (gündem yazısından ayrı)
        public List<Hazir> RenkSablonlari = new List<Hazir>();   // kullanıcının renk şablonları (Görünüm sekmesi)

        public int[] Siralar { get { return Yerlesim.Gecerli(Duzen, Sayi); } }
        public bool Icerde { get { return Yerlesim.Icerde(IsimlikYeri, Sayi); } }
    }

    // Hazır yayın ayarı: ayar dosyasındaki anahtar = değer çiftlerinin bir kısmı (konuklar, yazılar, renkler, logo, düzen)
    class Hazir
    {
        public string Ad = "";
        public Dictionary<string, string> D = new Dictionary<string, string>();
    }

    // ================= Konuk pencerelerinin yerleşimi =================
    struct Pencere { public double X, Y, W, H; public int Kh, Kg; public bool Icerde; }

    // Konuklar + Video (eski adı DSF): video alanı + en fazla 6 konuk; hepsi 16:9, isimlikler kutuların altında.
    // Normal düzenden ayrı bir çıkış (Konuklar + Video): şablon adresinin sonuna &video eklenir.
    // v5.4: saat için ülkeler (yaz / kış saati şablonda tarayıcının saat dilimi bilgisinden)
    static class SaatUlke
    {
        public static readonly string[][] Liste = {
            new[] { "TR", "Europe/Istanbul", "Türkiye", "Turkey", "Türkei" },
            new[] { "DE", "Europe/Berlin", "Almanya", "Germany", "Deutschland" },
            new[] { "AT", "Europe/Vienna", "Avusturya", "Austria", "Österreich" },
            new[] { "CH", "Europe/Zurich", "İsviçre", "Switzerland", "Schweiz" },
            new[] { "NL", "Europe/Amsterdam", "Hollanda", "Netherlands", "Niederlande" },
            new[] { "BE", "Europe/Brussels", "Belçika", "Belgium", "Belgien" },
            new[] { "FR", "Europe/Paris", "Fransa", "France", "Frankreich" },
            new[] { "UK", "Europe/London", "İngiltere", "United Kingdom", "Großbritannien" },
            new[] { "IT", "Europe/Rome", "İtalya", "Italy", "Italien" },
            new[] { "ES", "Europe/Madrid", "İspanya", "Spain", "Spanien" },
            new[] { "SE", "Europe/Stockholm", "İsveç", "Sweden", "Schweden" },
            new[] { "NO", "Europe/Oslo", "Norveç", "Norway", "Norwegen" },
            new[] { "DK", "Europe/Copenhagen", "Danimarka", "Denmark", "Dänemark" },
            new[] { "GR", "Europe/Athens", "Yunanistan", "Greece", "Griechenland" },
            new[] { "BG", "Europe/Sofia", "Bulgaristan", "Bulgaria", "Bulgarien" },
            new[] { "KKTC", "Asia/Nicosia", "Kıbrıs (KKTC)", "Cyprus (North)", "Zypern (Nord)" },
            new[] { "AZ", "Asia/Baku", "Azerbaycan", "Azerbaijan", "Aserbaidschan" },
            new[] { "RU", "Europe/Moscow", "Rusya (Moskova)", "Russia (Moscow)", "Russland (Moskau)" },
            new[] { "AE", "Asia/Dubai", "BAE (Dubai)", "UAE (Dubai)", "VAE (Dubai)" },
            new[] { "SA", "Asia/Riyadh", "Suudi Arabistan", "Saudi Arabia", "Saudi-Arabien" },
            new[] { "QA", "Asia/Qatar", "Katar", "Qatar", "Katar" },
            new[] { "IN", "Asia/Kolkata", "Hindistan", "India", "Indien" },
            new[] { "CN", "Asia/Shanghai", "Çin", "China", "China" },
            new[] { "KR", "Asia/Seoul", "Güney Kore", "South Korea", "Südkorea" },
            new[] { "JP", "Asia/Tokyo", "Japonya", "Japan", "Japan" },
            new[] { "AU", "Australia/Sydney", "Avustralya (Sidney)", "Australia (Sydney)", "Australien (Sydney)" },
            new[] { "BR", "America/Sao_Paulo", "Brezilya (São Paulo)", "Brazil (São Paulo)", "Brasilien (São Paulo)" },
            new[] { "CA", "America/Toronto", "Kanada (Toronto)", "Canada (Toronto)", "Kanada (Toronto)" },
            new[] { "NY", "America/New_York", "ABD (New York)", "USA (New York)", "USA (New York)" },
            new[] { "CHI", "America/Chicago", "ABD (Chicago)", "USA (Chicago)", "USA (Chicago)" },
            new[] { "LA", "America/Los_Angeles", "ABD (Los Angeles)", "USA (Los Angeles)", "USA (Los Angeles)" },
        };
        public static int Sira(string kod) { for (int i = 0; i < Liste.Length; i++) if (Liste[i][0] == kod) return i; return -1; }
        public static string Ad(int i) { return Liste[i][2 + Math.Max(0, Math.Min(2, Dil.K))]; }
        public static string Fark(int dk) { return "GMT" + (dk < 0 ? "−" : "+") + Math.Abs(dk) / 60 + (Math.Abs(dk) % 60 != 0 ? ":" + (Math.Abs(dk) % 60).ToString("00") : ""); }
        // şablona: null = 1. saatte bu bilgisayar / 2. saatte yok
        public static string Json(string kod, string ad, int fark)
        {
            if (kod == "elle") return "{ \"etiket\": " + Cikti.Js(ad.Trim()) + ", \"fark\": " + fark + " }";
            int i = Sira(kod);
            return i < 0 ? "null" : "{ \"etiket\": " + Cikti.Js(Liste[i][0]) + ", \"dilim\": " + Cikti.Js(Liste[i][1]) + " }";
        }
    }

    static class Dsf
    {
        public const int EnFazla = 6;
        const double X0 = 48, Y0 = 86, W = 1824, H = 825, B = 20;
        const int KH = 54, KG = 6;

        // v3.1: konuk pencereleri 16:9 olmak zorunda değil (kamera yanlardan kırpılır).
        // 1–3 konuk: video solda (tam boy), konuklar sağda tek sütun. 4–6 konuk: video ortada, konuklar iki yanda
        // (4: 2 + 2, 5: 3 + 2 ve sağda bir boş yer, 6: 3 + 3). Konuk sütunları videonun üst ve alt kenarıyla hizalı.
        // 4–6 konukta pencere biçimi seçilir: 0 = 4:3, 1 = kare, 2 = tam boy video (pencereler dar)
        public static string Kod(int n) { return n <= 3 ? "sol" : "orta"; }

        public static int Sayi(Ayar a) { return Math.Max(1, Math.Min(EnFazla, a.Sayi)); }

        public static readonly int[] VarsayilanBicim = { 1, 0, 0 };   // 4 konuk kare, 5 ve 6 konuk 4:3
        public static int Bicim(Ayar a, int n) { return n < 4 ? 0 : Math.Max(0, Math.Min(2, a.VideoBicim[Math.Min(6, n) - 4])); }
        public static string[] BicimAdlari(int n)
        {
            Pencere v; Pencere? b;
            var l = new List<string>();
            string[] ad = { Dil.T("4:3 pencereler", "4:3 windows", "4:3-Fenster"), Dil.T("Kare pencereler", "Square windows", "Quadratische Fenster"), Dil.T("Tam boy video (dar pencereler)", "Full-height video (narrow windows)", "Video volle Höhe (schmale Fenster)") };
            for (int i = 0; i < 3; i++)
            {
                var p = Hesapla(n, i, out v, out b);
                l.Add(ad[i] + "  ·  video " + Math.Round(v.W) + "×" + Math.Round(v.H) + ", " + Dil.T("konuk ", "guest ", "Gast ") + Math.Round(p[0].W) + "×" + Math.Round(p[0].H));
            }
            return l.ToArray();
        }

        public static readonly string[] BosKodlari = { "soru", "doviz", "rss", "logo", "bos" };
        public static string[] BosAdlar()
        {
            return new[] { Dil.T("Soru kartı", "Question card", "Fragekarte"), Dil.T("Döviz kurları", "Exchange rates", "Wechselkurse"),
                           Dil.T("RSS başlıkları", "RSS headlines", "RSS-Schlagzeilen"), "Logo", Dil.T("Boş", "Empty", "Leer") };
        }

        static Pencere P(double x, double y, double w, double h) { return new Pencere { X = Math.Round(x, 2), Y = Math.Round(y, 2), W = Math.Round(w, 2), H = Math.Round(h, 2), Kh = KH, Kg = KG }; }

        public static List<Pencere> Hesapla(Ayar a, out Pencere video) { Pencere? bos; return Hesapla(a, Sayi(a), out video, out bos); }

        public static List<Pencere> Hesapla(Ayar a, int n, out Pencere video, out Pencere? bos) { return Hesapla(n, Bicim(a, n), out video, out bos); }

        public static List<Pencere> Hesapla(int n, int bicim, out Pencere video, out Pencere? bos)
        {
            n = Math.Max(1, Math.Min(EnFazla, n));
            var l = new List<Pencere>();
            bos = null;
            if (n <= 3)
            {
                // Video solda; konuklar sağda tek sütun (4:3'e yakın; video tam boya sığarsa tam boy)
                int r = n; double a = 4.0 / 3, ek = r * (KG + KH) + (r - 1) * B;
                double vh = Math.Min(H, 9.0 / 16 * (W - B + a * ek / r) / (1 + 9.0 / 16 * a / r)), vw = vh * 16 / 9;
                double gw = W - B - vw, gh = (vh - ek) / r, ust = Y0 + (H - vh) / 2;
                video = new Pencere { X = X0, Y = Math.Round(ust, 2), W = Math.Round(vw, 2), H = Math.Round(vh, 2) };
                for (int i = 0; i < n; i++) l.Add(P(X0 + vw + B, ust + i * (gh + KG + KH + B), gw, gh));
            }
            else
            {
                // Video ortada; solda 2 ya da 3, sağda kalanlar
                int r = n == 4 ? 2 : 3, sagN = n - r;
                double ek = r * (KG + KH) + (r - 1) * B;
                double vh;
                if (bicim == 2) vh = H;
                else
                {
                    double a = bicim == 1 ? 1.0 : 4.0 / 3;
                    vh = Math.Min(H, 9.0 / 16 * (W - 2 * B + 2 * a * ek / r) / (1 + 9.0 / 16 * 2 * a / r));
                }
                double vw = vh * 16 / 9, gw = (W - 2 * B - vw) / 2, gh = (vh - ek) / r;
                double ust = Y0 + (H - vh) / 2, adim = gh + KG + KH + B;
                video = new Pencere { X = Math.Round(X0 + gw + B, 2), Y = Math.Round(ust, 2), W = Math.Round(vw, 2), H = Math.Round(vh, 2) };
                for (int i = 0; i < r; i++) l.Add(P(X0, ust + i * adim, gw, gh));
                for (int i = 0; i < sagN; i++) l.Add(P(X0 + W - gw, ust + i * adim, gw, gh));
                if (sagN < r)
                    bos = new Pencere { X = Math.Round(X0 + W - gw, 2), Y = Math.Round(ust + sagN * adim, 2), W = Math.Round(gw, 2), H = Math.Round(gh + KG + KH, 2) };
            }
            return l;
        }
    }

    // vMix HTTP API (varsayılan port 8088): giriş listesi, programdaki giriş, CutDirect ile geçiş
    static class VmixApi
    {
        public class Giris
        {
            public string Anahtar = "", Ad = ""; public int No;
            public override string ToString() { return No > 0 ? No + "  ·  " + Ad : Ad; }
        }

        public static string Kok(string adres)
        {
            adres = (adres ?? "").Trim().TrimEnd('/');
            if (adres == "") adres = "127.0.0.1:8088";
            if (!adres.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !adres.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) adres = "http://" + adres;
            if (adres.EndsWith("/api", StringComparison.OrdinalIgnoreCase)) adres = adres.Substring(0, adres.Length - 4);
            if (!Regex.IsMatch(adres, @"^https?://[^/]+:\d+")) { var m = Regex.Match(adres, @"^(https?://[^/]+)(.*)$"); adres = m.Groups[1].Value + ":8088" + m.Groups[2].Value; }
            return adres + "/api/";
        }

        static string Al(string url)
        {
            var r = (HttpWebRequest)WebRequest.Create(url);
            r.Proxy = null; r.Timeout = 2500; r.ReadWriteTimeout = 2500;
            using (var y = r.GetResponse())
            using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) return s.ReadToEnd();
        }

        static string Oz(string etiket, string ad)
        {
            var m = Regex.Match(etiket, "\\b" + ad + "=\"([^\"]*)\"");
            return m.Success ? WebUtility.HtmlDecode(m.Groups[1].Value) : "";
        }

        // vMix'in /api/ XML'inden girişler ve programdaki girişin anahtarı
        public static List<Giris> Coz(string xml, out string programdaki)
        {
            var l = new List<Giris>(); programdaki = "";
            int ins = xml.IndexOf("<inputs>"), son = xml.IndexOf("</inputs>");
            string bolum = ins >= 0 && son > ins ? xml.Substring(ins, son - ins) : xml;
            foreach (Match m in Regex.Matches(bolum, "<input\\s[^>]*>"))
            {
                int no; int.TryParse(Oz(m.Value, "number"), out no);
                var g = new Giris { Anahtar = Oz(m.Value, "key"), No = no, Ad = Oz(m.Value, "title") };
                if (g.Anahtar != "") l.Add(g);
            }
            var a = Regex.Match(xml, "<active>(\\d+)</active>");
            if (a.Success) { int an = int.Parse(a.Groups[1].Value); var g = l.Find(x => x.No == an); if (g != null) programdaki = g.Anahtar; }
            return l;
        }

        public static List<Giris> Girisler(string adres, out string programdaki) { return Coz(Al(Kok(adres)), out programdaki); }

        public static void Gec(string adres, string anahtar) { Al(Kok(adres) + "?Function=CutDirect&Input=" + Uri.EscapeDataString(anahtar)); }

        // v3.5: çıkışı vMix'e Web Browser girişi olarak ekler ve adını verir. Yeni girişin anahtarı döner.
        public static void Komut(string adres, string fonksiyon, string giris, string deger)
        {
            Al(Kok(adres) + "?Function=" + fonksiyon + "&Input=" + Uri.EscapeDataString(giris) + "&Value=" + Uri.EscapeDataString(deger));
        }

        // v3.6: kamera katmanları. Katman i = vMix'teki i numaralı giriş (konuklar), videolu çıkışta n+1 = video.
        // Değerler: SetLayerNRectangle "X,Y,Width,Height" (kırpılmamış görüntü, piksel), SetLayerNCrop "X1,Y1,X2,Y2" (0–1). vMix 27+
        public static List<string[]> KatmanKomutlari(List<Pencere> konuklar, Pencere? video, int olcek, string[] kameralar, bool girisAta = true)
        {
            var l = new List<string[]>();
            var I = System.Globalization.CultureInfo.InvariantCulture;
            int n = konuklar.Count + (video.HasValue ? 1 : 0);
            for (int i = 0; i < n && i < 10; i++)
            {
                bool vid = i >= konuklar.Count;
                int kw, kh;
                if (vid || !Cikti.KameraCoz(kameralar[i], out kw, out kh)) { kw = 1920; kh = 1080; }
                var v = Cikti.Katman(vid ? video.Value : konuklar[i], olcek, kw, kh);
                string L = "SetLayer" + (i + 1);
                if (girisAta) l.Add(new[] { "SetLayer", (i + 1) + "," + (i + 1) });
                l.Add(new[] { L + "Rectangle", string.Format(I, "{0:0},{1:0},{2:0},{3:0}", v.X, v.Y, v.W, v.H) });
                l.Add(new[] { L + "Crop", string.Format(I, "{0:0.#####},{1:0.#####},{2:0.#####},{3:0.#####}", (double)v.CX1 / kw, (double)v.CY1 / kh, (double)v.CX2 / kw, (double)v.CY2 / kh) });
            }
            return l;
        }

        // v3.8: adı verilen girişin (örn. "4 konuk + video") katman yer / boyut / kırpmasını günceller. Giriş yoksa false.
        public static bool KonumGuncelle(string adres, string ad, List<string[]> komutlar)
        {
            string pr;
            var g = Coz(Al(Kok(adres)), out pr).Find(x => string.Equals(x.Ad.Trim(), ad, StringComparison.OrdinalIgnoreCase));
            if (g == null) return false;
            foreach (var km in komutlar) Komut(adres, km[0], g.Anahtar, km[1]);
            return true;
        }

        public static string BrowserEkle(string adres, string url, string ad)
        {
            string kok = Kok(adres), pr;
            var once = new HashSet<string>(); foreach (var g in Coz(Al(kok), out pr)) once.Add(g.Anahtar);
            Al(kok + "?Function=AddInput&Value=" + Uri.EscapeDataString("Browser|" + url));
            for (int i = 0; i < 20; i++)
            {
                Thread.Sleep(400);
                foreach (var g in Coz(Al(kok), out pr))
                    if (!once.Contains(g.Anahtar))
                    {
                        Al(kok + "?Function=SetInputName&Input=" + Uri.EscapeDataString(g.Anahtar) + "&Value=" + Uri.EscapeDataString(ad));
                        return g.Anahtar;
                    }
            }
            throw new Exception(Dil.T("giriş eklendi ama vMix'te bulunamadı, adı verilemedi", "input added but not found in vMix, could not name it", "Eingang hinzugefügt, aber in vMix nicht gefunden; Name nicht gesetzt"));
        }
    }

    // ================= vMix tuşları (v6.3): Preview, Program, Key 1–8, geçişler ve ses; Stream Deck olmadan ekrandan =================
    // Tuş, vMix girişini sıra numarasıyla değil değişmeyen "key" değeriyle saklar; giriş silinip yeniden eklenirse aynı isimli tek girişe bağlanır.
    class VmixTus
    {
        public string Tur = "";              // "" boş, onizle, yayin, key, islev, komut (kayıt, stream, tam ekran), video, ptz (No = pozisyon, Giris = "ip;port;bağlantı")
        public string Giris = "", Ad = "";   // vMix input key ve son bilinen adı
        public string Yazi = "";             // Key tuşunun şeridinde "KEY 1" yerine yazan isim
        public int No = 1;                   // Key 1–8 ya da Stinger 1–4
        public string Gecis = "cut";
        public int Sure;                     // geçiş süresi (ms); 0 = vMix'teki aynı geçiş düğmesinin süresi
        public int Resim = 2;                // küçük görüntü kaç saniyede bir yenilensin; 0 kapalı
        public VmixTus Kopya() { return (VmixTus)MemberwiseClone(); }
        public bool GirisIster { get { return Tur == "onizle" || Tur == "yayin" || Tur == "key" || Tur == "keyon" || Tur == "video"; } }
    }

    // Elgato yedeği / profil dosyası (zip): sayfaların manifest.json'larından Kamil vMix Panel eklentisinin tuşlarını okur
    static class StreamDeckYedek
    {
        const string OnEk = "com.kamil.vmixpanel.vmix.", PanelOnEk = "com.kamil.vmixpanel.", KulaklikOnEk = "com.kamil.kulaklik.", Efektler = "com.elgato.streamdeck.soundboard.playaudio";
        const string Zipte = "zip:";   // tuş resmi henüz yedeğin içinde
        static readonly string[] Kulakliklar = { "tascam", "airpods", "castor", "realtek", "px8" };   // Voicemeeter'daki düğme sırası
        public static bool VarsayilanAd(string ad) { return KulaklikAdlari.Contains(ad) || ad == "Castor" || ad == "Tascam"; }
        static readonly string[] KulaklikAdlari = { "Castor Pro", "AirPods", "AKG", "Realtek", "PX8" };
        public class Sayfa
        {
            public string Aygit = "", Ornek = "";
            public int Sutun = 1, Satir = 1, Atlanan;
            public int EfektSes = -1;            // ses efektlerinin en sık düzeyi; -1: efekt yok
            public string EfektCikisKimlik = "";
            public Dictionary<string, VmixTus> Tuslar = new Dictionary<string, VmixTus>();
            public List<Sayfa> Butun;            // dolu: "bütün sayfalar" seçeneği (sayfalar sırasıyla, klasörler sonda)
            public string Kimlik = "", Kok = ""; // sayfanın klasörü ve ait olduğu profil
        }
        const string KlasorAc = "klasor:", KlasorGeri = "geri:";

        public static List<Sayfa> Oku(Stream kaynak)
        {
            var sonuc = new List<Sayfa>(); var hepsi = new List<Sayfa>();
            var dosyalar = new Dictionary<string, object>();
            using (var zip = new ZipArchive(kaynak, ZipArchiveMode.Read, true))
                foreach (var e in zip.Entries.Where(x => x.Name.Equals("manifest.json", StringComparison.OrdinalIgnoreCase)))
                    try { using (var r = new StreamReader(e.Open(), Encoding.UTF8)) dosyalar[e.FullName.Replace('\\', '/')] = Json.Coz(r.ReadToEnd().TrimStart('\uFEFF')); }
                    catch { }
            foreach (var kv in dosyalar)
            {
                var denetleyiciler = Json.Dizi(kv.Value, "Controllers");
                if (denetleyiciler.Count == 0) denetleyiciler = new List<object> { kv.Value };
                foreach (var c in denetleyiciler)
                {
                    var eylemler = Json.Al(c, "Actions") as Dictionary<string, object>;
                    var tur = Json.Yazi(c, "Type");
                    if (eylemler == null || (tur != null && tur != "Keypad")) continue;
                    var s = new Sayfa();
                    foreach (var e in eylemler)
                    {
                        var yer = e.Key.Split(',');   // "sütun,satır"
                        int sutun, satir;
                        if (yer.Length != 2 || !int.TryParse(yer[0], out sutun) || !int.TryParse(yer[1], out satir) || sutun < 0 || satir < 0 || sutun >= TusAyar.EnCokSutun || satir >= TusAyar.EnCokSatir) continue;
                        s.Sutun = Math.Max(s.Sutun, sutun + 1); s.Satir = Math.Max(s.Satir, satir + 1);
                        var t = Tus(Json.Yazi(e.Value, "UUID") ?? "", Json.Al(e.Value, "Settings"));
                        if (t == null) s.Atlanan++; else s.Tuslar[TusAyar.Yer(satir, sutun)] = t;
                        // Tuşun kendi resmi ve başlığı varsa birlikte gelsin (kulaklık tuşlarının resmini eklenti çiziyor, yedekteki eski kalıyor)
                        if (t != null && (t.Tur == "efekt" || t.Tur == "sistem" || t.Tur == "sayfa" && t.Gecis != "sayfano"))
                        {
                            var durumlar = Json.Dizi(e.Value, "States"); var resim = durumlar.Count > 0 ? Json.Yazi(durumlar[0], "Image") : null;
                            if (!string.IsNullOrEmpty(resim)) t.Ad = Zipte + kv.Key.Substring(0, kv.Key.LastIndexOf('/') + 1) + resim;
                            var baslik = durumlar.Count > 0 && t.Tur != "efekt" && !string.Equals(Json.Yazi(durumlar[0], "ShowTitle"), "false", StringComparison.OrdinalIgnoreCase) ? Json.Yazi(durumlar[0], "Title") : null;
                            if (!string.IsNullOrEmpty(baslik)) t.Yazi = Regex.Replace(baslik, @"\s+", " ").Trim();
                        }
                    }
                    int konum = kv.Key.LastIndexOf("Profiles/", StringComparison.OrdinalIgnoreCase);
                    if (konum >= 0) { s.Kok = kv.Key.Substring(0, konum); s.Kimlik = kv.Key.Substring(konum + 9).Split('/')[0].ToLowerInvariant(); }
                    hepsi.Add(s);
                    if (s.Tuslar.Count == 0) continue;
                    var sesler = eylemler.Values.Where(x => Json.Yazi(x, "UUID") == Efektler).Select(x => Json.Al(x, "Settings")).ToList();
                    if (sesler.Count > 0)
                    {
                        int n; s.EfektSes = sesler.Select(x => int.TryParse(Json.Yazi(x, "volume") ?? "", out n) ? Math.Max(0, Math.Min(100, n)) : 100).GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
                        s.EfektCikisKimlik = sesler.Select(x => Json.Yazi(x, "outputType") ?? "").GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
                    }
                    // Aygıt adı profilin kendi manifest'inde: …/X.sdProfile/Profiles/<sayfa>/manifest.json → …/X.sdProfile/manifest.json
                    int i = kv.Key.LastIndexOf("Profiles/", StringComparison.OrdinalIgnoreCase);
                    object profil;
                    string model = i >= 0 && dosyalar.TryGetValue(kv.Key.Substring(0, i) + "manifest.json", out profil) ? Json.Yazi(profil, "Device.Model") ?? "" : "";
                    s.Aygit = model == "UI Stream Deck" ? "Virtual Stream Deck" : "Stream Deck";
                    s.Ornek = string.Join(", ", s.Tuslar.Values.Select(t => t.Yazi != "" ? t.Yazi : t.Tur == "efekt" || t.Tur == "vm" || t.Tur == "ses" || t.Tur == "altyazi" ? "" : t.Tur == "cihaz" ? SesCihazi.Kisa(t.Ad) : t.Tur == "sistem" ? Sistem.Etiket(t) : t.Ad).Where(x => x != "").Distinct().Take(3));
                    sonuc.Add(s);
                }
            }
            var butunler = Butunler(hepsi, dosyalar);
            // Tek sayfa alınırken klasör tuşlarının gideceği yer yok
            foreach (var s in sonuc)
                foreach (var y in s.Tuslar.Where(x => x.Value.Giris.StartsWith(KlasorAc) || x.Value.Giris.StartsWith(KlasorGeri)).Select(x => x.Key).ToList()) { s.Tuslar.Remove(y); s.Atlanan++; }
            sonuc.RemoveAll(s => s.Tuslar.Count == 0);
            return butunler.Concat(sonuc.OrderByDescending(s => s.Aygit == "Virtual Stream Deck").ThenByDescending(s => s.Tuslar.Count)).ToList();
        }

        // Her profil için: sayfaları Stream Deck'teki sırayla, klasörleri sona ekleyip klasör / geri tuşlarını Sayfa tuşuna çevirir
        static List<Sayfa> Butunler(List<Sayfa> hepsi, Dictionary<string, object> dosyalar)
        {
            var l = new List<Sayfa>();
            foreach (var profil in hepsi.Where(x => x.Kok != "").GroupBy(x => x.Kok))
            {
                object m; if (!dosyalar.TryGetValue(profil.Key + "manifest.json", out m)) continue;
                var sayfa = profil.GroupBy(x => x.Kimlik).ToDictionary(g => g.Key, g => g.First());
                Func<string, Sayfa> bul = id => { Sayfa x; return sayfa.TryGetValue(id.ToLowerInvariant(), out x) ? x : null; };
                var sira = Json.Dizi(m, "Pages.Pages").Select(x => bul(Convert.ToString(x))).Where(x => x != null).ToList();
                var ust = new Dictionary<Sayfa, int>();   // klasör sayfası → açıldığı sayfanın sırası
                for (int i = 0; i < sira.Count; i++)
                    foreach (var t in sira[i].Tuslar.Values.Where(x => x.Giris.StartsWith(KlasorAc)))
                    {
                        var c = bul(t.Giris.Substring(KlasorAc.Length));
                        if (c != null && !sira.Contains(c)) { sira.Add(c); ust[c] = i; }
                    }
                if (sira.Count < 2 || sira.All(x => x.Tuslar.Count == 0)) continue;
                var b = new Sayfa { Aygit = profil.Select(x => x.Aygit).FirstOrDefault(x => x != "") ?? "Stream Deck", Butun = new List<Sayfa>() };
                foreach (var s in sira.Take(TusAyar.EnCokSayfa))
                {
                    var k = new Sayfa { Sutun = s.Sutun, Satir = s.Satir, Atlanan = s.Atlanan };
                    foreach (var e in s.Tuslar)
                    {
                        var t = e.Value.Kopya(); int hedef = -1;
                        if (t.Giris.StartsWith(KlasorAc)) { var c = bul(t.Giris.Substring(KlasorAc.Length)); hedef = c == null ? -1 : sira.IndexOf(c); }
                        else if (t.Giris.StartsWith(KlasorGeri)) { int u; hedef = ust.TryGetValue(s, out u) ? u : -1; }
                        else { k.Tuslar[e.Key] = t; continue; }
                        if (hedef < 0 || hedef >= TusAyar.EnCokSayfa) { k.Atlanan++; continue; }
                        t.Giris = ""; t.No = hedef + 1; k.Tuslar[e.Key] = t;
                    }
                    b.Butun.Add(k);
                }
                b.Sutun = b.Butun.Max(x => x.Sutun); b.Satir = b.Butun.Max(x => x.Satir); b.Atlanan = b.Butun.Sum(x => x.Atlanan);
                foreach (var k in b.Butun) foreach (var e in k.Tuslar) b.Tuslar[b.Butun.IndexOf(k) + ":" + e.Key] = e.Value;   // sayım ve ses ayarı için
                var ses = profil.Where(x => x.EfektSes >= 0).OrderByDescending(x => x.Tuslar.Count(t => t.Value.Tur == "efekt")).FirstOrDefault();
                if (ses != null) { b.EfektSes = ses.EfektSes; b.EfektCikisKimlik = ses.EfektCikisKimlik; }
                l.Add(b);
            }
            return l.OrderByDescending(x => x.Aygit == "Virtual Stream Deck").ThenByDescending(x => x.Tuslar.Count).ToList();
        }

        // Seçilen sayfanın tuş resimlerini yedekten çıkarıp logo klasörüne koyar
        public static void Resimler(Stream kaynak, Sayfa s)
        {
            using (var zip = new ZipArchive(kaynak, ZipArchiveMode.Read, true))
                foreach (var t in s.Tuslar.Values.Where(x => x.Ad.StartsWith(Zipte)))
                {
                    var ad = t.Ad.Substring(Zipte.Length); t.Ad = "";
                    var girdi = zip.Entries.FirstOrDefault(x => x.FullName.Replace('\\', '/') == ad);
                    if (girdi == null) continue;
                    var gecici = Path.Combine(Path.GetTempPath(), Path.GetFileName(ad));
                    try
                    {
                        using (var k = girdi.Open()) using (var h = File.Create(gecici)) k.CopyTo(h);
                        t.Ad = TusLogo.Kopyala(gecici);
                    }
                    catch { }
                    finally { try { File.Delete(gecici); } catch { } }
                }
        }

        // "{0.0.0.00000000}.{kimlik}" → Windows'taki cihaz adı ("Hoparlör (Aygıt)")
        public static string CikisAdi(string kimlik)
        {
            var m = Regex.Match(kimlik, @"\.(\{[0-9a-fA-F-]+\})$");
            if (!m.Success || Path.DirectorySeparatorChar != '\\') return "";
            try
            {
                using (var kok = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry64))
                using (var a = kok.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\Render\" + m.Groups[1].Value + @"\Properties"))
                {
                    if (a == null) return "";
                    var ad = a.GetValue("{a45c254e-df1c-4efd-8020-67d146a850e0},2") as string; var aygit = a.GetValue("{b3f8fa53-0004-438e-9003-51a46e139bfc},6") as string;
                    return ad == null ? "" : aygit == null ? ad : ad + " (" + aygit + ")";
                }
            }
            catch { return ""; }
        }

        const string AltyaziOnEk = "com.technoscope.canlialtyazi.", CihazOnEk = "com.kamil.sescihazi.";
        const string SistemOnEk = "com.elgato.streamdeck.system.", SayfaOnEk = "com.elgato.streamdeck.page.", ProfilOnEk = "com.elgato.streamdeck.profile.";
        const string PencereOnEk = "com.elgato.window-mover.";
        static readonly string[][] PencereDuzeni =
        {
            new[] { "leftHalf", "wsol" }, new[] { "rightHalf", "wsag" }, new[] { "topHalf", "wust" }, new[] { "bottomHalf", "walt" },
            new[] { "leftThird", "wsol13" }, new[] { "centerThird", "worta13" }, new[] { "rightThird", "wsag13" },
            new[] { "topThird", "wust13" }, new[] { "middleThird", "wortay13" }, new[] { "bottomThird", "walt13" }
        };
        static VmixTus SistemTusu(string gecis, string deger) { deger = (deger ?? "").Trim(); return deger == "" ? null : new VmixTus { Tur = "sistem", Gecis = gecis, Giris = deger, Resim = 0 }; }
        // Elgato kısayolu: KeyModifiers 1 Shift, 2 Ctrl, 4 Alt, 8 Win
        static string Kisayol(object ayar)
        {
            var l = new List<string>();
            foreach (var h in Json.Dizi(ayar, "Hotkeys"))
            {
                int kod, ek; if (!int.TryParse(Json.Yazi(h, "VKeyCode") ?? "", out kod) || kod <= 0 || !int.TryParse(Json.Yazi(h, "KeyModifiers") ?? "", out ek)) continue;
                var p = new List<string>();
                if ((ek & 2) != 0) p.Add("Ctrl"); if ((ek & 4) != 0) p.Add("Alt"); if ((ek & 1) != 0) p.Add("Shift"); if ((ek & 8) != 0) p.Add("Win");
                p.Add(kod >= '0' && kod <= '9' ? ((char)kod).ToString() : ((Keys)kod).ToString());
                l.Add(string.Join("+", p.ToArray()));
            }
            return string.Join(",", l.ToArray());
        }
        static VmixTus Tus(string uuid, object ayar)
        {
            if (uuid == SistemOnEk + "openapp")
            {
                var paket = Json.Yazi(ayar, "bundle_id") ?? "";
                return SistemTusu("sprogram", paket.Contains("!") ? "shell:AppsFolder\\" + paket : (Json.Yazi(ayar, "exec") ?? Json.Yazi(ayar, "source") ?? Json.Yazi(ayar, "path") ?? "").Trim('"'));
            }
            if (uuid == SistemOnEk + "open") { var yol = (Json.Yazi(ayar, "path") ?? "").Trim().Trim('"'); return SistemTusu(yol.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? "sprogram" : "sdosya", yol); }
            if (uuid == SistemOnEk + "website") return SistemTusu("sweb", Json.Yazi(ayar, "path") ?? Json.Yazi(ayar, "url"));
            if (uuid == SistemOnEk + "hotkey") return SistemTusu("skisayol", Kisayol(ayar));
            if (uuid == SistemOnEk + "text")
            {
                var metin = Json.Yazi(ayar, "pastedText") ?? "";
                return metin == "" ? null : new VmixTus { Tur = "sistem", Gecis = "smetin", Resim = 0, Giris = metin + (string.Equals(Json.Yazi(ayar, "isSendingEnter"), "true", StringComparison.OrdinalIgnoreCase) ? "\n" : "") };
            }
            if (uuid.StartsWith(PencereOnEk))
            {
                string ne = uuid.Substring(PencereOnEk.Length), yerAdi = Json.Yazi(ayar, "configuredBounds") ?? "", gc = null, konum = null;
                if (ne == "maximize") gc = "wtam";
                else if (ne == "layout") gc = PencereDuzeni.Where(x => x[0] == yerAdi).Select(x => x[1]).FirstOrDefault();
                else if (ne == "custom")
                {
                    var k = Json.Al(ayar, "customBounds");
                    konum = string.Join(",", Json.Yazi(k, "x"), Json.Yazi(k, "y"), Json.Yazi(k, "width"), Json.Yazi(k, "height"));
                    if (PencereYeri.Konum(konum) != null) gc = "wozel";
                }
                return gc == null ? null : new VmixTus { Tur = "sistem", Gecis = gc, Resim = 0, Giris = PencereYeri.Yaz(PencereYeri.EkranNo(Json.Yazi(ayar, "screenId")), konum) };
            }
            if (uuid == SayfaOnEk + "next") return new VmixTus { Tur = "sayfa", Gecis = "sayfaileri", Resim = 0 };
            if (uuid == SayfaOnEk + "previous") return new VmixTus { Tur = "sayfa", Gecis = "sayfageri", Resim = 0 };
            if (uuid == SayfaOnEk + "indicator") return new VmixTus { Tur = "sayfa", Gecis = "sayfano", Resim = 0 };
            if (uuid == SayfaOnEk + "goto")
            {
                int n; return int.TryParse(Json.Yazi(ayar, "PageIndex") ?? "", out n) && n >= 1 && n <= TusAyar.EnCokSayfa ? new VmixTus { Tur = "sayfa", Gecis = "sayfagit", No = n, Resim = 0 } : null;
            }
            if (uuid == ProfilOnEk + "openchild") return new VmixTus { Tur = "sayfa", Gecis = "sayfagit", Resim = 0, Giris = KlasorAc + (Json.Yazi(ayar, "ProfileUUID") ?? "") };
            if (uuid == ProfilOnEk + "backtoparent") return new VmixTus { Tur = "sayfa", Gecis = "sayfagit", Resim = 0, Giris = KlasorGeri, Yazi = Dil.T("← Geri", "← Back", "← Zurück") };
            if (uuid.StartsWith(AltyaziOnEk))
            {
                string komut = uuid.Substring(AltyaziOnEk.Length), deger = Json.Yazi(ayar, "deger") ?? "";
                if (!CanliAltyazi.Komutlar.Any(x => x[0] == komut)) return null;
                var at = new VmixTus { Tur = "altyazi", Gecis = "ca_" + komut, Resim = 0 };
                if (komut == "dil" || komut == "hedef") { at.Giris = deger; at.Ad = deger.ToUpperInvariant(); }
                if (komut == "kayit") at.Ad = deger;
                return at;
            }
            if (uuid == CihazOnEk + "giris" || uuid == CihazOnEk + "cikis")
            {
                var id = Json.Yazi(ayar, "deviceId") ?? ""; var rol = Json.Yazi(ayar, "role") ?? "";
                return id == "" ? null : new VmixTus { Tur = "cihaz", Gecis = uuid.EndsWith("giris") ? "cgiris" : "ccikis", Giris = id, Ad = Json.Yazi(ayar, "deviceName") ?? "", Sure = rol == "varsayilan" ? 1 : rol == "iletisim" ? 2 : 0, Resim = 0 };
            }
            if (uuid == KulaklikOnEk + "mikrofon")
            {
                var mikler = Json.Al(ayar, "mics") as List<object>;
                if (mikler == null) return null;
                var secilen = mikler.Where(x => (Json.Yazi(x, "key") ?? "") != "").ToList();
                return secilen.Count == 0 ? null : new VmixTus { Tur = "ses", Gecis = "ackapat", Resim = 0, Giris = string.Join(";", secilen.Select(x => Json.Yazi(x, "key"))), Ad = string.Join(VmixMotor.AdAyraci.ToString(), secilen.Select(x => Json.Yazi(x, "title") ?? "")) };
            }
            if (uuid == Efektler)
            {
                var yol = Json.Yazi(ayar, "path") ?? "";
                return yol == "" ? null : new VmixTus { Tur = "efekt", Gecis = "cal", Giris = Path.DirectorySeparatorChar == '\\' ? yol.Replace('/', '\\') : yol };
            }
            if (uuid.StartsWith(KulaklikOnEk))
            {
                int i = Array.IndexOf(Kulakliklar, uuid.Substring(KulaklikOnEk.Length));
                return i < 0 ? null : new VmixTus { Tur = "vm", Gecis = "dugme", No = i + 1, Yazi = KulaklikAdlari[i] };
            }
            if (uuid.StartsWith(PanelOnEk))
            {
                var id = uuid.Substring(PanelOnEk.Length).Replace(".", "");   // abone.oynat → aboneoynat
                if (PanelTus.Kimlikler.Contains(id))
                {
                    var pt = new VmixTus { Tur = "panel", Gecis = id }; int no;
                    if (id == "isimlik" || id == "hazir") pt.Giris = (int.TryParse(Json.Yazi(ayar, "no") ?? "", out no) && no > 0 ? no : 1).ToString();
                    return pt;
                }
            }
            if (!uuid.StartsWith(OnEk)) return null;
            string tur = uuid.Substring(OnEk.Length), gecis = Json.Yazi(ayar, "gecis") ?? "";
            if (tur == "cut" || tur == "fade" || tur == "stinger" || tur == "merge") { gecis = tur; tur = "islev"; }   // eklentinin eski tuşları
            if (tur == "islev" && gecis == "key") tur = "key";
            if (tur != "onizle" && tur != "yayin" && tur != "key" && tur != "islev") return null;
            if (tur == "islev" && !VmixMotor.Gecisler.Any(g => g[0] == gecis)) return null;   // fonksiyonu seçilmemiş tuş
            Func<string, int, int> sayi = (ad, yoksa) => { int n; return int.TryParse(Json.Yazi(ayar, ad) ?? "", out n) && n >= 0 ? n : yoksa; };
            var t = new VmixTus { Tur = tur, No = Math.Max(1, Math.Min(8, sayi("no", 1))), Sure = Math.Min(60000, sayi("gecisSure", 0)) };
            t.Resim = Math.Min(60, sayi("resim", tur == "islev" ? 0 : 2));
            if (tur == "islev") t.Gecis = gecis;
            else
            {
                t.Giris = Json.Yazi(ayar, "giris") ?? ""; t.Ad = Json.Yazi(ayar, "girisAd") ?? "";
                if (tur == "key") t.Yazi = (Json.Yazi(ayar, "yazi") ?? "").Trim();
            }
            return t;
        }
    }

    class TusAyar
    {
        public const int EnCokSutun = 50, EnCokSatir = 50;
        public static readonly string[] Kanallar = { "master", "a", "b", "c", "d", "e", "f", "g" };
        public int Sutun = 8, Satir = 6, SesAdim = 5, GainAdim = 1, EfektSes = 100;
        public string VmDosya = "";      // Voicemeeter Macro Buttons dosyası; boş: kendisi bulur
        public string EfektCikis = "";   // ses efektlerinin çalacağı cihaz; boş: Windows varsayılanı
        public bool Ustte = true;
        public class GirisSesi { public string Key = "", Ad = ""; }
        // Ayrı pencerenin görünüşü ve davranışı (Virtual Stream Deck'teki gibi)
        public int TusBoy = 104, KenarKalin = 1, Opaklik = 100;
        public bool Cerceve = true, Imlecte, BosGizle, AyrilincaGizle, KullanincaGizle;
        public string CerceveRenk = "#1E1E1E", KenarRenk = "#BFBFBF", Kisayol = "";
        public string Konum = "";   // Konum: ayrı pencerenin yeri "x,y"
        // Sayfalar: her biri "satır,sütun" → tuş; sütun / satır azalınca gizlenen tuş silinmez. T = açık sayfa.
        public const int EnCokSayfa = 20;
        public List<Dictionary<string, VmixTus>> Sayfalar = new List<Dictionary<string, VmixTus>> { new Dictionary<string, VmixTus>() };
        public int Sayfa;
        public Dictionary<string, VmixTus> T { get { return Sayfalar[Math.Max(0, Math.Min(Sayfalar.Count - 1, Sayfa))]; } }
        public void SayfaSayisi(int n) { while (Sayfalar.Count < Math.Min(EnCokSayfa, n)) Sayfalar.Add(new Dictionary<string, VmixTus>()); }
        public void SayfaSil()
        {
            if (Sayfalar.Count < 2) return;
            var acik = Acik;   // eski ortak ses seçimi silmeden önce dağıtılsın
            int no = Math.Max(0, Math.Min(Sayfalar.Count - 1, Sayfa));
            Sayfalar.RemoveAt(no);
            foreach (var t in Sayfalar.SelectMany(x => x.Values)) if (t.Tur == "sayfa" && t.Gecis == "sayfagit" && t.No > no + 1) t.No--;   // numaralar kayınca tuşlar aynı sayfaya gitsin
            Sayfa = Math.Max(0, Math.Min(Sayfalar.Count - 1, Sayfa));
        }

        // Ses çubukları her sayfanın kendisine aittir (v6.40): tuşların altında gösterilen kanallar ve girişler
        public class SayfaSesi { public HashSet<string> Ses = new HashSet<string>(); public List<GirisSesi> Girisler = new List<GirisSesi>(); }
        readonly Dictionary<Dictionary<string, VmixTus>, SayfaSesi> sesler = new Dictionary<Dictionary<string, VmixTus>, SayfaSesi>();
        bool sesSayfali;   // false: eski ayar, seçim bütün sayfalar için ortaktı
        SayfaSesi SayfaninSesi(Dictionary<string, VmixTus> sayfa) { SayfaSesi x; if (!sesler.TryGetValue(sayfa, out x)) sesler[sayfa] = x = new SayfaSesi(); return x; }
        SayfaSesi Acik { get { if (!sesSayfali) SesDagit(SayfaninSesi(Sayfalar[0])); return SayfaninSesi(T); } }
        public HashSet<string> Ses { get { return Acik.Ses; } set { Acik.Ses = value; } }
        public List<GirisSesi> Girisler { get { return Acik.Girisler; } set { Acik.Girisler = value; } }
        // Ortak seçimi vMix tuşu olan sayfalara verir (hiçbirinde yoksa ilk sayfaya)
        public void SesDagit(SayfaSesi ortak)
        {
            sesSayfali = true; sesler.Clear();
            var vmix = new[] { "onizle", "yayin", "key", "islev", "komut", "video", "ptz", "keyon", "panel" };
            var hedef = Sayfalar.Where(x => x.Values.Any(t => vmix.Contains(t.Tur))).ToList();
            if (hedef.Count == 0) hedef.Add(Sayfalar[0]);
            foreach (var h in hedef) sesler[h] = new SayfaSesi { Ses = new HashSet<string>(ortak.Ses), Girisler = ortak.Girisler.ToList() };
        }
        // Bütün sayfalar değişirken (yedek, hazır ayar) seçimler kaybolmasın
        public void SayfalariDegistir(List<Dictionary<string, VmixTus>> yeni, bool sirayla)
        {
            var ortak = new SayfaSesi { Ses = Ses, Girisler = Girisler };
            var eski = Sayfalar.Select(SayfaninSesi).ToList();
            var vmixli = eski.FirstOrDefault(x => x.Ses.Count + x.Girisler.Count > 0);
            Sayfalar = yeni; Sayfa = 0;
            if (!sirayla) SesDagit(ortak.Ses.Count + ortak.Girisler.Count > 0 || vmixli == null ? ortak : vmixli);
            else { sesler.Clear(); for (int i = 0; i < yeni.Count && i < eski.Count; i++) sesler[yeni[i]] = eski[i]; }
        }

        public static string Yer(int satir, int sutun) { return satir + "," + sutun; }
        public VmixTus Al(string yer) { VmixTus t; return T.TryGetValue(yer, out t) ? t : null; }

        public List<string> Satirlar()
        {
            Func<string, string> tek = s => (s ?? "").Replace("\r", " ").Replace("\n", " ");
            var acik = Acik;   // eski ortak seçim sayfalara dağıtılmış olsun
            var l = new List<string>
            {
                "T|sutun|" + Sutun, "T|satir|" + Satir, "T|ustte|" + (Ustte ? 1 : 0), "T|konum|" + Konum,
                "T|tusBoy|" + TusBoy, "T|cerceve|" + (Cerceve ? 1 : 0), "T|cerceveRenk|" + CerceveRenk, "T|kenarRenk|" + KenarRenk, "T|kenarKalin|" + KenarKalin, "T|opaklik|" + Opaklik, "T|kisayol|" + Kisayol,
                "T|sesSayfali|1", "T|imlecte|" + (Imlecte ? 1 : 0), "T|bosGizle|" + (BosGizle ? 1 : 0), "T|ayrilincaGizle|" + (AyrilincaGizle ? 1 : 0), "T|kullanincaGizle|" + (KullanincaGizle ? 1 : 0), "T|sesAdim|" + SesAdim, "T|gainAdim|" + GainAdim, "T|efektSes|" + EfektSes, "T|efektCikis|" + EfektCikis, "T|vmDosya|" + VmDosya
            };
            for (int sn = 0; sn < Sayfalar.Count; sn++)
            {
                var x = SayfaninSesi(Sayfalar[sn]); var on = sn == 0 ? "T|" : "T|s" + sn + ".";
                l.Add(on + "ses|" + string.Join(",", Kanallar.Where(k => x.Ses.Contains(k))));
                for (int i = 0; i < x.Girisler.Count; i++) l.Add(on + "giris" + i + "|" + tek(x.Girisler[i].Key) + "|" + tek(x.Girisler[i].Ad));
            }
            if (Sayfalar.Count > 1) { l.Add("T|sayfaSayisi|" + Sayfalar.Count); l.Add("T|sayfa|" + Sayfa); }
            for (int sn = 0; sn < Sayfalar.Count; sn++)
            {
                var on = sn == 0 ? "" : "s" + sn + ".";   // ilk sayfa eski biçimde kalır
                foreach (var kv in Sayfalar[sn].Where(x => x.Value.Tur != "").OrderBy(x => x.Key))
                {
                    l.Add("T|" + on + "k" + kv.Key + "|" + string.Join("|", kv.Value.Tur, kv.Value.No, kv.Value.Gecis, kv.Value.Sure, kv.Value.Resim, kv.Value.Tur == "sistem" ? Uri.EscapeDataString(kv.Value.Giris ?? "") : tek(kv.Value.Giris), tek(kv.Value.Ad)));
                    if (kv.Value.Yazi.Trim() != "") l.Add("T|" + on + "y" + kv.Key + "|" + tek(kv.Value.Yazi.Trim()));
                }
            }
            return l;
        }

        void TusOku(string ad, string deger)
        {
            if (Regex.IsMatch(ad, @"^y\d+,\d+$")) { var t = Al(ad.Substring(1)); if (t != null) t.Yazi = deger; }   // tuşun kendi satırından sonra gelir
            else if (Regex.IsMatch(ad, @"^k\d+,\d+$"))
            {
                var p = deger.Split(new[] { '|' }, 7); int no, sure, resim;
                if (p.Length != 7 || !new[] { "onizle", "yayin", "key", "islev", "komut", "video", "ptz", "keyon", "panel", "efekt", "vm", "ses", "altyazi", "cihaz", "sayfa", "sistem" }.Contains(p[0]) || !int.TryParse(p[1], out no) || !int.TryParse(p[3], out sure) || !int.TryParse(p[4], out resim)) return;
                T[ad.Substring(1)] = new VmixTus
                {
                    Tur = p[0], No = p[0] == "ptz" ? Math.Max(0, Math.Min(Ptz.EnCok, no)) : Math.Max(1, Math.Min(p[0] == "vm" ? Voicemeeter.EnCok : p[0] == "sayfa" ? TusAyar.EnCokSayfa : 8, no)), Gecis = VmixMotor.Gecisler.Any(g => g[0] == p[2]) || VmixMotor.Ekler.Any(g => g[0] == p[0] && g[1] == p[2]) ? p[2] : "cut",
                    Sure = Math.Max(0, Math.Min(60000, sure)), Resim = Math.Max(0, Math.Min(60, resim)), Giris = p[0] == "sistem" ? Uri.UnescapeDataString(p[5]) : p[5], Ad = p[6]
                };
            }
        }

        public void Oku(string ad, string deger)
        {
            int n; bool sayi = int.TryParse(deger, out n);
            // Tuş satırı: "k r,c" ilk sayfaya, "sN.k r,c" N numaralı sayfaya gider (açık sayfa değişmez)
            var sm = Regex.Match(ad, @"^(?:s(\d{1,3})\.)?([ky]\d+,\d+)$");
            if (sm.Success)
            {
                int hedef = sm.Groups[1].Success ? int.Parse(sm.Groups[1].Value) : 0; if (hedef >= EnCokSayfa) return;
                SayfaSayisi(hedef + 1); int eski = Sayfa; Sayfa = hedef; TusOku(sm.Groups[2].Value, deger); Sayfa = eski; return;
            }
            var sesm = Regex.Match(ad, @"^(?:s(\d{1,3})\.)?(ses|girisSes|giris\d+)$");
            if (sesm.Success)
            {
                int hedef = sesm.Groups[1].Success ? int.Parse(sesm.Groups[1].Value) : 0; if (hedef >= EnCokSayfa) return;
                SayfaSayisi(hedef + 1); var x = SayfaninSesi(Sayfalar[hedef]); var ne = sesm.Groups[2].Value;
                if (ne == "ses") x.Ses = new HashSet<string>(deger.Split(',').Where(k => Kanallar.Contains(k)));
                else if (ne == "girisSes") { var p = deger.Split(new[] { '|' }, 3); if (p.Length == 3 && p[0] == "1") x.Girisler.Add(new GirisSesi { Key = p[1], Ad = p[2] }); }   // v6.5 ve öncesi: tek giriş
                else { var p = deger.Split(new[] { '|' }, 2); if (p.Length == 2) x.Girisler.Add(new GirisSesi { Key = p[0], Ad = p[1] }); }
                return;
            }
            if (ad == "sesSayfali") sesSayfali = deger == "1";
            else if (ad == "sayfaSayisi" && sayi) SayfaSayisi(n);
            else if (ad == "sayfa" && sayi) Sayfa = Math.Max(0, Math.Min(EnCokSayfa - 1, n));
            else if (ad == "sutun" && sayi) Sutun = Math.Max(1, Math.Min(EnCokSutun, n));
            else if (ad == "satir" && sayi) Satir = Math.Max(1, Math.Min(EnCokSatir, n));
            else if (ad == "ustte") Ustte = deger == "1";
            else if (ad == "konum") Konum = deger;
            else if (ad == "tusBoy" && sayi) TusBoy = Math.Max(40, Math.Min(200, n));
            else if (ad == "cerceve") Cerceve = deger == "1";
            else if (ad == "cerceveRenk") CerceveRenk = Cikti.Hex(deger, "#1E1E1E");
            else if (ad == "kenarRenk") KenarRenk = Cikti.Hex(deger, "#BFBFBF");
            else if (ad == "kenarKalin" && sayi) KenarKalin = Math.Max(0, Math.Min(10, n));
            else if (ad == "opaklik" && sayi) Opaklik = Math.Max(20, Math.Min(100, n));
            else if (ad == "kisayol") Kisayol = deger;
            else if (ad == "imlecte") Imlecte = deger == "1";
            else if (ad == "bosGizle") BosGizle = deger == "1";
            else if (ad == "ayrilincaGizle") AyrilincaGizle = deger == "1";
            else if (ad == "kullanincaGizle") KullanincaGizle = deger == "1";
            else if (ad == "sesAdim" && sayi) SesAdim = Math.Max(1, Math.Min(25, n));
            else if (ad == "gainAdim" && sayi) GainAdim = Math.Max(1, Math.Min(12, n));
            else if (ad == "efektSes" && sayi) EfektSes = Math.Max(0, Math.Min(100, n));
            else if (ad == "efektCikis") EfektCikis = deger;
            else if (ad == "vmDosya") VmDosya = deger;
        }
    }

    // vMix'le konuşan arka plan: durumu okur, küçük görüntüleri çeker, komutları sırayla gönderir. Arayüz yalnızca Son'a bakar.
    static class VmixMotor
    {
        public const int EnCokGain = 24;

        public class Seviye
        {
            public int Yuzde = -1, Gain = -1;        // -1: ses / gain yok
            public bool Sessiz, Goruntu, Cagri, Onizlemede, Yayinda, Oynuyor, Dongu;
            public long Sure, Konum;                   // video uzunluğu ve konumu (ms)
            public string Ad = "", No = "", CagriNo = "";
            public HashSet<string> Katman = new HashSet<string>();   // girişin yayında açık olduğu overlay numaraları
            public HashSet<string> KatmanOn = new HashSet<string>();   // yalnız Preview'de açık olduğu overlay numaraları
        }

        public class Durum
        {
            public Dictionary<string, Seviye> D;     // "master", "a"…"g", "giris:<key>"; null = vMix'e ulaşılamıyor
            public List<string[]> Gecis = new List<string[]>();   // vMix'teki geçiş düğmeleri: numara, efekt, süre
            public string Uyari = "bekle";           // "" iyi; bekle, web, kapali, yanit, ag
            public bool[] Kanallar = new bool[5];   // stream 1…5 açık mı
            public bool Kayit, Stream, TamEkran;
        }

        public class Kare { public Bitmap Tam, Kirpik; public bool Kucuk; }   // Kirpik: siyah boşluğu atılmış hali, tamamen karanlıksa null; Kucuk: grafik ekranın %40'ından az

        // v6.12: geçiş dışındaki tuşlar: tür, ayardaki değer, vMix fonksiyonu
        public static readonly string[][] Ekler =
        {
            new[] { "komut", "kayit", "StartRecording" }, new[] { "komut", "stream", "StartStreaming" }, new[] { "komut", "tamekran", "Fullscreen" },
            new[] { "video", "oynat", "PlayPause" }, new[] { "video", "basa", "Restart" }, new[] { "video", "dongu", "Loop" },
            new[] { "ptz", "git", "" },  // vMix'e değil kameraya gider
            new[] { "keyon", "goster", "PreviewOverlayInput" },
            // panelin kendi düğmeleri (vMix gerekmez)
            new[] { "efekt", "cal", "" },
            new[] { "vm", "dugme", "" },
            // vMix mikrofon: seçilen girişlerin sesi aç / kapat
            new[] { "ses", "ackapat", "" },
            // Canlı Altyazı programı ve Windows ses cihazları (vMix gerekmez)
            new[] { "altyazi", "ca_baslat", "" }, new[] { "altyazi", "ca_dil", "" }, new[] { "altyazi", "ca_hedef", "" }, new[] { "altyazi", "ca_kayit", "" }, new[] { "altyazi", "ca_serit", "" },
            new[] { "altyazi", "ca_buyut", "" }, new[] { "altyazi", "ca_kucult", "" }, new[] { "altyazi", "ca_alt", "" }, new[] { "altyazi", "ca_ust", "" }, new[] { "altyazi", "ca_ara", "" },
            new[] { "altyazi", "ca_orijinal", "" }, new[] { "altyazi", "ca_kaynak", "" }, new[] { "altyazi", "ca_takip", "" }, new[] { "altyazi", "ca_kilit", "" }, new[] { "altyazi", "ca_temizle", "" },
            new[] { "cihaz", "cgiris", "" }, new[] { "cihaz", "ccikis", "" },
            // Stream Deck'in kendi eylemleri (vMix gerekmez)
            new[] { "sistem", "sprogram", "" }, new[] { "sistem", "sdosya", "" }, new[] { "sistem", "sweb", "" }, new[] { "sistem", "skisayol", "" }, new[] { "sistem", "smetin", "" },
            new[] { "sistem", "mplay", "" }, new[] { "sistem", "msonraki", "" }, new[] { "sistem", "monceki", "" }, new[] { "sistem", "msesac", "" }, new[] { "sistem", "mseskis", "" }, new[] { "sistem", "msessiz", "" },
            new[] { "sistem", "wsol", "" }, new[] { "sistem", "wsag", "" }, new[] { "sistem", "wust", "" }, new[] { "sistem", "walt", "" }, new[] { "sistem", "wsol13", "" }, new[] { "sistem", "worta13", "" }, new[] { "sistem", "wsag13", "" }, new[] { "sistem", "wust13", "" }, new[] { "sistem", "wortay13", "" }, new[] { "sistem", "walt13", "" }, new[] { "sistem", "wtam", "" }, new[] { "sistem", "wozel", "" },
            // tuş sayfaları arasında geçiş
            new[] { "sayfa", "sayfagit", "" }, new[] { "sayfa", "sayfaileri", "" }, new[] { "sayfa", "sayfageri", "" }, new[] { "sayfa", "sayfano", "" },
            new[] { "panel", "kart", "" },
            new[] { "panel", "isimlik", "" }, new[] { "panel", "aboneoynat", "" }, new[] { "panel", "aboneses", "" }, new[] { "panel", "abonedongu", "" },
            new[] { "panel", "hazir", "" }, new[] { "panel", "hazironceki", "" }, new[] { "panel", "hazirsonraki", "" }, new[] { "panel", "haziruygula", "" },
            new[] { "panel", "kayanyavas", "" }, new[] { "panel", "kayanhizli", "" }, new[] { "panel", "bosyeronceki", "" }, new[] { "panel", "bosyersonraki", "" }, new[] { "panel", "kayan", "" }, new[] { "panel", "canli", "" }, new[] { "panel", "ust", "" }, new[] { "panel", "yer", "" }, new[] { "panel", "saat", "" }
        };
        public static string EkAdi(string id)
        {
            if (PanelTus.Ad(id) != null) return "Panel: " + PanelTus.UzunAd(id);
            if (id.StartsWith("ca_")) return CanliAltyazi.UzunAd(id.Substring(3));
            if (id == "ackapat") return Dil.T("Mikrofon: ses aç / kapat", "Microphone: audio on / off", "Mikrofon: Ton ein / aus");
            if (Sistem.Liste.Any(x => x[0] == id)) return Sistem.UzunAd(id);
            if (id == "sayfagit") return Dil.T("Sayfaya git", "Go to page", "Zu Seite gehen");
            if (id == "sayfaileri") return Dil.T("Sonraki sayfa", "Next page", "Nächste Seite");
            if (id == "sayfageri") return Dil.T("Önceki sayfa", "Previous page", "Vorige Seite");
            if (id == "sayfano") return Dil.T("Açık sayfanın numarasını göster", "Show the current page number", "Aktuelle Seitennummer anzeigen");
            if (id == "cgiris") return Dil.T("Mikrofon / giriş seç", "Select microphone / input", "Mikrofon / Eingang wählen");
            if (id == "ccikis") return Dil.T("Kulaklık / hoparlör seç", "Select headphones / speaker", "Kopfhörer / Lautsprecher wählen");
            return id == "dugme" ? Dil.T("Voicemeeter düğmesi", "Voicemeeter button", "Voicemeeter-Taste")
                : id == "cal" ? Dil.T("Ses efekti çal", "Play sound effect", "Soundeffekt abspielen")
                : id == "goster" ? Dil.T("Key ön izleme (Preview'de göster)", "Key preview (show in Preview)", "Key-Vorschau (in Preview zeigen)")
                : id == "git" ? Dil.T("PTZ kamera: pozisyona git", "PTZ camera: go to preset", "PTZ-Kamera: Position anfahren")
                : id == "kayit" ? Dil.T("Kayıt başlat / durdur", "Start / stop recording", "Aufnahme starten / stoppen")
                : id == "stream" ? Dil.T("Stream başlat / durdur", "Start / stop streaming", "Stream starten / stoppen")
                : id == "tamekran" ? Dil.T("Tam ekran aç / kapat", "Fullscreen on / off", "Vollbild ein / aus")
                : id == "oynat" ? Dil.T("Video: oynat / duraklat", "Video: play / pause", "Video: Start / Pause")
                : id == "basa" ? Dil.T("Video: başa al", "Video: restart", "Video: zum Anfang")
                : Dil.T("Video: döngü", "Video: loop", "Video: Schleife");
        }

        // Ayardaki değer, vMix fonksiyonu
        public static readonly string[][] Gecisler =
        {
            new[] { "cut", "Cut" }, new[] { "fade", "Fade" }, new[] { "stinger", "Stinger" }, new[] { "merge", "Merge" }, new[] { "wipe", "Wipe" }, new[] { "wipereverse", "WipeReverse" },
            new[] { "verticalwipe", "VerticalWipe" }, new[] { "verticalwipereverse", "VerticalWipeReverse" }, new[] { "slide", "Slide" }, new[] { "slidereverse", "SlideReverse" },
            new[] { "verticalslide", "VerticalSlide" }, new[] { "verticalslidereverse", "VerticalSlideReverse" }, new[] { "fly", "Fly" }, new[] { "flyrotate", "FlyRotate" }, new[] { "zoom", "Zoom" },
            new[] { "crosszoom", "CrossZoom" }, new[] { "cube", "Cube" }, new[] { "cubezoom", "CubeZoom" }, new[] { "barndoor", "BarnDoor" }
        };
        public static string GecisFonksiyon(string g) { return Gecisler.First(x => x[0] == g)[1]; }
        public static string GecisAdi(string g) { return Regex.Replace(GecisFonksiyon(g), "(?<=[a-z])(?=[A-Z])", " "); }

        public static volatile Durum Son = new Durum();
        public static volatile string Kok = "http://127.0.0.1:8088/api/";
        public static volatile int Surum;            // her değişiklikte artar; arayüz buna bakıp yeniden çizer
        public static volatile Dictionary<string, int> Istenen = new Dictionary<string, int>();   // küçük görüntüsü istenen girişler → saniye
        static volatile bool calis;
        static bool basladi;
        static readonly object kilit = new object();
        static readonly AutoResetEvent uyan = new AutoResetEvent(false), komutVar = new AutoResetEvent(false), sesVar = new AutoResetEvent(false);
        static readonly Dictionary<string, Kare> kareler = new Dictionary<string, Kare>();
        static readonly List<Kare> atik = new List<Kare>();
        static readonly Queue<Is> isler = new Queue<Is>();
        static readonly Dictionary<string, SesIsi> sesler = new Dictionary<string, SesIsi>();
        static readonly Dictionary<string, DateTime> hatalar = new Dictionary<string, DateTime>();

        class Is { public string Yer, Sorgu, Kok; public DateTime At; }
        class SesIsi { public string Kanal, Kok; public bool Gain, Bekliyor; public int Hedef; public DateTime At; }

        // Pencere ya da sekme açıkken çalışır; kapalıyken vMix'e hiç sorulmaz
        public static void Calistir(bool ac)
        {
            if (ac == calis) return;
            calis = ac;
            if (!ac) return;   // son durum ve görüntüler durur: pencere kısayolla yeniden açılınca hemen dolu gelir
            Surum++;
            if (!basladi)
            {
                basladi = true;
                ServicePointManager.DefaultConnectionLimit = Math.Max(16, ServicePointManager.DefaultConnectionLimit);   // görüntü çekilirken tuş komutu sırada beklemesin
                foreach (var is_ in new ThreadStart[] { DurumDongusu, ResimDongusu, KomutDongusu, SesDongusu }) new Thread(is_) { IsBackground = true }.Start();
            }
            uyan.Set();
        }

        static string Al(string url, int ms)
        {
            var r = (HttpWebRequest)WebRequest.Create(url);
            r.Proxy = null; r.Timeout = ms; r.ReadWriteTimeout = ms;
            using (var y = r.GetResponse())
            using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) return s.ReadToEnd();
        }

        // ---- Durum ----
        public static Durum Coz(string xml)
        {
            var x = new System.Xml.XmlDocument { XmlResolver = null };
            x.LoadXml(xml);
            var s = new Durum { D = new Dictionary<string, Seviye>(), Uyari = "" };
            Action<System.Xml.XmlElement, Seviye> ses = (e, v) =>
            {
                double d; var st = System.Globalization.NumberStyles.Float; var I = System.Globalization.CultureInfo.InvariantCulture;
                // XML'deki değer genlik (0–100); vMix'teki sürgü = genlik^0,25
                if (double.TryParse(e.GetAttribute("volume"), st, I, out d)) v.Yuzde = (int)Math.Round(Math.Pow(Math.Max(0, Math.Min(100, d)) / 100, 0.25) * 100);
                if (double.TryParse(e.GetAttribute("gainDb"), st, I, out d)) v.Gain = (int)Math.Round(d);
                v.Sessiz = string.Equals(e.GetAttribute("muted"), "True", StringComparison.OrdinalIgnoreCase);
            };
            foreach (System.Xml.XmlNode n in x.SelectNodes("/vmix/audio/*"))
            {
                var e = n as System.Xml.XmlElement; if (e == null) continue;
                string ad = e.Name == "master" ? "master" : e.Name.StartsWith("bus") ? e.Name.Substring(3).ToLowerInvariant() : "";
                if (!TusAyar.Kanallar.Contains(ad)) continue;
                var v = new Seviye(); ses(e, v); s.D[ad] = v;
            }
            Func<string, string> metin = yol => { var n = x.SelectSingleNode(yol); return n == null ? "" : n.InnerText.Trim(); };
            string oniz = metin("/vmix/preview"), yayin = metin("/vmix/active");
            Func<string, bool> acik = yol => string.Equals(metin(yol), "True", StringComparison.OrdinalIgnoreCase);
            s.Kayit = acik("/vmix/recording"); s.Stream = acik("/vmix/streaming");
            // Birden çok yayın hedefi varken vMix açık olanları channel1="True" … diye ayrıca yazar; yoksa tek hedef 1. stream'dir
            var yn = x.SelectSingleNode("/vmix/streaming") as System.Xml.XmlElement;
            bool kanalli = yn != null && yn.Attributes.OfType<System.Xml.XmlAttribute>().Any(a => a.Name.StartsWith("channel"));
            for (int i = 0; i < s.Kanallar.Length; i++)
                s.Kanallar[i] = kanalli ? string.Equals(yn.GetAttribute("channel" + (i + 1)), "True", StringComparison.OrdinalIgnoreCase) : i == 0 && s.Stream; s.TamEkran = acik("/vmix/fullscreen");
            var katmanlar = x.SelectNodes("/vmix/overlays/overlay").OfType<System.Xml.XmlElement>().ToList();
            foreach (System.Xml.XmlNode n in x.SelectNodes("/vmix/inputs/input"))
            {
                var e = n as System.Xml.XmlElement; if (e == null || e.GetAttribute("key") == "") continue;
                var v = new Seviye
                {
                    Ad = e.GetAttribute("title"), No = e.GetAttribute("number"), CagriNo = e.GetAttribute("callPassword"),
                    Goruntu = e.GetAttribute("type") != "Audio", Cagri = e.GetAttribute("type") == "VideoCall"
                };
                ses(e, v);
                long ms;
                v.Oynuyor = e.GetAttribute("state") == "Running"; v.Dongu = string.Equals(e.GetAttribute("loop"), "True", StringComparison.OrdinalIgnoreCase);
                if (long.TryParse(e.GetAttribute("duration"), out ms)) v.Sure = ms;
                if (long.TryParse(e.GetAttribute("position"), out ms)) v.Konum = ms;
                v.Onizlemede = v.No != "" && v.No == oniz; v.Yayinda = v.No != "" && v.No == yayin;
                foreach (var k in katmanlar) if (v.No != "" && k.InnerText.Trim() == v.No) (string.Equals(k.GetAttribute("preview"), "True", StringComparison.OrdinalIgnoreCase) ? v.KatmanOn : v.Katman).Add(k.GetAttribute("number"));
                s.D["giris:" + e.GetAttribute("key")] = v;
            }
            foreach (System.Xml.XmlNode n in x.SelectNodes("/vmix/transitions/transition"))
            {
                var e = n as System.Xml.XmlElement; if (e != null) s.Gecis.Add(new[] { e.GetAttribute("number"), e.GetAttribute("effect"), e.GetAttribute("duration") });
            }
            return s;
        }

        // vMix Call girişinin adına vMix her seferinde değişen arama numarasını ekler; uzantıyı da göstermeyiz
        public static string Sade(string ad, string cagriNo)
        {
            string s = Regex.Replace(ad ?? "", @"^Offline\s*-\s*", "", RegexOptions.IgnoreCase).Trim();
            if (!string.IsNullOrEmpty(cagriNo) && s.EndsWith(cagriNo)) s = s.Substring(0, s.Length - cagriNo.Length).Trim();
            else if (cagriNo == null) s = Regex.Replace(s, @"\s+\d{6,}$", "").Trim();
            s = Regex.Replace(s, @"\.(png|jpe?g|bmp|gif|tga|tiff?|psd|webp|mov|mp4|m4v|avi|mkv|mpe?g|mts|ts|mxf|wmv|webm|mp3|wav|m4a|gtzip|gtxml|xaml|pptx?)$", "", RegexOptions.IgnoreCase).Trim();
            return s == "" ? ad ?? "" : s;
        }

        static string CagriAdi(string ad, string no) { return Regex.Replace(Sade(ad, no), @"\s+(vmix\s+)?call$", "", RegexOptions.IgnoreCase).Trim().ToUpper(new System.Globalization.CultureInfo("tr-TR")); }

        // Önce key; yoksa aynı isimli TEK giriş. Aynı isimde birden çok giriş varsa seçmez.
        public static string Bul(Durum s, string key, string ad, bool sesli, out bool birden)
        {
            birden = false;
            if (s.D == null || (key == "" && ad == "")) return null;
            if (s.D.ContainsKey("giris:" + key)) return "giris:" + key;
            if (ad == "") return null;
            var l = s.D.Where(g => g.Key.StartsWith("giris:") && (!sesli || g.Value.Yuzde >= 0)).ToList();
            var ayni = l.Where(g => g.Value.Ad == ad).Select(g => g.Key).ToList();
            if (ayni.Count == 0) { string a = CagriAdi(ad, null); ayni = l.Where(g => g.Value.Cagri && CagriAdi(g.Value.Ad, g.Value.CagriNo) == a).Select(g => g.Key).ToList(); }
            birden = ayni.Count > 1;
            return ayni.Count == 1 ? ayni[0] : null;
        }

        static void DurumDongusu()
        {
            int kac = 0;
            while (true)
            {
                if (!calis) { uyan.WaitOne(); continue; }
                string kok = Kok; Durum s = null;
                try { s = Coz(Al(kok, 1500)); kac = 0; }
                catch { kac++; }
                if (s == null && kac > 1) s = new Durum { Uyari = Neden(kok) };   // tek seferlik gecikmede uyarı yanıp sönmesin
                if (s != null) { Son = s; Surum++; }
                uyan.WaitOne(500);
            }
        }

        // Görüntüyü vMix bu bilgisayardaki bir dosyaya yazar; vMix başka bilgisayardaysa alınamaz
        public static bool Yerel(string kok)
        {
            try
            {
                string h = new Uri(kok).Host; IPAddress ip;
                if (h == "localhost" || string.Equals(h, Environment.MachineName, StringComparison.OrdinalIgnoreCase)) return true;
                if (!IPAddress.TryParse(h, out ip)) return false;
                return IPAddress.IsLoopback(ip) || System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces().SelectMany(n => n.GetIPProperties().UnicastAddresses).Any(a => a.Address.Equals(ip));
            }
            catch { return false; }
        }

        static string Neden(string kok)
        {
            if (!Yerel(kok)) return "ag";
            try
            {
                using (var c = new TcpClient())
                {
                    var u = new Uri(kok); var b = c.BeginConnect(u.Host, u.Port, null, null);
                    if (b.AsyncWaitHandle.WaitOne(1000) && c.Connected) return "yanit";
                }
                foreach (var ad in new[] { "vMix64", "vMix" })
                {
                    var l = Process.GetProcessesByName(ad); foreach (var p in l) p.Dispose();
                    if (l.Length > 0) return "web";
                }
                return "kapali";
            }
            catch { return "ag"; }
        }

        public static string UyariMetni(string u)
        {
            return u == "web" ? Dil.T("vMix açık ama Web Controller kapalı: vMix'te Settings → Web Controller'ı açın", "vMix is running but Web Controller is off: turn on Settings → Web Controller in vMix", "vMix läuft, aber der Web Controller ist aus: in vMix Settings → Web Controller einschalten")
                : u == "kapali" ? Dil.T("vMix açık değil", "vMix is not running", "vMix läuft nicht")
                : u == "yanit" ? Dil.T("vMix cevap vermiyor", "vMix does not respond", "vMix antwortet nicht")
                : u == "ag" ? Dil.T("vMix'e ulaşılamıyor: adresi vMix sekmesinden kontrol edin", "vMix cannot be reached: check the address on the vMix tab", "vMix nicht erreichbar: Adresse im Reiter vMix prüfen")
                : u == "bekle" ? Dil.T("vMix'e bağlanılıyor…", "Connecting to vMix…", "Verbindung zu vMix…") : "";
        }

        // ---- Komutlar: basıldıkları sırayla gider ----
        public static string TusSorgusu(VmixTus t, Durum s)
        {
            if (t.GirisIster)
            {
                bool birden; string k = Bul(s, t.Giris, t.Ad, false, out birden);
                if (k == null && (s.D != null || t.Giris == "")) return null;
                return "?Function=" + (t.Tur == "video" ? Ekler.First(x => x[0] == "video" && x[1] == t.Gecis)[2] : t.Tur == "key" ? "OverlayInput" + t.No : t.Tur == "keyon" ? "PreviewOverlayInput" + t.No : t.Tur == "yayin" ? "CutDirect" : "PreviewInput") + "&Input=" + Uri.EscapeDataString(k == null ? t.Giris : k.Substring(6));
            }
            if (t.Tur == "komut") return "?Function=" + Ekler.First(x => x[0] == "komut" && x[1] == t.Gecis)[2] + StreamEki(t);
            if (t.Tur != "islev") return null;
            if (t.Gecis == "cut") return "?Function=Cut";
            if (t.Gecis == "stinger") return "?Function=Stinger" + Math.Min(4, t.No);
            string f = GecisFonksiyon(t.Gecis);
            if (t.Sure == 0)
            {
                var d = s.Gecis.FirstOrDefault(g => string.Equals(g[1], f, StringComparison.OrdinalIgnoreCase));
                if (d != null) return "?Function=Transition" + d[0];
            }
            return "?Function=" + f + "&Duration=" + (t.Sure == 0 ? 1000 : t.Sure);
        }

        // Geçiş tuşunun süresi (ms): elle verilen, yoksa vMix'teki aynı geçiş düğmesininki, o da yoksa 1000. 0: süresi olmayan tuş / bilinmiyor
        public static int GecisSuresi(VmixTus t, Durum s)
        {
            if (t.Tur != "islev" || t.Gecis == "cut" || t.Gecis == "stinger") return 0;
            if (t.Sure > 0) return t.Sure;
            if (s.D == null) return 0;
            var d = s.Gecis.FirstOrDefault(g => string.Equals(g[1], GecisFonksiyon(t.Gecis), StringComparison.OrdinalIgnoreCase));
            int ms; return d != null && int.TryParse(d[2], out ms) && ms > 0 ? ms : 1000;
        }

        // Mikrofon tuşu: seçili girişler (Giris "key;key", Ad aynı sırada)
        public const char AdAyraci = '\u001f';
        public static List<KeyValuePair<string, Seviye>> Mikrofonlar(VmixTus t, Durum s)
        {
            var l = new List<KeyValuePair<string, Seviye>>();
            if (s.D == null || t.Giris == "") return l;
            var kimlik = t.Giris.Split(';'); var ad = t.Ad.Split(AdAyraci);
            for (int i = 0; i < kimlik.Length; i++)
            {
                bool birden; var k = Bul(s, kimlik[i], i < ad.Length ? ad[i] : "", false, out birden);
                if (k != null && s.D[k].Yuzde >= 0) l.Add(new KeyValuePair<string, Seviye>(k, s.D[k]));
            }
            return l;
        }
        // Biri bile açıksa hepsi kapanır, hepsi kapalıysa hepsi açılır
        public static List<string> MikSorgulari(VmixTus t, Durum s)
        {
            var l = Mikrofonlar(t, s); string ek = l.Any(x => !x.Value.Sessiz) ? "Off" : "On";
            return l.Select(x => "?Function=Audio" + ek + "&Input=" + Uri.EscapeDataString(x.Key.Substring(6))).ToList();
        }

        // vMix'te bir key kanalı ya Preview'de ya yayındadır: yayındayken ön izleme komutu onu yayından alır
        public static bool KeyYayinda(VmixTus t, Durum s) { return t.Tur == "keyon" && s.D != null && s.D.Values.Any(v => v.Katman.Contains(t.No.ToString())); }

        public static void Bas(string yer, VmixTus t)
        {
            if (t.Tur == "panel") { if (!PanelTus.Bas(t)) HataVer(yer); Surum++; return; }
            if (t.Tur == "sistem") { if (!Sistem.Calistir(t, () => HataVer(yer))) HataVer(yer); Surum++; return; }
            if (t.Tur == "sayfa") { if (AnaForm.Etkin == null || !AnaForm.Etkin.SayfaGit(t)) HataVer(yer); Surum++; return; }
            if (t.Tur == "altyazi") { if (!CanliAltyazi.Bas(t.Gecis.Substring(3), t.Gecis == "ca_kayit" ? t.Ad : t.Giris)) HataVer(yer); Surum++; return; }
            if (t.Tur == "cihaz") { if (!SesCihazi.Sec(t.Gecis == "cgiris", SesCihazi.Kimlik(t.Gecis == "cgiris", t.Giris, t.Ad), t.Sure)) HataVer(yer); Surum++; return; }
            if (t.Tur == "ses")
            {
                var sorgular = MikSorgulari(t, Son);
                if (sorgular.Count == 0) HataVer(yer); else foreach (var x in sorgular) Gonder(yer, x);
                return;
            }
            if (t.Tur == "vm")
            {
                // Seçim: aynı tuş penceresindeki diğer seçim düğmeleri söner. Aç-kapat: her basışta durum değişir.
                var tuslar = AnaForm.Etkin == null ? new List<VmixTus>() : AnaForm.Etkin.Ayarlar.Tus.Sayfalar.SelectMany(x => x.Values).Where(x => x.Tur == "vm" && x.Sure == 0 && x.No != t.No).ToList();
                bool tamam = t.Sure == 1 ? Voicemeeter.Degistir(t.No) : Voicemeeter.Sec(t.No, tuslar.Select(x => x.No));
                if (!tamam) HataVer(yer);
                Surum++; return;
            }
            if (t.Tur == "efekt")
            {
                var a = AnaForm.Etkin == null ? new TusAyar() : AnaForm.Etkin.Ayarlar.Tus;
                if (!Efekt.CalDurdur(t.Giris, a.EfektCikis, a.EfektSes)) HataVer(yer);
                Surum++; return;
            }
            if (t.Tur == "ptz")
            {
                string adres = t.Giris; int no = t.No;
                ThreadPool.QueueUserWorkItem(o => { if (!Ptz.Git(adres, no)) HataVer(yer); });
                return;
            }
            if (KeyYayinda(t, Son)) return;   // yayındaki key'i ön izleme yayından almasın
            string q = TusSorgusu(t, Son);
            if (q == null) { HataVer(yer); return; }
            Gonder(yer, q);
        }

        // Kayıt / stream yalnız basılı tutunca başlar ve durur (yanlışlıkla basılmasın)
        public static bool BasiliIster(VmixTus t) { return t.Tur == "komut" && (t.Gecis == "kayit" || t.Gecis == "stream") || PanelTus.Tutulur(t); }
        public static bool Durdurulur(VmixTus t, Durum s) { return t.Tur == "komut" && (t.Gecis == "kayit" && s.Kayit || t.Gecis == "stream" && StreamAcik(t, s)); }
        public static string DurdurSorgusu(VmixTus t) { return t.Gecis == "kayit" ? "?Function=StopRecording" : "?Function=StopStreaming" + StreamEki(t); }
        // Stream tuşu: Giris "1"…"5" ise yalnız o stream, boşsa hepsi (API'de numara 0'dan başlar)
        public const int EnCokStream = 5;
        public static int StreamNo(VmixTus t) { int n; return t.Tur == "komut" && t.Gecis == "stream" && int.TryParse(t.Giris, out n) && n >= 1 && n <= EnCokStream ? n : 0; }
        static string StreamEki(VmixTus t) { int n = StreamNo(t); return n == 0 ? "" : "&Value=" + (n - 1); }
        public static bool StreamAcik(VmixTus t, Durum s) { int n = StreamNo(t); return n == 0 ? s.Stream : s.Kanallar[n - 1]; }
        public static void Durdur(string yer, VmixTus t) { Gonder(yer, DurdurSorgusu(t)); }

        public static void Sustur(string kanal)
        {
            Seviye v; var s = Son;
            if (s.D == null || !s.D.TryGetValue(kanal, out v) || v.Yuzde < 0) { HataVer(kanal); return; }
            string ek = v.Sessiz ? "On" : "Off";
            Gonder(kanal, kanal == "master" ? "?Function=MasterAudio" + ek
                : kanal.StartsWith("giris:") ? "?Function=Audio" + ek + "&Input=" + Uri.EscapeDataString(kanal.Substring(6))
                : "?Function=BusXAudio" + ek + "&Value=" + kanal.ToUpperInvariant());
        }

        static void Gonder(string yer, string sorgu)
        {
            lock (kilit) isler.Enqueue(new Is { Yer = yer, Sorgu = sorgu, Kok = Kok, At = DateTime.UtcNow });
            komutVar.Set();
        }

        static void HataVer(string yer) { lock (kilit) hatalar[yer] = DateTime.UtcNow; Surum++; }
        public static bool Hatali(string yer) { DateTime z; lock (kilit) return hatalar.TryGetValue(yer, out z) && (DateTime.UtcNow - z).TotalSeconds < 1.5; }

        static void KomutDongusu()
        {
            while (true)
            {
                Is i = null;
                lock (kilit) if (isler.Count > 0) i = isler.Dequeue();
                if (i == null) { komutVar.WaitOne(); continue; }
                try
                {
                    // vMix takıldıysa birikmiş basışlar sonradan yayına düşmesin
                    if ((DateTime.UtcNow - i.At).TotalSeconds > 2) throw new TimeoutException();
                    Al(i.Kok + i.Sorgu, 2000);
                }
                catch { HataVer(i.Yer); }
                uyan.Set();
            }
        }

        // ---- Ses: sürüklerken yalnızca en son değer gider ----
        public static void SesAyarla(string kanal, bool gain, int deger)
        {
            deger = Math.Max(0, Math.Min(gain ? EnCokGain : 100, deger));
            lock (kilit) sesler[kanal + (gain ? "|gain" : "")] = new SesIsi { Kanal = kanal, Gain = gain, Kok = Kok, Hedef = deger, Bekliyor = true, At = DateTime.UtcNow };
            Surum++; sesVar.Set();
        }

        // Az önce gönderilen değer, vMix'ten okunandan yenidir. Ses / gain yoksa -1.
        public static int SesDegeri(string kanal, bool gain)
        {
            lock (kilit) { SesIsi i; if (sesler.TryGetValue(kanal + (gain ? "|gain" : ""), out i) && (i.Bekliyor || (DateTime.UtcNow - i.At).TotalSeconds < 1)) return i.Hedef; }
            Seviye v; var s = Son;
            return s.D == null || !s.D.TryGetValue(kanal, out v) ? -1 : gain ? v.Gain : v.Yuzde;
        }

        public static string SesSorgusu(string kanal, bool gain, int deger)
        {
            return "?Function=" + (kanal == "master" ? "SetMaster" : kanal.StartsWith("giris:") ? "Set" : "SetBus" + kanal.ToUpperInvariant()) + (gain ? "Gain" : "Volume") + "&Value=" + deger
                + (kanal.StartsWith("giris:") ? "&Input=" + Uri.EscapeDataString(kanal.Substring(6)) : "");
        }

        static void SesDongusu()
        {
            while (true)
            {
                SesIsi i;
                lock (kilit) { i = sesler.Values.FirstOrDefault(x => x.Bekliyor); if (i != null) { i.Bekliyor = false; i.At = DateTime.UtcNow; } }
                if (i == null) { sesVar.WaitOne(); continue; }
                try { Al(i.Kok + SesSorgusu(i.Kanal, i.Gain, i.Hedef), 2000); i.At = DateTime.UtcNow; }
                catch { i.At = DateTime.MinValue; HataVer(i.Kanal); }
                uyan.Set();
            }
        }

        // ---- Küçük görüntüler: sırayla çekilir ki vMix'e aynı anda çok istek gitmesin ----
        public static Kare KareAl(string kanal) { Kare k; lock (kilit) return kareler.TryGetValue(kanal, out k) ? k : null; }

        static void KareKoy(string kanal, Kare k)
        {
            lock (kilit)
            {
                Kare e; if (kareler.TryGetValue(kanal, out e)) atik.Add(e);
                if (k == null) kareler.Remove(kanal); else kareler[kanal] = k;
            }
            Surum++;
        }

        // Yalnızca arayüz iş parçacığından çağrılır: o sırada çizim olmadığı için eski resimler güvenle bırakılır
        public static void AtikTemizle()
        {
            lock (kilit) { foreach (var k in atik) { k.Tam.Dispose(); if (k.Kirpik != null) k.Kirpik.Dispose(); } atik.Clear(); }
        }

        static void ResimDongusu()
        {
            var sira = new Dictionary<string, DateTime>();
            while (true)
            {
                Thread.Sleep(calis ? 150 : 500);
                string kok = Kok;
                List<string> fazla; var ist = Istenen;
                lock (kilit) fazla = kareler.Keys.Where(k => !ist.ContainsKey(k)).ToList();
                foreach (var k in fazla) { KareKoy(k, null); sira.Remove(k); }
                if (!calis || Son.D == null || !Yerel(kok)) continue;
                foreach (var kv in ist)
                {
                    DateTime z; if (sira.TryGetValue(kv.Key, out z) && DateTime.UtcNow < z) continue;
                    Kare k = null;
                    try { k = Cek(kok, kv.Key.Substring(6)); } catch { }
                    KareKoy(kv.Key, k);
                    sira[kv.Key] = DateTime.UtcNow.AddSeconds(k == null ? 15 : kv.Value);   // alınamazsa vMix'i yormadan sonra yeniden dene
                    if (!calis) break;
                }
            }
        }

        static Kare Cek(string kok, string key)
        {
            string klasor = Path.Combine(Path.GetTempPath(), "technoscope-vmix-tuslari"); Directory.CreateDirectory(klasor);
            string yol = Path.Combine(klasor, Regex.Replace(key, "[^0-9A-Za-z-]", "") + ".jpg");
            File.Delete(yol);
            Al(kok + "?Function=SnapshotInput&Value=" + Uri.EscapeDataString(yol) + "&Input=" + Uri.EscapeDataString(key), 2000);
            var son = DateTime.UtcNow.AddSeconds(3);
            while (DateTime.UtcNow < son)
            {
                Thread.Sleep(40);
                try
                {
                    byte[] b;
                    using (var f = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.None))   // vMix yazmayı bitirene kadar açılamaz
                    using (var m = new MemoryStream()) { f.CopyTo(m); b = m.ToArray(); }
                    if (b.Length == 0) continue;
                    Kare k;
                    using (var m = new MemoryStream(b)) using (var i = Image.FromStream(m)) k = KareYap(i);
                    File.Delete(yol);
                    return k;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                catch (ArgumentException) { }   // dosya henüz tam yazılmadı
            }
            return null;
        }

        static Bitmap Kucult(Image i, RectangleF parca, int w, int h)
        {
            var b = new Bitmap(Math.Max(1, w), Math.Max(1, h));
            using (var g = Graphics.FromImage(b))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                g.DrawImage(i, new RectangleF(0, 0, b.Width, b.Height), parca, GraphicsUnit.Pixel);
            }
            return b;
        }

        public static Kare KareYap(Image i)
        {
            const int W = 480, H = 270;
            int sol = W, ust = H, sag = -1, alt = -1;
            var tamami = new RectangleF(0, 0, i.Width, i.Height);
            using (var b = Kucult(i, tamami, W, H))
            {
                var v = b.LockBits(new Rectangle(0, 0, W, H), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                var p = new byte[v.Stride * H]; Marshal.Copy(v.Scan0, p, 0, p.Length); b.UnlockBits(v);
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        int n = y * v.Stride + x * 3;
                        if (Math.Max(p[n], Math.Max(p[n + 1], p[n + 2])) <= 40) continue;   // JPEG kırıntıları siyah sayılsın
                        if (x < sol) sol = x; if (x > sag) sag = x; if (y < ust) ust = y; alt = y;
                    }
                var k = new Kare { Tam = Kucult(b, new RectangleF(0, 0, W, H), 320, 180) };
                if (sag < 0) return k;
                var r = tamami;
                if (sag - sol < W * 0.9 || alt - ust < H * 0.9)
                {
                    float ox = i.Width / (float)W, oy = i.Height / (float)H;
                    r = RectangleF.FromLTRB(Math.Max(0, sol - 1) * ox, Math.Max(0, ust - 1) * oy, Math.Min(W, sag + 2) * ox, Math.Min(H, alt + 2) * oy);
                }
                k.Kucuk = (sag - sol + 1) * (alt - ust + 1) < W * H * 0.4;
                float c = Math.Min(1f, Math.Min(320 / r.Width, 262 / r.Height));
                k.Kirpik = Kucult(i, r, (int)(r.Width * c), (int)(r.Height * c));
                return k;
            }
        }

        // Ekran görüntüsü ve kılavuz için örnek durum (vMix'e bağlanmaz)
        public static void Ornek(Dictionary<string, Bitmap> resimler, string xml)
        {
            Son = Coz(xml);
            lock (kilit) foreach (var kv in resimler) kareler[kv.Key] = KareYap(kv.Value);
            Surum++;
        }
    }

    // PTZ kameraya VISCA over IP ile "kayıtlı pozisyona git" (81 01 04 3F 02 pp FF). Marka bağımsız; vMix gerekmez.
    static class Ptz
    {
        public const int EnCok = 254;
        public static readonly int[] Portlar = { 52381, 1259, 5678 };   // bağlantı türünün olağan portu
        public static string TurAdi(int tur)
        {
            return tur == 0 ? "UDP · Sony VISCA-IP" : tur == 1 ? "UDP · VISCA" : "TCP · VISCA";
        }

        public static void Coz(string adres, out string ip, out int port, out int tur)
        {
            var p = (adres ?? "").Split(';');
            ip = p[0].Trim();
            if (p.Length < 3 || !int.TryParse(p[2], out tur) || tur < 0 || tur > 2) tur = 0;
            if (p.Length < 2 || !int.TryParse(p[1], out port) || port < 1 || port > 65535) port = Portlar[tur];
        }
        public static string Yaz(string ip, int port, int tur) { return (ip ?? "").Replace(";", "").Replace("|", "").Trim() + ";" + port + ";" + tur; }

        public static byte[] Komut(int no) { return new byte[] { 0x81, 0x01, 0x04, 0x3F, 0x02, (byte)Math.Max(0, Math.Min(EnCok, no)), 0xFF }; }
        // Sony VISCA-IP paketi: tür (2) + uzunluk (2) + sıra no (4) + veri
        public static byte[] SonyPaket(byte tur1, byte[] veri, int sira)
        {
            var b = new byte[8 + veri.Length];
            b[0] = tur1; b[3] = (byte)veri.Length;
            b[4] = (byte)(sira >> 24); b[5] = (byte)(sira >> 16); b[6] = (byte)(sira >> 8); b[7] = (byte)sira;
            veri.CopyTo(b, 8);
            return b;
        }

        // true: kamera cevap verdi
        public static bool Git(string adres, int no)
        {
            string ip; int port, tur; Coz(adres, out ip, out port, out tur);
            if (ip == "") return false;
            try
            {
                if (tur == 2)
                    using (var c = new TcpClient())
                    {
                        var b = c.BeginConnect(ip, port, null, null);
                        if (!b.AsyncWaitHandle.WaitOne(1500) || !c.Connected) return false;
                        c.EndConnect(b);
                        var akis = c.GetStream(); akis.WriteTimeout = akis.ReadTimeout = 1500;
                        var k = Komut(no); akis.Write(k, 0, k.Length);
                        return akis.Read(new byte[16], 0, 16) > 0;
                    }
                using (var u = new UdpClient())
                {
                    u.Connect(ip, port); u.Client.ReceiveTimeout = 1500;
                    if (tur == 0) { var sifirla = SonyPaket(0x02, new byte[] { 0x01 }, 0); u.Send(sifirla, sifirla.Length); Thread.Sleep(30); }   // sıra numarasını sıfırla
                    var p = tur == 0 ? SonyPaket(0x01, Komut(no), 1) : Komut(no);
                    if (tur == 0) p[0] = 0x01;
                    u.Send(p, p.Length);
                    IPEndPoint kim = null;
                    u.Receive(ref kim);
                    return true;
                }
            }
            catch { return false; }
        }
    }

    // Kayıt / stream / tam ekran tuşuna konan logo (kullanıcının kendi resmi). Yolu tuşun Ad alanında durur.
    static class TusLogo
    {
        static readonly Dictionary<string, Bitmap> onbellek = new Dictionary<string, Bitmap>();
        // Hazır logolar: ikon/platformlar.png içinde yan yana (Simple Icons, CC0). Ayarda "@youtube" gibi durur.
        public static readonly string[][] Hazir =
        {
            new[] { "@youtube", "YouTube" }, new[] { "@facebook", "Facebook" }, new[] { "@instagram", "Instagram" }, new[] { "@twitch", "Twitch" },
            new[] { "@tiktok", "TikTok" }, new[] { "@x", "X (Twitter)" }, new[] { "@kick", "Kick" }, new[] { "@vimeo", "Vimeo" }
        };
        static Bitmap Gomulu(int i)
        {
            try
            {
                using (var akis = Assembly.GetExecutingAssembly().GetManifestResourceStream("platformlar.png"))
                using (var serit = new Bitmap(akis)) return serit.Clone(new Rectangle(i * serit.Height, 0, serit.Height, serit.Height), serit.PixelFormat);
            }
            catch { return null; }
        }
        public static Bitmap Al(string yol)
        {
            if (string.IsNullOrEmpty(yol)) return null;
            Bitmap b; if (onbellek.TryGetValue(yol, out b)) return b;
            int sira = Array.FindIndex(Hazir, h => h[0] == yol);
            if (sira >= 0) return onbellek[yol] = Gomulu(sira);
            try { if (Path.IsPathRooted(yol) && File.Exists(yol)) using (var ms = new MemoryStream(File.ReadAllBytes(yol))) using (var im = Image.FromStream(ms)) b = new Bitmap(im); }
            catch { b = null; }
            return onbellek[yol] = b;
        }
        // Resmi uygulama klasörüne kopyalar (asıl dosya taşınsa da tuş bozulmasın)
        public static string Kopyala(string kaynak)
        {
            string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Technoscope", "logolar");
            Directory.CreateDirectory(klasor);
            var bayt = File.ReadAllBytes(kaynak);
            string hedef = Path.Combine(klasor, Path.GetFileNameWithoutExtension(kaynak) + "-" + bayt.Length + Path.GetExtension(kaynak));
            File.WriteAllBytes(hedef, bayt); onbellek.Remove(hedef);
            return hedef;
        }
    }

    // Panelin kendi düğmeleri: soru kartı, kayan yazı, CANLI, üst yazı, yer, saat
    // ================= Canlı Altyazı: programla yalnız bu bilgisayardaki Windows borusundan konuşulur =================
    // Gelen her satır programın durumu (JSON), giden {"komut":"…","deger":"…"} — Stream Deck eklentisiyle aynı yol.
    static class CanliAltyazi
    {
        public class Hal
        {
            public bool Calisiyor, Basliyor, Serit, Ara, Orijinal, Kilit, Takip;
            public string Kaynak = "cikis", Kayit = "", DilKod = "", DilAd = "", HedefKod = "", HedefAd = "";
            public List<string[]> Diller = new List<string[]>();   // kod, ad
            public List<string> Kayitlar = new List<string>();
        }
        // komut, tuştaki ad (TR/EN/DE), listedeki ad (TR/EN/DE)
        public static readonly string[][] Komutlar =
        {
            new[] { "baslat", "BAŞLAT", "START", "START", "Başlat / durdur", "Start / stop", "Start / Stopp" },
            new[] { "dil", "KONUŞULAN", "SPOKEN", "SPRACHE", "Konuşulan dil", "Spoken language", "Gesprochene Sprache" },
            new[] { "hedef", "ALTYAZI", "SUBTITLE", "UNTERTITEL", "Altyazı dili", "Subtitle language", "Untertitelsprache" },
            new[] { "kayit", "AYAR SEÇ", "SETTING", "EINSTELLUNG", "Kayıtlı ayarı seç", "Choose saved setting", "Gespeicherte Einstellung" },
            new[] { "serit", "ŞERİT", "BAR", "LEISTE", "Şeridi göster / gizle", "Show / hide the bar", "Leiste ein / aus" },
            new[] { "buyut", "BÜYÜT", "LARGER", "GRÖSSER", "Yazıyı büyüt", "Larger text", "Größere Schrift" },
            new[] { "kucult", "KÜÇÜLT", "SMALLER", "KLEINER", "Yazıyı küçült", "Smaller text", "Kleinere Schrift" },
            new[] { "alt", "ALTA", "BOTTOM", "UNTEN", "Alta yerleştir", "Move to bottom", "Nach unten" },
            new[] { "ust", "ÜSTE", "TOP", "OBEN", "Üste yerleştir", "Move to top", "Nach oben" },
            new[] { "ara", "ARA ÇEVİRİ", "PREVIEW", "VORSCHAU", "Ara çeviri", "Preview translation", "Vorschau" },
            new[] { "orijinal", "ORİJİNAL", "ORIGINAL", "ORIGINAL", "Orijinal metin", "Original text", "Originaltext" },
            new[] { "kaynak", "SES", "AUDIO", "AUDIO", "Ses çıkışı / girişi", "Audio output / input", "Audioausgabe / -eingang" },
            new[] { "takip", "VİDEO TAKİP", "FOLLOW", "FOLGEN", "Videoyu takip et", "Follow the video", "Video folgen" },
            new[] { "kilit", "KİLİT", "LOCK", "SPERRE", "Şeridi kilitle", "Lock the bar", "Leiste sperren" },
            new[] { "temizle", "TEMİZLE", "CLEAR", "LÖSCHEN", "Altyazıyı temizle", "Clear subtitles", "Untertitel löschen" }
        };
        public static string[] Bul(string komut) { return Komutlar.FirstOrDefault(x => x[0] == komut) ?? Komutlar[0]; }
        public static string Ad(string komut) { var k = Bul(komut); return Dil.T(k[1], k[2], k[3]); }
        public static string UzunAd(string komut) { var k = Bul(komut); return Dil.T(k[4], k[5], k[6]); }

        static volatile Hal son;   // null: program açık değil
        static Stream boru; static bool basladi; static DateTime baslatBekle;
        static readonly object kilit = new object();
        static readonly Queue<string> kuyruk = new Queue<string>();
        static readonly AutoResetEvent var_ = new AutoResetEvent(false);

        public static Hal Bak()
        {
            if (!basladi && Path.DirectorySeparatorChar == '\\')
            {
                basladi = true;
                new Thread(Dinle) { IsBackground = true, Name = "Altyazı" }.Start();
                new Thread(Gonderici) { IsBackground = true, Name = "Altyazı komut" }.Start();
            }
            return son;
        }

        public static Hal Coz(string satir)
        {
            var o = Json.Coz(satir);
            if ((Json.Yazi(o, "surum") ?? "") == "") return null;
            Func<string, bool> b = k => string.Equals(Convert.ToString(Json.Al(o, k)), "true", StringComparison.OrdinalIgnoreCase);
            Func<object, string, string> y = (x, k) => Json.Yazi(x, k) ?? "";
            var h = new Hal
            {
                Calisiyor = b("calisiyor"), Basliyor = b("basliyor"), Serit = b("serit"), Ara = b("ara"), Orijinal = b("orijinal"), Kilit = b("kilit"), Takip = b("takip"),
                Kaynak = y(o, "kaynak") == "giris" ? "giris" : "cikis", Kayit = y(o, "kayit"),
                DilKod = y(Json.Al(o, "dil"), "kod"), DilAd = y(Json.Al(o, "dil"), "ad"), HedefKod = y(Json.Al(o, "hedef"), "kod"), HedefAd = y(Json.Al(o, "hedef"), "ad")
            };
            var diller = Json.Al(o, "diller") as List<object>;
            if (diller != null) h.Diller = diller.Select(x => new[] { y(x, "kod"), y(x, "ad") }).ToList();
            var kayitlar = Json.Al(o, "kayitlar") as List<object>;
            if (kayitlar != null) h.Kayitlar = kayitlar.Select(Convert.ToString).ToList();
            return h;
        }

        static void Dinle()
        {
            while (true)
            {
                try
                {
                    using (var s = new System.IO.Pipes.NamedPipeClientStream(".", "technoscope-canli-altyazi", System.IO.Pipes.PipeDirection.InOut, System.IO.Pipes.PipeOptions.Asynchronous))
                    {
                        s.Connect(500);
                        lock (kilit) boru = s;
                        var r = new StreamReader(s, new UTF8Encoding(false));
                        string satir;
                        while ((satir = r.ReadLine()) != null)
                        {
                            Hal h; try { h = Coz(satir); } catch { continue; }
                            if (h == null) continue;
                            son = h;
                            if (DateTime.UtcNow < baslatBekle) { baslatBekle = DateTime.MinValue; Yolla("baslat", "ac"); }
                            VmixMotor.Surum++;
                        }
                    }
                }
                catch { }
                lock (kilit) boru = null;
                if (son != null) { son = null; VmixMotor.Surum++; }
                Thread.Sleep(1500);
            }
        }

        static void Yolla(string komut, string deger)
        {
            lock (kuyruk) kuyruk.Enqueue("{\"komut\":\"" + komut + "\",\"deger\":\"" + (deger ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"}\n");
            var_.Set();
        }

        static void Gonderici()
        {
            while (true)
            {
                var_.WaitOne();
                while (true)
                {
                    string s; lock (kuyruk) { if (kuyruk.Count == 0) break; s = kuyruk.Dequeue(); }
                    Stream b; lock (kilit) b = boru;
                    if (b == null) continue;
                    try { var v = Encoding.UTF8.GetBytes(s); b.Write(v, 0, v.Length); b.Flush(); } catch { }
                }
            }
        }

        // Program kapalıyken Başlat tuşu programı açar (yerini program kendisi yazar), açılınca altyazıyı başlatır
        public static bool Bas(string komut, string deger)
        {
            var h = Bak();
            if (h == null) return komut == "baslat" && Ac();
            if (komut == "kayit" && !h.Kayitlar.Contains(deger)) return false;
            Yolla(komut, deger);
            return true;
        }

        static bool Ac()
        {
            try
            {
                var yol = File.ReadAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Technoscope", "CanliAltyazi-yol.txt")).Trim('\uFEFF', ' ', '\r', '\n');
                if (!yol.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || !File.Exists(yol)) return false;
                Process.Start(new ProcessStartInfo(yol) { WorkingDirectory = Path.GetDirectoryName(yol) });
                baslatBekle = DateTime.UtcNow.AddSeconds(60);
                return true;
            }
            catch { return false; }
        }

        static Bitmap simgeler; static bool simgeBakildi;
        static readonly string[] SimgeSira = { "program", "klasor", "web", "klavye", "metin", "oynatdur", "sonraki", "onceki", "sesac", "seskis", "sessiz", "baslat", "durdur", "serit", "ara", "orijinal", "cikis", "giris", "buyut", "kucult", "alt", "ust", "takip", "kilit", "temizle", "kayit", "dil", "hedef" };
        // Beyaz çizgi simgeler (ses cihazı ve mikrofon tuşu da bunları kullanır)
        public static void Ikon(Graphics g, string ad, RectangleF r, float k)
        {
            if (!simgeBakildi)
            {
                simgeBakildi = true;
                try { var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("altyazi.png"); if (s != null) simgeler = new Bitmap(s); } catch { }
            }
            int i = Array.IndexOf(SimgeSira, ad);
            if (simgeler == null || i < 0) return;
            g.DrawImage(simgeler, new RectangleF(r.X + 30 * k, r.Y + 27 * k, 84 * k, 84 * k), new RectangleF(i * 144 + 0.5f, 0.5f, 143, 143), GraphicsUnit.Pixel);
        }
    }

    // ================= Ses cihazları: Windows'un varsayılan mikrofonunu / hoparlörünü seçer =================
    static class SesCihazi
    {
        public class Aygit { public string Id = "", Ad = ""; public bool Bagli; }

        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class SayaciSinifi { }
        [ComImport, Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")] class KuralSinifi { }
        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ISayac
        {
            [PreserveSig] int Listele(int akis, int maske, out IKume k);
            [PreserveSig] int Varsayilan(int akis, int rol, out ICihaz c);
            [PreserveSig] int Getir([MarshalAs(UnmanagedType.LPWStr)] string id, out ICihaz c);
        }
        [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IKume { [PreserveSig] int Say(out int n); [PreserveSig] int Al(int i, out ICihaz c); }
        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ICihaz
        {
            [PreserveSig] int Ac(ref Guid g, int baglam, IntPtr p, out IntPtr o);
            [PreserveSig] int Ozellikler(int kip, out IOzellik s);
            [PreserveSig] int Kimlik([MarshalAs(UnmanagedType.LPWStr)] out string id);
            [PreserveSig] int Durumu(out int d);
        }
        [StructLayout(LayoutKind.Sequential)] struct Anahtar { public Guid G; public int No; }
        [StructLayout(LayoutKind.Sequential)] struct Deger { public ushort Tur, B1, B2, B3; public IntPtr P, P2; }
        [ComImport, Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IOzellik { [PreserveSig] int Say(out int n); [PreserveSig] int Sira(int i, out Anahtar a); [PreserveSig] int Oku(ref Anahtar a, out Deger d); }
        [ComImport, Guid("f8679f50-850a-41cf-9c72-430f290290c8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IKural
        {
            void a1(); void a2(); void a3(); void a4(); void a5(); void a6(); void a7(); void a8(); void a9(); void a10();
            [PreserveSig] int VarsayilanYap([MarshalAs(UnmanagedType.LPWStr)] string id, int rol);
        }
        // Bluetooth cihazı bağlı değilse basınca bağlamak için
        [ComImport, Guid("2A07407E-6497-4A18-9787-32F79BD0D98F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ITopoloji { [PreserveSig] int Say(out int n); [PreserveSig] int Baglayici(int i, out IBaglayici b); }
        [ComImport, Guid("9c2c4058-23f5-41de-877a-df3af236a09e"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IBaglayici
        {
            void c1(); void c2(); void c3(); void c4(); void c5(); void c6(); void c7();
            [PreserveSig] int BagliCihaz([MarshalAs(UnmanagedType.LPWStr)] out string id);
        }
        [ComImport, Guid("28F54685-06FD-11D2-B27A-00A0C9223196"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IDenetim { [PreserveSig] int Ozellik(ref Anahtar2 p, int n, IntPtr veri, int boy, out int gelen); }
        [StructLayout(LayoutKind.Sequential)] struct Anahtar2 { public Guid Kume; public int No, Bayrak; }
        [DllImport("ole32.dll")] static extern int PropVariantClear(ref Deger d);

        static bool Windows { get { return Path.DirectorySeparatorChar == '\\'; } }
        static ISayac Sayac() { return (ISayac)new SayaciSinifi(); }

        static string Isim(ICihaz c)
        {
            IOzellik o; if (c.Ozellikler(0, out o) != 0) return "";
            var a = new Anahtar { G = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), No = 14 }; Deger d;
            if (o.Oku(ref a, out d) != 0) return "";
            string s = d.Tur == 31 ? Marshal.PtrToStringUni(d.P) : ""; PropVariantClear(ref d); return s ?? "";
        }

        // akis: 0 çıkış, 1 giriş. Bağlı olanlar ve fişi çekili / bağlanmamış olanlar
        static List<Aygit> Tara(int akis)
        {
            var l = new List<Aygit>();
            if (!Windows) return l;
            try
            {
                IKume k; if (Sayac().Listele(akis, 1 | 8, out k) != 0) return l;
                int n; k.Say(out n);
                for (int i = 0; i < n; i++)
                {
                    ICihaz c; string id; int d;
                    if (k.Al(i, out c) != 0 || c.Kimlik(out id) != 0 || c.Durumu(out d) != 0) continue;
                    l.Add(new Aygit { Id = id, Ad = Isim(c), Bagli = d == 1 });
                }
            }
            catch { }
            return l.OrderByDescending(x => x.Bagli).ThenBy(x => x.Ad).ToList();
        }
        static string Secili(int akis, int rol)
        {
            try { ICihaz c; string id; return Windows && Sayac().Varsayilan(akis, rol, out c) == 0 && c.Kimlik(out id) == 0 ? id : ""; }
            catch { return ""; }
        }

        // Tuşların rengi için anlık görüntü; saniyede bir yenilenir, değişince tuşlar yeniden çizilir
        static List<Aygit>[] liste; static string[] secili; static string imza = ""; static System.Windows.Forms.Timer izle;
        static void Yenile()
        {
            liste = new[] { Tara(0), Tara(1) };
            secili = new[] { Secili(0, 0), Secili(1, 0), Secili(0, 2), Secili(1, 2) };
            var yeni = string.Join("|", secili) + string.Join("|", liste.SelectMany(x => x).Select(x => x.Id + x.Bagli));
            if (yeni != imza) { imza = yeni; VmixMotor.Surum++; }
        }
        static void Hazirla()
        {
            if (izle != null) return;
            Yenile();
            izle = new System.Windows.Forms.Timer { Interval = 1000 };
            izle.Tick += (o, e) => Yenile();
            izle.Start();
        }

        public static List<Aygit> Liste(bool giris) { Hazirla(); return liste[giris ? 1 : 0]; }

        public static string Kimlik(bool giris, string id, string ad)
        {
            Hazirla(); var l = liste[giris ? 1 : 0];
            if (l.Any(x => x.Id == id) || string.IsNullOrEmpty(ad)) return id;
            var a = l.FirstOrDefault(x => x.Ad == ad); return a == null ? id : a.Id;
        }

        // 1 seçili, 0 seçili değil, -1 bağlı değil. rol: 0 her şey, 1 genel ses, 2 aramalar
        public static int Durum(bool giris, string id, int rol)
        {
            Hazirla();
            if (secili[(rol == 2 ? 2 : 0) + (giris ? 1 : 0)] == id) return 1;
            var a = liste[giris ? 1 : 0].FirstOrDefault(x => x.Id == id);
            return a != null && a.Bagli ? 0 : -1;
        }

        static bool Yap(string id, int rol)
        {
            var k = (IKural)new KuralSinifi(); bool ok = true;
            foreach (int r in rol == 1 ? new[] { 0, 1 } : rol == 2 ? new[] { 2 } : new[] { 0, 1, 2 }) ok &= k.VarsayilanYap(id, r) == 0;
            return ok;
        }

        public static bool Sec(bool giris, string id, int rol)
        {
            if (!Windows || id == "") return false;
            try
            {
                Hazirla(); Yenile();
                var a = liste[giris ? 1 : 0].FirstOrDefault(x => x.Id == id);
                if (a == null) return false;
                if (a.Bagli) { bool ok = Yap(id, rol); Yenile(); return ok; }
                if (BtSurucu(id) == "") return false;
                // Bluetooth: aynı aygıtın bütün uçlarını bağla, hazır olunca seç
                var kardes = liste[0].Concat(liste[1]).Where(x => Kisa(x.Ad) == Kisa(a.Ad)).Select(x => x.Id).ToList();
                var t = new Thread(() =>
                {
                    try
                    {
                        foreach (var x in kardes) Baglan(x);
                        for (int i = 0; i < 40; i++)
                        {
                            ICihaz c; int d;
                            if (Sayac().Getir(id, out c) == 0 && c.Durumu(out d) == 0 && d == 1) { Yap(id, rol); return; }
                            Thread.Sleep(250);
                        }
                    }
                    catch { }
                }) { IsBackground = true };
                t.Start();
                return true;
            }
            catch { return false; }
        }

        // "Mikrofon (Brio 500)" → "Brio 500"
        public static string Kisa(string ad)
        {
            var m = Regex.Match(ad ?? "", @"\((.*)\)\s*$");
            var s = m.Success ? m.Groups[1].Value : ad ?? "";
            return Regex.Replace(Regex.Replace(s, @"^\d+- ", ""), " Hands-Free.*$", "").Trim();
        }

        static T Arayuz<T>(ICihaz c) where T : class
        {
            var g = typeof(T).GUID; IntPtr p;
            if (c.Ac(ref g, 0x17, IntPtr.Zero, out p) != 0 || p == IntPtr.Zero) return null;
            try { return Marshal.GetObjectForIUnknown(p) as T; } finally { Marshal.Release(p); }
        }
        static string BtSurucu(string id)
        {
            ICihaz c; if (Sayac().Getir(id, out c) != 0) return "";
            var t = Arayuz<ITopoloji>(c); IBaglayici b; string diger;
            if (t == null || t.Baglayici(0, out b) != 0 || b.BagliCihaz(out diger) != 0 || diger == null) return "";
            return Regex.IsMatch(diger, "bth", RegexOptions.IgnoreCase) ? diger : "";
        }
        static void Baglan(string id)
        {
            var surucu = BtSurucu(id); ICihaz c;
            if (surucu == "" || Sayac().Getir(surucu, out c) != 0) return;
            var d = Arayuz<IDenetim>(c); if (d == null) return;
            var p = new Anahtar2 { Kume = new Guid("7FA06C40-B8F6-4C7E-8556-E8C33A12E54D"), No = 0, Bayrak = 1 }; int gelen;   // tek seferlik yeniden bağlan
            d.Ozellik(ref p, 24, IntPtr.Zero, 0, out gelen);
        }
    }

    // ================= Sistem tuşları: Stream Deck'in kendi eylemleri (program, dosya, site, kısayol, metin, medya) =================
    // Kontrol paneli sekmesindeki sayfa numaraları (tuş penceresinin sol üstündekiler gibi)
    class SayfaNumaralari : Control
    {
        int adet = 1, secik;
        public Action<int> Secildi;
        public SayfaNumaralari() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); TabStop = false; }
        public void Goster(int sayi, int acik) { adet = Math.Max(1, sayi); secik = acik; Invalidate(); }
        Rectangle Alan(int i)
        {
            int ara = Math.Max(2, Height / 9), en = Math.Min(Height + 4, (Width - (adet - 1) * ara) / adet);
            return new Rectangle(i * (en + ara), 0, en, Height);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? BackColor : Parent.BackColor);
            for (int i = 0; i < adet; i++)
            {
                var r = Alan(i);
                using (var f = new SolidBrush(i == secik ? Color.FromArgb(46, 110, 220) : Color.FromArgb(70, 74, 82))) e.Graphics.FillRectangle(f, r);
                using (var f = new Font("Arial", Math.Max(7f, Math.Min(r.Height, r.Width) * 0.5f), FontStyle.Bold, GraphicsUnit.Pixel)) using (var o = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
                    e.Graphics.DrawString((i + 1).ToString(), f, Brushes.White, (RectangleF)r, o);
            }
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            for (int i = 0; i < adet; i++) if (Alan(i).Contains(e.Location)) { if (Secildi != null) Secildi(i); return; }
        }
    }

    // Öndeki pencereyi yerleştirme (Elgato "Window Mover" karşılığı)
    static class PencereYeri
    {
        // Giris: "" (pencerenin bulunduğu ekran), "DISPLAY2" ya da özel konumda "DISPLAY2;x,y,en,boy" (ekranın sol üstüne göre)
        public static int EkranNo(string giris)
        {
            var m = Regex.Match(giris ?? "", @"DISPLAY(\d+)");
            return m.Success ? int.Parse(m.Groups[1].Value) : 0;
        }
        public static int[] Konum(string giris)
        {
            var p = (giris ?? "").Split(';').Last().Split(','); var l = new int[4];
            if (p.Length != 4) return null;
            for (int i = 0; i < 4; i++) if (!int.TryParse(p[i].Trim(), out l[i])) return null;
            return l[2] > 0 && l[3] > 0 ? l : null;
        }
        public static string Yaz(int ekran, string konum) { var e = ekran > 0 ? "DISPLAY" + ekran : ""; return konum == null ? e : e + ";" + konum; }
        public static Rectangle Alan(string id, Rectangle e, string giris)
        {
            if (id == "wozel") { var k = Konum(giris); return k == null ? Rectangle.Empty : new Rectangle(e.X + k[0], e.Y + k[1], k[2], k[3]); }
            int y2 = e.Width / 2, b2 = e.Height / 2, y3 = e.Width / 3, b3 = e.Height / 3;
            switch (id)
            {
                case "wsol": return new Rectangle(e.X, e.Y, y2, e.Height);
                case "wsag": return new Rectangle(e.X + y2, e.Y, e.Width - y2, e.Height);
                case "wust": return new Rectangle(e.X, e.Y, e.Width, b2);
                case "walt": return new Rectangle(e.X, e.Y + b2, e.Width, e.Height - b2);
                case "wsol13": return new Rectangle(e.X, e.Y, y3, e.Height);
                case "worta13": return new Rectangle(e.X + y3, e.Y, y3, e.Height);
                case "wsag13": return new Rectangle(e.X + 2 * y3, e.Y, e.Width - 2 * y3, e.Height);
                case "wust13": return new Rectangle(e.X, e.Y, e.Width, b3);
                case "wortay13": return new Rectangle(e.X, e.Y + b3, e.Width, b3);
                case "walt13": return new Rectangle(e.X, e.Y + 2 * b3, e.Width, e.Height - 2 * b3);
                default: return e;
            }
        }

        [StructLayout(LayoutKind.Sequential)] struct Kutu { public int Sol, Ust, Sag, Alt; public Rectangle R { get { return Rectangle.FromLTRB(Sol, Ust, Sag, Alt); } } }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct Ekran { public int Boy; public Kutu Tum, Is; public int Bayrak; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Ad; }
        delegate bool EkranGezer(IntPtr ekran, IntPtr dc, IntPtr r, IntPtr veri);
        [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr r, EkranGezer f, IntPtr veri);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr ekran, ref Ekran bilgi);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, int bayrak);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder ad, int boy);
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int komut);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr sonra, int x, int y, int en, int boy, uint bayrak);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Kutu r);
        [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int ne, out Kutu r, int boy);

        // Farklı ölçekli ekranlarda gerçek pikselle çalışılır (eski Windows'ta bu çağrı yoktur)
        static IntPtr Gercek() { try { return SetThreadDpiAwarenessContext(new IntPtr(-4)); } catch { return IntPtr.Zero; } }
        static void Geri(IntPtr eski) { try { if (eski != IntPtr.Zero) SetThreadDpiAwarenessContext(eski); } catch { } }
        static IntPtr Hedef()
        {
            var h = GetForegroundWindow(); if (h == IntPtr.Zero) return h;
            var sinif = new StringBuilder(64); GetClassName(h, sinif, 64); var s = sinif.ToString();
            return s == "Progman" || s == "WorkerW" || s == "Shell_TrayWnd" ? IntPtr.Zero : h;   // masaüstü ve görev çubuğu taşınmaz
        }
        // Görünen çerçeve ile gerçek pencere kutusu arasındaki fark (Windows 10/11 görünmez kenarlık)
        static int[] Pay(IntPtr h)
        {
            Kutu tum, gorunen;
            try
            {
                if (GetWindowRect(h, out tum) && DwmGetWindowAttribute(h, 9, out gorunen, Marshal.SizeOf(typeof(Kutu))) == 0)
                    return new[] { gorunen.Sol - tum.Sol, gorunen.Ust - tum.Ust, tum.Sag - gorunen.Sag, tum.Alt - gorunen.Alt };
            }
            catch { }
            return new int[4];
        }
        static Ekran Bul(IntPtr pencere, int no)
        {
            var secilen = new Ekran(); bool var_ = false;
            if (no > 0)
                EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, dc, r, v) =>
                {
                    var b = new Ekran { Boy = Marshal.SizeOf(typeof(Ekran)) };
                    if (GetMonitorInfo(m, ref b) && EkranNo(b.Ad) == no) { secilen = b; var_ = true; }
                    return true;
                }, IntPtr.Zero);
            if (!var_) { secilen = new Ekran { Boy = Marshal.SizeOf(typeof(Ekran)) }; GetMonitorInfo(MonitorFromWindow(pencere, 2), ref secilen); }
            return secilen;
        }
        static void Koy(IntPtr h, Rectangle r)
        {
            var p = Pay(h);
            SetWindowPos(h, IntPtr.Zero, r.X - p[0], r.Y - p[1], r.Width + p[0] + p[2], r.Height + p[1] + p[3], 0x0014);   // NOZORDER | NOACTIVATE
        }
        public static bool Tasi(string id, string giris)
        {
            var eski = Gercek();
            try
            {
                var h = Hedef(); if (h == IntPtr.Zero) return false;
                var e = Bul(h, EkranNo(giris)).Is.R; var alan = Alan(id, e, giris);
                if (e.Width <= 0 || alan.Width <= 0) return false;
                if (IsIconic(h) || IsZoomed(h)) ShowWindow(h, 9);
                if (id == "wtam") { Koy(h, new Rectangle(e.X + e.Width / 8, e.Y + e.Height / 8, e.Width * 3 / 4, e.Height * 3 / 4)); ShowWindow(h, 3); }
                else { Koy(h, alan); Koy(h, alan); }   // farklı ölçekli ekrana geçince ikinci kez oturtulur
                return true;
            }
            catch { return false; }
            finally { Geri(eski); }
        }
        // Öndeki pencerenin şimdiki yeri: "DISPLAY2;x,y,en,boy"
        public static string Simdiki()
        {
            if (Path.DirectorySeparatorChar != '\\') return null;
            var eski = Gercek();
            try
            {
                var h = Hedef(); Kutu k; if (h == IntPtr.Zero || !GetWindowRect(h, out k)) return null;
                var p = Pay(h); var b = Bul(h, 0); var e = b.Is.R;
                var r = Rectangle.FromLTRB(k.Sol + p[0], k.Ust + p[1], k.Sag - p[2], k.Alt - p[3]);
                return Yaz(EkranNo(b.Ad), string.Join(",", r.X - e.X, r.Y - e.Y, r.Width, r.Height));
            }
            catch { return null; }
            finally { Geri(eski); }
        }

        static readonly Dictionary<string, Bitmap> simgeler = new Dictionary<string, Bitmap>();
        // Ekran çerçevesi içinde pencerenin gideceği yer boyalı
        public static Bitmap Simge(string id)
        {
            Bitmap b; if (simgeler.TryGetValue(id, out b)) return b;
            b = new Bitmap(144, 144);
            using (var g = Graphics.FromImage(b))
            {
                var ekran = new Rectangle(15, 30, 114, 84);
                var alan = id == "wozel" ? new Rectangle(ekran.X + 24, ekran.Y + 18, 66, 46) : Alan(id, ekran, "");
                if (id == "wtam") alan = ekran;
                using (var f = new SolidBrush(Color.FromArgb(46, 140, 255))) g.FillRectangle(f, alan);
                using (var p = new Pen(Color.White, 6)) g.DrawRectangle(p, ekran);
                if (id == "wozel") using (var p = new Pen(Color.White, 3)) g.DrawRectangle(p, alan);
            }
            return simgeler[id] = b;
        }
    }

    static class Sistem
    {
        // id, tuştaki ad (TR/EN/DE), listedeki ad (TR/EN/DE), simge, medya tuş kodu
        public static readonly string[][] Liste =
        {
            new[] { "sprogram", "PROGRAM", "APP", "PROGRAMM", "Program aç", "Open application", "Programm öffnen", "program", "" },
            new[] { "sdosya", "AÇ", "OPEN", "ÖFFNEN", "Dosya ya da klasör aç", "Open file or folder", "Datei oder Ordner öffnen", "klasor", "" },
            new[] { "sweb", "WEB", "WEB", "WEB", "Web sitesi aç", "Open website", "Webseite öffnen", "web", "" },
            new[] { "skisayol", "KISAYOL", "HOTKEY", "KÜRZEL", "Klavye kısayolu gönder", "Send keyboard shortcut", "Tastenkürzel senden", "klavye", "" },
            new[] { "smetin", "METİN", "TEXT", "TEXT", "Hazır metin yazdır", "Type a text", "Text schreiben", "metin", "" },
            new[] { "mplay", "OYNAT", "PLAY", "PLAY", "Medya: oynat / duraklat", "Media: play / pause", "Medien: Start / Pause", "oynatdur", "179" },
            new[] { "msonraki", "SONRAKİ", "NEXT", "WEITER", "Medya: sonraki", "Media: next", "Medien: nächster", "sonraki", "176" },
            new[] { "monceki", "ÖNCEKİ", "PREVIOUS", "ZURÜCK", "Medya: önceki", "Media: previous", "Medien: voriger", "onceki", "177" },
            new[] { "msesac", "SES AÇ", "VOL. UP", "LAUTER", "Medya: ses aç", "Media: volume up", "Medien: lauter", "sesac", "175" },
            new[] { "mseskis", "SES KIS", "VOL. DOWN", "LEISER", "Medya: ses kıs", "Media: volume down", "Medien: leiser", "seskis", "174" },
            new[] { "msessiz", "SESSİZ", "MUTE", "STUMM", "Medya: sessiz", "Media: mute", "Medien: stumm", "sessiz", "173" },
            new[] { "wsol", "SOL 1/2", "LEFT 1/2", "LINKS 1/2", "Pencere: sol yarım", "Window: left half", "Fenster: linke Hälfte", "", "" },
            new[] { "wsag", "SAĞ 1/2", "RIGHT 1/2", "RECHTS 1/2", "Pencere: sağ yarım", "Window: right half", "Fenster: rechte Hälfte", "", "" },
            new[] { "wust", "ÜST 1/2", "TOP 1/2", "OBEN 1/2", "Pencere: üst yarım", "Window: top half", "Fenster: obere Hälfte", "", "" },
            new[] { "walt", "ALT 1/2", "BOTTOM 1/2", "UNTEN 1/2", "Pencere: alt yarım", "Window: bottom half", "Fenster: untere Hälfte", "", "" },
            new[] { "wsol13", "SOL 1/3", "LEFT 1/3", "LINKS 1/3", "Pencere: sol üçte bir", "Window: left third", "Fenster: linkes Drittel", "", "" },
            new[] { "worta13", "ORTA 1/3", "CENTER 1/3", "MITTE 1/3", "Pencere: orta üçte bir (dikey)", "Window: center third", "Fenster: mittleres Drittel (senkrecht)", "", "" },
            new[] { "wsag13", "SAĞ 1/3", "RIGHT 1/3", "RECHTS 1/3", "Pencere: sağ üçte bir", "Window: right third", "Fenster: rechtes Drittel", "", "" },
            new[] { "wust13", "ÜST 1/3", "TOP 1/3", "OBEN 1/3", "Pencere: üst üçte bir", "Window: top third", "Fenster: oberes Drittel", "", "" },
            new[] { "wortay13", "ORTA 1/3", "MIDDLE 1/3", "MITTE 1/3", "Pencere: orta üçte bir (yatay)", "Window: middle third", "Fenster: mittleres Drittel (waagerecht)", "", "" },
            new[] { "walt13", "ALT 1/3", "BOTTOM 1/3", "UNTEN 1/3", "Pencere: alt üçte bir", "Window: bottom third", "Fenster: unteres Drittel", "", "" },
            new[] { "wtam", "TAM EKRAN", "MAXIMIZE", "VOLLBILD", "Pencere: tam ekran", "Window: maximize", "Fenster: maximieren", "", "" },
            new[] { "wozel", "KONUM", "POSITION", "POSITION", "Pencere: özel konum", "Window: custom position", "Fenster: eigene Position", "", "" }
        };
        public static string[] Bul(string id) { return Liste.FirstOrDefault(x => x[0] == id) ?? Liste[0]; }
        public static string UzunAd(string id) { var k = Bul(id); return Dil.T(k[4], k[5], k[6]); }
        // Tuşun altında yazan: verilen ad yoksa açılacak şeyin adı
        public static string Etiket(VmixTus t)
        {
            var k = Bul(t.Gecis); var v = (t.Giris ?? "").Trim();
            if (PencereMi(t.Gecis)) { int no = PencereYeri.EkranNo(v); return Dil.T(k[1], k[2], k[3]) + (no > 0 ? "  ·" + no : ""); }
            if (v == "" || k[8] != "") return Dil.T(k[1], k[2], k[3]);
            try
            {
                if (t.Gecis == "sweb") return new Uri(Adres(v)).Host.Replace("www.", "");
                if (t.Gecis == "sprogram") return Path.GetFileNameWithoutExtension(v);
                if (t.Gecis == "sdosya") { var ad = Path.GetFileName(v.TrimEnd('\\', '/')); return ad == "" ? v : ad; }
            }
            catch { }
            return v.Replace("\r", " ").Replace("\n", " ");
        }
        public static bool PencereMi(string id) { return id != null && id.StartsWith("w"); }
        public static string Adres(string v) { v = v.Trim(); return v.Contains("://") || v.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) ? v : "https://" + v; }

        // "Ctrl+Shift+S" → basılacak sanal tuş kodları (boş: çözülemedi)
        public static List<int> Kodlar(string s)
        {
            var l = new List<int>(); var tus = Keys.None;
            foreach (var p in (s ?? "").Split('+'))
            {
                Keys k;
                if (p == "Ctrl") l.Add(0x11); else if (p == "Alt") l.Add(0x12); else if (p == "Shift") l.Add(0x10); else if (p == "Win") l.Add(0x5B);
                else if (p.Length == 1 && p[0] >= '0' && p[0] <= '9') tus = (Keys)p[0];
                else if (p != "" && !char.IsDigit(p[0]) && Enum.TryParse(p, out k)) tus = k;
            }
            if (tus == Keys.None) return new List<int>();
            l.Add((int)tus); return l;
        }

        [StructLayout(LayoutKind.Sequential)] struct Fare { public int X, Y; public uint Veri, Bayrak, Zaman; public IntPtr Ek; }
        [StructLayout(LayoutKind.Sequential)] struct Klavye { public ushort Tus, Tarama; public uint Bayrak, Zaman; public IntPtr Ek; }
        [StructLayout(LayoutKind.Explicit)] struct Birlik { [FieldOffset(0)] public Fare F; [FieldOffset(0)] public Klavye K; }
        [StructLayout(LayoutKind.Sequential)] struct Girdi { public uint Tur; public Birlik U; }
        [DllImport("user32.dll", SetLastError = true)] static extern uint SendInput(uint n, Girdi[] g, int boy);
        [DllImport("user32.dll")] static extern uint MapVirtualKey(uint kod, uint tur);

        static Girdi Vurus(int kod, int harf, bool birak)
        {
            var g = new Girdi { Tur = 1 };
            // yön, gezinme, Win ve medya tuşları "genişletilmiş" tuştur
            bool genis = kod >= 0x21 && kod <= 0x2E || kod == 0x5B || kod == 0x6F || kod >= 0xAD && kod <= 0xB3;
            g.U.K.Tus = (ushort)kod; g.U.K.Tarama = (ushort)(harf != 0 ? harf : (int)MapVirtualKey((uint)kod, 0));
            g.U.K.Bayrak = (birak ? 2u : 0) | (harf != 0 ? 4u : 0) | (genis ? 1u : 0);
            return g;
        }
        static bool Gonder(List<Girdi> l) { return l.Count > 0 && SendInput((uint)l.Count, l.ToArray(), Marshal.SizeOf(typeof(Girdi))) == l.Count; }

        // hata: program / dosya / site arka planda açılır, açılamazsa çağrılır
        public static bool Calistir(VmixTus t, Action hata)
        {
            if (Path.DirectorySeparatorChar != '\\') return false;
            var k = Bul(t.Gecis); var v = t.Giris ?? "";
            try
            {
                if (k[8] != "") { int kod = int.Parse(k[8]); return Gonder(new List<Girdi> { Vurus(kod, 0, false), Vurus(kod, 0, true) }); }
                if (PencereMi(t.Gecis)) return PencereYeri.Tasi(t.Gecis, v);
                if (v.Trim() == "") return false;
                if (t.Gecis == "skisayol")
                {
                    var l = new List<Girdi>();
                    foreach (var parca in v.Split(','))   // "Ctrl+K,Ctrl+C": sırayla
                    {
                        var kodlar = Kodlar(parca.Trim()); if (kodlar.Count == 0) return false;
                        l.AddRange(kodlar.Select(x => Vurus(x, 0, false)));
                        l.AddRange(Enumerable.Reverse(kodlar).Select(x => Vurus(x, 0, true)));
                    }
                    return Gonder(l);
                }
                if (t.Gecis == "smetin")
                {
                    var l = new List<Girdi>();
                    foreach (char c in v.Replace("\r\n", "\n"))
                        if (c == '\n') { l.Add(Vurus(13, 0, false)); l.Add(Vurus(13, 0, true)); }
                        else { l.Add(Vurus(0, c, false)); l.Add(Vurus(0, c, true)); }
                    return Gonder(l);
                }
                var hedef = t.Gecis == "sweb" ? Adres(v) : v.Trim().Trim('"');
                bool magaza = hedef.StartsWith("shell:", StringComparison.OrdinalIgnoreCase);   // Windows mağaza uygulaması
                if (t.Gecis != "sweb" && !magaza && !File.Exists(hedef) && !Directory.Exists(hedef)) return false;
                ThreadPool.QueueUserWorkItem(o =>
                {
                    try
                    {
                        var bilgi = magaza ? new ProcessStartInfo("explorer.exe", "\"" + hedef + "\"") : new ProcessStartInfo(hedef) { UseShellExecute = true };
                        if (File.Exists(hedef)) bilgi.WorkingDirectory = Path.GetDirectoryName(hedef);
                        Process.Start(bilgi);
                    }
                    catch { hata(); }
                });
                return true;
            }
            catch { return false; }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int PrivateExtractIcons(string dosya, int sira, int en, int boy, IntPtr[] simge, int[] no, int n, int bayrak);
        [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
        static readonly Dictionary<string, Bitmap> simgeler = new Dictionary<string, Bitmap>();
        // Programın / dosyanın kendi simgesi (bulunamazsa null)
        public static Bitmap Simge(string yol)
        {
            yol = (yol ?? "").Trim().Trim('"');
            Bitmap b; if (simgeler.TryGetValue(yol, out b)) return b;
            try
            {
                if (Path.DirectorySeparatorChar == '\\' && File.Exists(yol))
                {
                    var h = new IntPtr[1]; var no = new int[1];
                    if (PrivateExtractIcons(yol, 0, 256, 256, h, no, 1, 0) == 1 && h[0] != IntPtr.Zero)
                        try { using (var i = Icon.FromHandle(h[0])) b = i.ToBitmap(); } finally { DestroyIcon(h[0]); }
                    else using (var i = Icon.ExtractAssociatedIcon(yol)) b = i.ToBitmap();
                }
            }
            catch { b = null; }
            return simgeler[yol] = b;
        }
    }

    // Kısayol kaydeden kutu: basılan tuş birleşimi yazılır
    class KisayolKutusu : TextBox
    {
        public event Action<string> Kaydedildi;
        public KisayolKutusu() { ReadOnly = true; BackColor = SystemColors.Window; ShortcutsEnabled = false; }
        protected override bool ProcessCmdKey(ref Message m, Keys k)
        {
            var tus = k & Keys.KeyCode;
            if (tus == Keys.ControlKey || tus == Keys.ShiftKey || tus == Keys.Menu || tus == Keys.LWin || tus == Keys.RWin) return true;
            var l = new List<string>();
            if ((k & Keys.Control) != 0) l.Add("Ctrl"); if ((k & Keys.Alt) != 0) l.Add("Alt"); if ((k & Keys.Shift) != 0) l.Add("Shift");
            l.Add(tus >= Keys.D0 && tus <= Keys.D9 ? ((char)tus).ToString() : tus.ToString());
            if (Kaydedildi != null) Kaydedildi(string.Join("+", l.ToArray()));
            return true;
        }
    }

    // ================= Kontrol paneli yedeği (bundle): tuşlar, sayfalar ve kullandıkları dosyalar tek dosyada =================
    static class TusPaket
    {
        const string Onek = "paket:", Liste = "panel.txt";
        static readonly string[] Calisir = { ".exe", ".lnk", ".bat", ".cmd", ".com", ".scr", ".msi", ".ps1", ".vbs", ".js" };
        static bool Tasinir(string yol)
        {
            try { return yol != "" && !yol.StartsWith("@") && Path.IsPathRooted(yol) && File.Exists(yol) && !Calisir.Contains(Path.GetExtension(yol).ToLowerInvariant()); }
            catch { return false; }
        }
        static TusAyar Coz(IEnumerable<string> satirlar)
        {
            var t = new TusAyar();
            foreach (var satir in satirlar) { var p = satir.Split(new[] { '|' }, 3); if (p.Length == 3 && p[0] == "T") t.Oku(p[1], p[2]); }
            return t;
        }
        // Dönen: yedeğe giremeyen (bulunamayan ya da program olan) dosyalar
        public static List<string> Yaz(TusAyar asil, string hedef)
        {
            var kopya = Coz(asil.Satirlar());
            var dosyalar = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); var eksik = new List<string>();
            Func<string, string> koy = yol =>
            {
                if (!Tasinir(yol)) return yol;
                string ad; if (!dosyalar.TryGetValue(yol, out ad)) dosyalar[yol] = ad = dosyalar.Count + "_" + Path.GetFileName(yol);
                return Onek + ad;
            };
            foreach (var t in kopya.Sayfalar.SelectMany(x => x.Values))
            {
                if (t.Ad != "" && (t.Tur == "komut" || t.Tur == "panel" || t.Tur == "efekt" || t.Tur == "vm" || t.Tur == "islev" || t.Tur == "altyazi" || t.Tur == "cihaz" || t.Tur == "ses" || t.Tur == "sistem" || t.Tur == "sayfa")) t.Ad = koy(t.Ad);
                if (t.Tur == "efekt" && t.Giris != "") { var y = koy(t.Giris); if (y == t.Giris) eksik.Add(t.Giris); t.Giris = y; }
                if (t.Tur == "sistem" && (t.Gecis == "sdosya" || t.Gecis == "sprogram") && t.Giris != "")
                {
                    var yol = t.Giris.Trim().Trim('"'); var y = koy(yol);
                    if (y != yol) t.Giris = y; else eksik.Add(yol);
                }
            }
            using (var f = File.Create(hedef))
            using (var zip = new ZipArchive(f, ZipArchiveMode.Create))
            {
                using (var y = new StreamWriter(zip.CreateEntry(Liste).Open(), new UTF8Encoding(false))) foreach (var satir in kopya.Satirlar()) y.WriteLine(satir);
                foreach (var kv in dosyalar)
                    using (var k = File.OpenRead(kv.Key)) using (var h = zip.CreateEntry("dosyalar/" + kv.Value).Open()) k.CopyTo(h);
            }
            return eksik.Distinct().ToList();
        }
        // Dosyaları klasöre açar, tuşlardaki yolları ona çevirir
        public static TusAyar Oku(string kaynak, string klasor)
        {
            using (var f = File.OpenRead(kaynak))
            using (var zip = new ZipArchive(f, ZipArchiveMode.Read))
            {
                var giris = zip.GetEntry(Liste);
                if (giris == null) throw new FormatException(Dil.T("Bu bir kontrol paneli yedeği değil.", "This is not a control panel backup.", "Keine Sicherung des Steuerpanels."));
                var satirlar = new List<string>();
                using (var r = new StreamReader(giris.Open(), Encoding.UTF8)) { string satir; while ((satir = r.ReadLine()) != null) satirlar.Add(satir); }
                var t = Coz(satirlar);
                Directory.CreateDirectory(klasor);
                var yollar = new Dictionary<string, string>();
                foreach (var e in zip.Entries.Where(x => x.FullName.StartsWith("dosyalar/")))
                {
                    var ad = Path.GetFileName(e.FullName);   // yalnız ad: klasör dışına yazılmasın
                    if (ad == "" || Calisir.Contains(Path.GetExtension(ad).ToLowerInvariant())) continue;
                    var yol = Path.Combine(klasor, ad);
                    using (var k = e.Open()) using (var h = File.Create(yol)) k.CopyTo(h);
                    yollar[Onek + ad] = yol;
                }
                foreach (var x in t.Sayfalar.SelectMany(s => s.Values))
                {
                    string y;
                    if (yollar.TryGetValue(x.Ad, out y)) x.Ad = y;
                    if (yollar.TryGetValue(x.Giris, out y)) x.Giris = y;
                }
                return t;
            }
        }
    }

    static class PanelTus
    {
        // id, kısa ad (tuşta), uzun ad (listede)
        static readonly string[][] Liste =
        {
            new[] { "kart", "SORU", "QUESTION", "FRAGE", "Soru kartı göster / kaldır", "Question card show / remove", "Fragekarte zeigen / entfernen" },
            new[] { "kayan", "KAYAN", "TICKER", "LAUFBAND", "Kayan yazı aç / kapat", "Ticker on / off", "Laufschrift ein / aus" },
            new[] { "canli", "CANLI", "LIVE", "LIVE", "CANLI rozeti aç / kapat", "LIVE badge on / off", "LIVE-Badge ein / aus" },
            new[] { "ust", "ÜST YAZI", "TOP TEXT", "OBEN", "Üst yazı aç / kapat", "Top text on / off", "Text oben ein / aus" },
            new[] { "yer", "YER", "PLACE", "ORT", "Yer yazısı aç / kapat", "Place text on / off", "Ortstext ein / aus" },
            new[] { "saat", "SAAT", "CLOCK", "UHR", "Saat aç / kapat", "Clock on / off", "Uhr ein / aus" },
            new[] { "isimlik", "İSİMLİK", "NAME TAG", "NAME", "Konuk isimliği aç / kapat", "Guest name on / off", "Gastname ein / aus" },
            new[] { "aboneoynat", "ABONE", "SUBSCRIBE", "ABO", "Abone videosunu oynat", "Play subscribe video", "Abo-Video abspielen" },
            new[] { "aboneses", "ABONE SES", "SUB. SOUND", "ABO-TON", "Abone videosu sesi aç / kapat", "Subscribe video sound on / off", "Abo-Video Ton ein / aus" },
            new[] { "abonedongu", "DÖNGÜ", "LOOP", "SCHLEIFE", "Abone videosu döngü aç / kapat", "Subscribe video loop on / off", "Abo-Video Schleife ein / aus" },
            new[] { "hazir", "HAZIR AYAR", "PRESET", "VORLAGE", "Hazır ayar yükle (basılı tut)", "Load preset (hold)", "Vorlage laden (halten)" },
            new[] { "hazironceki", "◀ HAZIR", "◀ PRESET", "◀ VORL.", "Önceki hazır ayarı seç", "Select previous preset", "Vorherige Vorlage wählen" },
            new[] { "hazirsonraki", "HAZIR ▶", "PRESET ▶", "VORL. ▶", "Sonraki hazır ayarı seç", "Select next preset", "Nächste Vorlage wählen" },
            new[] { "haziruygula", "YÜKLE", "LOAD", "LADEN", "Seçili hazır ayarı yükle (basılı tut)", "Load selected preset (hold)", "Gewählte Vorlage laden (halten)" },
            new[] { "kayanyavas", "YAVAŞ", "SLOWER", "LANGSAMER", "Kayan yazı yavaşlasın", "Ticker slower", "Laufschrift langsamer" },
            new[] { "kayanhizli", "HIZLI", "FASTER", "SCHNELLER", "Kayan yazı hızlansın", "Ticker faster", "Laufschrift schneller" },
            new[] { "bosyeronceki", "◀ BOŞ YER", "◀ SPACE", "◀ PLATZ", "Boş yerde önceki içerik", "Empty space: previous", "Freier Platz: zurück" },
            new[] { "bosyersonraki", "BOŞ YER ▶", "SPACE ▶", "PLATZ ▶", "Boş yerde sonraki içerik", "Empty space: next", "Freier Platz: weiter" },
        };
        public static IEnumerable<string> Kimlikler { get { return Liste.Select(x => x[0]); } }
        public static string Ad(string id) { var x = Liste.FirstOrDefault(y => y[0] == id); return x == null ? null : Dil.T(x[1], x[2], x[3]); }
        public static string UzunAd(string id) { var x = Liste.FirstOrDefault(y => y[0] == id); return x == null ? id : Dil.T(x[4], x[5], x[6]); }

        // Tuşta yazacak ad (kendi adı yazılmamışsa)
        public static string Etiket(VmixTus t)
        {
            if (t.Gecis == "isimlik") return t.Giris == "" ? Dil.T("İSİMLİKLER", "NAME TAGS", "NAMEN") : Ad(t.Gecis) + " " + t.Giris;
            if (t.Gecis == "hazir" && t.Giris != "") { var f = AnaForm.Etkin; var h = f == null ? null : Depo.HazirBul(f.Ayarlar.Hazirlar, t.Giris); return h != null ? h.Ad : Ad(t.Gecis) + " " + t.Giris; }
            return Ad(t.Gecis);
        }
        public static bool Tutulur(VmixTus t) { return t.Tur == "panel" && (t.Gecis == "hazir" || t.Gecis == "haziruygula"); }

        // Tuşun rengi: 1 açık (kırmızı), 0 kapalı (yeşil), -1 durumu yok (siyah)
        public static int Durum(VmixTus t)
        {
            var f = AnaForm.Etkin; if (f == null) return -1;
            var a = f.Ayarlar; var id = t.Gecis; int n;
            bool acik;
            if (id == "kart") acik = f.KartAcik();
            else if (id == "kayan") acik = a.KayanGoster;
            else if (id == "canli") acik = a.CanliGoster;
            else if (id == "ust") acik = a.UstGoster;
            else if (id == "yer") acik = a.YerGoster;
            else if (id == "saat") acik = a.SaatGoster;
            else if (id == "aboneses") acik = a.AboneSes;
            else if (id == "abonedongu") acik = a.AboneDongu;
            else if (id == "isimlik") acik = int.TryParse(t.Giris, out n) && n >= 1 && n <= Ayar.EnFazla ? a.K[n - 1].Goster : a.K.Take(a.Sayi).Any(k => k.Goster);
            else if (id == "hazir") return f.HazirYuklu(t.Giris) ? 1 : -1;
            else return -1;
            return acik ? 1 : 0;
        }

        static string Komutu(VmixTus t, AnaForm f)
        {
            switch (t.Gecis)
            {
                case "kart": return f.KartAcik() ? "kart/kaldir" : "kart/goster";
                case "isimlik": return "isimlik/" + (t.Giris == "" ? "hepsi" : t.Giris) + "/degistir";
                case "aboneoynat": return "abone/ver";
                case "aboneses": return "abone/ses/degistir";
                case "abonedongu": return "abone/dongu/degistir";
                case "hazironceki": return "hazir/onceki";
                case "hazirsonraki": return "hazir/sonraki";
                case "haziruygula": return "hazir/uygula";
                case "kayanyavas": return "kayan/yavas";
                case "kayanhizli": return "kayan/hizli";
                case "bosyeronceki": return "bosyer/onceki";
                case "bosyersonraki": return "bosyer/sonraki";
                default: return t.Gecis + "/degistir";
            }
        }
        public static bool Bas(VmixTus t)
        {
            var f = AnaForm.Etkin; if (f == null) return false;
            if (t.Gecis == "hazir") return f.Komut("hazir", new Dictionary<string, string> { { "ad", t.Giris } }) == "OK";
            return f.Komut(Komutu(t, f), new Dictionary<string, string>()) == "OK";
        }

        public static void Ikon(Graphics g, string id, RectangleF r, float k)
        {
            float x = r.X + r.Width / 2, y = r.Y + 56 * k;
            using (var p = new Pen(Color.White, Math.Max(1f, 5 * k))) using (var f = new SolidBrush(Color.White)) using (var of = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                if (id == "isimlik")
                {
                    using (var yol = TusIzgara.Yuvarlak(new RectangleF(x - 34 * k, y - 24 * k, 68 * k, 48 * k), 7 * k)) g.DrawPath(p, yol);
                    g.FillEllipse(f, x - 23 * k, y - 11 * k, 14 * k, 14 * k); g.DrawArc(p, x - 27 * k, y + 6 * k, 22 * k, 20 * k, 200, 140);
                    g.DrawLine(p, x + 3 * k, y - 6 * k, x + 24 * k, y - 6 * k); g.DrawLine(p, x + 3 * k, y + 9 * k, x + 24 * k, y + 9 * k);
                }
                else if (id == "aboneoynat")
                {
                    using (var yol = TusIzgara.Yuvarlak(new RectangleF(x - 36 * k, y - 25 * k, 72 * k, 50 * k), 12 * k)) g.DrawPath(p, yol);
                    g.FillPolygon(f, new[] { new PointF(x - 9 * k, y - 13 * k), new PointF(x + 16 * k, y), new PointF(x - 9 * k, y + 13 * k) });
                }
                else if (id == "aboneses") Efekt.Ikon(g, r, k);
                else if (id == "abonedongu")
                {
                    g.DrawArc(p, x - 27 * k, y - 27 * k, 54 * k, 54 * k, -20, 300);
                    g.FillPolygon(f, new[] { new PointF(x + 14 * k, y - 34 * k), new PointF(x + 34 * k, y - 12 * k), new PointF(x + 6 * k, y - 9 * k) });
                }
                else if (id == "hazir" || id == "haziruygula")
                {
                    for (int i = 0; i < 3; i++) using (var yol = TusIzgara.Yuvarlak(new RectangleF(x - 32 * k, y + (-28 + i * 20) * k, 64 * k, 14 * k), 4 * k)) g.DrawPath(p, yol);
                }
                else if (id == "kayanyavas" || id == "kayanhizli" || id.StartsWith("bosyer") || id == "hazironceki" || id == "hazirsonraki")
                {
                    float yon = id == "kayanyavas" || id.EndsWith("onceki") ? -1 : 1;
                    foreach (var d in new[] { -14f, 12f }) g.DrawLines(p, new[] { new PointF(x + (d - yon * 9) * k, y - 22 * k), new PointF(x + (d + yon * 9) * k, y), new PointF(x + (d - yon * 9) * k, y + 22 * k) });
                }
                else if (id == "kart")
                {
                    using (var yol = TusIzgara.Yuvarlak(new RectangleF(x - 34 * k, y - 26 * k, 68 * k, 52 * k), 7 * k)) g.DrawPath(p, yol);
                    using (var yf = new Font("Arial", 34 * k, FontStyle.Bold, GraphicsUnit.Pixel)) g.DrawString("?", yf, f, new RectangleF(x - 34 * k, y - 24 * k, 68 * k, 52 * k), of);
                }
                else if (id == "kayan")
                {
                    using (var yol = TusIzgara.Yuvarlak(new RectangleF(x - 40 * k, y - 13 * k, 80 * k, 26 * k), 7 * k)) g.DrawPath(p, yol);
                    for (int i = 0; i < 3; i++) g.DrawLines(p, new[] { new PointF(x - (2 - i * 12) * k, y - 7 * k), new PointF(x + (6 + i * 12) * k, y), new PointF(x - (2 - i * 12) * k, y + 7 * k) });
                    g.DrawLine(p, x - 28 * k, y, x - 10 * k, y);
                }
                else if (id == "canli")
                {
                    g.FillEllipse(f, x - 6 * k, y - 6 * k, 12 * k, 12 * k);
                    foreach (var d in new[] { 17 * k, 30 * k }) { g.DrawArc(p, x - d, y - d, 2 * d, 2 * d, -45, 90); g.DrawArc(p, x - d, y - d, 2 * d, 2 * d, 135, 90); }
                }
                else if (id == "yer")
                {
                    g.DrawArc(p, x - 20 * k, y - 32 * k, 40 * k, 40 * k, 150, 240);
                    g.DrawLines(p, new[] { new PointF(x - 17.3f * k, y - 2 * k), new PointF(x, y + 26 * k), new PointF(x + 17.3f * k, y - 2 * k) });
                    g.DrawEllipse(p, x - 7 * k, y - 19 * k, 14 * k, 14 * k);
                }
                else if (id == "ust")
                {
                    using (var yol = TusIzgara.Yuvarlak(new RectangleF(x - 34 * k, y - 26 * k, 68 * k, 52 * k), 7 * k)) g.DrawPath(p, yol);
                    g.DrawLine(p, x - 34 * k, y - 8 * k, x + 34 * k, y - 8 * k);
                }
                else
                {
                    g.DrawEllipse(p, x - 30 * k, y - 30 * k, 60 * k, 60 * k);
                    g.DrawLines(p, new[] { new PointF(x, y - 17 * k), new PointF(x, y), new PointF(x + 13 * k, y) });
                }
            }
        }
    }

    // Voicemeeter Macro Buttons: Voicemeeter Remote API (aynı bilgisayarda). Düğme sırası 1'den başlar.
    static class Voicemeeter
    {
        public const int EnCok = 80;
        const int Bas = 0, YalnizDurum = 2;   // MacroButton bitmode
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Bos();
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Oku(int dugme, ref float deger, int kip);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Yaz(int dugme, float deger, int kip);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr LoadLibrary(string yol);
        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)] static extern IntPtr GetProcAddress(IntPtr h, string ad);

        static Bos degisti; static Oku oku; static Yaz yaz; static bool bagli;
        static readonly Dictionary<int, bool> durum = new Dictionary<int, bool>();
        static System.Windows.Forms.Timer izle;

        static T Al<T>(IntPtr h, string ad) where T : class { return (T)(object)Marshal.GetDelegateForFunctionPointer(GetProcAddress(h, ad), typeof(T)); }

        static bool Baglan()
        {
            if (bagli) return true;
            try
            {
                if (Path.DirectorySeparatorChar != '\\') return false;
                var kok = Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                var h = LoadLibrary(Path.Combine(kok, "VB", "Voicemeeter", IntPtr.Size == 8 ? "VoicemeeterRemote64.dll" : "VoicemeeterRemote.dll"));
                if (h == IntPtr.Zero) return false;
                var giris = Al<Bos>(h, "VBVMR_Login"); var cikis = Al<Bos>(h, "VBVMR_Logout");
                degisti = Al<Bos>(h, "VBVMR_MacroButton_IsDirty"); oku = Al<Oku>(h, "VBVMR_MacroButton_GetStatus"); yaz = Al<Yaz>(h, "VBVMR_MacroButton_SetStatus");
                if (giris() < 0) return false;
                bagli = true; Application.ApplicationExit += (o, e) => { try { cikis(); } catch { } };
                return true;
            }
            catch { return false; }
        }

        static bool Sor(int no, out bool acik)
        {
            float v = 0; acik = false;
            if (oku(no - 1, ref v, YalnizDurum) != 0) return false;
            acik = v > 0.5f; return true;
        }

        // Tuşun rengi için: 1 açık, 0 kapalı, -1 Voicemeeter'a ulaşılamıyor
        public static int Durum(int no)
        {
            if (!Baglan()) return -1;
            if (izle == null)
            {
                izle = new System.Windows.Forms.Timer { Interval = 300 };
                izle.Tick += (o, e) =>
                {
                    if (degisti() == 0) return;
                    bool yeni = false;
                    foreach (var n in durum.Keys.ToList()) { bool a; if (Sor(n, out a) && a != durum[n]) { durum[n] = a; yeni = true; } }
                    if (yeni) VmixMotor.Surum++;
                };
                izle.Start();
            }
            bool acik;
            if (!durum.TryGetValue(no, out acik)) { degisti(); if (!Sor(no, out acik)) return -1; durum[no] = acik; }
            return acik ? 1 : 0;
        }

        static bool Uygula(int no, float deger, int kip)
        {
            if (yaz(no - 1, deger, kip) != 0) return false;
            durum[no] = deger > 0.5f; return true;
        }

        public static bool Sec(int no, IEnumerable<int> digerleri)
        {
            if (!Baglan()) return false;
            degisti(); bool acik; if (!Sor(no, out acik)) return false;
            if (acik) yaz(no - 1, 0, YalnizDurum);   // zaten yanıyorsa komutu yeniden çalışsın
            if (!Uygula(no, 1, Bas)) return false;
            foreach (var n in digerleri) Uygula(n, 0, YalnizDurum);
            return true;
        }

        public static bool Degistir(int no)
        {
            if (!Baglan()) return false;
            degisti(); bool acik; return Sor(no, out acik) && Uygula(no, acik ? 0 : 1, Bas);
        }

        // ---- Macro Buttons dosyası: düğmelerin adı ve resimleri (API bunları vermiyor) ----
        public class Dugme { public int No; public string Ad = "", Resim = "", ResimAcik = ""; }
        static List<Dugme> dugmeler = new List<Dugme>();
        static string okunan = ""; static DateTime bakildi;

        // Dosyayı ayrıştırır. Voicemeeter "&" gibi karakterleri kaçışsız yazdığı için XML okuyucu kullanılmaz.
        public static List<Dugme> Coz(string metin)
        {
            var l = new List<Dugme>();
            foreach (Match m in Regex.Matches(metin, @"<MacroButton\s+index='(\d+)'.*?</MacroButton>", RegexOptions.Singleline))
            {
                Func<string, string> al = ad => System.Net.WebUtility.HtmlDecode(Regex.Match(m.Value, "<" + ad + ">(.*?)</" + ad + ">", RegexOptions.Singleline).Groups[1].Value.Trim());
                var d = new Dugme { No = int.Parse(m.Groups[1].Value), Ad = (al("MB_Name") + " " + al("MB_Subname")).Trim(), Resim = al("MB_Bmpfilename"), ResimAcik = al("MB_Bmpfilename_on") };
                if (d.Ad == "" && d.Resim != "")   // adsız düğme: resim dosyasının adından
                    d.Ad = Regex.Replace(d.Resim.Substring(d.Resim.LastIndexOfAny(new[] { '\\', '/' }) + 1), @"(?i)([-_ ](yesil|yeşil|kirmizi|kırmızı|green|red|on|off))?\.[a-z]+$", "").Replace('-', ' ').Replace('_', ' ');
                if (d.Ad != "" || d.Resim != "" || al("MB_OnRequest") != "") l.Add(d);
            }
            return l;
        }

        static string Bul()
        {
            var adaylar = new List<FileInfo>();
            foreach (var k in new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Voicemeeter"), Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) })
                try
                {
                    foreach (var f in new DirectoryInfo(k).GetFiles("*.xml"))
                        using (var o = new StreamReader(f.FullName))
                        {
                            var bas = new char[300]; int n = o.ReadBlock(bas, 0, bas.Length);
                            if (new string(bas, 0, n).Contains("VBAudioVoicemeeterMacroButtonMap")) adaylar.Add(f);
                        }
                }
                catch { }
            var sec = adaylar.OrderByDescending(f => f.Name.IndexOf("MacroButton", StringComparison.OrdinalIgnoreCase) >= 0).ThenByDescending(f => f.LastWriteTimeUtc).FirstOrDefault();
            return sec == null ? "" : sec.FullName;
        }

        // Birkaç saniyede bir bakar; dosya değiştiyse yeniden okur
        public static List<Dugme> Dugmeler(string secilen)
        {
            var simdi = DateTime.UtcNow;
            if ((simdi - bakildi).TotalSeconds < 3 && (string.IsNullOrEmpty(secilen) || okunan.StartsWith(secilen + "|"))) return dugmeler;
            bakildi = simdi;
            try
            {
                var yol = !string.IsNullOrEmpty(secilen) && File.Exists(secilen) ? secilen : Bul();
                var imza = yol == "" ? "" : yol + "|" + File.GetLastWriteTimeUtc(yol).Ticks;
                if (imza != okunan) { dugmeler = yol == "" ? new List<Dugme>() : Coz(File.ReadAllText(yol)); okunan = imza; }
            }
            catch { }
            return dugmeler;
        }

        public static void Ikon(Graphics g, RectangleF r, float k)
        {
            float x = r.X + r.Width / 2, y = r.Y + 62 * k;
            using (var p = new Pen(Color.White, Math.Max(1f, 6 * k))) using (var f = new SolidBrush(Color.White))
            {
                g.DrawArc(p, x - 25 * k, y - 27 * k, 50 * k, 54 * k, 180, 180);
                g.FillRectangle(f, x - 29 * k, y - 2 * k, 13 * k, 27 * k);
                g.FillRectangle(f, x + 16 * k, y - 2 * k, 13 * k, 27 * k);
            }
        }
    }

    // Ses efekti: DirectShow ile seçilen ses cihazından çalar (mp3, wav…). Çalarken tekrar basınca durur.
    static class Efekt
    {
        [ComImport, Guid("56a86895-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IBaseFilter { }
        [ComImport, Guid("56a868a9-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IGraphBuilder
        {
            [PreserveSig] int AddFilter(IBaseFilter f, [MarshalAs(UnmanagedType.LPWStr)] string ad);
            void b1(); void b2(); void b3(); void b4(); void b5(); void b6(); void b7();   // kullanılmayan IFilterGraph yöntemleri
            void c1(); void c2();                                                          // Connect, Render
            [PreserveSig] int RenderFile([MarshalAs(UnmanagedType.LPWStr)] string dosya, [MarshalAs(UnmanagedType.LPWStr)] string liste);
        }
        [ComImport, Guid("56a868b1-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
        interface IMediaControl { [PreserveSig] int Run(); [PreserveSig] int Pause(); [PreserveSig] int Stop(); }
        [ComImport, Guid("56a868b6-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
        interface IMediaEvent
        {
            [PreserveSig] int GetEventHandle(out IntPtr h); [PreserveSig] int GetEvent(out int kod, out IntPtr p1, out IntPtr p2, int ms);
            [PreserveSig] int WaitForCompletion(int ms, out int kod);
        }
        [ComImport, Guid("56a868b3-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
        interface IBasicAudio { [PreserveSig] int put_Volume(int v); }
        [ComImport, Guid("29840822-5B84-11D0-BD3B-00A0C911CE86"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ICreateDevEnum { [PreserveSig] int CreateClassEnumerator(ref Guid sinif, out System.Runtime.InteropServices.ComTypes.IEnumMoniker e, int bayrak); }
        [ComImport, Guid("55272A00-42CB-11CE-8135-00AA004BB851"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IPropertyBag { [PreserveSig] int Read([MarshalAs(UnmanagedType.LPWStr)] string ad, [MarshalAs(UnmanagedType.Struct)] out object deger, IntPtr log); }

        const string OnEk = "DirectSound: ";
        static readonly Dictionary<string, object> calan = new Dictionary<string, object>();   // dosya → filtre grafiği
        static System.Windows.Forms.Timer izle;

        static object Yeni(string clsid) { return Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid(clsid))); }

        // Ses çıkışları: (görünen ad, filtre)
        static IEnumerable<KeyValuePair<string, System.Runtime.InteropServices.ComTypes.IMoniker>> Cihazlar()
        {
            var liste = new List<KeyValuePair<string, System.Runtime.InteropServices.ComTypes.IMoniker>>();
            try
            {
                var de = (ICreateDevEnum)Yeni("62BE5D10-60EB-11d0-BD3B-00A0C911CE86");
                var sinif = new Guid("E0F158E1-CB04-11d0-BD4E-00A0C911CE86"); System.Runtime.InteropServices.ComTypes.IEnumMoniker e;
                if (de.CreateClassEnumerator(ref sinif, out e, 0) != 0 || e == null) return liste;
                var m = new System.Runtime.InteropServices.ComTypes.IMoniker[1];
                while (e.Next(1, m, IntPtr.Zero) == 0)
                {
                    var iid = new Guid("55272A00-42CB-11CE-8135-00AA004BB851"); object torba; m[0].BindToStorage(null, null, ref iid, out torba);
                    object ad; if (((IPropertyBag)torba).Read("FriendlyName", out ad, IntPtr.Zero) == 0 && ((string)ad).StartsWith(OnEk)) liste.Add(new KeyValuePair<string, System.Runtime.InteropServices.ComTypes.IMoniker>(((string)ad).Substring(OnEk.Length), m[0]));
                }
            }
            catch { }
            return liste;
        }
        public static List<string> CikisAdlari() { return Cihazlar().Select(c => c.Key).ToList(); }

        public static bool Caliyor(string dosya) { return calan.ContainsKey(dosya ?? ""); }
        public static bool CalDurdur(string dosya, string cikis, int ses)
        {
            if (Caliyor(dosya)) { Durdur(dosya); return true; }
            if (string.IsNullOrEmpty(dosya) || !File.Exists(dosya)) return false;
            try
            {
                var g = (IGraphBuilder)Yeni("e436ebb3-524f-11ce-9f53-0020af0ba770");
                if (!string.IsNullOrEmpty(cikis))
                {
                    var c = Cihazlar().Where(x => x.Key == cikis).ToList();
                    if (c.Count == 0) return false;   // seçilen çıkış yoksa başka yerden çalma
                    var iid = new Guid("56a86895-0ad4-11ce-b03a-0020af0ba770"); object filtre; c[0].Value.BindToObject(null, null, ref iid, out filtre);
                    g.AddFilter((IBaseFilter)filtre, "cikis");
                }
                if (g.RenderFile(dosya, null) < 0) return false;
                ((IBasicAudio)g).put_Volume(ses >= 100 ? 0 : ses <= 0 ? -10000 : (int)(2000 * Math.Log10(ses / 100.0)));
                if (((IMediaControl)g).Run() < 0) return false;
                calan[dosya] = g;
                if (izle == null)
                {
                    izle = new System.Windows.Forms.Timer { Interval = 200 };
                    izle.Tick += (o, e) =>
                    {
                        foreach (var d in calan.Keys.ToList()) { int kod; if (((IMediaEvent)calan[d]).WaitForCompletion(0, out kod) == 0) Durdur(d); }
                        if (calan.Count == 0) izle.Stop();
                    };
                }
                izle.Start();
                return true;
            }
            catch { return false; }
        }
        static void Durdur(string dosya)
        {
            object g; if (!calan.TryGetValue(dosya, out g)) return;
            calan.Remove(dosya);
            try { ((IMediaControl)g).Stop(); Marshal.ReleaseComObject(g); } catch { }
            VmixMotor.Surum++;
        }

        public static void Ikon(Graphics gr, RectangleF r, float k)
        {
            float x = r.X + r.Width / 2 - 8 * k, y = r.Y + 62 * k;
            using (var f = new SolidBrush(Color.White)) using (var p = new Pen(Color.White, Math.Max(1f, 5 * k)))
            {
                gr.FillPolygon(f, new[] { new PointF(x - 24 * k, y - 11 * k), new PointF(x - 12 * k, y - 11 * k), new PointF(x + 4 * k, y - 27 * k), new PointF(x + 4 * k, y + 27 * k), new PointF(x - 12 * k, y + 11 * k), new PointF(x - 24 * k, y + 11 * k) });
                foreach (var d in new[] { 16 * k, 29 * k }) gr.DrawArc(p, x + 4 * k - d, y - d, 2 * d, 2 * d, -40, 80);
            }
        }
    }

    // Tuşların çizildiği alan. Ayar = true ise tıklama tuşu çalıştırmaz, seçer.
    class TusIzgara : Control
    {
        public Func<TusAyar> Al; public bool Ayar; public string Secili = "0,0"; public Action SecimDegisti;
        string uzerinde = "", basili = "";
        static Bitmap ikonlar; static bool ikonBakildi;
        static readonly string[] IkonSira = { "cut", "fade", "merge", "wipe", "wipereverse", "verticalwipe", "verticalwipereverse", "slide", "slidereverse", "verticalslide", "verticalslidereverse",
            "fly", "flyrotate", "zoom", "crosszoom", "cube", "cubezoom", "barndoor", "stinger1", "stinger2", "stinger3", "stinger4" };
        const int IkonBoy = 144;

        public TusIzgara()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.StandardDoubleClick | ControlStyles.Selectable, false);
            Tag = "sabit";
        }

        RectangleF Hucre(int r, int c)
        {
            var a = Al(); float o = Ara, kn = Ayar ? 0.06f : Kenar, boy = Math.Min(Width / (a.Sutun + o * (a.Sutun - 1) + 2 * kn), Height / (a.Satir + o * (a.Satir - 1) + 2 * kn));
            float x = (Width - boy * (a.Sutun + o * (a.Sutun - 1))) / 2, y = (Height - boy * (a.Satir + o * (a.Satir - 1))) / 2;
            return new RectangleF(x + c * boy * (1 + o), y + r * boy * (1 + o), boy, boy);
        }
        // Virtual Stream Deck'in ölçüleri: 104 piksellik tuşta ara 22, kenar 28, halka 4, köşe 22
        public const float Ara = 22 / 104f, Kenar = 28 / 104f, Halka = 4 / 104f, Kose = 22 / 104f;
        public Action Yansit;   // ayrı pencerede: çizimi pencere yapar
        void Tazele() { if (Yansit != null) Yansit(); else Invalidate(); }
        public Action Kullanildi;

        public string Neresi(Point p)
        {
            var a = Al();
            for (int r = 0; r < a.Satir; r++) for (int c = 0; c < a.Sutun; c++) if (Hucre(r, c).Contains(p)) return TusAyar.Yer(r, c);
            return "";
        }

        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); FareBas(e); }
        public void FareBas(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            string y = Neresi(e.Location); if (y == "") return;
            if (Ayar) { Secili = y; surukle = Al().Al(y) != null && Al().Al(y).Tur != "" ? y : ""; suruBas = e.Location; Tazele(); if (SecimDegisti != null) SecimDegisti(); return; }
            var t = Al().Al(y); if (t == null || t.Tur == "") return;
            basili = y; kisaYer = "";
            if (VmixMotor.BasiliIster(t)) { TutmaBasla(y, t); Tazele(); return; }
            Tazele();
            if (!AnaForm.Demo) VmixMotor.Bas(y, t);
            if (Kullanildi != null && t.Tur != "sayfa") Kullanildi();   // sayfa değiştirince pencere gizlenmesin
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && surukle != "") { Tasi(surukle, Neresi(e.Location)); surukle = ""; Cursor = Cursors.Hand; }
            FareBirak();
        }

        // Ayar sekmesinde sürükle-bırak: boş yere taşır, dolu tuşla yer değiştirir
        string surukle = ""; Point suruBas;
        public Action Tasindi, SureDegisti;
        // Açık tuş penceresinde geçiş tuşunun üstünde tekerlek: süre ±100 ms
        public void Tekerlek(Point p, int delta)
        {
            string y = Neresi(p); if (y == "" || delta == 0 || Ayar) return;
            var t = Al().Al(y); if (t == null) return;
            int ms = VmixMotor.GecisSuresi(t, VmixMotor.Son); if (ms == 0 && (t.Tur != "islev" || t.Gecis == "cut" || t.Gecis == "stinger")) return;
            if (ms == 0) ms = 1000;
            t.Sure = Math.Max(100, Math.Min(60000, ms + (delta > 0 ? 100 : -100))); Tazele();
            if (SureDegisti != null) SureDegisti();
        }
        public void Tasi(string kaynak, string hedef)
        {
            var T = Al().T;
            if (hedef == "" || hedef == kaynak || !T.ContainsKey(kaynak)) return;
            VmixTus a = T[kaynak], b; bool dolu = T.TryGetValue(hedef, out b) && b.Tur != "";
            T[hedef] = a; if (dolu) T[kaynak] = b; else T.Remove(kaynak);
            Secili = hedef; Tazele();
            if (SecimDegisti != null) SecimDegisti();
            if (Tasindi != null) Tasindi();
        }

        public void FareBirak()
        {
            if (tutYer != "") { kisaYer = tutYer; kisaBitis = DateTime.UtcNow.AddSeconds(1.5); TutmaBitir(); Sonra(1600); }
            if (basili != "") { basili = ""; Tazele(); }
        }

        const int TutmaMs = 1000;
        string tutYer = "", kisaYer = ""; DateTime tutBas, kisaBitis; System.Windows.Forms.Timer tutZaman;
        void TutmaBasla(string y, VmixTus t)
        {
            TutmaBitir(); tutYer = y; tutBas = DateTime.UtcNow;
            bool durdur = VmixMotor.Durdurulur(t, VmixMotor.Son);   // basıldığı andaki durum: tutarken değişse de tersine dönmez
            tutZaman = new System.Windows.Forms.Timer { Interval = 40 };
            tutZaman.Tick += (o, e) =>
            {
                if ((Control.MouseButtons & MouseButtons.Left) == 0) { FareBirak(); return; }   // bırakma olayı kaçtıysa durdurma
                if ((DateTime.UtcNow - tutBas).TotalMilliseconds >= TutmaMs)
                {
                    TutmaBitir(); basili = "";
                    if (!AnaForm.Demo) { if (durdur) VmixMotor.Durdur(y, t); else VmixMotor.Bas(y, t); }
                    if (Kullanildi != null) Kullanildi();
                }
                Tazele();
            };
            tutZaman.Start();
        }
        void TutmaBitir() { tutYer = ""; if (tutZaman != null) { tutZaman.Dispose(); tutZaman = null; } }
        void Sonra(int ms)
        {
            var z = new System.Windows.Forms.Timer { Interval = ms };
            z.Tick += (o, e) => { z.Dispose(); if (!IsDisposed) Tazele(); };
            z.Start();
        }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); FareOynat(e); }
        public void FareOynat(MouseEventArgs e) { string y = Neresi(e.Location); Cursor = surukle != "" && (Math.Abs(e.X - suruBas.X) > 6 || Math.Abs(e.Y - suruBas.Y) > 6) ? Cursors.SizeAll : y == "" ? (Ayar ? Cursors.Default : Cursors.SizeAll) : Cursors.Hand; if (y != uzerinde) { uzerinde = y; Tazele(); } }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); FareCik(); }
        public void FareCik() { if (uzerinde != "") { uzerinde = ""; Tazele(); } }

        static bool IkonCiz(Graphics g, VmixTus t, RectangleF r)
        {
            if (!ikonBakildi)
            {
                ikonBakildi = true;
                try { var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("gecisler.png"); if (s != null) ikonlar = new Bitmap(s); } catch { }
            }
            int i = Array.IndexOf(IkonSira, t.Gecis == "stinger" ? "stinger" + Math.Min(4, t.No) : t.Gecis);
            if (ikonlar == null || i < 0) return false;
            g.DrawImage(ikonlar, r, new RectangleF(i * IkonBoy + 0.5f, 0.5f, IkonBoy - 1, IkonBoy - 1), GraphicsUnit.Pixel);
            return true;
        }

        public static string OnizlemeKanali(VmixMotor.Durum s)
        {
            return s.D == null ? null : s.D.Where(g => g.Value.Onizlemede && g.Value.Goruntu && g.Key.StartsWith("giris:")).Select(g => g.Key).FirstOrDefault();
        }

        protected override void OnPaint(PaintEventArgs e) { e.Graphics.Clear(ColorTranslator.FromHtml(Al().CerceveRenk)); Ciz(e.Graphics); }

        public void Ciz(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            var a = Al(); var s = VmixMotor.Son;
            for (int r = 0; r < a.Satir; r++) for (int c = 0; c < a.Sutun; c++) TusCiz(g, a, s, TusAyar.Yer(r, c), Hucre(r, c));
        }

        public static System.Drawing.Drawing2D.GraphicsPath Yuvarlak(RectangleF r, float y)
        {
            var p = new System.Drawing.Drawing2D.GraphicsPath(); float d = y * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90); p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure();
            return p;
        }

        // Eklentideki tuşların aynısı: üstte renkli şerit, ortada görüntü, altta isim; geçişlerde ikon (144 piksellik tuşa göre ölçülü)
        void TusCiz(Graphics g, TusAyar a, VmixMotor.Durum s, string yer, RectangleF r)
        {
            var t = a.Al(yer); bool bos = t == null || t.Tur == "", secili = Ayar && Secili == yer;
            if (bos && !Ayar && a.BosGizle) return;
            var dis = r; float h = Math.Max(1f, r.Width * Halka); r.Inflate(-h, -h);   // halka tuşun içinde
            float k = r.Width / 144f; Color serit = Color.FromArgb(90, 90, 96), kirmizi = Color.FromArgb(214, 32, 24);
            string ust = "", isim = "", simge = "", buyukYazi = ""; bool cizgili = false; Color isimRenk = Color.White; Image resim = null; bool ikon = false, buyuk = false, logoResim = false; Image kapak = null;
            Color zemin = Color.Black;
            if (!bos && t.GirisIster)
            {
                bool birden; string b = VmixMotor.Bul(s, t.Giris, t.Ad, false, out birden); var v = b == null ? null : s.D[b];
                isim = v != null ? VmixMotor.Sade(v.Ad, v.CagriNo) : t.Giris == "" ? Dil.T("Giriş seç", "Choose input", "Eingang?") : s.D == null ? VmixMotor.Sade(t.Ad, null)
                    : birden ? Dil.T("Aynı isim", "Same name", "Gleicher Name") : Dil.T("Giriş yok", "No input", "Kein Eingang");
                if (v == null && s.D != null) isimRenk = Color.FromArgb(255, 170, 70);
                ust = t.Tur == "onizle" ? "PREVIEW" : t.Tur == "yayin" ? "PROGRAM" : t.Yazi.Trim() != "" ? t.Yazi.Trim() : "KEY " + t.No + (t.Tur == "keyon" ? " PVW" : "");
                if (t.Tur == "keyon" && v != null && v.KatmanOn.Contains(t.No.ToString())) { zemin = Color.FromArgb(27, 128, 56); }
                bool yayinda = VmixMotor.KeyYayinda(t, s); if (yayinda) { isim = Dil.T("YAYINDA", "ON AIR", "ON AIR"); isimRenk = Color.FromArgb(255, 90, 80); }
                if (t.Tur == "video")
                {
                    ust = t.Gecis == "oynat" ? Dil.T("OYNAT", "PLAY", "PLAY") : t.Gecis == "basa" ? Dil.T("BAŞA AL", "RESTART", "ANFANG") : Dil.T("DÖNGÜ", "LOOP", "LOOP");
                    if (t.Gecis == "oynat" && v != null && v.Sure > 0) { long kalan = Math.Max(0, v.Sure - v.Konum) / 1000; isim = "-" + (kalan / 60).ToString("00") + ":" + (kalan % 60).ToString("00"); if (v.Oynuyor) ust = Dil.T("DURAKLAT", "PAUSE", "PAUSE"); }
                }
                serit = zemin != Color.Black && t.Tur == "keyon" ? Color.FromArgb(90, 0, 0, 0) : t.Tur == "video" ? (v != null && (t.Gecis == "oynat" && v.Oynuyor || t.Gecis == "dongu" && v.Dongu) ? Color.FromArgb(27, 138, 56) : serit)
                    : t.Tur == "key" && v != null && v.Katman.Contains(t.No.ToString()) ? kirmizi : serit;   // Preview / Program seçili değilken gri
                // Preview tuşu yalnız yeşil (girişi Preview'deyken), Program tuşu yalnız kırmızı (girişi yayındayken)
                if (v != null && (t.Tur == "onizle" && v.Onizlemede || t.Tur == "yayin" && v.Yayinda)) { zemin = t.Tur == "yayin" ? Color.FromArgb(200, 36, 30) : Color.FromArgb(27, 128, 56); serit = Color.FromArgb(90, 0, 0, 0); }
                var kr = v != null && t.Resim > 0 ? VmixMotor.KareAl(b) : null;
                if (kr != null) { buyuk = t.Tur == "key" || t.Tur == "keyon"; resim = buyuk ? kr.Kirpik : kr.Tam; if (buyuk && resim != null && !VmixMotor.KeyYayinda(t, s)) isim = ""; }   // Key'de resim ne olduğunu zaten gösteriyor
            }
            else if (!bos && t.Tur == "sistem")
            {
                var sk = Sistem.Bul(t.Gecis); simge = sk[7];
                isim = t.Yazi.Trim() != "" ? t.Yazi.Trim() : Sistem.Etiket(t);
                if (Sistem.PencereMi(t.Gecis)) { if (TusLogo.Al(t.Ad) == null) { resim = PencereYeri.Simge(t.Gecis); logoResim = true; } }
                else if (sk[8] == "" && t.Giris.Trim() == "") isimRenk = Color.FromArgb(255, 170, 70);
                // Program ve dosyada kendi simgesi gösterilir
                if ((t.Gecis == "sprogram" || t.Gecis == "sdosya") && TusLogo.Al(t.Ad) == null) { var kendi = Sistem.Simge(t.Giris); if (kendi != null) { resim = kendi; logoResim = true; simge = ""; } }
            }
            else if (!bos && (t.Tur == "sistem" || t.Tur == "sayfa" && t.Gecis != "sayfano") && t.Ad != "" && !t.Ad.StartsWith("@") && TusLogo.Al(t.Ad) != null)
            {
                kapak = TusLogo.Al(t.Ad); isim = t.Yazi.Trim();   // kendi resmi tuşun tamamını kaplar, yazı altta
            }
            else if (!bos && t.Tur == "sayfa")
            {
                int c = a.Sayfalar.Count; bool git = t.Gecis == "sayfagit";
                buyukYazi = git ? t.No.ToString() : t.Gecis == "sayfaileri" ? "›" : "‹";
                ust = t.Yazi.Trim();
                isim = git ? Dil.T("SAYFA", "PAGE", "SEITE") : t.Gecis == "sayfaileri" ? Dil.T("SONRAKİ", "NEXT", "WEITER") : Dil.T("ÖNCEKİ", "PREVIOUS", "ZURÜCK");
                if (git && t.No == a.Sayfa + 1) { zemin = Color.FromArgb(46, 110, 220); serit = Color.FromArgb(90, 0, 0, 0); }
                if (t.Gecis == "sayfano") { buyukYazi = (a.Sayfa + 1).ToString(); isim = Dil.T("SAYFA ", "PAGE ", "SEITE ") + (a.Sayfa + 1) + " / " + c; }
                if (git && t.No > c) { isim = Dil.T("SAYFA YOK", "NO PAGE", "KEINE SEITE"); isimRenk = Color.FromArgb(255, 170, 70); }
            }
            else if (!bos && t.Tur == "ses")
            {
                var mik = VmixMotor.Mikrofonlar(t, s); var ad = t.Ad.Split(VmixMotor.AdAyraci);
                ust = t.Yazi.Trim() != "" ? t.Yazi.Trim() : t.Giris == "" ? "" : t.Giris.Contains(";") ? t.Giris.Split(';').Length + Dil.T(" MİKROFON", " MICS", " MIKROFONE") : VmixMotor.Sade(ad[0], null);
                simge = "giris";
                if (t.Giris == "") { isim = Dil.T("Giriş seç", "Choose input", "Eingang?"); isimRenk = Color.FromArgb(255, 170, 70); }
                else if (s.D == null) isim = "";
                else if (mik.Count == 0) { isim = Dil.T("Giriş yok", "No input", "Kein Eingang"); isimRenk = Color.FromArgb(255, 170, 70); }
                else
                {
                    bool acik = mik.Any(x => !x.Value.Sessiz);
                    isim = acik ? Dil.T("AÇIK", "ON", "AN") : Dil.T("KAPALI", "OFF", "AUS"); cizgili = !acik;
                    zemin = acik ? Color.FromArgb(27, 128, 56) : Color.FromArgb(200, 36, 30); serit = Color.FromArgb(90, 0, 0, 0);
                }
            }
            else if (!bos && t.Tur == "altyazi")
            {
                var hal = CanliAltyazi.Bak(); string komut = t.Gecis.Substring(3); simge = komut;
                ust = t.Yazi.Trim();
                isim = CanliAltyazi.Ad(komut); bool? acik = null;
                if (komut == "kayit" && t.Ad != "") isim = t.Ad;
                if ((komut == "dil" || komut == "hedef") && t.Giris != "") isim = t.Ad;
                if (hal != null)
                {
                    if (komut == "baslat") { acik = hal.Calisiyor; if (hal.Calisiyor) { simge = "durdur"; isim = Dil.T("DURDUR", "STOP", "STOPP"); } }
                    else if (komut == "serit") acik = hal.Serit;
                    else if (komut == "ara") acik = hal.Ara;
                    else if (komut == "orijinal") acik = hal.Orijinal;
                    else if (komut == "kilit") acik = hal.Kilit;
                    else if (komut == "takip") acik = hal.Takip;
                    else if (komut == "kaynak") { simge = hal.Kaynak; isim = hal.Kaynak == "giris" ? Dil.T("GİRİŞ", "INPUT", "EINGANG") : Dil.T("ÇIKIŞ", "OUTPUT", "AUSGABE"); }
                    else if (komut == "dil" || komut == "hedef")
                    {
                        var d = hal.Diller.FirstOrDefault(x => x[0] == t.Giris); string kod = komut == "dil" ? hal.DilKod : hal.HedefKod;
                        if (d != null) { isim = d[1]; acik = kod == t.Giris; } else if (t.Giris == "") isim = komut == "dil" ? hal.DilAd : hal.HedefAd;
                        if (ust == "") ust = CanliAltyazi.Ad(komut);
                    }
                    else if (komut == "kayit" && t.Ad != "") acik = hal.Kayit == t.Ad;
                    if (acik == true) { zemin = Color.FromArgb(27, 128, 56); serit = Color.FromArgb(90, 0, 0, 0); }
                    if (komut == "baslat" && hal.Basliyor) { isim = Dil.T("HAZIRLANIYOR", "LOADING", "LÄDT"); zemin = Color.FromArgb(214, 120, 0); }
                }
                else isimRenk = Color.FromArgb(150, 150, 160);
                if (komut == "kaynak" && hal == null) simge = "cikis";
            }
            else if (!bos && t.Tur == "cihaz")
            {
                bool giris = t.Gecis == "cgiris"; simge = giris ? "giris" : "cikis";
                isim = t.Yazi.Trim() != "" ? t.Yazi.Trim() : t.Giris == "" ? Dil.T("Cihaz seç", "Choose device", "Gerät?") : SesCihazi.Kisa(t.Ad);
                int d = t.Giris == "" ? -1 : SesCihazi.Durum(giris, SesCihazi.Kimlik(giris, t.Giris, t.Ad), t.Sure);
                if (d >= 0) zemin = d == 1 ? Color.FromArgb(200, 36, 30) : Color.FromArgb(27, 128, 56);
                else { isimRenk = Color.FromArgb(255, 170, 70); if (t.Giris != "") ust = Dil.T("Bağlı değil", "Not connected", "Nicht verbunden"); }
            }
            else if (!bos && t.Tur == "ptz")
            {
                string ip; int port, tur; Ptz.Coz(t.Giris, out ip, out port, out tur);
                ust = "PTZ"; serit = Color.FromArgb(34, 100, 170);
                isim = t.Yazi.Trim() != "" ? t.Yazi.Trim() : ip == "" ? Dil.T("IP yaz", "Enter IP", "IP eingeben") : ip;
                if (ip == "") isimRenk = Color.FromArgb(255, 170, 70);
            }
            else if (!bos && t.Tur == "efekt")
            {
                isim = t.Yazi.Trim() != "" ? t.Yazi.Trim() : t.Giris == "" ? Dil.T("Ses seç", "Choose sound", "Ton wählen") : Path.GetFileNameWithoutExtension(t.Giris);
                if (Efekt.Caliyor(t.Giris)) zemin = Color.FromArgb(200, 36, 30);
                if (t.Giris == "") isimRenk = Color.FromArgb(255, 170, 70);
                // Kendi resmi olan ve ad yazılmamış efekt tuşu: resim tuşun tamamını kaplar (yazısı zaten resimde)
                if (t.Yazi.Trim() == "" && t.Giris != "" && t.Ad != "" && !t.Ad.StartsWith("@") && TusLogo.Al(t.Ad) != null) { kapak = TusLogo.Al(t.Ad); isim = ""; }
            }
            else if (!bos && t.Tur == "vm")
            {
                var vd = Voicemeeter.Dugmeler(Al().VmDosya).FirstOrDefault(x => x.No == t.No);
                isim = t.Yazi.Trim() != "" ? t.Yazi.Trim() : vd != null && vd.Ad != "" ? vd.Ad : Dil.T("DÜĞME ", "BUTTON ", "TASTE ") + t.No;
                int d = Voicemeeter.Durum(t.No);
                // Voicemeeter'daki resim aynen (seçiliyken "açık" resmi); kendi logo ya da ad verildiyse o kalır
                if (vd != null && t.Ad == "" && (t.Yazi.Trim() == "" || StreamDeckYedek.VarsayilanAd(t.Yazi.Trim())))
                {
                    kapak = TusLogo.Al(d == 1 && vd.ResimAcik != "" ? vd.ResimAcik : vd.Resim);
                    if (kapak != null) isim = "";
                }
                if (d >= 0) zemin = d == 1 ? Color.FromArgb(200, 36, 30) : Color.FromArgb(27, 128, 56);
                else { ust = "Voicemeeter?"; isimRenk = Color.FromArgb(255, 170, 70); }
            }
            else if (!bos && t.Tur == "panel")
            {
                isim = t.Yazi.Trim() != "" ? t.Yazi.Trim() : PanelTus.Etiket(t);
                int d = PanelTus.Durum(t);
                if (d >= 0) zemin = d == 1 ? Color.FromArgb(200, 36, 30) : Color.FromArgb(27, 128, 56);
            }
            else if (!bos && t.Tur == "komut")
            {
                bool on = t.Gecis == "kayit" ? s.Kayit : t.Gecis == "stream" ? VmixMotor.StreamAcik(t, s) : s.TamEkran;
                ust = t.Gecis == "kayit" ? Dil.T("KAYIT", "RECORD", "AUFNAHME") : t.Gecis == "stream" ? "STREAM" + (VmixMotor.StreamNo(t) > 0 ? " " + VmixMotor.StreamNo(t) : "") : Dil.T("TAM EKRAN", "FULLSCREEN", "VOLLBILD");
                if (t.Yazi.Trim() != "") ust = t.Yazi.Trim();   // verilen ad üst şeritte, altta durum
                isim = s.D == null ? "" : on ? Dil.T("AÇIK", "ON", "AN") : Dil.T("KAPALI", "OFF", "AUS");
                serit = on ? kirmizi : serit;
                // Kayıt ve stream tuşu baştan sona renklenir: açıkken kırmızı, kapalıyken yeşil
                if (t.Gecis != "tamekran" && s.D != null) { zemin = on ? Color.FromArgb(200, 36, 30) : Color.FromArgb(27, 128, 56); serit = Color.FromArgb(90, 0, 0, 0); }
                // Yayın gidiyor ama kayıt kapalı: kayıt tuşu turuncu yanıp sönerek uyarır
                if (t.Gecis == "kayit" && s.Stream && !s.Kayit && !Ayar) { isim = Dil.T("KAYIT YOK", "NOT REC", "KEINE AUFN."); if (DateTime.UtcNow.Ticks / TimeSpan.TicksPerSecond % 2 == 0) zemin = Color.FromArgb(214, 120, 0); }
            }
            else if (!bos)
            {
                ust = t.Gecis == "stinger" ? "STINGER " + Math.Min(4, t.No) : VmixMotor.GecisAdi(t.Gecis).ToUpperInvariant().Replace("VERTICAL", "V.").Replace("REVERSE", "REV");
                string b = t.Resim > 0 ? OnizlemeKanali(s) : null; var kr = b == null ? null : VmixMotor.KareAl(b);
                if (kr != null) { buyuk = true; resim = kr.Kucuk ? kr.Kirpik : kr.Tam; }
                ikon = resim == null;
                int ms = VmixMotor.GecisSuresi(t, s); string sure = ms > 0 ? ms + " ms" : "";
                if (ikon && TusLogo.Al(t.Ad) != null) { ikon = false; resim = TusLogo.Al(t.Ad); logoResim = true; isim = sure; }   // kendi logosu: adı üstte, süresi altta
                else if (ikon) { ust = sure; serit = Color.FromArgb(60, 0, 0, 0); }   // hazır ikonun adı altında yazıyor
                else if (sure != "") { isim = sure; buyuk = false; }   // küçük görüntüde süre altta; üstteki ad küçülmesin
            }
            if (!bos && !Ayar && VmixMotor.Hatali(yer)) { isim = t.Tur == "ptz" ? Dil.T("Cevap yok", "No reply", "Keine Antwort") : Dil.T("Gönderilemedi", "Not sent", "Nicht gesendet"); isimRenk = Color.FromArgb(255, 150, 30); }
            using (var yol = Yuvarlak(r, dis.Width * Kose - h))
            {
                using (var f = new SolidBrush(zemin)) g.FillPath(f, yol);
                if (!bos)
                {
                    var eski = g.Save(); g.SetClip(yol, System.Drawing.Drawing2D.CombineMode.Intersect);
                    if (kapak != null)
                    {
                        g.DrawImage(kapak, r);
                        if (isim != "") using (var f = new SolidBrush(Color.FromArgb(170, 0, 0, 0))) g.FillRectangle(f, r.X, r.Y + 112 * k, r.Width, r.Height - 112 * k);
                        if (Efekt.Caliyor(t.Giris)) using (var p = new Pen(Color.FromArgb(255, 214, 0), 16 * k)) g.DrawPath(p, yol);   // çalıyor
                    }
                    else if (t.Tur == "ptz")
                        using (var f = new Font("Arial", 56 * k, FontStyle.Bold, GraphicsUnit.Pixel)) using (var of2 = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            g.DrawString(t.No.ToString(), f, Brushes.White, new RectangleF(r.X, r.Y + 28 * k, r.Width, 82 * k), of2);
                    else if ((t.Tur == "komut" || t.Tur == "panel" || t.Tur == "efekt" || t.Tur == "vm" || t.Tur == "ses" || t.Tur == "altyazi" || t.Tur == "cihaz" || t.Tur == "sistem") && TusLogo.Al(t.Ad) != null)
                    {
                        var logo = TusLogo.Al(t.Ad); var alan = new RectangleF(r.X + 14 * k, r.Y + 34 * k, r.Width - 28 * k, 74 * k);
                        float o2 = Math.Min(alan.Width / logo.Width, alan.Height / logo.Height);
                        var yer2 = new RectangleF(alan.X + (alan.Width - logo.Width * o2) / 2, alan.Y + (alan.Height - logo.Height * o2) / 2, logo.Width * o2, logo.Height * o2);
                        if (zemin != Color.Black && t.Ad.StartsWith("@")) BeyazCiz(g, logo, yer2);   // hazır logo renkli zeminde beyaz
                        else g.DrawImage(logo, yer2);
                    }
                    else if (buyukYazi != "")
                        using (var f = new Font("Arial", 68 * k, FontStyle.Bold, GraphicsUnit.Pixel)) using (var of3 = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            g.DrawString(buyukYazi, f, Brushes.White, new RectangleF(r.X, r.Y + 28 * k, r.Width, 82 * k), of3);
                    else if (simge != "")
                    {
                        CanliAltyazi.Ikon(g, simge, r, k);
                        if (cizgili) using (var p = new Pen(Color.White, 8 * k)) g.DrawLine(p, r.X + 42 * k, r.Y + 38 * k, r.X + 102 * k, r.Y + 98 * k);
                    }
                    else if (t.Tur == "panel") PanelTus.Ikon(g, t.Gecis, r, k);
                    else if (t.Tur == "efekt") Efekt.Ikon(g, r, k);
                    else if (t.Tur == "vm") Voicemeeter.Ikon(g, r, k);
                    else if (t.Tur == "komut") KomutIkonu(g, t.Gecis, t.Gecis == "kayit" ? s.Kayit : t.Gecis == "stream" ? VmixMotor.StreamAcik(t, s) : s.TamEkran, zemin == Color.Black ? Color.Empty : Color.White, r, k);
                    else if (ikon) IkonCiz(g, t, r);
                    else if (logoResim)
                    {
                        var alan = new RectangleF(r.X + 14 * k, r.Y + 34 * k, r.Width - 28 * k, 74 * k); float o3 = Math.Min(alan.Width / resim.Width, alan.Height / resim.Height);
                        g.DrawImage(resim, alan.X + (alan.Width - resim.Width * o3) / 2, alan.Y + (alan.Height - resim.Height * o3) / 2, resim.Width * o3, resim.Height * o3);
                    }
                    else if (resim != null)
                    {
                        var alan = new RectangleF(r.X, r.Y + 26 * k, r.Width, (buyuk ? 118 : 81) * k); float pay = buyuk && (t.Tur == "key" || t.Tur == "keyon") ? 4 * k : 0; alan.Inflate(-pay, -pay);
                        float o = Math.Min(alan.Width / resim.Width, alan.Height / resim.Height);
                        g.DrawImage(resim, alan.X + (alan.Width - resim.Width * o) / 2, alan.Y + (alan.Height - resim.Height * o) / 2, resim.Width * o, resim.Height * o);
                    }
                    using (var of = new StringFormat(StringFormatFlags.NoWrap) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                    {
                        if (ust != "")
                        {
                            using (var f = new SolidBrush(serit)) g.FillRectangle(f, r.X, r.Y, r.Width, 26 * k);
                            float py = 18; Font f1 = null;   // uzun isim sığana kadar küçülür, en küçükte de sığmazsa "…" ile biter
                            while (true) { f1 = new Font("Arial", py * k, FontStyle.Bold, GraphicsUnit.Pixel); if (py <= 13 || g.MeasureString(ust, f1, 10000, of).Width <= r.Width - 12 * k) break; f1.Dispose(); py--; }
                            string tam = ust; for (int n = tam.Length - 1; n > 0 && g.MeasureString(ust, f1, 10000, of).Width > r.Width - 8 * k; n--) ust = tam.Substring(0, n).Trim() + "…";
                            using (f1) g.DrawString(ust, f1, Brushes.White, new RectangleF(r.X + 4 * k, r.Y + k, r.Width - 8 * k, 26 * k), of);
                        }
                        if (isim != "") using (var f = new Font("Arial", 22 * k, FontStyle.Bold, GraphicsUnit.Pixel)) using (var z = new SolidBrush(isimRenk))
                            AralikliYaz(g, isim, f, z, new RectangleF(r.X + 4 * k, r.Y + 112 * k, r.Width - 8 * k, 35 * k), 1.6f * k, of);
                    }
                    if ((s.D == null && t.Tur != "ptz" && t.Tur != "panel" && t.Tur != "efekt" && t.Tur != "vm" && t.Tur != "altyazi" && t.Tur != "cihaz" && t.Tur != "sayfa" && t.Tur != "sistem") || (t.Tur == "altyazi" && CanliAltyazi.Bak() == null)) using (var f = new SolidBrush(Color.FromArgb(130, 0, 0, 0))) g.FillRectangle(f, r);
                    // basılı tutarken alttan dolan şerit; erken bırakınca uyarı
                    if (!Ayar && (tutYer == yer || kisaYer == yer && DateTime.UtcNow < kisaBitis))
                    {
                        using (var f = new SolidBrush(Color.FromArgb(235, 20, 20, 20))) g.FillRectangle(f, r.X, r.Y + 112 * k, r.Width, r.Height - 112 * k);
                        if (tutYer == yer) using (var f = new SolidBrush(Color.FromArgb(232, 48, 40)))
                            g.FillRectangle(f, r.X, r.Y + 112 * k, r.Width * (float)Math.Min(1, (DateTime.UtcNow - tutBas).TotalMilliseconds / TutmaMs), r.Height - 112 * k);
                        using (var f = new Font("Arial", 19 * k, FontStyle.Bold, GraphicsUnit.Pixel)) using (var of2 = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                            g.DrawString(Dil.T("BASILI TUT", "HOLD", "HALTEN"), f, Brushes.White, new RectangleF(r.X, r.Y + 112 * k, r.Width, 35 * k), of2);
                    }
                    if (basili == yer) using (var f = new SolidBrush(Color.FromArgb(90, 0, 0, 0))) g.FillRectangle(f, r);
                    else if (uzerinde == yer) using (var f = new SolidBrush(Color.FromArgb(28, 255, 255, 255))) g.FillRectangle(f, r);
                    g.Restore(eski);
                }
                else if (Ayar) using (var f = new Pen(Color.FromArgb(120, 120, 120), Math.Max(1f, 4 * k))) { float cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2, d = 16 * k; g.DrawLine(f, cx - d, cy, cx + d, cy); g.DrawLine(f, cx, cy - d, cx, cy + d); }
                using (var hy = Yuvarlak(RectangleF.Inflate(r, h / 2, h / 2), dis.Width * Kose - h / 2)) using (var p = new Pen(secili ? Tema.Mavi : Color.FromArgb(71, 71, 71), secili ? h * 1.8f : h)) g.DrawPath(p, hy);
            }
        }

        // Kayıt: daire; stream: yayın dalgaları; tam ekran: köşeler. Açıkken kırmızı
        static void BeyazCiz(Graphics g, Bitmap b, RectangleF yer)
        {
            var m = new System.Drawing.Imaging.ColorMatrix(new[] { new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 1, 0 }, new float[] { 1, 1, 1, 0, 1 } });
            using (var a = new System.Drawing.Imaging.ImageAttributes())
            {
                a.SetColorMatrix(m);
                g.DrawImage(b, new[] { new PointF(yer.X, yer.Y), new PointF(yer.Right, yer.Y), new PointF(yer.X, yer.Bottom) }, new RectangleF(0, 0, b.Width, b.Height), GraphicsUnit.Pixel, a);
            }
        }

        static void KomutIkonu(Graphics g, string id, bool acik, Color zorla, RectangleF r, float k)
        {
            var renk = !zorla.IsEmpty ? zorla : acik ? Color.FromArgb(232, 48, 40) : Color.FromArgb(150, 150, 156);
            float x = r.X + r.Width / 2, y = r.Y + 68 * k, b = 28 * k;
            using (var p = new Pen(renk, Math.Max(1f, 6 * k))) using (var f = new SolidBrush(renk))
            {
                if (id == "kayit") g.FillEllipse(f, x - b, y - b, 2 * b, 2 * b);
                else if (id == "stream")
                {
                    g.FillEllipse(f, x - 7 * k, y - 7 * k, 14 * k, 14 * k);
                    foreach (var d in new[] { 19 * k, 32 * k }) { g.DrawArc(p, x - d, y - d, 2 * d, 2 * d, -45, 90); g.DrawArc(p, x - d, y - d, 2 * d, 2 * d, 135, 90); }
                }
                else
                    foreach (var sx in new[] { -1, 1 }) foreach (var sy in new[] { -1, 1 })
                        g.DrawLines(p, new[] { new PointF(x + sx * b * 1.3f, y + sy * b * 0.35f), new PointF(x + sx * b * 1.3f, y + sy * b), new PointF(x + sx * b * 0.55f, y + sy * b) });
            }
        }

        // Harfleri biraz aralıklı yazar (Virtual Stream Deck'teki gibi); sığmazsa aralıksız, gerekirse "…" ile
        static void AralikliYaz(Graphics g, string t, Font f, Brush z, RectangleF r, float ara, StringFormat dar)
        {
            using (var o = new StringFormat(StringFormat.GenericTypographic) { LineAlignment = StringAlignment.Center })
            {
                o.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces;
                var h = new List<string>(); var e = System.Globalization.StringInfo.GetTextElementEnumerator(t); while (e.MoveNext()) h.Add(e.GetTextElement());
                var en = h.Select(x => g.MeasureString(x, f, 10000, o).Width).ToList(); float top = en.Sum() + ara * (h.Count - 1);
                if (top > r.Width) { g.DrawString(t, f, z, r, dar); return; }
                float x0 = r.X + (r.Width - top) / 2;
                for (int i = 0; i < h.Count; i++) { g.DrawString(h[i], f, z, new RectangleF(x0, r.Y, en[i] + f.Size, r.Height), o); x0 += en[i] + ara; }
            }
        }
    }

    // Ses çubukları. Tekerlek: ses, Ctrl + tekerlek: gain, sürükle: ses, ada tıkla: sessiz / aç
    class SesCubuklari : Control
    {
        public Func<TusAyar> Al;
        string surukle; int bas, basX;
        public SesCubuklari()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.StandardDoubleClick | ControlStyles.Selectable, false);
            Tag = "sabit";
        }

        public int SatirBoyu { get { return Font.Height + 10; } }

        // Çubuklar: kanal ("" = giriş vMix'te yok) ve ad
        public List<string[]> Satirlar()
        {
            var a = Al(); var s = VmixMotor.Son;
            var l = TusAyar.Kanallar.Where(k => a.Ses.Contains(k)).Select(k => new[] { k, k == "master" ? "Master" : "Bus " + k.ToUpperInvariant() }).ToList();
            foreach (var g in a.Girisler)
            {
                bool birden; string k = VmixMotor.Bul(s, g.Key, g.Ad, true, out birden);
                l.Add(new[] { k ?? "", k != null ? VmixMotor.Sade(s.D[k].Ad, s.D[k].CagriNo) : VmixMotor.Sade(g.Ad, null) });
            }
            return l;
        }

        // v6.9: ad alanı en uzun ada göre genişler, çubuk o kadar kısalır (çubuğa en az genişliğin dörtte biri kalır)
        int AdBoyu
        {
            get
            {
                int enAz = Math.Min(Width / 3, Font.Height * 6), enCok = Math.Max(enAz, Width - DegerBoyu - Width / 4);
                float en = 0;
                using (var g = Graphics.FromHwnd(IntPtr.Zero))
                    foreach (var x in Satirlar()) en = Math.Max(en, g.MeasureString(x[1], Font).Width);
                return Math.Max(enAz, Math.Min(enCok, (int)Math.Ceiling(en) + 12));
            }
        }
        int DegerBoyu { get { return Font.Height * 6; } }
        Rectangle Cubuk(int i) { int h = SatirBoyu; return new Rectangle(AdBoyu, i * h + h / 4, Math.Max(20, Width - AdBoyu - DegerBoyu), h / 2); }
        string[] Neresi(int y) { var l = Satirlar(); int i = y / SatirBoyu; return y >= 0 && i < l.Count && l[i][0] != "" ? l[i] : null; }

        public void FareBas(MouseEventArgs e)
        {
            var k = Neresi(e.Y); if (k == null || e.Button != MouseButtons.Left || AnaForm.Demo) return;
            if (e.X < AdBoyu) { VmixMotor.Sustur(k[0]); return; }
            int v = VmixMotor.SesDegeri(k[0], false); if (v < 0) return;
            surukle = k[0]; bas = v; basX = e.X;   // tıklamak sesi sıçratmaz; bulunduğu yerden sürüklenir
        }
        public void FareOynat(MouseEventArgs e)
        {
            Cursor = surukle != null ? Cursors.SizeWE : Neresi(e.Y) == null ? Cursors.Default : e.X < AdBoyu ? Cursors.Hand : Cursors.SizeWE;
            if (surukle == null) return;
            int y = Math.Max(0, Math.Min(100, bas + (int)Math.Round((e.X - basX) * 100.0 / Cubuk(0).Width)));
            if (y != VmixMotor.SesDegeri(surukle, false)) VmixMotor.SesAyarla(surukle, false, y);
        }
        public void FareBirak() { surukle = null; }
        public bool Suruklenen { get { return surukle != null; } }

        public void Tekerlek(Point p, int delta)
        {
            var k = ClientRectangle.Contains(p) ? Neresi(p.Y) : null; if (k == null || delta == 0 || AnaForm.Demo) return;
            bool gain = (ModifierKeys & Keys.Control) != 0; int v = VmixMotor.SesDegeri(k[0], gain); if (v < 0) return;
            VmixMotor.SesAyarla(k[0], gain, v + Math.Sign(delta) * (gain ? Al().GainAdim : Al().SesAdim));
        }

        // Ayrı pencere çizer; yazılar DrawString ile (saydam pencerede TextRenderer çalışmaz)
        public void Ciz(Graphics g, Color zemin)
        {
            bool koyu = zemin.GetBrightness() < 0.5f; Color yazi = koyu ? Color.FromArgb(228, 232, 238) : Color.FromArgb(40, 50, 65), uyariRenk = koyu ? Color.FromArgb(255, 120, 120) : Color.FromArgb(200, 40, 40);
            var l = Satirlar(); var s = VmixMotor.Son;
            Action<string, Rectangle, Color, bool> yaz = (t, r, c, sag) =>
            {
                using (var o = new StringFormat(StringFormatFlags.NoWrap) { Alignment = sag ? StringAlignment.Far : StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                using (var z = new SolidBrush(c)) g.DrawString(t, Font, z, r, o);
            };
            for (int i = 0; i < l.Count; i++)
            {
                VmixMotor.Seviye v = null; if (s.D != null) s.D.TryGetValue(l[i][0], out v);
                int ses = v == null ? -1 : VmixMotor.SesDegeri(l[i][0], false), gain = v == null ? -1 : VmixMotor.SesDegeri(l[i][0], true);
                bool hata = l[i][0] != "" && VmixMotor.Hatali(l[i][0]), sessiz = v != null && v.Sessiz; var c = Cubuk(i); int h = SatirBoyu;
                yaz(l[i][1], new Rectangle(0, i * h, AdBoyu - 6, h), sessiz ? uyariRenk : yazi, false);
                using (var f = new SolidBrush(koyu ? Color.FromArgb(64, 66, 70) : Color.FromArgb(214, 219, 226))) g.FillRectangle(f, c);
                if (ses > 0) using (var f = new SolidBrush(sessiz ? Color.FromArgb(200, 50, 46) : Color.FromArgb(37, 168, 74))) g.FillRectangle(f, c.X, c.Y, c.Width * ses / 100, c.Height);
                string d = hata ? Dil.T("Gönderilemedi", "Not sent", "Fehler") : v == null ? "–" : ses < 0 ? Dil.T("Ses yok", "No audio", "Kein Ton") : (sessiz ? Dil.T("Sessiz", "Muted", "Stumm") : "%" + ses) + (gain > 0 ? "  +" + gain + " dB" : "");
                yaz(d, new Rectangle(c.Right + 4, i * h, DegerBoyu - 4, h), hata ? uyariRenk : yazi, true);
            }
        }
    }

    // Tuşların çalıştığı ayrı pencere: başlık çubuğu yok, boşluğundan tutup taşınır, tıklayınca klavye vMix'te kalır.
    // Köşeler yumuşak ve çerçeve saydam olabilsin diye pencerenin tamamı tek resim olarak çizilir (UpdateLayeredWindow).
    class TusPencere : Form
    {
        readonly TusIzgara izgara; readonly SesCubuklari ses; readonly Func<TusAyar> al; readonly Action kaydet;
        Point? tut; bool icerdeydi; string uyari = ""; Bitmap resim; float olcek = 1; byte opak = 255;
        static readonly bool Katmanli = Environment.OSVersion.Platform == PlatformID.Win32NT;
        // v6.7: sağ üstte simge durumuna küçült ve tam ekran düğmeleri
        bool buyuk; Point eskiYer; Rectangle kucultAlan, buyutAlan, kapatAlan; int uzerinde;   // 1 = küçült, 2 = tam ekran, 3 = kapat

        public Action SureDegisti, BoyutDegisti, SayfaDegisti;
        // Sol üstte sayfa numaraları (birden çok sayfa varken)
        List<Rectangle> sayfaAlanlari = new List<Rectangle>();
        int SayfaUstunde(Point p) { return sayfaAlanlari.FindIndex(x => x.Contains(p)); }
        int tutKenar, tutBoy; Rectangle tutAlan; Point tutFare;   // kenardan boyutlandırma (1 sol, 2 sağ, 4 üst, 8 alt)
        // Fare hangi kenarda / köşede
        int Kenarda(Point p)
        {
            if (buyuk) return 0;
            float kn = al().TusBoy * olcek * TusIzgara.Kenar; int m = (int)Math.Max(5 * olcek, Math.Min(kn - 2, 10 * olcek)), k = 2 * m;
            bool yanKose = p.X < k || p.X >= Width - k, dikKose = p.Y < k || p.Y >= Height - k;
            return (p.X < m || (p.X < k && (p.Y < m || p.Y >= Height - m)) ? 1 : 0) | (p.X >= Width - m || (p.X >= Width - k && (p.Y < m || p.Y >= Height - m)) ? 2 : 0)
                 | (p.Y < m || (p.Y < k && (p.X < m || p.X >= Width - m)) ? 4 : 0) | (p.Y >= Height - m || (p.Y >= Height - k && (p.X < m || p.X >= Width - m)) ? 8 : 0);
        }
        static Cursor KenarImleci(int k) { return k == 1 || k == 2 ? Cursors.SizeWE : k == 4 || k == 8 ? Cursors.SizeNS : k == 5 || k == 10 ? Cursors.SizeNWSE : Cursors.SizeNESW; }
        // Sürüklenen boya göre tuş boyutu: pencere her zaman tuşlara tam oturur, karşı kenar yerinde kalır
        public void Boyutlandir(int kenar, Rectangle ilk, int ilkBoy, int dx, int dy)
        {
            var a = al(); int n = ses.Satirlar().Count;
            float en = a.Sutun + (a.Sutun - 1) * TusIzgara.Ara + 2 * TusIzgara.Kenar, boyK = a.Satir + (a.Satir - 1) * TusIzgara.Ara + 2 * TusIzgara.Kenar + (n == 0 ? 0 : TusIzgara.Kenar * 2 / 3);
            float yatay = (ilk.Width + ((kenar & 1) != 0 ? -dx : (kenar & 2) != 0 ? dx : 0)) / en / olcek;
            float dikey = (ilk.Height + ((kenar & 4) != 0 ? -dy : (kenar & 8) != 0 ? dy : 0) - n * ses.SatirBoyu - izgara.Top) / boyK / olcek;
            float boy = (kenar & 3) == 0 ? dikey : (kenar & 12) == 0 ? yatay : Math.Abs(yatay - ilkBoy) > Math.Abs(dikey - ilkBoy) ? yatay : dikey;
            a.TusBoy = Math.Max(40, Math.Min(200, (int)Math.Round(boy)));
            Yenile();
            Location = new Point((kenar & 1) != 0 ? ilk.Right - Width : ilk.Left, (kenar & 4) != 0 ? ilk.Bottom - Height : ilk.Top);
            if (BoyutDegisti != null) BoyutDegisti();
        }
        public TusPencere(Func<TusAyar> al, Action kaydet, Action ayarlar, Action tuslar)
        {
            this.al = al; this.kaydet = kaydet;
            Text = Dil.T("Kontrol paneli", "Control panel", "Steuerpanel"); Font = new Font("Segoe UI", 9.5f); AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.Manual;   // görev çubuğunda durur: küçültülünce oradan geri açılır
            using (var g = Graphics.FromHwnd(IntPtr.Zero)) olcek = g.DpiX / 96f;
            izgara = new TusIzgara { Al = al, Yansit = Yansit }; ses = new SesCubuklari { Al = al, Font = Font };
            var menu = new ContextMenuStrip();
            menu.Items.Add(Dil.T("Pencere ayarları…", "Window settings…", "Fenstereinstellungen…"), null, (s, e) => ayarlar());
            menu.Items.Add(Dil.T("Tuşları ayarla…", "Set up buttons…", "Tasten einrichten…"), null, (s, e) => tuslar());
            menu.Items.Add(Dil.T("Pencereyi kapat", "Close window", "Fenster schließen"), null, (s, e) => Hide());
            ContextMenuStrip = menu; Disposed += (s, e) => { menu.Dispose(); izgara.Dispose(); ses.Dispose(); if (resim != null) resim.Dispose(); };
            izgara.Kullanildi = () => { if (al().KullanincaGizle) BeginInvoke((Action)Hide); };
            izgara.SureDegisti = () => { kaydet(); if (SureDegisti != null) SureDegisti(); };
            Yenile(); KonumOku();
        }

        protected override CreateParams CreateParams { get { var c = base.CreateParams; c.ExStyle |= 0x08000000 | 0x40000 | (Katmanli ? 0x80000 : 0); c.Style |= 0x20000; return c; } }   // WS_EX_NOACTIVATE, WS_EX_APPWINDOW, WS_EX_LAYERED, WS_MINIMIZEBOX
        protected override bool ShowWithoutActivation { get { return true; } }

        void KonumOku()
        {
            var p = al().Konum.Split(','); int x, y;
            // Monitör artık bağlı değilse pencere görünmez yerde açılmasın
            if (p.Length >= 2 && int.TryParse(p[0], out x) && int.TryParse(p[1], out y) && Screen.AllScreens.Any(e => { var r = Rectangle.Intersect(e.WorkingArea, new Rectangle(new Point(x, y), Size)); return r.Width >= 60 && r.Height >= 60; })) Location = new Point(x, y);
            else { var a = Screen.PrimaryScreen.WorkingArea; Location = new Point(a.X + Math.Max(0, (a.Width - Width) / 2), a.Y + Math.Max(0, (a.Height - Height) / 2)); }
        }

        void KonumYaz() { string k = Left + "," + Top; if (al().Konum != k) { al().Konum = k; kaydet(); } }

        public void Ac(bool imlecte)
        {
            icerdeydi = false; if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal; Yenile();
            if (imlecte && !buyuk)
            {
                var f = Cursor.Position; var a = Screen.FromPoint(f).WorkingArea;
                Location = new Point(Math.Max(a.X, Math.Min(a.Right - Width, f.X - Width / 2)), Math.Max(a.Y, Math.Min(a.Bottom - Height, f.Y - Height / 2)));
            }
            if (!Visible) Show();
            BringToFront(); Yansit();
        }

        // Fare pencereden çıkınca gizle (seçiliyse); ses sürüklenirken ya da pencere taşınırken gizlenmez
        public void FareBak()
        {
            if (!Visible || WindowState == FormWindowState.Minimized || !al().AyrilincaGizle || MouseButtons != MouseButtons.None || ContextMenuStrip.Visible) return;
            bool icerde = Bounds.Contains(Cursor.Position);
            if (icerdeydi && !icerde) Hide();
            icerdeydi = icerde;
        }

        static MouseEventArgs Kaydir(MouseEventArgs e, Control c) { return new MouseEventArgs(e.Button, e.Clicks, e.X - c.Left, e.Y - c.Top, e.Delta); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e); if (e.Button != MouseButtons.Left) return;
            if (kucultAlan.Contains(e.Location)) { uzerinde = 0; WindowState = FormWindowState.Minimized; return; }
            if (buyutAlan.Contains(e.Location)) { TamEkran(); return; }
            if (kapatAlan.Contains(e.Location)) { uzerinde = 0; Hide(); return; }
            int sy = SayfaUstunde(e.Location);
            if (sy >= 0) { if (sy != al().Sayfa) { al().Sayfa = sy; kaydet(); Yansit(); if (SayfaDegisti != null) SayfaDegisti(); } return; }
            int kenar = Kenarda(e.Location);
            if (kenar != 0) { tutKenar = kenar; tutBoy = al().TusBoy; tutAlan = Bounds; tutFare = Cursor.Position; Yansit(); return; }
            if (ses.Bounds.Contains(e.Location)) ses.FareBas(Kaydir(e, ses));
            else if (izgara.Neresi(Kaydir(e, izgara).Location) != "") izgara.FareBas(Kaydir(e, izgara));
            else if (!buyuk) tut = new Point(Cursor.Position.X - Left, Cursor.Position.Y - Top);
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (tutKenar != 0) { Boyutlandir(tutKenar, tutAlan, tutBoy, Cursor.Position.X - tutFare.X, Cursor.Position.Y - tutFare.Y); return; }
            if (tut.HasValue) { Location = new Point(Cursor.Position.X - tut.Value.X, Cursor.Position.Y - tut.Value.Y); return; }
            int u = kucultAlan.Contains(e.Location) ? 1 : buyutAlan.Contains(e.Location) ? 2 : kapatAlan.Contains(e.Location) ? 3 : 0;
            if (u != uzerinde) { uzerinde = u; Yansit(); }
            if (e.Button == MouseButtons.None && SayfaUstunde(e.Location) >= 0) { izgara.FareCik(); Cursor = Cursors.Hand; return; }
            if (u != 0 && !ses.Suruklenen) { izgara.FareCik(); Cursor = Cursors.Hand; return; }
            int kn = e.Button == MouseButtons.None ? Kenarda(e.Location) : 0;
            if (kn != 0) { izgara.FareCik(); Cursor = KenarImleci(kn); return; }
            bool s = ses.Suruklenen || ses.Bounds.Contains(e.Location);
            if (s) { izgara.FareCik(); ses.FareOynat(Kaydir(e, ses)); } else izgara.FareOynat(Kaydir(e, izgara));
            Cursor = s ? ses.Cursor : izgara.Cursor;
        }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); izgara.FareBirak(); ses.FareBirak(); if (tut.HasValue) { tut = null; KonumYaz(); } if (tutKenar != 0) { tutKenar = 0; icerdeydi = false; al().Konum = Left + "," + Top; kaydet(); Yansit(); } }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); izgara.FareCik(); if (uzerinde != 0) { uzerinde = 0; Yansit(); } }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (ses.Bounds.Contains(e.Location)) ses.Tekerlek(Kaydir(e, ses).Location, e.Delta); else izgara.Tekerlek(Kaydir(e, izgara).Location, e.Delta);
        }

        void TamEkran()
        {
            buyuk = !buyuk; uzerinde = 0;
            if (buyuk) eskiYer = Location;
            Yenile();
            if (!buyuk) Location = eskiYer;
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); if (izgara != null && WindowState == FormWindowState.Normal) Yansit(); }

        // Üstteki sayfa numaraları ve pencere düğmeleri için yer: büyüklükleri (ib), üstten uzaklıkları (ust) ve ızgaranın aşağı kayması
        int UstBant(float boy, int en, out int ust, out int ib)
        {
            ib = (int)Math.Round(Math.Max(20 * olcek, Math.Min(boy * 0.3f, 34 * olcek)));
            ib = Math.Max(12, Math.Min(ib, (en - (int)(44 * olcek)) / 3));
            ust = (int)Math.Round(7 * olcek);
            return Math.Max(0, ust + ib + (int)Math.Round(11 * olcek) - (int)(boy * TusIzgara.Kenar));
        }

        public void Yenile()
        {
            if (WindowState == FormWindowState.Minimized) return;
            var a = al(); if (TopMost != a.Ustte) TopMost = a.Ustte;
            uyari = VmixMotor.UyariMetni(VmixMotor.Son.Uyari); opak = (byte)(a.Opaklik * 255 / 100); if (!Katmanli) Opacity = a.Opaklik / 100.0;
            float boy = a.TusBoy * olcek; int n = ses.Satirlar().Count, kn = (int)Math.Round(boy * TusIzgara.Kenar), sh = n * ses.SatirBoyu;
            int w = (int)Math.Round(boy * (a.Sutun + (a.Sutun - 1) * TusIzgara.Ara + 2 * TusIzgara.Kenar)), h = (int)Math.Round(boy * (a.Satir + (a.Satir - 1) * TusIzgara.Ara + 2 * TusIzgara.Kenar));
            int ust, ib, ek = UstBant(boy, w, out ust, out ib);
            izgara.Bounds = new Rectangle(0, ek, w, h); ses.Bounds = new Rectangle(kn, ek + h - kn / 3, w - 2 * kn, sh);
            var boyut = new Size(w, ek + (n == 0 ? h : h + sh + kn * 2 / 3));
            if (buyuk)
            {
                // Tam ekran: ızgara bulunduğu ekranı doldurur (ses çubukları altta)
                var ekran = Screen.FromControl(this).Bounds;
                int alt = n == 0 ? 0 : sh + kn * 2 / 3;
                boy = Math.Min(ekran.Width / (a.Sutun + (a.Sutun - 1) * TusIzgara.Ara + 2 * TusIzgara.Kenar), (ekran.Height - alt) / (a.Satir + (a.Satir - 1) * TusIzgara.Ara + 2 * TusIzgara.Kenar));
                ek = UstBant(boy, ekran.Width, out ust, out ib);
                boy = Math.Min(boy, (ekran.Height - alt - ek) / (a.Satir + (a.Satir - 1) * TusIzgara.Ara + 2 * TusIzgara.Kenar));
                izgara.Bounds = new Rectangle(0, ek, ekran.Width, ekran.Height - alt - ek); ses.Bounds = new Rectangle(kn, ekran.Height - alt - kn / 3, ekran.Width - 2 * kn, sh);
                boyut = ekran.Size; if (Location != ekran.Location) Location = ekran.Location;
            }
            if (Size != boyut) Size = boyut;
            int sag = Width - (int)(14 * olcek) - ib, ara = ib + (int)(8 * olcek);
            sayfaAlanlari.Clear();
            if (a.Sayfalar.Count > 1)
            {
                // Sayfa çoksa numaralar sağdaki düğmelere değmeyecek kadar küçülür
                int sol = (int)(14 * olcek), bosluk = (int)(6 * olcek), yer = sag - 2 * ara - sol - (int)(10 * olcek);
                int eni = Math.Max(8, Math.Min(ib, (yer - (a.Sayfalar.Count - 1) * bosluk) / a.Sayfalar.Count));
                for (int i = 0; i < a.Sayfalar.Count; i++) sayfaAlanlari.Add(new Rectangle(sol + i * (eni + bosluk), ust, eni, ib));
            }
            kapatAlan = new Rectangle(sag, ust, ib, ib); buyutAlan = new Rectangle(sag - ara, ust, ib, ib); kucultAlan = new Rectangle(sag - 2 * ara, ust, ib, ib);
            Yansit();
        }

        public void Ciz(Graphics g)
        {
            var a = al(); var zemin = ColorTranslator.FromHtml(a.CerceveRenk); float kal = a.KenarKalin * olcek, kose = 24 * olcek;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (!a.Cerceve) g.Clear(Color.FromArgb(1, 0, 0, 0));   // görünmez ama fareyle tutulup taşınabilir
            else
                using (var yol = TusIzgara.Yuvarlak(new RectangleF(kal / 2, kal / 2, Width - Math.Max(1, kal), Height - Math.Max(1, kal)), kose - kal / 2))
                {
                    using (var f = new SolidBrush(zemin)) g.FillPath(f, yol);
                    if (kal > 0) using (var p = new Pen(ColorTranslator.FromHtml(a.KenarRenk), kal)) g.DrawPath(p, yol);
                }
            var d0 = g.Save(); g.TranslateTransform(izgara.Left, izgara.Top); izgara.Ciz(g); g.Restore(d0);
            DugmeCiz(g, kucultAlan, 1, !a.Cerceve || zemin.GetBrightness() < 0.5f);
            DugmeCiz(g, buyutAlan, 2, !a.Cerceve || zemin.GetBrightness() < 0.5f);
            DugmeCiz(g, kapatAlan, 3, !a.Cerceve || zemin.GetBrightness() < 0.5f);
            for (int i = 0; i < sayfaAlanlari.Count; i++)
            {
                var sr = sayfaAlanlari[i]; bool secik = i == a.Sayfa;
                using (var yol = TusIzgara.Yuvarlak(sr, 4 * olcek)) using (var f = new SolidBrush(secik ? Color.FromArgb(46, 110, 220) : Color.FromArgb(200, 70, 74, 82))) g.FillPath(f, yol);
                using (var f = new Font("Arial", Math.Min(sr.Height, sr.Width) * 0.6f, FontStyle.Bold, GraphicsUnit.Pixel)) using (var o = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString((i + 1).ToString(), f, Brushes.White, (RectangleF)sr, o);
            }
            if (ses.Height > 0) { var d = g.Save(); g.TranslateTransform(ses.Left, ses.Top); ses.Ciz(g, a.Cerceve ? zemin : Color.Black); g.Restore(d); }
            if (tutKenar != 0)
            {
                // Boyutlandırırken tuş boyutu ortada yazar
                using (var f = new Font("Segoe UI Semibold", 18f))
                {
                    var yazi = al().TusBoy + " px"; var o2 = g.MeasureString(yazi, f);
                    var k2 = new RectangleF((Width - o2.Width) / 2 - 12 * olcek, izgara.Top + (izgara.Height - o2.Height) / 2 - 6 * olcek, o2.Width + 24 * olcek, o2.Height + 12 * olcek);
                    using (var yol = TusIzgara.Yuvarlak(k2, 8 * olcek)) using (var z = new SolidBrush(Color.FromArgb(225, 20, 24, 32))) g.FillPath(z, yol);
                    using (var o = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }) g.DrawString(yazi, f, Brushes.White, k2, o);
                }
                return;
            }
            if (uyari == "") return;
            float uh = Font.Height * 2 + 10; var r = new RectangleF(10 * olcek, izgara.Top + (izgara.Height - uh) / 2, Width - 20 * olcek, uh);
            using (var yol = TusIzgara.Yuvarlak(r, 8 * olcek)) using (var f = new SolidBrush(Color.FromArgb(150, 60, 10))) g.FillPath(f, yol);
            using (var o = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }) g.DrawString(uyari, Font, Brushes.White, r, o);
        }

        void DugmeCiz(Graphics g, Rectangle r, int no, bool koyu)
        {
            // Çerçeve kapalıyken arkada her renk olabilir: düğmenin altına her zaman hafif bir zemin
            using (var yol = TusIzgara.Yuvarlak(r, 4 * olcek))
            using (var f = new SolidBrush(uzerinde == no ? Color.FromArgb(koyu ? 110 : 90, koyu ? Color.White : Color.Black) : Color.FromArgb(al().Cerceve ? 30 : 150, al().Cerceve && !koyu ? Color.Black : al().Cerceve ? Color.White : Color.Black))) g.FillPath(f, yol);
            float b = r.Width * 0.26f, x1 = r.Left + b, x2 = r.Right - b, y1 = r.Top + b, y2 = r.Bottom - b;
            using (var p = new Pen(koyu ? Color.FromArgb(225, 228, 232) : Color.FromArgb(50, 56, 66), Math.Max(1.4f, 1.6f * olcek)))
            {
                if (no == 1) g.DrawLine(p, x1, y2, x2, y2);
                else if (no == 3) { g.DrawLine(p, x1, y1, x2, y2); g.DrawLine(p, x1, y2, x2, y1); }
                else if (!buyuk) g.DrawRectangle(p, x1, y1, x2 - x1, y2 - y1);
                else { float k = (x2 - x1) * 0.28f; g.DrawRectangle(p, x1, y1 + k, x2 - x1 - k, y2 - y1 - k); g.DrawLines(p, new[] { new PointF(x1 + k, y1 + k), new PointF(x1 + k, y1), new PointF(x2, y1), new PointF(x2, y2 - k), new PointF(x2 - k, y2 - k) }); }
            }
        }

        protected override void OnPaint(PaintEventArgs e) { if (!Katmanli) { e.Graphics.Clear(Color.Black); Ciz(e.Graphics); } }

        [StructLayout(LayoutKind.Sequential)] struct Nokta { public int X, Y; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)] struct Karisim { public byte Islem, Bayrak, Opaklik, Bicim; }
        [DllImport("user32.dll", SetLastError = true)] static extern bool UpdateLayeredWindow(IntPtr h, IntPtr hedef, IntPtr yer, ref Nokta boyut, IntPtr kaynak, ref Nokta kaynakYer, int renk, ref Karisim k, int bayrak);
        [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr n);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr n);

        void Yansit()
        {
            if (!Visible || IsDisposed || WindowState == FormWindowState.Minimized) return;
            if (!Katmanli) { Invalidate(); return; }
            if (resim == null || resim.Size != Size) { if (resim != null) resim.Dispose(); resim = new Bitmap(Width, Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb); }
            using (var g = Graphics.FromImage(resim)) { g.Clear(Color.Transparent); Ciz(g); }
            IntPtr ekran = GetDC(IntPtr.Zero), dc = CreateCompatibleDC(ekran), bm = IntPtr.Zero, eski = IntPtr.Zero;
            try
            {
                bm = resim.GetHbitmap(Color.FromArgb(0)); eski = SelectObject(dc, bm);
                var boyut = new Nokta { X = Width, Y = Height }; var sifir = new Nokta(); var k = new Karisim { Opaklik = opak, Bicim = 1 };
                UpdateLayeredWindow(Handle, ekran, IntPtr.Zero, ref boyut, dc, ref sifir, 0, ref k, 2);
            }
            finally { if (eski != IntPtr.Zero) SelectObject(dc, eski); if (bm != IntPtr.Zero) DeleteObject(bm); DeleteDC(dc); ReleaseDC(IntPtr.Zero, ekran); }
        }
    }

    // Tuş penceresinin görünüşü ve davranışı; değişiklik hemen uygulanır
    class TusPencereAyar : Form
    {
        public Action BoyutYaz;
        public TusPencereAyar(TusAyar a, Action degisti, Func<string> kisayolHata)
        {
            Text = Dil.T("Tuş penceresi ayarları", "Button window settings", "Tastenfenster-Einstellungen"); Font = new Font("Segoe UI", 9.5f);
            AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96f, 96f);
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = false; ShowInTaskbar = false; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(400, 560);
            int y = 12;
            Action<string> baslik = t => { Controls.Add(new Label { Text = t, Location = new Point(16, y + 2), AutoSize = true, Font = new Font("Segoe UI Semibold", 10f) }); y += 30; };
            Action<string> etiket = t => Controls.Add(new Label { Text = t, Location = new Point(16, y + 3), AutoSize = true });
            Func<int, int, int, int, Action<int>, NumericUpDown> sayi = (x, min, max, v, f) =>
            {
                var n = new NumericUpDown { Location = new Point(x, y), Size = new Size(64, 26), Minimum = min, Maximum = max, Value = v };
                n.ValueChanged += (o, e) => { f((int)n.Value); degisti(); }; Controls.Add(n); return n;
            };
            Action<string, bool, Action<bool>> kutu = (t, v, f) =>
            {
                var c = new CheckBox { Text = t, Location = new Point(18, y), AutoSize = true, Checked = v }; c.CheckedChanged += (o, e) => { f(c.Checked); degisti(); }; Controls.Add(c); y += 28;
            };
            Action<string, string, string, Action<string>> renk = (t, v, vars, f) =>
            {
                etiket(t);
                // v6.5: renk kodu görünür ve yapıştırılabilir bir kutu; yanındaki renkli düğme Windows renk penceresini açar
                var kod = new TextBox { Location = new Point(190, y), Size = new Size(76, 26), MaxLength = 9, CharacterCasing = CharacterCasing.Upper };
                var b = new Button { Location = new Point(272, y - 1), Size = new Size(28, 26), Tag = "sabit", FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                string simdiki = Cikti.Hex(v, vars);
                Action<string> yaz = h => { simdiki = h; b.BackColor = ColorTranslator.FromHtml(h); if (Cikti.Hex(kod.Text, "") != h) kod.Text = h; };
                yaz(simdiki);
                Action<string> sec = h => { if (h == simdiki) return; yaz(h); f(h); degisti(); };
                kod.TextChanged += (o, e) => { if (kod.Text.Trim().TrimStart('#').Length == 6) { var h = Cikti.Hex(kod.Text, ""); if (h != "") sec(h); } };   // 6 hane yazılınca / yapıştırılınca uygulanır
                kod.Leave += (o, e) => { var h = Cikti.Hex(kod.Text, ""); if (h != "") sec(h); kod.Text = simdiki; };
                b.Click += (o, e) => { using (var d = new ColorDialog { FullOpen = true, Color = b.BackColor }) if (d.ShowDialog(this) == DialogResult.OK) sec("#" + d.Color.R.ToString("X2") + d.Color.G.ToString("X2") + d.Color.B.ToString("X2")); };
                var sifir = new Button { Text = "↺", Location = new Point(306, y), Size = new Size(30, 26), FlatStyle = FlatStyle.System }; sifir.Click += (o, e) => { sec(Cikti.Hex(vars, vars)); kod.Text = simdiki; };
                Controls.Add(kod);
                Controls.Add(b); Controls.Add(sifir); y += 32;
            };
            baslik(Dil.T("Genel", "General", "Allgemein"));
            etiket(Dil.T("Sütun × satır", "Columns × rows", "Spalten × Zeilen")); sayi(190, 1, TusAyar.EnCokSutun, a.Sutun, v => a.Sutun = v); sayi(262, 1, TusAyar.EnCokSatir, a.Satir, v => a.Satir = v); y += 32;
            etiket(Dil.T("Tuş boyutu (px)", "Key size (px)", "Tastengröße (px)")); var nBoy = sayi(190, 40, 200, a.TusBoy, v => a.TusBoy = v); nBoy.Increment = 4; y += 40;
            BoyutYaz = () => { if (nBoy.Value != a.TusBoy) nBoy.Value = a.TusBoy; };
            baslik(Dil.T("Çerçeve", "Frame", "Rahmen"));
            kutu(Dil.T("Çerçeve ve arka plan", "Frame and background", "Rahmen und Hintergrund"), a.Cerceve, v => a.Cerceve = v);
            renk(Dil.T("Renk", "Color", "Farbe"), a.CerceveRenk, "#1E1E1E", v => a.CerceveRenk = v);
            renk(Dil.T("Kenar rengi", "Border color", "Randfarbe"), a.KenarRenk, "#BFBFBF", v => a.KenarRenk = v);
            etiket(Dil.T("Kenar kalınlığı (px)", "Border thickness (px)", "Randstärke (px)")); sayi(190, 0, 10, a.KenarKalin, v => a.KenarKalin = v); y += 32;
            etiket(Dil.T("Opaklık (%)", "Opacity (%)", "Deckkraft (%)")); sayi(190, 20, 100, a.Opaklik, v => a.Opaklik = v).Increment = 5; y += 40;
            baslik(Dil.T("Davranış", "Behavior", "Verhalten"));
            etiket(Dil.T("Kısayol (aç / gizle)", "Hotkey (show / hide)", "Tastenkürzel (ein / aus)"));
            var txt = new TextBox { Location = new Point(190, y), Size = new Size(110, 26), ReadOnly = true, Text = a.Kisayol };
            var sil = new Button { Text = "✕", Location = new Point(306, y), Size = new Size(30, 26), FlatStyle = FlatStyle.System }; y += 30;
            var lbl = new Label { Location = new Point(16, y), Size = new Size(370, 20), Tag = "sabit", ForeColor = Tema.Kirmizi }; y += 22;
            Action<string> kis = v => { a.Kisayol = v; txt.Text = v; degisti(); lbl.Text = kisayolHata(); };
            txt.KeyDown += (o, e) =>
            {
                e.SuppressKeyPress = true;
                if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu || e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin) return;
                bool islevTusu = e.KeyCode >= Keys.F1 && e.KeyCode <= Keys.F24;
                if (!e.Control && !e.Alt && !islevTusu) { lbl.Text = Dil.T("Ctrl ya da Alt ile birlikte basın", "Press together with Ctrl or Alt", "Zusammen mit Strg oder Alt drücken"); return; }
                kis((e.Control ? "Ctrl+" : "") + (e.Alt ? "Alt+" : "") + (e.Shift ? "Shift+" : "") + e.KeyCode);
            };
            sil.Click += (o, e) => kis("");
            Controls.AddRange(new Control[] { txt, sil, lbl });
            kutu(Dil.T("Hep üstte", "Always on top", "Immer oben"), a.Ustte, v => a.Ustte = v);
            kutu(Dil.T("Kısayolla farenin yanında aç", "Show at cursor (hotkey)", "Mit Kürzel am Mauszeiger öffnen"), a.Imlecte, v => a.Imlecte = v);
            kutu(Dil.T("Boş tuşları gizle", "Hide unused keys", "Leere Tasten ausblenden"), a.BosGizle, v => a.BosGizle = v);
            kutu(Dil.T("Fare çıkınca gizle", "Hide on leave", "Beim Verlassen ausblenden"), a.AyrilincaGizle, v => a.AyrilincaGizle = v);
            kutu(Dil.T("Tuşa basınca gizle", "Hide on use", "Nach Tastendruck ausblenden"), a.KullanincaGizle, v => a.KullanincaGizle = v);
            ClientSize = new Size(400, y + 10);
            Load += (o, e) => { Tema.Uygula(this); lbl.Text = kisayolHata(); };
        }

        // "Ctrl+Shift+Q" → RegisterHotKey değerleri; geçersizse false
        public static bool KisayolCoz(string s, out int mod, out int tus)
        {
            mod = 0; tus = 0; Keys k; var p = (s ?? "").Split('+'); if (p[0] == "") return false;
            foreach (var x in p.Take(p.Length - 1)) { if (x == "Alt") mod |= 1; else if (x == "Ctrl") mod |= 2; else if (x == "Shift") mod |= 4; else return false; }
            if (!Enum.TryParse(p[p.Length - 1], out k)) return false;
            tus = (int)k; return true;
        }
    }

    static class Yerlesim
    {
        // 1920 × 1080 sahnede konuk alanı: üst çubuğun altından alt bandın üstüne kadar
        const double X0 = 48, Y0 = 86, W = 1824, H = 825;

        // Konuk sayısına göre seçilebilecek yerleşimler (her sıradaki konuk sayısı)
        public static List<int[]> Secenekler(int n)
        {
            // Kutular her zaman 16:9; yalnızca tek sıradan daha büyük kutu veren 2 sıralı düzenler var
            n = Math.Max(1, Math.Min(Ayar.EnFazla, n));
            switch (n)
            {
                case 5: return new List<int[]> { new[] { 5 }, new[] { 3, 2 }, new[] { 2, 3 } };
                case 6: return new List<int[]> { new[] { 3, 3 } };
                default: return new List<int[]> { new[] { n } };
            }
        }

        public static string Metin(int[] s) { return string.Join(",", s.Select(x => x.ToString()).ToArray()); }

        public static string Ad(int[] s)
        {
            if (s.Length == 1) return Dil.T("Tek sıra", "One row", "Eine Reihe") + " · " + s[0];
            return s.Length + " " + Dil.T("sıra", "rows", "Reihen") + " · " + string.Join(" + ", s.Select(x => x.ToString()).ToArray());
        }

        // Kayıtlı düzen bu konuk sayısına uymuyorsa ilk seçenek
        public static int[] Gecerli(string duzen, int n)
        {
            var sec = Secenekler(n);
            try
            {
                var s = (duzen ?? "").Split(',').Select(x => int.Parse(x.Trim())).ToArray();
                if (s.Sum() == n && sec.Any(x => x.SequenceEqual(s))) return s;
            }
            catch { }
            return sec[0];
        }

        // İsimlik yeri: 0 altta, 1 içeride, 2 otomatik (4 konuğa kadar altta, 5+ içeride)
        public static bool Icerde(int yer, int sayi) { return yer == 1 || (yer == 2 && sayi >= 5); }

        public static List<Pencere> Hesapla(Ayar a) { return Hesapla(a.Siralar, a.Oran, a.Icerde); }
        // v3.0 hazır çıkışlar (&k=3…6): konuk sayısı sabit, o sayının ilk yerleşimi
        // v5.8: 1 ve 2 konuk geri geldi (1 konukta pencere çerçevesi yok, yalnız isimlik)
        public static readonly int[] SabitSayilar = { 1, 2, 3, 4, 5, 6 };
        // SabitDuzen / SabitVideo / SabitIsimlik sırası (eski kayıtlarla uyumlu): 3,4,5,6,1,2
        public static int Ni(int n) { return n >= 3 ? n - 3 : n + 3; }
        // Çıkışa özel dizilerin sırası: 0–3 konuklu 3–6, 4–7 videolu 3–6, 8–9 konuklu 1–2, 10–11 videolu 1–2
        public static int Idx(int n, bool video) { return n >= 3 ? n - 3 + (video ? 4 : 0) : 7 + n + (video ? 2 : 0); }
        public static int IdxSayi(int i) { return i < 8 ? i % 4 + 3 : (i - 8) % 2 + 1; }
        public static bool IdxVideo(int i) { return i < 8 ? i >= 4 : i >= 10; }
        public static List<Pencere> Sabit(Ayar a, int n) { var sc = Secenekler(n); return Hesapla(sc[Math.Max(0, Math.Min(sc.Count - 1, a.SabitDuzen[Ni(n)]))], a.Oran, a.SabitIsimlik[Ni(n)] == 1); }

        public static List<Pencere> Hesapla(int[] siralar, int oran) { return Hesapla(siralar, oran, false); }

        // icerde: isimlik çerçevenin alt şeridinde; kamera penceresi isimliğin hemen üstünde biter (boşluk yok),
        // böylece vMix'te grafiğin üstünde duran kamera isimliği kapatmaz
        public static List<Pencere> Hesapla(int[] siralar, int oran, bool icerde)
        {
            var l = new List<Pencere>();
            int r = siralar.Length;
            double bosluk = siralar.Max() <= 3 ? 28 : 20;
            int kh = r == 1 ? 88 : r == 2 ? 66 : 54, kg = icerde ? 0 : r == 1 ? 10 : 8;
            double siraH = (H - (r - 1) * bosluk) / r;
            for (int ri = 0; ri < r; ri++)
            {
                int c = siralar[ri];
                double sutunW = (W - (c - 1) * bosluk) / c, y = Y0 + ri * (siraH + bosluk);
                // Tek sıra (1–5 konuk): pencereler alanı doldurur. 2 sıra: her zaman 16:9, sıra bir bütün olarak ortalanır (oran yok sayılır)
                double w, h, sol, yy;
                if (r == 1) { w = sutunW; h = siraH - kh - kg; sol = X0; yy = y; }
                else
                {
                    w = Math.Min(sutunW, (siraH - kh - kg) * 16 / 9); h = w * 9 / 16;
                    sol = X0 + (W - (c * w + (c - 1) * bosluk)) / 2; yy = y + (siraH - (h + kg + kh)) / 2;
                }
                for (int ci = 0; ci < c; ci++)
                {
                    double x = sol + ci * (w + bosluk);
                    l.Add(new Pencere { X = Math.Round(x, 2), Y = Math.Round(yy, 2), W = Math.Round(w, 2), H = Math.Round(h, 2), Kh = kh, Kg = kg, Icerde = icerde });
                }
            }
            return l;
        }
    }

    // Ayar dosyası: düz metin, satır başına bir değer (diğer Technoscope araçlarıyla aynı biçim)
    static class Depo
    {
        public const string AktarimBasligi = "TECHNOSCOPE-VMIX-PANEL";
        const string EskiAktarimBasligi = "TECHNOSCOPE-VMIX-GUEST-PANEL";   // v3.1 ve öncesinin yedek dosyaları da açılır
        static readonly string[] ResimAnahtarlari = { "ozelLogo", "arkaResim", "ekLogo" };   // dışa aktarırken dosyanın içine gömülen resimler
        static string Tek(string s) { return (s ?? "").Replace("\r", " ").Replace("\n", " "); }
        static string Ad(string s) { return Tek(s).Replace("|", "/").Trim(); }

        // Bütün tek değerli ayarlar (N| satırları), dosyadaki sırayla
        public static List<KeyValuePair<string, string>> Degerler(Ayar a)
        {
            var l = new List<KeyValuePair<string, string>>();
            Action<string, object> n = (k, v) => l.Add(new KeyValuePair<string, string>(k, Tek(Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture))));
            for (int i = 0; i < Ayar.EnFazla; i++) { n("k" + i + "ad", a.K[i].Ad); n("k" + i + "unvan", a.K[i].Unvan); n("k" + i + "goster", a.K[i].Goster ? 1 : 0); }
            n("sayi", a.Sayi); n("duzen", a.Duzen); n("oran", a.Oran);
            n("gundemEtiketi", a.GundemEtiketi); n("baslik", a.Baslik); n("baslikOrtada", a.BaslikOrtada ? 1 : 0); n("kayan", a.Kayan); n("kayanSure", a.KayanSure);
            n("ust", a.UstEtiket); n("ustGoster", a.UstGoster ? 1 : 0); n("canli", a.CanliEtiketi); n("canliGoster", a.CanliGoster ? 1 : 0);
            n("saat", a.SaatGoster ? 1 : 0); n("saat1", a.Saat1); n("saat1Ad", a.Saat1Ad); n("saat1Fark", a.Saat1Fark); n("saat2", a.Saat2); n("saat2Ad", a.Saat2Ad); n("saat2Fark", a.Saat2Fark); n("yer", a.Yer); n("yerGoster", a.YerGoster ? 1 : 0);
            n("logo", a.Logo); n("ozelLogo", a.OzelLogo); n("ekLogo", a.EkLogo); n("ekLogoGoster", a.EkLogoGoster ? 1 : 0); n("ekLogoKonum", a.EkLogoKonum); n("ekLogoX", a.EkLogoX); n("ekLogoY", a.EkLogoY); n("ekLogoW", a.EkLogoW); n("ozelSekil", a.OzelSekil); n("cozunurluk", a.Cozunurluk);
            for (int i = 0; i < Ayar.RenkAnahtar.Length; i++) n("renk_" + Ayar.RenkAnahtar[i], a.Renk[i]);
            for (int i = 0; i < Ayar.EnFazla; i++) n("k" + i + "kamera", a.Kamera[i]);
            n("cerceveKalinlik", a.CerceveKalinlik); n("cerceveRadius", a.CerceveRadius); n("kose", a.KoseVurgu ? 1 : 0); n("parlama", a.Parlama ? 1 : 0);
            n("isimFont", a.IsimFont); n("bilgiFont", a.BilgiFont); n("aboneGoster", a.AboneGoster ? 1 : 0); n("aboneVideo", a.AboneVideo); n("aboneAralik", a.AboneAralik); n("aboneBoyut", a.AboneBoyut); n("aboneDongu", a.AboneDongu ? 1 : 0); n("aboneSes", a.AboneSes ? 1 : 0); n("aboneX", a.AboneX); n("aboneY", a.AboneY); n("unvanFont", a.UnvanFont); n("isimBoyutu", a.IsimBoyutu); n("unvanBoyutu", a.UnvanBoyutu); n("unvanYeri", a.UnvanYeri); n("arkaPlan", a.ArkaPlan); n("arkaRenk1", a.ArkaRenk1); n("arkaRenk2", a.ArkaRenk2); n("arkaResim", a.ArkaResim); n("kayanBoyutu", a.KayanBoyutu); n("kayanGoster", a.KayanGoster ? 1 : 0); n("kartSure", a.KartSure); n("soruBoyutu", a.SoruBoyutu);
            n("isimlikYeri", a.IsimlikYeri); n("gundemBoyutu", a.GundemBoyutu); n("etiketBoyutu", a.EtiketBoyutu);
            foreach (int sn in Yerlesim.SabitSayilar) { n("sabitDuzen" + sn, a.SabitDuzen[Yerlesim.Ni(sn)]); n("sabitVideo" + sn, a.SabitVideo[Yerlesim.Ni(sn)]); }
            for (int i = 0; i < 12; i++) { n("sabitIsim" + i, a.SabitIsim[i]); n("sabitUnvan" + i, a.SabitUnvan[i]); n("sabitUnvanYeri" + i, a.SabitUnvanYeri[i]); n("sabitIsimKaydir" + i, a.SabitIsimKaydir[i]); n("sabitUnvanKaydir" + i, a.SabitUnvanKaydir[i]); n("sabitAralik" + i, a.SabitAralik[i]); n("sabitSol" + i, a.SabitSol[i]); }
            for (int i = 0; i < 6; i++) n("sabitIsimlik" + i, a.SabitIsimlik[i]);
            n("videoTekIcerde", a.VideoTekIcerde ? 1 : 0); n("videoTekCersiz", a.VideoTekCercevesiz ? 1 : 0);
            n("canliKonum", a.CanliKonum); n("ustKonum", a.UstKonum); n("saatKonum", a.SaatKonum); n("yerKonum", a.YerKonum);
            n("kaynakRss", a.KaynakRss ? 1 : 0); n("rssAdres", a.RssAdres); n("kaynakDoviz", a.KaynakDoviz ? 1 : 0);
            n("dsfDuzen", a.DsfDuzen); n("bosYer", a.BosYer);
            for (int i = 0; i < 3; i++) n("videoBicim" + (i + 4), a.VideoBicim[i]);
            n("vmixAdres", a.VmixAdres); n("normalGiris", a.NormalGirisAnahtar); n("normalGirisAd", a.NormalGirisAd); n("videoGiris", a.VideoGirisAnahtar); n("videoGirisAd", a.VideoGirisAd);
            n("kontrolAcik", a.KontrolAcik ? 1 : 0); n("kontrolAg", a.KontrolAg ? 1 : 0); n("kontrolPort", a.KontrolPort);
            n("companionBildir", a.CompanionAcik ? 1 : 0); n("companionAdres", a.CompanionAdres);
            n("klasor", a.Klasor); n("otomatik", a.Otomatik ? 1 : 0); n("sonHazir", a.SonHazir);
            n("ytAdres", a.YtAdres); n("ytAnahtar", a.YtAnahtar);
            return l;
        }

        // v4.1 (Kamil): hazır ayar her şeyi kapsar (Companion, vMix, klasör, YouTube, kamera çözünürlükleri…).
        // Dışa aktarmada API anahtarı istenmezse hazır ayarlardan da çıkarılır.
        public static bool HazirAnahtari(string k) { return k != "sonHazir"; }

        public static Hazir HazirOlustur(Ayar a, string ad)
        {
            var h = new Hazir { Ad = Ad(ad) };
            foreach (var kv in Degerler(a)) if (HazirAnahtari(kv.Key)) h.D[kv.Key] = kv.Value;
            foreach (var kv in TusDizilimi(a.Tus)) h.D[kv.Key] = kv.Value;
            return h;
        }

        // v6.4: hazır ayar vMix tuşlarını da saklar (ızgara + tuşlar; pencerenin yeri, boyutu, renkleri ve ses çubukları değil).
        // Hiç tuş yoksa bir şey yazılmaz; böylece öyle bir hazır ayar yüklenince mevcut tuşlar silinmez.
        public const string TusOnEki = "tus:";
        static Dictionary<string, string> TusDizilimi(TusAyar t)
        {
            var d = new Dictionary<string, string>();
            foreach (var satir in t.Satirlar())
            {
                var p = satir.Split(new[] { '|' }, 3);
                if (p[1] == "sutun" || p[1] == "satir" || p[1] == "sayfaSayisi" || Regex.IsMatch(p[1], @"^(s\d+\.)?[ky]\d+,\d+$")) d[TusOnEki + p[1]] = p[2];
            }
            if (!d.Keys.Any(k => Regex.IsMatch(k, "^" + TusOnEki + @"(s\d+\.)?k"))) d.Clear();
            return d;
        }
        static void TusUygula(TusAyar t, Hazir h)
        {
            var l = h.D.Where(kv => kv.Key.StartsWith(TusOnEki)).Select(kv => new KeyValuePair<string, string>(kv.Key.Substring(TusOnEki.Length), kv.Value)).ToList();
            if (l.Count == 0) return;   // eski hazır ayar: tuşlara dokunma
            int acik = t.Sayfa;
            var eski = t.Sayfalar.Count; t.SayfalariDegistir(Enumerable.Range(0, eski).Select(i => new Dictionary<string, VmixTus>()).ToList(), true);
            foreach (var kv in l.OrderBy(x => Regex.IsMatch(x.Key, @"^(s\d+\.)?y") ? 1 : 0)) t.Oku(kv.Key, kv.Value);   // isim (y) tuşun kendisinden sonra
            // hazır ayardaki sayfa sayısı daha azsa fazlalar atılır
            var sm = l.Where(kv => kv.Key == "sayfaSayisi").Select(kv => { int n; return int.TryParse(kv.Value, out n) ? n : 1; }).FirstOrDefault();
            while (t.Sayfalar.Count > Math.Max(1, sm)) t.Sayfalar.RemoveAt(t.Sayfalar.Count - 1);
            t.Sayfa = Math.Max(0, Math.Min(t.Sayfalar.Count - 1, acik));
        }

        // Hazır ayarı uygular; listede olmayan ayarlar (klasör, YouTube, kamera çözünürlükleri…) değişmez
        public static void HazirUygula(Ayar a, Hazir h)
        {
            var d = new Dictionary<string, string>();
            foreach (var kv in Degerler(a)) d[kv.Key] = kv.Value;
            foreach (var kv in h.D) if (HazirAnahtari(kv.Key)) d[kv.Key] = kv.Value;
            Oku(a, d);
            TusUygula(a.Tus, h);
        }

        // ---- Renk şablonları: yalnızca renkler, yazı tipleri ve pencere çerçevesi ----
        static readonly string[] SablonEk = { "isimFont", "unvanFont", "cerceveKalinlik", "cerceveRadius", "kose", "parlama" };
        public static bool SablonAnahtari(string k) { return k.StartsWith("renk_") || SablonEk.Contains(k); }

        public static Hazir SablonOlustur(Ayar a, string ad)
        {
            var h = new Hazir { Ad = Ad(ad) };
            foreach (var kv in Degerler(a)) if (SablonAnahtari(kv.Key)) h.D[kv.Key] = kv.Value;
            return h;
        }

        public static void SablonUygula(Ayar a, Hazir h)
        {
            var d = new Dictionary<string, string>();
            foreach (var kv in Degerler(a)) d[kv.Key] = kv.Value;
            foreach (var kv in h.D) if (SablonAnahtari(kv.Key)) d[kv.Key] = kv.Value;
            Oku(a, d);
        }

        // Programla gelen hazır renk şablonları (yalnızca renkler; yazı tipi ve çerçeve değişmez)
        public static List<Hazir> HazirSablonlar()
        {
            var l = new List<Hazir>();
            Action<string, string[]> ekle = (ad, r) =>
            {
                var h = new Hazir { Ad = ad };
                for (int i = 0; i < Ayar.RenkAnahtar.Length; i++) h.D["renk_" + Ayar.RenkAnahtar[i]] = r[i];
                l.Add(h);
            };
            ekle(Dil.T("Mavi (varsayılan)", "Blue (default)", "Blau (Standard)"), Ayar.RenkVarsayilan);
            ekle(Dil.T("Kırmızı", "Red", "Rot"), new[] { "#FF3B4E", "#E0202F", "#1A0A0D", "#22090D", "#FF3B4E", "#FFFFFF", "#FF8A94", "#F2B8BD", "#FF2A4B", "#E0202F" });
            ekle(Dil.T("Yeşil", "Green", "Grün"), new[] { "#2BFF88", "#14C46A", "#08190F", "#0A2014", "#2BFF88", "#FFFFFF", "#7DFFB6", "#B5E8CB", "#FF2A4B", "#14C46A" });
            ekle(Dil.T("Mor", "Purple", "Lila"), new[] { "#C77DFF", "#9D4EDD", "#140A24", "#1B0D30", "#C77DFF", "#FFFFFF", "#DDB4FF", "#CDB8E8", "#FF2A4B", "#9D4EDD" });
            ekle(Dil.T("Turuncu", "Orange", "Orange"), new[] { "#FFA62B", "#FF7A00", "#1E1206", "#261607", "#FFA62B", "#FFFFFF", "#FFC77A", "#EED2AE", "#FF2A4B", "#FF7A00" });
            ekle(Dil.T("Siyah-altın", "Black-gold", "Schwarz-Gold"), new[] { "#E8C15A", "#C9A23A", "#0A0A0A", "#111111", "#E8C15A", "#FFFFFF", "#E8C15A", "#D9CBA3", "#FF2A4B", "#C9A23A" });
            return l;
        }

        // Ada göre (büyük/küçük harf fark etmez) ya da sıra numarasına göre (1 = ilk)
        public static Hazir HazirBul(List<Hazir> l, string ad)
        {
            ad = (ad ?? "").Trim();
            if (ad == "") return null;
            var h = l.FirstOrDefault(x => string.Equals(x.Ad, ad, StringComparison.CurrentCultureIgnoreCase))
                 ?? l.FirstOrDefault(x => x.Ad.ToLowerInvariant() == ad.ToLowerInvariant());
            int n;
            if (h == null && int.TryParse(ad, out n) && n >= 1 && n <= l.Count) h = l[n - 1];
            return h;
        }

        // Ayar dosyasının satırları (dil ve tema hariç)
        public static List<string> Satirlar(Ayar a)
        {
            var l = Degerler(a).Select(kv => "N|" + kv.Key + "|" + kv.Value).ToList();
            foreach (var k in a.Liste) l.Add("L|" + Ad(k.Ad) + "|" + Tek(k.Unvan));
            foreach (var h in a.Hazirlar)
                foreach (var kv in h.D) l.Add("P|" + Ad(h.Ad) + "|" + kv.Key + "|" + Tek(kv.Value));
            foreach (var h in a.RenkSablonlari)
                foreach (var kv in h.D) l.Add("S|" + Ad(h.Ad) + "|" + kv.Key + "|" + Tek(kv.Value));
            l.AddRange(a.Tus.Satirlar());
            return l;
        }

        public static void Kaydet(string dosya, Ayar a)
        {
            var l = new List<string> { "AYAR|dil|" + Dil.Kodlar[Dil.K], Tema.AyarSatiri(), "AYAR|olcek|" + Tema.Olcek, "AYAR|tuspencere|" + (Tema.TusAcikti ? 1 : 0), "AYAR|tepsi|" + (Tema.Tepsi ? 1 : 0), "AYAR|acilistepsi|" + (Tema.AcilisTepsi ? 1 : 0) };
            l.AddRange(Satirlar(a));
            Directory.CreateDirectory(Path.GetDirectoryName(dosya));
            File.WriteAllLines(dosya, l.ToArray(), Encoding.UTF8);
        }

        public static Ayar Yukle(string dosya)
        {
            string[] satirlar = new string[0];
            try { if (File.Exists(dosya)) satirlar = File.ReadAllLines(dosya, Encoding.UTF8); } catch { }
            return Coz(satirlar);
        }

        public static Ayar Coz(IEnumerable<string> satirlar)
        {
            var a = new Ayar();
            var d = new Dictionary<string, string>();
            try
            {
                foreach (var s in satirlar)
                {
                    var p = s.Split(new[] { '|' }, 3);
                    if (p.Length != 3) continue;
                    if (p[0] == "N") d[p[1]] = p[2];
                    else if (p[0] == "T") a.Tus.Oku(p[1], p[2]);
                    else if (p[0] == "L" && p[1].Trim() != "") a.Liste.Add(new Konuk { Ad = p[1], Unvan = p[2] });
                    else if (p[0] == "P" && p[1].Trim() != "")
                    {
                        var kv = p[2].Split(new[] { '|' }, 2);
                        if (kv.Length != 2 || kv[0] == "") continue;
                        var h = a.Hazirlar.FirstOrDefault(x => x.Ad == p[1]);
                        if (h == null) { h = new Hazir { Ad = p[1] }; a.Hazirlar.Add(h); }
                        h.D[kv[0]] = kv[1];
                    }
                    else if (p[0] == "S" && p[1].Trim() != "")
                    {
                        var kv = p[2].Split(new[] { '|' }, 2);
                        if (kv.Length != 2 || kv[0] == "") continue;
                        var h = a.RenkSablonlari.FirstOrDefault(x => x.Ad == p[1]);
                        if (h == null) { h = new Hazir { Ad = p[1] }; a.RenkSablonlari.Add(h); }
                        h.D[kv[0]] = kv[1];
                    }
                }
            }
            catch { }
            if (d.Count == 0)
            {
                a.GundemEtiketi = Dil.T("GÜNDEM", "TOPIC", "THEMA");
                a.CanliEtiketi = Dil.T("CANLI", "LIVE", "LIVE");
                a.UstEtiket = Dil.T("TECHNOSCOPE • CANLI YAYIN STÜDYOSU", "TECHNOSCOPE • LIVE STUDIO", "TECHNOSCOPE • LIVE-STUDIO");
            }
            Oku(a, d);
            return a;
        }

        // Anahtar = değer listesinden ayarları okur; olmayan ya da geçersiz değer varsayılana döner
        static void Oku(Ayar a, Dictionary<string, string> d)
        {
            Func<string, string, string> al = (k, v) => { string x; return d.TryGetValue(k, out x) ? x : v; };
            Func<string, bool, bool> ev = (k, v) => al(k, v ? "1" : "0") == "1";
            Func<string, int, int, int, int> sayi = (k, v, min, max) => { int x; return int.TryParse(al(k, ""), out x) && x >= min && x <= max ? x : v; };
            for (int i = 0; i < Ayar.EnFazla; i++) { a.K[i].Ad = al("k" + i + "ad", ""); a.K[i].Unvan = al("k" + i + "unvan", ""); a.K[i].Goster = ev("k" + i + "goster", true); }
            a.Sayi = sayi("sayi", 3, 1, Ayar.EnFazla); a.Duzen = Yerlesim.Metin(Yerlesim.Gecerli(al("duzen", ""), a.Sayi)); a.Oran = 1;
            a.GundemEtiketi = al("gundemEtiketi", a.GundemEtiketi); a.Baslik = al("baslik", ""); a.BaslikOrtada = ev("baslikOrtada", false); a.Kayan = al("kayan", "");
            a.KayanSure = sayi("kayanSure", 28, 5, 300);
            a.UstEtiket = al("ust", a.UstEtiket); a.UstGoster = ev("ustGoster", true);
            a.CanliEtiketi = al("canli", a.CanliEtiketi); a.CanliGoster = ev("canliGoster", true);
            a.SaatGoster = ev("saat", true); a.SaatDilimi = sayi("saatDilimi", 0, 0, 3);
            if (d.ContainsKey("saat1") || d.ContainsKey("saat2"))
            {
                Func<string, string> kod = k => { var x = al(k, ""); return x == "elle" || SaatUlke.Sira(x) >= 0 ? x : ""; };
                a.Saat1 = kod("saat1"); a.Saat2 = kod("saat2"); a.Saat1Ad = al("saat1Ad", ""); a.Saat2Ad = al("saat2Ad", "");
                a.Saat1Fark = sayi("saat1Fark", 0, -720, 840); a.Saat2Fark = sayi("saat2Fark", 0, -720, 840);
            }
            else { a.Saat1 = new[] { "", "TR", "DE", "TR" }[a.SaatDilimi]; a.Saat2 = a.SaatDilimi == 3 ? "DE" : ""; }   /* v5.3 ayarı */
            a.Yer = al("yer", ""); a.YerGoster = ev("yerGoster", true);
            a.Logo = sayi("logo", 0, 0, 2); a.OzelLogo = al("ozelLogo", ""); a.EkLogo = al("ekLogo", ""); a.EkLogoGoster = ev("ekLogoGoster", false); a.EkLogoKonum = sayi("ekLogoKonum", 1, 0, 3); a.EkLogoX = sayi("ekLogoX", 40, -1920, 1920); a.EkLogoY = sayi("ekLogoY", 100, -1080, 1080); a.EkLogoW = sayi("ekLogoW", 220, 20, 1920); a.OzelSekil = sayi("ozelSekil", 0, 0, 1);
            a.Cozunurluk = sayi("cozunurluk", 0, 0, 1);
            for (int i = 0; i < Ayar.RenkAnahtar.Length; i++) a.Renk[i] = Cikti.Hex(al("renk_" + Ayar.RenkAnahtar[i], ""), Ayar.RenkVarsayilan[i]);
            for (int i = 0; i < Ayar.EnFazla; i++) { int w, h; var kc = al("k" + i + "kamera", ""); a.Kamera[i] = Cikti.KameraCoz(kc, out w, out h) ? w + "x" + h : "1920x1080"; }
            a.CerceveKalinlik = sayi("cerceveKalinlik", 2, 0, 20); a.CerceveRadius = sayi("cerceveRadius", 14, 0, 80);
            a.KoseVurgu = ev("kose", true); a.Parlama = ev("parlama", true);
            a.IsimFont = al("isimFont", "Chakra Petch").Trim(); a.UnvanFont = al("unvanFont", "Inter").Trim(); a.BilgiFont = al("bilgiFont", "Chakra Petch").Trim(); a.AboneGoster = ev("aboneGoster", false); a.AboneVideo = al("aboneVideo", ""); a.AboneDongu = ev("aboneDongu", false); a.AboneSes = ev("aboneSes", true); a.AboneBoyut = sayi("aboneBoyut", 100, 30, 300); a.AboneX = sayi("aboneX", 0, -150, 150); a.AboneY = sayi("aboneY", 0, -150, 150); a.AboneAralik = sayi("aboneAralik", 5, 1, 120); a.IsimBoyutu = sayi("isimBoyutu", 100, 50, 200); a.UnvanBoyutu = sayi("unvanBoyutu", 100, 50, 200); a.UnvanYeri = sayi("unvanYeri", 0, 0, 1);
            a.ArkaPlan = sayi("arkaPlan", 0, 0, 3); a.ArkaRenk1 = Cikti.Hex(al("arkaRenk1", ""), "#0B1424"); a.ArkaRenk2 = Cikti.Hex(al("arkaRenk2", ""), "#1E4A8A"); a.ArkaResim = al("arkaResim", "");
            a.KayanBoyutu = sayi("kayanBoyutu", 100, 60, 150); a.KayanGoster = ev("kayanGoster", true); a.KartSure = sayi("kartSure", 15, 0, 600); a.SoruBoyutu = sayi("soruBoyutu", 100, 60, 200);
            a.IsimlikYeri = sayi("isimlikYeri", 0, 0, 2); a.GundemBoyutu = sayi("gundemBoyutu", 100, 60, 250); a.EtiketBoyutu = sayi("etiketBoyutu", a.GundemBoyutu, 60, 250);
            foreach (int sn in Yerlesim.SabitSayilar) { a.SabitDuzen[Yerlesim.Ni(sn)] = sayi("sabitDuzen" + sn, 0, 0, 2); a.SabitVideo[Yerlesim.Ni(sn)] = sayi("sabitVideo" + sn, 0, 0, 2); }
            // v4.7: kayıtta yoksa genel isim / unvan boyutu alınır
            for (int i = 0; i < 12; i++) { a.SabitIsim[i] = sayi("sabitIsim" + i, a.IsimBoyutu, 50, 200); a.SabitUnvan[i] = sayi("sabitUnvan" + i, a.UnvanBoyutu, 50, 200); a.SabitUnvanYeri[i] = sayi("sabitUnvanYeri" + i, a.UnvanYeri, 0, 1); a.SabitIsimKaydir[i] = sayi("sabitIsimKaydir" + i, 0, -30, 30); a.SabitUnvanKaydir[i] = sayi("sabitUnvanKaydir" + i, 0, -30, 30); a.SabitAralik[i] = sayi("sabitAralik" + i, 0, -30, 30); a.SabitSol[i] = sayi("sabitSol" + i, 0, -20, 80); }
            // v4.8: kayıtta yoksa genel isimlik yeri (otomatik: 5+ konukta içeride)
            a.VideoTekIcerde = ev("videoTekIcerde", false); a.VideoTekCercevesiz = ev("videoTekCersiz", false);
            for (int i = 0; i < 6; i++) a.SabitIsimlik[i] = sayi("sabitIsimlik" + i, Yerlesim.Icerde(a.IsimlikYeri, i < 4 ? i + 3 : i - 3) ? 1 : 0, 0, 1);
            a.CanliKonum = sayi("canliKonum", 0, 0, 3); a.UstKonum = sayi("ustKonum", 1, 0, 3); a.SaatKonum = sayi("saatKonum", 4, 0, 4); a.YerKonum = sayi("yerKonum", 4, 0, 4);
            // v3.1: alt köşeler (bant üstü) kalktı; eski ayardaki alt köşe aynı taraftaki üst köşeye geçer
            Func<int, int> ustKose = v => v == 2 || v == 3 ? v - 2 : v;
            a.CanliKonum = ustKose(a.CanliKonum); a.UstKonum = ustKose(a.UstKonum); a.YerKonum = ustKose(a.YerKonum);
            a.SaatKonum = 4;   // v3.3: saat her zaman alt bantta
            a.KaynakRss = ev("kaynakRss", false); a.RssAdres = al("rssAdres", "").Trim(); a.KaynakDoviz = ev("kaynakDoviz", false);
            a.DsfDuzen = sayi("dsfDuzen", 0, 0, 2); a.BosYer = sayi("bosYer", 0, 0, 4);
            for (int i = 0; i < 3; i++) a.VideoBicim[i] = sayi("videoBicim" + (i + 4), Dsf.VarsayilanBicim[i], 0, 2);
            a.VmixAdres = al("vmixAdres", "127.0.0.1:8088").Trim(); if (a.VmixAdres == "") a.VmixAdres = "127.0.0.1:8088";
            a.NormalGirisAnahtar = al("normalGiris", ""); a.NormalGirisAd = al("normalGirisAd", ""); a.VideoGirisAnahtar = al("videoGiris", ""); a.VideoGirisAd = al("videoGirisAd", "");
            a.KontrolAcik = ev("kontrolAcik", true); a.KontrolAg = true; a.KontrolPort = sayi("kontrolPort", 8090, 1024, 65535);
            if (Ayar.VmixPortu(a.KontrolPort)) { a.KontrolPort = 8090; a.PortTasindi = true; }
            a.CompanionAcik = ev("companionBildir", false); a.CompanionAdres = al("companionAdres", "http://127.0.0.1:8000").Trim();
            if (a.CompanionAdres == "") a.CompanionAdres = "http://127.0.0.1:8000";
            a.Klasor = al("klasor", ""); a.Otomatik = ev("otomatik", false); a.SonHazir = al("sonHazir", "");
            a.YtAdres = al("ytAdres", ""); a.YtAnahtar = al("ytAnahtar", "").Trim();
        }

        // ---- Dışa / içe aktarma: başka bilgisayara taşımak ya da yedek için ----
        // Ayarlar, konuk listesi, hazır ayarlar ve kendi logolarınız (dosyanın içine gömülü). Onaylı yorumlar alınmaz.
        public static List<string> DisaAktar(Ayar a, bool anahtarDahil)
        {
            var l = new List<string> { AktarimBasligi + "|1|" + DateTime.Now.ToString("yyyy-MM-dd HH:mm") };
            foreach (var s in Satirlar(a))
            {
                if (!anahtarDahil && s.StartsWith("P|") && s.Split('|').Length > 2 && s.Split('|')[2] == "ytAnahtar") continue;
                l.Add(!anahtarDahil && s.StartsWith("N|ytAnahtar|") ? "N|ytAnahtar|" : s);
            }
            var logolar = new List<string>();
            if (!string.IsNullOrEmpty(a.OzelLogo)) logolar.Add(a.OzelLogo);
            if (!string.IsNullOrEmpty(a.EkLogo)) logolar.Add(a.EkLogo);
            if (!string.IsNullOrEmpty(a.ArkaResim)) logolar.Add(a.ArkaResim);
            foreach (var h in a.Hazirlar) foreach (var rk in ResimAnahtarlari) { string y; if (h.D.TryGetValue(rk, out y) && y != "") logolar.Add(y); }
            foreach (var yol in logolar.Distinct(StringComparer.OrdinalIgnoreCase))
                try
                {
                    var fi = new FileInfo(yol);
                    if (fi.Exists && fi.Length <= 8 * 1024 * 1024) l.Add("G|" + yol + "|" + Convert.ToBase64String(File.ReadAllBytes(yol)));
                }
                catch { }
            return l;
        }

        // Dosyadaki logoları logoKlasoru'ne çıkarır ve ayarlardaki yolları yeni yerlerine çevirir. Dosya bu programın değilse null.
        public static Ayar IceAktar(string[] satirlar, string logoKlasoru)
        {
            if (satirlar.Length == 0 || !(satirlar[0].TrimStart('﻿').StartsWith(AktarimBasligi + "|") || satirlar[0].TrimStart('﻿').StartsWith(EskiAktarimBasligi + "|"))) return null;
            var yeni = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var digerleri = new List<string>();
            foreach (var s in satirlar.Skip(1))
            {
                if (!s.StartsWith("G|")) { digerleri.Add(s); continue; }
                var p = s.Split(new[] { '|' }, 3);
                if (p.Length != 3 || p[1] == "") continue;
                try
                {
                    var bayt = Convert.FromBase64String(p[2]);
                    Directory.CreateDirectory(logoKlasoru);
                    string ad = Path.GetFileName(p[1]), govde = Path.GetFileNameWithoutExtension(ad), uz = Path.GetExtension(ad);
                    string hedef = Path.Combine(logoKlasoru, ad);
                    for (int i = 2; File.Exists(hedef) && !File.ReadAllBytes(hedef).SequenceEqual(bayt); i++) hedef = Path.Combine(logoKlasoru, govde + " (" + i + ")" + uz);
                    if (!File.Exists(hedef)) File.WriteAllBytes(hedef, bayt);
                    yeni[p[1]] = hedef;
                }
                catch { }
            }
            var a = Coz(digerleri);
            string yol;
            if (a.OzelLogo != "" && yeni.TryGetValue(a.OzelLogo, out yol)) a.OzelLogo = yol;
            if (a.EkLogo != "" && yeni.TryGetValue(a.EkLogo, out yol)) a.EkLogo = yol;
            if (a.ArkaResim != "" && yeni.TryGetValue(a.ArkaResim, out yol)) a.ArkaResim = yol;
            foreach (var h in a.Hazirlar)
                foreach (var rk in ResimAnahtarlari)
                {
                    string eski;
                    if (h.D.TryGetValue(rk, out eski) && eski != "" && yeni.TryGetValue(eski, out yol)) h.D[rk] = yol;
                }
            return a;
        }
    }

    // ================= vMix şablonu ve ayarlar.js =================
    static class Cikti
    {
        public const string SablonAdi = "Technoscope_vMix_Panel.html";
        // v1.5'e kadarki ad; klasörde varsa o da güncellenir, vMix'teki eski adres bozulmasın
        public const string EskiSablonAdi = "Technoscope_3Konuk_Overlay.html";
        public const string EskiSablonAdi2 = "Technoscope_vMix_Guest_Panel.html";   // v1.6–v3.1 adı; v3.2'de silinir
        public const string AyarAdi = "ayarlar.js";
        static readonly System.Globalization.CultureInfo Inv = System.Globalization.CultureInfo.InvariantCulture;

        // Google Fonts'tan yüklenen yazı tipleri (şablondaki liste ile aynı)
        public static readonly string[] GoogleFontlari = { "Chakra Petch", "Inter", "Montserrat", "Poppins", "Roboto", "Roboto Condensed", "Oswald", "Rajdhani", "Barlow",
            "Barlow Condensed", "Exo 2", "Titillium Web", "Teko", "Bebas Neue", "Saira", "Saira Condensed", "Orbitron", "Source Sans 3",
            "Open Sans", "Lato", "Raleway", "Nunito", "Ubuntu", "Fira Sans", "PT Sans", "Archivo", "Kanit", "Play" };

        // Şablonun sürümü = programın sürümü (major.minor). Şablon, ayarlar.js'teki sürüm kendisininkinden farklıysa kendini yeniden yükler.
        public static string SablonSurum { get { var v = Assembly.GetExecutingAssembly().GetName().Version; return v.Major + "." + v.Minor; } }

        public static string Sablon()
        {
            var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("overlay.html");
            if (s == null) return null;
            using (var r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd().Replace("__SABLON_SURUM__", SablonSurum);
        }

        // "#0b1a34", "0B1A34", "#0B1A34" → "#0B1A34"; geçersizse varsayılan
        public static string Hex(string s, string varsayilan)
        {
            var t = (s ?? "").Trim().TrimStart('#');
            if (t.Length == 3 && t.All(Uri.IsHexDigit)) t = new string(t.SelectMany(c => new[] { c, c }).ToArray());
            return t.Length == 6 && t.All(Uri.IsHexDigit) ? "#" + t.ToUpperInvariant() : varsayilan;
        }

        // JavaScript dizesi: tırnak, ters bölü, satır sonu ve </script> güvenli
        public static string Js(string s)
        {
            var sb = new StringBuilder("\"");
            foreach (char c in s ?? "")
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': break;
                    case '\t': sb.Append(' '); break;
                    case '<': sb.Append("\\u003c"); break;
                    case '\u2028': sb.Append("\\u2028"); break;
                    case '\u2029': sb.Append("\\u2029"); break;
                    default: if (c < ' ') sb.Append(' '); else sb.Append(c); break;
                }
            }
            return sb.Append('"').ToString();
        }

        static string B(bool b) { return b ? "true" : "false"; }
        static string D(double d) { return d.ToString("0.##", Inv); }

        // Arka plan resmini şablon klasörüne arka_plan.<uzantı> olarak kopyalar (logo gibi)
        static string ArkaKopyala(Ayar a, string klasor)
        {
            if (a.ArkaPlan != 3 || string.IsNullOrEmpty(a.ArkaResim) || !File.Exists(a.ArkaResim)) return null;
            string uzanti = Path.GetExtension(a.ArkaResim).ToLowerInvariant();
            if (uzanti != ".png" && uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".webp" && uzanti != ".gif") uzanti = ".jpg";
            string ad = "arka_plan" + uzanti, hedef = Path.Combine(klasor, ad);
            var kaynak = new FileInfo(a.ArkaResim);
            if (!string.Equals(Path.GetFullPath(a.ArkaResim), Path.GetFullPath(hedef), StringComparison.OrdinalIgnoreCase))
            {
                var h = new FileInfo(hedef);
                if (!h.Exists || h.Length != kaynak.Length || h.LastWriteTimeUtc != kaynak.LastWriteTimeUtc)
                {
                    File.Copy(a.ArkaResim, hedef, true);
                    File.SetLastWriteTimeUtc(hedef, kaynak.LastWriteTimeUtc);
                }
            }
            return ad + "?v=" + kaynak.LastWriteTimeUtc.Ticks.ToString(Inv) + "-" + kaynak.Length;
        }

        public static string AyarlarJs(Ayar a, string ozelLogoAdresi) { return AyarlarJs(a, ozelLogoAdresi, null); }

        public static string AyarlarJs(Ayar a, string ozelLogoAdresi, string arkaResimAdresi) { return AyarlarJs(a, ozelLogoAdresi, arkaResimAdresi, null); }

        public static string AyarlarJs(Ayar a, string ozelLogoAdresi, string arkaResimAdresi, string ekLogoAdresi) { return AyarlarJs(a, ozelLogoAdresi, arkaResimAdresi, ekLogoAdresi, null); }

        public static string AyarlarJs(Ayar a, string ozelLogoAdresi, string arkaResimAdresi, string ekLogoAdresi, string aboneAdresi)
        {
            var sb = new StringBuilder();
            sb.Append("// Technoscope vMix Panel tarafından yazıldı · ").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append("\n");
            sb.Append("// Bu dosyayı elle düzenlemeyin; programdan değiştirin.\n");
            sb.Append("window.VMIX_CONFIG = {\n");
            sb.Append("  \"cozunurluk\": ").Append(Js(a.Cozunurluk == 1 ? "1080p" : "2160p")).Append(",\n");
            sb.Append("  \"konuklar\": [\n");
            a.Sayi = Math.Max(1, Math.Min(Ayar.EnFazla, a.Sayi));   // v3.7: en fazla 6 konuk
            for (int i = 0; i < a.Sayi; i++)
                sb.Append("    { \"isim\": ").Append(Js(a.K[i].Ad)).Append(", \"unvan\": ").Append(Js(a.K[i].Unvan))
                  .Append(", \"goster\": ").Append(B(a.K[i].Goster)).Append(" }").Append(i < a.Sayi - 1 ? "," : "").Append("\n");
            sb.Append("  ],\n");
            var p = Yerlesim.Hesapla(a);
            sb.Append("  \"isimlikYeri\": ").Append(Js(a.Icerde ? "icerde" : "alt")).Append(",\n");
            sb.Append("  \"pencereler\": [\n");
            for (int i = 0; i < p.Count; i++)
                sb.Append("    { \"x\": ").Append(D(p[i].X)).Append(", \"y\": ").Append(D(p[i].Y)).Append(", \"w\": ").Append(D(p[i].W)).Append(", \"h\": ").Append(D(p[i].H))
                  .Append(", \"kh\": ").Append(p[i].Kh).Append(", \"kg\": ").Append(p[i].Kg).Append(" }").Append(i < p.Count - 1 ? "," : "").Append("\n");
            sb.Append("  ],\n");
            Pencere dv; Pencere? dbos;
            var dp = Dsf.Hesapla(a, Dsf.Sayi(a), out dv, out dbos);
            Func<Pencere?, string> kutu = w => w == null ? "null" : "{ \"x\": " + D(w.Value.X) + ", \"y\": " + D(w.Value.Y) + ", \"w\": " + D(w.Value.W) + ", \"h\": " + D(w.Value.H) + " }";
            sb.Append("  \"dsf\": { \"duzen\": ").Append(Js(Dsf.Kod(Dsf.Sayi(a)))).Append(", \"bos\": ").Append(kutu(dbos)).Append(", \"video\": { \"x\": ").Append(D(dv.X)).Append(", \"y\": ").Append(D(dv.Y))
              .Append(", \"w\": ").Append(D(dv.W)).Append(", \"h\": ").Append(D(dv.H)).Append(" }, \"pencereler\": [\n");
            for (int i = 0; i < dp.Count; i++)
                sb.Append("    { \"x\": ").Append(D(dp[i].X)).Append(", \"y\": ").Append(D(dp[i].Y)).Append(", \"w\": ").Append(D(dp[i].W)).Append(", \"h\": ").Append(D(dp[i].H))
                  .Append(", \"kh\": ").Append(dp[i].Kh).Append(", \"kg\": ").Append(dp[i].Kg).Append(" }").Append(i < dp.Count - 1 ? "," : "").Append("\n");
            sb.Append("  ] },\n");
            // v3.0: 8 hazır çıkış (…&k=3…6 ve …&video&k=3…6); konuk bilgisi ilk 6 konuktan
            Func<List<Pencere>, string> pl = l => "[" + string.Join(", ", l.Select(w => "{ \"x\": " + D(w.X) + ", \"y\": " + D(w.Y) + ", \"w\": " + D(w.W) + ", \"h\": " + D(w.H) + ", \"kh\": " + w.Kh + ", \"kg\": " + w.Kg + " }").ToArray()) + "]";
            sb.Append("  \"konuklarSabit\": [");
            for (int i = 0; i < 6; i++)
                sb.Append(i > 0 ? ", " : "").Append("{ \"isim\": ").Append(Js(a.K[i].Ad)).Append(", \"unvan\": ").Append(Js(a.K[i].Unvan)).Append(", \"goster\": ").Append(B(a.K[i].Goster)).Append(" }");
            sb.Append("],\n  \"sabit\": {");
            for (int i = 0; i < Yerlesim.SabitSayilar.Length; i++)
            {
                int n = Yerlesim.SabitSayilar[i], ni = Yerlesim.Ni(n), ix = Yerlesim.Idx(n, false), iv = Yerlesim.Idx(n, true); Pencere sv; Pencere? sbos;
                var sd = Dsf.Hesapla(a, n, out sv, out sbos);
                sb.Append(i > 0 ? "," : "").Append("\n    \"").Append(n).Append("\": { \"icerde\": ").Append(B(a.SabitIsimlik[ni] == 1)).Append(", \"unvanYeri\": ").Append(Js(a.SabitUnvanYeri[ix] == 1 ? "sag" : "alt")).Append(", \"isimKaydir\": ").Append(a.SabitIsimKaydir[ix]).Append(", \"unvanKaydir\": ").Append(a.SabitUnvanKaydir[ix]).Append(", \"aralik\": ").Append(a.SabitAralik[ix]).Append(", \"solBosluk\": ").Append(a.SabitSol[ix]).Append(", \"isimBoyutu\": ").Append(a.SabitIsim[ix]).Append(", \"unvanBoyutu\": ").Append(a.SabitUnvan[ix]).Append(", \"pencereler\": ").Append(pl(Yerlesim.Sabit(a, n))).Append(", \"cercevesiz\": ").Append(B(n == 1))
                  .Append(", \"video\": { \"unvanYeri\": ").Append(Js(a.SabitUnvanYeri[iv] == 1 ? "sag" : "alt")).Append(", \"isimKaydir\": ").Append(a.SabitIsimKaydir[iv]).Append(", \"unvanKaydir\": ").Append(a.SabitUnvanKaydir[iv]).Append(", \"aralik\": ").Append(a.SabitAralik[iv]).Append(", \"solBosluk\": ").Append(a.SabitSol[iv]).Append(", \"isimBoyutu\": ").Append(a.SabitIsim[iv]).Append(", \"unvanBoyutu\": ").Append(a.SabitUnvan[iv]).Append(", \"duzen\": ").Append(Js(Dsf.Kod(n))).Append(", \"bos\": ").Append(kutu(sbos)).Append(", \"video\": { \"x\": ").Append(D(sv.X)).Append(", \"y\": ").Append(D(sv.Y)).Append(", \"w\": ").Append(D(sv.W)).Append(", \"h\": ").Append(D(sv.H)).Append(" }, \"pencereler\": ").Append(pl(sd)).Append(", \"icerde\": ").Append(B(n == 1 && a.VideoTekIcerde)).Append(", \"cercevesiz\": ").Append(B(n == 1 && a.VideoTekCercevesiz)).Append(" } }");
            }
            sb.Append("\n  },\n");
            sb.Append("  \"gundemEtiketi\": ").Append(Js(a.GundemEtiketi)).Append(",\n");
            sb.Append("  \"yayinBasligi\": ").Append(Js(a.Baslik)).Append(", \"baslikOrtada\": ").Append(a.BaslikOrtada ? "true" : "false").Append(", \"gundemBoyutu\": ").Append(a.GundemBoyutu).Append(",\n");
            sb.Append("  \"altKayanYazi\": ").Append(Js(a.Kayan)).Append(",\n");
            sb.Append("  \"kayanYaziSure\": ").Append(a.KayanSure).Append(",\n");
            sb.Append("  \"kayanGoster\": ").Append(a.KayanGoster ? "true" : "false").Append(", \"kayanBoyutu\": ").Append(a.KayanBoyutu).Append(",\n");
            sb.Append("  \"soruKarti\": { \"goster\": ").Append(a.KartGoster && a.KartMetin != "" ? "true" : "false")
              .Append(", \"ad\": ").Append(Js(a.KartAd)).Append(", \"metin\": ").Append(Js(a.KartMetin))
              .Append(", \"youtube\": ").Append(a.KartYoutube ? "true" : "false").Append(", \"bitis\": ").Append(a.KartBitis).Append(" },\n");
            sb.Append("  \"emojiler\": ").Append(EmojiYuz.Js(new[] { a.KartAd, a.KartMetin })).Append(",\n");
            // v3.0: YouTube yorumları kayan yazıya gitmez (yalnızca soru kartı). Kayan yazıya dış kaynaklar eklenir.
            var ek = Kaynak.Ogeler(a);
            sb.Append("  \"kayanEk\": [");
            for (int i = 0; i < ek.Count; i++) sb.Append(i > 0 ? ", " : "").Append(Js(ek[i]));
            sb.Append("], \"kayanKaynak\": ").Append(Js((a.KaynakRss ? "rss" : "") + "," + (a.KaynakDoviz ? "doviz" : "")));   // v4.6: kaynak açılıp kapanınca kayan yazı hemen yenilenir
            sb.Append(", \"etiketBoyutu\": ").Append(a.EtiketBoyutu).Append(",\n");
            // v3.1: videolu çıkışta boş kalan yerin içeriği
            var bs = Kaynak.Kutu(a);
            sb.Append("  \"bosYer\": { \"tur\": ").Append(Js(Dsf.BosKodlari[Math.Max(0, Math.Min(4, a.BosYer))])).Append(", \"baslik\": ").Append(Js(bs.Count > 0 ? bs[0] : "")).Append(", \"satirlar\": [");
            for (int i = 1; i < bs.Count; i++) sb.Append(i > 1 ? ", " : "").Append(Js(bs[i]));
            sb.Append("] },\n");
            sb.Append("  \"ustEtiket\": ").Append(Js(a.UstEtiket)).Append(", \"ustEtiketGoster\": ").Append(B(a.UstGoster)).Append(",\n");
            sb.Append("  \"canliEtiketi\": ").Append(Js(a.CanliEtiketi)).Append(", \"canliGoster\": ").Append(B(a.CanliGoster)).Append(",\n");
            sb.Append("  \"saatGoster\": ").Append(B(a.SaatGoster)).Append(", \"saat1\": ").Append(SaatUlke.Json(a.Saat1, a.Saat1Ad, a.Saat1Fark)).Append(", \"saat2\": ").Append(SaatUlke.Json(a.Saat2, a.Saat2Ad, a.Saat2Fark)).Append(",\n");
            string[] ky = { "sol-ust", "sag-ust", "sol-alt", "sag-alt" };
            sb.Append("  \"rozetler\": { \"canli\": ").Append(Js(ky[Math.Min(3, a.CanliKonum)])).Append(", \"ust\": ").Append(Js(ky[Math.Min(3, a.UstKonum)]))
              .Append(", \"saat\": ").Append(Js(a.SaatKonum >= 4 ? "bant" : ky[a.SaatKonum])).Append(", \"yer\": ").Append(Js(a.YerKonum >= 4 ? "saat" : ky[a.YerKonum])).Append(" },\n");
            sb.Append("  \"abone\": { \"goster\": ").Append(B(a.AboneGoster && aboneAdresi != null)).Append(", \"boyut\": ").Append(a.AboneBoyut).Append(", \"x\": ").Append(a.AboneX).Append(", \"y\": ").Append(a.AboneY).Append(", \"dongu\": ").Append(B(a.AboneDongu)).Append(", \"ses\": ").Append(B(a.AboneSes)).Append(", \"simdi\": ").Append(a.AboneSimdi).Append(", \"video\": ").Append(Js(aboneAdresi ?? "")).Append(", \"aralik\": ").Append(a.AboneAralik).Append(" },\n");
            sb.Append("  \"yerBilgisi\": ").Append(Js(a.Yer)).Append(", \"yerGoster\": ").Append(B(a.YerGoster)).Append(",\n");
            string tip = a.Logo == 1 ? "banner" : a.Logo == 2 && !string.IsNullOrEmpty(ozelLogoAdresi) ? "ozel" : "yuvarlak";
            sb.Append("  \"logoTipi\": ").Append(Js(tip)).Append(", \"ozelLogoYolu\": ").Append(Js(tip == "ozel" ? ozelLogoAdresi : ""))
              .Append(", \"ozelLogoSekli\": ").Append(Js(a.OzelSekil == 1 ? "banner" : "yuvarlak")).Append(",\n");
            string[] kosel = { "sol-ust", "sag-ust", "sol-alt", "sag-alt" };
            sb.Append("  \"ekLogo\": { \"goster\": ").Append(B(a.EkLogoGoster && !string.IsNullOrEmpty(ekLogoAdresi))).Append(", \"yol\": ").Append(Js(ekLogoAdresi ?? ""))
              .Append(", \"kose\": ").Append(Js(kosel[Math.Max(0, Math.Min(3, a.EkLogoKonum))])).Append(", \"x\": ").Append(a.EkLogoX).Append(", \"y\": ").Append(a.EkLogoY).Append(", \"w\": ").Append(a.EkLogoW).Append(" },\n");
            sb.Append("  \"renkler\": { ");
            for (int i = 0; i < Ayar.RenkAnahtar.Length; i++)
                sb.Append(i > 0 ? ", " : "").Append("\"").Append(Ayar.RenkAnahtar[i]).Append("\": ").Append(Js(Hex(a.Renk[i], Ayar.RenkVarsayilan[i])));
            sb.Append(" },\n");
            sb.Append("  \"cerceve\": { \"kalinlik\": ").Append(a.CerceveKalinlik).Append(", \"radius\": ").Append(a.CerceveRadius)
              .Append(", \"kose\": ").Append(B(a.KoseVurgu)).Append(", \"parlama\": ").Append(B(a.Parlama)).Append(" },\n");
            sb.Append("  \"isimYaziTipi\": ").Append(Js(a.IsimFont)).Append(", \"unvanYaziTipi\": ").Append(Js(a.UnvanFont)).Append(", \"bilgiYaziTipi\": ").Append(Js(a.BilgiFont)).Append(", \"isimBoyutu\": ").Append(a.IsimBoyutu).Append(", \"unvanBoyutu\": ").Append(a.UnvanBoyutu).Append(", \"soruBoyutu\": ").Append(a.SoruBoyutu).Append(", \"unvanYeri\": ").Append(Js(a.UnvanYeri == 1 ? "sag" : "alt")).Append(",\n");
            sb.Append("  \"sablonSurum\": ").Append(Js(SablonSurum)).Append(",\n");
            sb.Append("  \"arkaPlan\": { \"tur\": ").Append(Js(a.ArkaPlan == 1 ? "renk" : a.ArkaPlan == 2 ? "gecis" : a.ArkaPlan == 3 && arkaResimAdresi != null ? "resim" : "seffaf"))
              .Append(", \"renk1\": ").Append(Js(a.ArkaRenk1)).Append(", \"renk2\": ").Append(Js(a.ArkaRenk2)).Append(", \"resim\": ").Append(Js(arkaResimAdresi ?? "")).Append(" },\n");
            sb.Append("  \"dil\": ").Append(Js(Dil.Kodlar[Dil.K])).Append("\n");
            sb.Append("};\n");
            return sb.ToString();
        }

        // Yarım yazılmış dosya okunmasın diye önce geçici dosyaya yaz, sonra yerine koy
        static void GuvenliYaz(string hedef, string metin)
        {
            var enc = new UTF8Encoding(false);
            string gecici = hedef + ".yaziliyor";
            File.WriteAllText(gecici, metin, enc);
            try
            {
                if (File.Exists(hedef)) File.Replace(gecici, hedef, null);
                else File.Move(gecici, hedef);
            }
            catch
            {
                File.Copy(gecici, hedef, true);
                try { File.Delete(gecici); } catch { }
            }
        }

        public static bool Kurulu(string klasor)
        {
            return !string.IsNullOrEmpty(klasor) && File.Exists(Path.Combine(klasor, SablonAdi));
        }

        // Klasördeki şablon bu programın şablonundan farklı mı (eski sürüm)?
        public static bool Eski(string klasor)
        {
            try
            {
                string yeni = Sablon(), eski = Path.Combine(klasor, EskiSablonAdi);
                return Kurulu(klasor) && (File.ReadAllText(Path.Combine(klasor, SablonAdi), Encoding.UTF8) != yeni
                    || (File.Exists(eski) && File.ReadAllText(eski, Encoding.UTF8) != yeni));
            }
            catch { return false; }
        }

        public static void SablonKur(string klasor)
        {
            string s = Sablon();
            if (s == null) throw new Exception(Dil.T("Şablon programın içinde bulunamadı.", "Template not found inside the program.", "Vorlage im Programm nicht gefunden."));
            Directory.CreateDirectory(klasor);
            GuvenliYaz(Path.Combine(klasor, SablonAdi), s);
            if (File.Exists(Path.Combine(klasor, EskiSablonAdi))) GuvenliYaz(Path.Combine(klasor, EskiSablonAdi), s);
            // v3.2: program adı "vMix Panel"; eski adlı şablon kalmaz (vMix'teki girişler yeni adla eklenmeli)
            try { File.Delete(Path.Combine(klasor, EskiSablonAdi2)); } catch { }
        }

        // Kendi logomu şablon klasörüne kopyalar ve sayfanın kullanacağı adresi döndürür
        static string LogoKopyala(Ayar a, string klasor)
        {
            if (a.Logo != 2 || string.IsNullOrEmpty(a.OzelLogo) || !File.Exists(a.OzelLogo)) return null;
            string uzanti = Path.GetExtension(a.OzelLogo).ToLowerInvariant();
            if (uzanti != ".png" && uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".webp" && uzanti != ".gif" && uzanti != ".svg") uzanti = ".png";
            string ad = "ozel_logo" + uzanti, hedef = Path.Combine(klasor, ad);
            var kaynak = new FileInfo(a.OzelLogo);
            bool ayni = string.Equals(Path.GetFullPath(a.OzelLogo), Path.GetFullPath(hedef), StringComparison.OrdinalIgnoreCase);
            if (!ayni)
            {
                var h = new FileInfo(hedef);
                if (!h.Exists || h.Length != kaynak.Length || h.LastWriteTimeUtc != kaynak.LastWriteTimeUtc)
                {
                    File.Copy(a.OzelLogo, hedef, true);
                    File.SetLastWriteTimeUtc(hedef, kaynak.LastWriteTimeUtc);
                }
            }
            // ?v=... dosya değişince tarayıcının eski resmi göstermesini önler
            return ad + "?v=" + kaynak.LastWriteTimeUtc.Ticks.ToString(Inv) + "-" + kaynak.Length;
        }

        // v5.9: abone videosunu şablon klasörüne kopyalar (abone_video.mp4 / .webm) ve adresini döndürür
        static string AboneKopyala(Ayar a, string klasor)
        {
            if (string.IsNullOrEmpty(a.AboneVideo) || !File.Exists(a.AboneVideo)) return null;
            string uzanti = Path.GetExtension(a.AboneVideo).ToLowerInvariant() == ".webm" ? ".webm" : ".mp4";
            string ad = "abone_video" + uzanti, hedef = Path.Combine(klasor, ad);
            var kaynak = new FileInfo(a.AboneVideo);
            if (!string.Equals(Path.GetFullPath(a.AboneVideo), Path.GetFullPath(hedef), StringComparison.OrdinalIgnoreCase))
            {
                var h = new FileInfo(hedef);
                if (!h.Exists || h.Length != kaynak.Length || h.LastWriteTimeUtc != kaynak.LastWriteTimeUtc)
                {
                    File.Copy(a.AboneVideo, hedef, true);
                    File.SetLastWriteTimeUtc(hedef, kaynak.LastWriteTimeUtc);
                }
            }
            return ad + "?v=" + kaynak.LastWriteTimeUtc.Ticks.ToString(Inv) + "-" + kaynak.Length;
        }

        // Ek logoyu şablon klasörüne kopyalar (ek_logo.*) ve adresini döndürür
        static string EkLogoKopyala(Ayar a, string klasor)
        {
            if (!a.EkLogoGoster || string.IsNullOrEmpty(a.EkLogo) || !File.Exists(a.EkLogo)) return null;
            string uzanti = Path.GetExtension(a.EkLogo).ToLowerInvariant();
            if (uzanti != ".png" && uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".webp" && uzanti != ".gif" && uzanti != ".svg") uzanti = ".png";
            string ad = "ek_logo" + uzanti, hedef = Path.Combine(klasor, ad);
            var kaynak = new FileInfo(a.EkLogo);
            if (!string.Equals(Path.GetFullPath(a.EkLogo), Path.GetFullPath(hedef), StringComparison.OrdinalIgnoreCase))
            {
                var h = new FileInfo(hedef);
                if (!h.Exists || h.Length != kaynak.Length || h.LastWriteTimeUtc != kaynak.LastWriteTimeUtc)
                {
                    File.Copy(a.EkLogo, hedef, true);
                    File.SetLastWriteTimeUtc(hedef, kaynak.LastWriteTimeUtc);
                }
            }
            return ad + "?v=" + kaynak.LastWriteTimeUtc.Ticks.ToString(Inv) + "-" + kaynak.Length;
        }

        public static void Yaz(Ayar a)
        {
            string klasor = a.Klasor;
            if (!Kurulu(klasor)) SablonKur(klasor);
            GuvenliYaz(Path.Combine(klasor, AyarAdi), AyarlarJs(a, LogoKopyala(a, klasor), ArkaKopyala(a, klasor), EkLogoKopyala(a, klasor), AboneKopyala(a, klasor)));
        }

        public static string Url(string klasor)
        {
            if (string.IsNullOrEmpty(klasor)) return "";
            // "?vmix": şablon boyut uyarısını yalnızca bu adresle (vMix'te) gösterir; Chrome'da dosyayı açınca çıkmaz
            try { return new Uri(Path.Combine(klasor, SablonAdi)).AbsoluteUri + "?vmix"; } catch { return ""; }
        }

        // "1920x1080", "1920 × 1080", "3840*2160" → genişlik, yükseklik
        public static bool KameraCoz(string s, out int w, out int h)
        {
            w = h = 0;
            var m = Regex.Match(s ?? "", @"(\d{3,5})\s*[x×X*]\s*(\d{3,5})");
            if (!m.Success) return false;
            w = int.Parse(m.Groups[1].Value); h = int.Parse(m.Groups[2].Value);
            return w >= 160 && h >= 90 && w <= 16384 && h <= 16384;
        }

        // vMix katmanı: Layers → Move (X, Y, Width, Height = kırpılmamış görüntü) ve Position → Crop (kamera pikseli)
        public struct VmixKatman { public double X, Y, W, H, Zoom; public int CX1, CY1, CX2, CY2; public double FX, FY, FW, FH; }

        // Kamerayı pencereyi tamamen dolduracak kadar büyütür, taşan kısmı ortadan eşit kırpar
        public static VmixKatman Katman(Pencere p, int olcek, int kw, int kh)
        {
            var v = new VmixKatman { FX = p.X * olcek, FY = p.Y * olcek, FW = p.W * olcek, FH = p.H * olcek };
            double z = Math.Max(v.FW / kw, v.FH / kh), gw = v.FW / z, gh = v.FH / z;
            double x1 = (kw - gw) / 2, y1 = (kh - gh) / 2;
            v.Zoom = z;
            v.CX1 = (int)Math.Round(x1); v.CY1 = (int)Math.Round(y1);
            v.CX2 = (int)Math.Round(x1 + gw); v.CY2 = (int)Math.Round(y1 + gh);
            v.X = v.FX - x1 * z; v.Y = v.FY - y1 * z; v.W = kw * z; v.H = kh * z;
            return v;
        }

        // vMix'e yazılacak sayılar Windows'un ondalık işaretiyle (Almanca/Türkçe: virgül)
        public static string Sayi(double d) { return d.ToString("0.#", System.Globalization.CultureInfo.CurrentCulture); }

        public static string KatmanMetni(VmixKatman v)
        {
            return string.Format("   Layers → Move:     X {0}   Y {1}   Width {2}   Height {3}\n   Position → Crop:   X1 {4}   Y1 {5}   X2 {6}   Y2 {7}",
                Sayi(v.X), Sayi(v.Y), Sayi(v.W), Sayi(v.H), v.CX1, v.CY1, v.CX2, v.CY2);
        }

        public static bool OnAltiyaDokuz(int kw, int kh) { return (long)kw * 9 == (long)kh * 16; }

        // vMix Position → Copy / Paste biçimi (MatrixPosition). Sadece 16:9 kameralar için kesin:
        // Zoom 1 = görüntü çıkışı doldurur, Pan 1 = yarım ekran, PanY yukarı doğru artı, Clipping = kameranın oranı (0–1)
        public static string VmixXml(VmixKatman v, int kw, int kh, int olcek)
        {
            double cw = 1920.0 * olcek, ch = 1080.0 * olcek;
            double zoom = v.W / cw;
            double panX = (v.X + v.W / 2 - cw / 2) / (cw / 2);
            double panY = (ch / 2 - (v.Y + v.H / 2)) / (ch / 2);
            Func<double, string> F = d => d.ToString("0.#########", Inv);
            var sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"utf-16\"?>\r\n");
            sb.Append("<MatrixPosition xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">\r\n");
            sb.Append("  <Hidden>false</Hidden>\r\n");
            if (v.CX1 > 0 || v.CY1 > 0 || v.CX2 < kw || v.CY2 < kh)
                sb.Append("  <Clipping>\r\n    <float>" + F((double)v.CX1 / kw) + "</float>\r\n    <float>" + F((double)v.CY1 / kh) + "</float>\r\n    <float>" + F((double)v.CX2 / kw) + "</float>\r\n    <float>" + F((double)v.CY2 / kh) + "</float>\r\n  </Clipping>\r\n");
            sb.Append("  <Border>\r\n    <Enabled>false</Enabled>\r\n    <Thickness>0</Thickness>\r\n    <Radius>0</Radius>\r\n    <ColourHTML>White</ColourHTML>\r\n  </Border>\r\n");
            sb.Append("  <MultiplyPosition>\r\n    <Hidden>false</Hidden>\r\n    <Border>\r\n      <Enabled>false</Enabled>\r\n      <Thickness>0</Thickness>\r\n      <Radius>0</Radius>\r\n      <ColourHTML>White</ColourHTML>\r\n    </Border>\r\n");
            sb.Append("    <Mirror>false</Mirror>\r\n    <ZoomX>1</ZoomX>\r\n    <DesignerLocked>false</DesignerLocked>\r\n    <ZoomY>1</ZoomY>\r\n    <PostZoomX>1</PostZoomX>\r\n    <PostZoomY>1</PostZoomY>\r\n");
            sb.Append("    <RotateOrigin>\r\n      <X>0</X>\r\n      <Y>0</Y>\r\n      <Z>0</Z>\r\n    </RotateOrigin>\r\n    <Rotate>\r\n      <X>0</X>\r\n      <Y>0</Y>\r\n      <Z>0</Z>\r\n    </Rotate>\r\n");
            sb.Append("    <PanX>0</PanX>\r\n    <PanY>0</PanY>\r\n    <SourceRotation>R0</SourceRotation>\r\n  </MultiplyPosition>\r\n");
            sb.Append("  <Mirror>false</Mirror>\r\n  <ZoomX>" + F(zoom) + "</ZoomX>\r\n  <DesignerLocked>false</DesignerLocked>\r\n  <ZoomY>" + F(zoom) + "</ZoomY>\r\n  <PostZoomX>1</PostZoomX>\r\n  <PostZoomY>1</PostZoomY>\r\n");
            sb.Append("  <RotateOrigin>\r\n    <X>0</X>\r\n    <Y>0</Y>\r\n    <Z>0</Z>\r\n  </RotateOrigin>\r\n  <Rotate>\r\n    <X>0</X>\r\n    <Y>0</Y>\r\n    <Z>0</Z>\r\n  </Rotate>\r\n");
            sb.Append("  <PanX>" + F(panX) + "</PanX>\r\n  <PanY>" + F(panY) + "</PanY>\r\n  <SourceRotation>R0</SourceRotation>\r\n</MatrixPosition>");
            return sb.ToString();
        }

        // vMix'te kameraları yerleştirmek için pencerelerin konumu ve her kamera için katman değerleri
        public static string Konumlar(Ayar a)
        {
            int k = a.Cozunurluk == 1 ? 1 : 2;
            var sb = new StringBuilder();
            sb.Append(Dil.T("Çıkış: ", "Output: ", "Ausgabe: ") + (k == 2 ? "3840 × 2160" : "1920 × 1080") + "\n\n");
            var p = Yerlesim.Hesapla(a);
            for (int i = 0; i < p.Count; i++)
            {
                int kw, kh;
                if (!KameraCoz(a.Kamera[i], out kw, out kh)) { kw = 1920; kh = 1080; }
                var v = Katman(p[i], k, kw, kh);
                string ad = a.K[i].Ad.Trim() != "" ? " (" + a.K[i].Ad.Trim() + ")" : "";
                sb.Append(Dil.T("Konuk ", "Guest ", "Gast ") + (i + 1) + ad + " · " + Dil.T("kamera ", "camera ", "Kamera ") + kw + "×" + kh + "\n");
                sb.Append("   " + Dil.T("Pencere", "Window", "Fenster") + ":            X " + Sayi(v.FX) + "   Y " + Sayi(v.FY) + "   " + Dil.T("Genişlik ", "Width ", "Breite ") + Sayi(v.FW) + "   " + Dil.T("Yükseklik ", "Height ", "Höhe ") + Sayi(v.FH) + "\n");
                sb.Append(KatmanMetni(v) + "\n\n");
            }
            return sb.ToString();
        }
    }

    static class Kilavuz
    {
        public static string Md(string kod)
        {
            try
            {
                var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("kilavuz-" + kod + ".md");
                if (s == null) return null;
                using (var r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd();
            }
            catch { return null; }
        }

        static string Esc(string s) { return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;"); }

        static string Satir(string s)
        {
            s = Esc(s);
            s = Regex.Replace(s, @"`([^`]+)`", "<code>$1</code>");
            s = Regex.Replace(s, @"\*\*(.+?)\*\*", "<b>$1</b>");
            s = Regex.Replace(s, @"\[([^\]]+)\]\(([^)\s]+)\)", "<a href=\"$2\">$1</a>");
            return s;
        }

        // Kılavuzda kullanılan kadar Markdown: başlık {#id}, paragraf, liste, tablo, kod, alıntı. Resimler programda gösterilmez.
        public static string Html(string md)
        {
            var sb = new StringBuilder();
            var para = new List<string>(); string liste = null; List<string[]> tablo = null; bool kod = false;
            Action kapat = () =>
            {
                if (para.Count > 0) { sb.Append("<p>").Append(string.Join(" ", para)).Append("</p>\n"); para.Clear(); }
                if (liste != null) { sb.Append("</").Append(liste).Append(">\n"); liste = null; }
                if (tablo != null)
                {
                    sb.Append("<table>");
                    for (int i = 0; i < tablo.Count; i++)
                    {
                        sb.Append("<tr>");
                        foreach (var c in tablo[i]) sb.Append(i == 0 ? "<th>" : "<td>").Append(Satir(c)).Append(i == 0 ? "</th>" : "</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</table>\n"); tablo = null;
                }
            };
            foreach (var ham in (md ?? "").Replace("\r", "").Split('\n'))
            {
                if (kod) { if (ham.StartsWith("```")) { sb.Append("</pre>\n"); kod = false; } else sb.Append(Esc(ham)).Append("\n"); continue; }
                if (ham.StartsWith("```")) { kapat(); sb.Append("<pre>"); kod = true; continue; }
                string t = ham.Trim();
                if (t == "") { kapat(); continue; }
                var m = Regex.Match(t, @"^(#{1,3})\s+(.*?)(?:\s+\{#([\w-]+)\})?$");
                if (m.Success)
                {
                    kapat(); int n = m.Groups[1].Length;
                    sb.Append("<h").Append(n).Append(m.Groups[3].Success ? " id=\"" + m.Groups[3].Value + "\"" : "").Append(">").Append(Satir(m.Groups[2].Value)).Append("</h").Append(n).Append(">\n");
                    continue;
                }
                if (t.StartsWith("|"))
                {
                    if (tablo == null) { kapat(); tablo = new List<string[]>(); }
                    var h = t.Trim('|').Split('|').Select(x => x.Trim()).ToArray();
                    if (!h.All(x => Regex.IsMatch(x, @"^:?-+:?$"))) tablo.Add(h);
                    continue;
                }
                if (Regex.IsMatch(t, @"^!\[[^\]]*\]\([^)]+\)$")) { kapat(); continue; }
                m = Regex.Match(t, @"^([-*]|\d+\.)\s+(.*)$");
                if (m.Success)
                {
                    string tur = char.IsDigit(m.Groups[1].Value[0]) ? "ol" : "ul";
                    if (liste != tur) { kapat(); sb.Append("<").Append(tur).Append(">\n"); liste = tur; }
                    sb.Append("<li>").Append(Satir(m.Groups[2].Value)).Append("</li>\n");
                    continue;
                }
                if (t.StartsWith(">")) { kapat(); sb.Append("<blockquote>").Append(Satir(t.TrimStart('>').Trim())).Append("</blockquote>\n"); continue; }
                if (liste != null || tablo != null) kapat();
                para.Add(Satir(t));
            }
            kapat();
            if (kod) sb.Append("</pre>\n");
            return sb.ToString();
        }

        public static string Sayfa(string md, bool koyu)
        {
            string z = koyu ? "#1c1e22" : "#f4f7fb", y = koyu ? "#26292e" : "#ffffff", m = koyu ? "#e4e8ee" : "#283241", k = koyu ? "#4e545e" : "#c8cdd4", a = koyu ? "#9fd0ff" : "#1565c0", kz = koyu ? "#16181c" : "#eef2f7";
            return "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\"><style>" +
                "body{margin:0;background:" + z + ";color:" + m + ";font:15px/1.55 'Segoe UI',sans-serif}" +
                ".s{max-width:760px;margin:0 auto;padding:18px 26px 40px;background:" + y + ";min-height:100%}" +
                "h1{font:600 24px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:6px 0 4px;color:#1e90ff}" +
                "h2{font:600 19px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:28px 0 8px;padding-top:12px;border-top:1px solid " + k + "}" +
                "h3{font:600 16px 'Segoe UI Semibold','Segoe UI',sans-serif;margin:18px 0 6px}" +
                "a{color:" + a + "}code{font:13px Consolas,monospace;background:" + kz + ";padding:1px 4px;border-radius:3px}" +
                "pre{font:13px/1.45 Consolas,monospace;background:" + kz + ";border:1px solid " + k + ";padding:10px 12px;overflow:auto}" +
                "table{border-collapse:collapse;width:100%;margin:8px 0}th,td{border:1px solid " + k + ";padding:6px 8px;text-align:left;vertical-align:top}th{background:" + kz + "}" +
                "blockquote{margin:12px 0;padding:8px 12px;border-left:4px solid #1e90ff;background:" + kz + "}li{margin:3px 0}" +
                "</style></head><body><div class=\"s\">" + Html(md) + "</div></body></html>";
        }
    }

    class KilavuzForm : Form
    {
        static KilavuzForm acik;
        readonly WebBrowser wb;
        string bekleyen;

        public static void Goster(string bolum)
        {
            if (acik == null || acik.IsDisposed) { acik = new KilavuzForm(); acik.Show(); }
            else { if (acik.WindowState == FormWindowState.Minimized) acik.WindowState = FormWindowState.Normal; acik.Activate(); }
            acik.Git(bolum);
        }

        KilavuzForm()
        {
            Text = Dil.T("Kılavuz", "Manual", "Handbuch") + " · " + AnaForm.Baslik;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(860, Math.Min(820, Screen.PrimaryScreen.WorkingArea.Height - 40));
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            wb = new WebBrowser { Dock = DockStyle.Fill, IsWebBrowserContextMenuEnabled = false, AllowWebBrowserDrop = false, ScriptErrorsSuppressed = true };
            wb.Navigating += (o, e) =>
            {
                string u = e.Url.ToString();
                if (u.StartsWith("http") || u.StartsWith("mailto:")) { e.Cancel = true; AnaForm.Ac(u); }
            };
            wb.DocumentCompleted += (o, e) => { if (bekleyen != null) { Kaydir(bekleyen); bekleyen = null; } };
            Controls.Add(wb);
            Tema.Uygula(this);
            string md = Kilavuz.Md(Dil.Kodlar[Dil.K]) ?? Kilavuz.Md("tr") ?? "# " + AnaForm.Baslik;
            wb.DocumentText = Kilavuz.Sayfa(md, Tema.Koyu);
        }

        void Git(string b)
        {
            if (string.IsNullOrEmpty(b)) return;
            if (wb.ReadyState == WebBrowserReadyState.Complete && wb.Document != null) Kaydir(b); else bekleyen = b;
        }

        void Kaydir(string b) { try { var el = wb.Document.GetElementById(b); if (el != null) el.ScrollIntoView(true); } catch { } }
    }


    // ================= Güncelleme (soran) =================
    // Açılışta GitHub'daki son sürüme bir kez bakar. Yeni sürüm varsa başlıkta sarı bir bağlantı gösterir.
    // Asla kendiliğinden kurmaz: kullanıcı "Güncelle"ye basıp onaylarsa zip'i indirir, yeni exe'yi aynı klasöre koyar,
    // yeni programı açar ve eski exe'yi sildirir. Ayarlar (%APPDATA%) olduğu gibi kalır.
    // ================= Küçük JSON okuyucu (YouTube yanıtları için) =================
    static class Json
    {
        public static object Coz(string s) { int i = 0; var v = Deger(s, ref i); return v; }

        static void Bosluk(string s, ref int i) { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }

        static object Deger(string s, ref int i)
        {
            Bosluk(s, ref i);
            if (i >= s.Length) throw new FormatException("JSON");
            char c = s[i];
            if (c == '{')
            {
                var d = new Dictionary<string, object>(); i++;
                Bosluk(s, ref i);
                if (s[i] == '}') { i++; return d; }
                while (true)
                {
                    Bosluk(s, ref i); var k = Metin(s, ref i); Bosluk(s, ref i);
                    if (s[i] != ':') throw new FormatException("JSON"); i++;
                    d[k] = Deger(s, ref i); Bosluk(s, ref i);
                    if (s[i] == ',') { i++; continue; }
                    if (s[i] == '}') { i++; return d; }
                    throw new FormatException("JSON");
                }
            }
            if (c == '[')
            {
                var l = new List<object>(); i++;
                Bosluk(s, ref i);
                if (s[i] == ']') { i++; return l; }
                while (true)
                {
                    l.Add(Deger(s, ref i)); Bosluk(s, ref i);
                    if (s[i] == ',') { i++; continue; }
                    if (s[i] == ']') { i++; return l; }
                    throw new FormatException("JSON");
                }
            }
            if (c == '"') return Metin(s, ref i);
            if (string.CompareOrdinal(s, i, "true", 0, 4) == 0) { i += 4; return true; }
            if (string.CompareOrdinal(s, i, "false", 0, 5) == 0) { i += 5; return false; }
            if (string.CompareOrdinal(s, i, "null", 0, 4) == 0) { i += 4; return null; }
            int b = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            if (b == i) throw new FormatException("JSON");
            return double.Parse(s.Substring(b, i - b), System.Globalization.CultureInfo.InvariantCulture);
        }

        static string Metin(string s, ref int i)
        {
            if (s[i] != '"') throw new FormatException("JSON");
            var sb = new StringBuilder(); i++;
            while (true)
            {
                char c = s[i++];
                if (c == '"') return sb.ToString();
                if (c != '\\') { sb.Append(c); continue; }
                char e = s[i++];
                switch (e)
                {
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'u': sb.Append((char)Convert.ToInt32(s.Substring(i, 4), 16)); i += 4; break;
                    default: sb.Append(e); break;
                }
            }
        }

        // "a.b.c" yolundaki değer; yoksa null
        public static object Al(object o, string yol)
        {
            foreach (var p in yol.Split('.'))
            {
                var d = o as Dictionary<string, object>;
                if (d == null || !d.TryGetValue(p, out o)) return null;
            }
            return o;
        }

        public static string Yazi(object o, string yol) { var v = Al(o, yol); return v == null ? null : Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture); }
        public static List<object> Dizi(object o, string yol) { return Al(o, yol) as List<object> ?? new List<object>(); }
    }

    // ================= Yazım düzeltme önerisi (Windows yazım denetleyicisi + basit kurallar) =================
    // Çevrimdışı ve ücretsiz: Windows 8 ve sonrasının kendi yazım denetleyicisini kullanır. Yoksa yalnızca kurallar uygulanır.
    [ComImport, Guid("8E018A9D-2415-4677-BF08-794EA61F94BB"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISpellCheckerFactory
    {
        System.Runtime.InteropServices.ComTypes.IEnumString SupportedLanguages { get; }
        int IsSupported([MarshalAs(UnmanagedType.LPWStr)] string languageTag);
        ISpellChecker CreateSpellChecker([MarshalAs(UnmanagedType.LPWStr)] string languageTag);
    }
    [ComImport, Guid("B6FD0B71-E2BC-4653-8D05-F197E412770B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISpellChecker
    {
        string LanguageTag { [return: MarshalAs(UnmanagedType.LPWStr)] get; }
        IEnumSpellingError Check([MarshalAs(UnmanagedType.LPWStr)] string text);
        System.Runtime.InteropServices.ComTypes.IEnumString Suggest([MarshalAs(UnmanagedType.LPWStr)] string word);
    }
    [ComImport, Guid("803E3BD4-2828-4410-8290-418D1D73C762"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IEnumSpellingError
    {
        [PreserveSig] int Next(out ISpellingError value);
    }
    [ComImport, Guid("B7C82D61-FBE8-4B47-9B27-6C0D2E0DE0A3"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ISpellingError
    {
        uint StartIndex { get; }
        uint Length { get; }
        int CorrectiveAction { get; }
        string Replacement { [return: MarshalAs(UnmanagedType.LPWStr)] get; }
    }

    static class Yazim
    {
        static ISpellChecker denetci;
        static string denetciDil;
        public static bool DenetciVar { get { return Denetci() != null; } }

        static ISpellChecker Denetci()
        {
            string dil = new[] { "tr-TR", "en-US", "de-DE" }[Math.Max(0, Math.Min(2, Dil.K))];
            if (denetciDil == dil) return denetci;
            denetciDil = dil; denetci = null;
            try
            {
                var f = (ISpellCheckerFactory)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("7AB36653-1796-484B-BDFA-E74F1DB7C1DC")));
                if (f.IsSupported(dil) != 0) denetci = f.CreateSpellChecker(dil);
            }
            catch { denetci = null; }
            return denetci;
        }

        // Basit kurallar: fazla boşluk, noktalama öncesi boşluk, "!!!!" gibi tekrarlar
        public static string Kurallar(string s)
        {
            s = Regex.Replace(s ?? "", @"\s+", " ").Trim();
            s = Regex.Replace(s, @"!{2,}", "!");
            s = Regex.Replace(s, @"\?{2,}", "?");
            s = Regex.Replace(s, @"\.{4,}", "...");
            s = Regex.Replace(s, @",{2,}", ",");
            s = Regex.Replace(s, @"\s+([,.!?;])(?=\s|$)", "$1");
            return s;
        }

        static string IlkHarfBuyuk(string s)
        {
            if (EmojiKod.Desen.Match(s).Index == 0 && s.StartsWith(":")) return s;   // emoji koduyla başlıyor
            for (int i = 0; i < s.Length; i++)
                if (char.IsLetter(s[i])) { return s.Substring(0, i) + s[i].ToString().ToUpper(new System.Globalization.CultureInfo(Dil.K == 0 ? "tr-TR" : Dil.K == 2 ? "de-DE" : "en-US")) + s.Substring(i + 1); }
                else if (!char.IsWhiteSpace(s[i]) && !char.IsPunctuation(s[i])) return s;
            return s;
        }

        // Düzeltilmiş metni ve denetleyicinin değiştirdiği yerleri (başlangıç, uzunluk) verir
        public static string Duzelt(string metin, out List<int[]> yerler)
        {
            yerler = new List<int[]>();
            string s = Kurallar(metin);
            var d = Denetci();
            if (d != null && s != "")
            {
                try
                {
                    var hatalar = new List<Tuple<int, int, string>>();
                    var en = d.Check(s);
                    ISpellingError h;
                    while (en.Next(out h) == 0 && h != null)
                    {
                        int bas = (int)h.StartIndex, uz = (int)h.Length;
                        if (bas < 0 || uz <= 0 || bas + uz > s.Length || EmojiKod.Desen.Matches(s).Cast<Match>().Any(m => bas < m.Index + m.Length && m.Index < bas + uz)) continue;
                        string yeni = null;
                        if (h.CorrectiveAction == 2) yeni = h.Replacement;          // değiştir
                        else if (h.CorrectiveAction == 1) yeni = IlkOneri(d, s.Substring(bas, uz));
                        else if (h.CorrectiveAction == 3)                           // sil (yinelenen kelime), yanındaki boşlukla
                        {
                            yeni = "";
                            if (bas + uz < s.Length && s[bas + uz] == ' ') uz++; else if (bas > 0 && s[bas - 1] == ' ') { bas--; uz++; }
                        }
                        if (yeni != null && yeni != s.Substring(bas, uz)) hatalar.Add(Tuple.Create(bas, uz, yeni));
                    }
                    var sb = new StringBuilder(); int son = 0;
                    foreach (var x in hatalar.OrderBy(x => x.Item1))
                    {
                        if (x.Item1 < son) continue;
                        sb.Append(s, son, x.Item1 - son);
                        if (x.Item3 != "") yerler.Add(new[] { sb.Length, x.Item3.Length });
                        sb.Append(x.Item3);
                        son = x.Item1 + x.Item2;
                    }
                    sb.Append(s, son, s.Length - son);
                    s = sb.ToString().Trim();
                }
                catch { yerler.Clear(); s = Kurallar(metin); }
            }
            return IlkHarfBuyuk(s);
        }

        static string IlkOneri(ISpellChecker d, string kelime)
        {
            var e = d.Suggest(kelime);
            var a = new string[1];
            return e != null && e.Next(1, a, IntPtr.Zero) == 0 && !string.IsNullOrEmpty(a[0]) ? a[0] : null;
        }
    }

    // ================= Emoji =================
    // v5.6: YouTube'un kendi emojileri API'den resim değil ad olarak gelir (:face-blue-smiling:). Benzer standart emojiye çevrilir,
    // karşılığı olmayanlar (üye emojileri vb.) silinir. Yüzler (face-renk-ifade) kod olarak kalır ve kendi çizimlerimizle gösterilir.
    static class EmojiYuz
    {
        public const int Kare = 72;
        static readonly List<string[]> renkler = new List<string[]>(), ifadeler = new List<string[]>();
        static Bitmap resim;

        static EmojiYuz()
        {
            try
            {
                using (var st = Assembly.GetExecutingAssembly().GetManifestResourceStream("yuzler.txt"))
                using (var o = new StreamReader(st, Encoding.UTF8))
                    for (string l; (l = o.ReadLine()) != null;)
                    {
                        var p = l.Split(new[] { '|' }, 4);
                        if (p[0] == "renk" && p.Length == 4) renkler.Add(p); else if (p[0] == "ifade") ifadeler.Add(l.Split(new[] { '|' }, 3));
                    }
                using (var st = Assembly.GetExecutingAssembly().GetManifestResourceStream("yuzler.png")) resim = new Bitmap(st);
            }
            catch { renkler.Clear(); }
        }

        static bool Bul(string kod, out int renk, out int ifade)
        {
            string k = (kod ?? "").Trim(':').ToLowerInvariant(); renk = ifade = -1;
            if (!k.StartsWith("face-") && !k.StartsWith("eyes-")) return false;
            if (k.StartsWith("eyes-")) k = k.Replace("heart-shape", "heart-eyes");
            k = k.Replace("turqouise", "turquoise");
            renk = renkler.FindIndex(x => k.Contains("-" + x[1] + "-")); ifade = ifadeler.FindIndex(x => k.Contains("-" + x[1]));
            return renk >= 0 && ifade >= 0;
        }

        public static bool Var(string kod) { int r, i; return Bul(kod, out r, out i); }

        public static string Svg(string kod)
        {
            int r, i; if (!Bul(kod, out r, out i)) return "";
            return "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 64 64\">" + ifadeler[i][2].Replace("{C}", renkler[r][2]).Replace("{D}", renkler[r][3]) + "</svg>";
        }

        public static void Ciz(Graphics g, string kod, RectangleF h)
        {
            int r, i; if (!Bul(kod, out r, out i)) return;
            var eski = g.InterpolationMode; g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(resim, h, new RectangleF(i * Kare, r * Kare, Kare, Kare), GraphicsUnit.Pixel);
            g.InterpolationMode = eski;
        }

        // Metinlerde geçen yüzler: {"face-blue-smiling":"data:image/svg+xml;base64,…"} (vMix grafiği ve kontrol paneli için)
        public static string Js(IEnumerable<string> metinler)
        {
            var d = new Dictionary<string, string>();
            foreach (var t in metinler)
                foreach (Match m in EmojiKod.Desen.Matches(t ?? ""))
                { string k = m.Groups[1].Value.ToLowerInvariant(); if (!d.ContainsKey(k) && Var(k)) d[k] = "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(Svg(k))); }
            return "{" + string.Join(",", d.Select(x => Cikti.Js(x.Key) + ":" + Cikti.Js(x.Value))) + "}";
        }
    }

    static class EmojiKod
    {
        public static Regex Desen { get { return desen; } }
        // Yalnızca düz yazı gösterilebilen yerler ve yedek çizim için: yüz kodları da benzer standart emojiye döner
        public static string Duz(string s) { return Cevir(s, false); }

        static readonly Regex desen = new Regex(@":(_?[A-Za-z][A-Za-z0-9_\-]*):", RegexOptions.CultureInvariant);

        // Tam adlar
        static readonly Dictionary<string, string> tam = new Dictionary<string, string>
        {
            { "yt", "▶️" }, { "oops", "😬" }, { "buffering", "⏳" }, { "stayhome", "🏠" }, { "dothefive", "🖐️" }, { "elbowbump", "💪" }, { "goodvibes", "✌️" },
            { "thanksdoc", "🧑‍⚕️" }, { "videocall", "💻" }, { "virtualhug", "🤗" }, { "washhands", "🧼" }, { "socialdist", "↔️" }, { "hydrate", "🥤" }, { "chillwcat", "🐱" },
            { "chillwdog", "🐶" }, { "elbowcough", "🤧" }, { "learning", "📚" }, { "shelterin", "🏠" }, { "fish-orange-wide-eyes", "🐟" }, { "text-green-game-over", "🎮" },
            { "smile", "😄" }, { "smiley", "😃" }, { "grinning", "😀" }, { "joy", "😂" }, { "rofl", "🤣" }, { "wink", "😉" }, { "blush", "😊" }, { "sob", "😭" }, { "cry", "😢" },
            { "thinking", "🤔" }, { "sunglasses", "😎" }, { "heart", "❤️" }, { "red_heart", "❤️" }, { "heart_eyes", "😍" }, { "kissing_heart", "😘" }, { "fire", "🔥" }, { "clap", "👏" },
            { "wave", "👋" }, { "pray", "🙏" }, { "thumbsup", "👍" }, { "thumbs_up", "👍" }, { "thumbsdown", "👎" }, { "ok_hand", "👌" }, { "muscle", "💪" }, { "tada", "🎉" }, { "rocket", "🚀" }, { "eyes", "👀" }
        };

        // YouTube adlarında geçen sözcükler (renk adları önemsiz); ilk uyan geçerli
        static readonly string[][] sozcuk =
        {
            new[] { "heart-eyes", "😍" }, new[] { "star-eyes", "🤩" }, new[] { "heart-shape", "❤️" }, new[] { "poop", "💩" }, new[] { "three-eyes", "👽" },
            new[] { "smiling-tears", "😂" }, new[] { "crying", "😭" }, new[] { "tears", "😢" }, new[] { "fangs", "😈" }, new[] { "sweating", "😅" },
            new[] { "covering-eyes", "🙈" }, new[] { "biting-nails", "😰" }, new[] { "raised-eyebrow", "🤨" }, new[] { "tongue-out", "😛" }, new[] { "question-mark", "🤔" },
            new[] { "drinking", "☕" }, new[] { "coffee", "☕" }, new[] { "droopy-eyes", "😴" }, new[] { "frowning", "🙁" }, new[] { "waving", "👋" }, new[] { "raised-arms", "🙌" },
            new[] { "crystal-ball", "🔮" }, new[] { "peace", "✌️" }, new[] { "trophy", "🏆" }, new[] { "planet", "🪐" }, new[] { "goat", "🐐" }, new[] { "cat-", "🐱" },
            new[] { "glasses", "😎" }, new[] { "headphone", "🎧" }, new[] { "microphone", "🎤" }, new[] { "wide-eyes", "😳" }, new[] { "smiling", "😊" }
        };

        static string Karsilik(string ad)
        {
            string v, k = ad.ToLowerInvariant();
            if (k[0] == '_') return "";                       // kanal üyelerinin özel emojisi
            if (tam.TryGetValue(k, out v)) return v;
            if (k.IndexOf('-') < 0) return null;              // emoji adı değil: metne dokunma
            foreach (var s in sozcuk) if (k.Contains(s[0])) return s[1];
            return "";
        }

        public static string Cevir(string s, bool yuzKalsin = true)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf(':') < 0) return s ?? "";
            string y = desen.Replace(s, m => yuzKalsin && EmojiYuz.Var(m.Value) ? m.Value.ToLowerInvariant() : Karsilik(m.Groups[1].Value) ?? m.Value);
            if (y == s) return s;
            y = Regex.Replace(y, @"\s+", " ").Trim();
            return y == "" ? "(emoji)" : y;
        }
    }

    // v5.6: GDI emojileri renksiz çizer; Direct2D / DirectWrite (Windows 8.1+) renkli çizer. Olmazsa false döner, çağıran eski yolla çizer.
    static class EmojiCizim
    {
        [DllImport("d2d1.dll")] static extern int D2D1CreateFactory(int tur, ref Guid iid, IntPtr secenek, out IntPtr f);
        [DllImport("dwrite.dll")] static extern int DWriteCreateFactory(int tur, ref Guid iid, out IntPtr f);

        [StructLayout(LayoutKind.Sequential)] struct HedefOzellik { public int Tur, Bicim, Alfa; public float DpiX, DpiY; public int Kullanim, EnAz; }
        [StructLayout(LayoutKind.Sequential)] struct Renk4 { public float R, G, B, A; public Renk4(Color c) { R = c.R / 255f; G = c.G / 255f; B = c.B / 255f; A = 1; } }
        [StructLayout(LayoutKind.Sequential)] struct DikF { public float Sol, Ust, Sag, Alt; }
        [StructLayout(LayoutKind.Sequential)] struct DikI { public int Sol, Ust, Sag, Alt; }
        [StructLayout(LayoutKind.Sequential)] struct Kirpma { public int Olcu, Ayrac, Sayi; }

        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int HedefYarat(IntPtr t, ref HedefOzellik o, out IntPtr h);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int FircaYarat(IntPtr t, ref Renk4 r, IntPtr o, out IntPtr f);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void YaziCiz(IntPtr t, [MarshalAs(UnmanagedType.LPWStr)] string s, int n, IntPtr bicim, ref DikF r, IntPtr firca, int secenek, int olcum);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void Doldur(IntPtr t, ref Renk4 r);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate void Basla(IntPtr t);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Bitir(IntPtr t, IntPtr a, IntPtr b);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DcBagla(IntPtr t, IntPtr dc, ref DikI r);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int BicimYarat(IntPtr t, [MarshalAs(UnmanagedType.LPWStr)] string aile, IntPtr koleksiyon, int kalinlik, int stil, int genislik, float boy, [MarshalAs(UnmanagedType.LPWStr)] string dil, out IntPtr b);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Ayarla(IntPtr t, int v);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int IsaretYarat(IntPtr t, IntPtr bicim, out IntPtr i);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int KirpmaAyarla(IntPtr t, ref Kirpma k, IntPtr isaret);

        [StructLayout(LayoutKind.Sequential)] struct Yer { public int Bas, Uzunluk; public float Sol, Ust, En, Boy; public int Yon, Yazi, Kirpik; }
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int DuzenYarat(IntPtr t, [MarshalAs(UnmanagedType.LPWStr)] string s, int n, IntPtr bicim, float en, float boy, out IntPtr d);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int YerBul(IntPtr t, int konum, int son, out float x, out float y, out Yer yer);

        static IntPtr hedef, yazi;
        static bool denendi;

        // COM nesnesinin sanal tablosundaki n. yöntem
        static T Y<T>(IntPtr o, int n) where T : class
        {
            return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(o), n * IntPtr.Size), typeof(T));
        }

        static void Birak(ref IntPtr p) { if (p != IntPtr.Zero) { Marshal.Release(p); p = IntPtr.Zero; } }

        static bool Hazirla()
        {
            if (hedef != IntPtr.Zero) return true;
            if (denendi) return false;
            denendi = true;
            IntPtr d2 = IntPtr.Zero;
            try
            {
                var g1 = new Guid("06152247-6f50-465a-9245-118bfd3b6007"); var g2 = new Guid("b859ee5a-d838-4b5b-a2e8-1adc7d93db48");
                if (D2D1CreateFactory(0, ref g1, IntPtr.Zero, out d2) != 0 || DWriteCreateFactory(0, ref g2, out yazi) != 0) return false;
                return HedefAc(d2);
            }
            catch { hedef = IntPtr.Zero; return false; }
            finally { Birak(ref d2); }
        }

        static bool HedefAc(IntPtr d2)
        {
            var o = new HedefOzellik { Bicim = 87, Alfa = 3, DpiX = 96, DpiY = 96 };   // B8G8R8A8, alfa yok sayılır
            return Y<HedefYarat>(d2, 16)(d2, ref o, out hedef) == 0;
        }

        public static bool Var(string s)
        {
            foreach (Match m in EmojiKod.Desen.Matches(s ?? "")) if (EmojiYuz.Var(m.Value)) return true;
            foreach (char c in s ?? "")
                if ((c >= '\uD83C' && c <= '\uD83E') || (c >= '\u2600' && c <= '\u27BF') || c == '\uFE0F' || (c >= '\u231A' && c <= '\u23FF') || (c >= '\u2B00' && c <= '\u2BFF')) return true;
            return false;
        }

        // Düz zemin üzerine yazar (r'nin tamamı zeminle boyanır)
        public static bool Yaz(Graphics g, string s, Font f, Rectangle r, Color on, Color zemin, bool tekSatir)
        {
            if (r.Width <= 0 || r.Height <= 0) return true;
            IntPtr bicim = IntPtr.Zero, firca = IntPtr.Zero, isaret = IntPtr.Zero;
            float boy = f.SizeInPoints * g.DpiY / 72f;
            // Yüz kodlarının yerine aynı genişlikte bir emoji dizilir, sonra üzerine kendi çizimimiz konur
            const string yerTutan = "😊";
            var yuzler = new List<KeyValuePair<int, string>>(); var yerler = new List<KeyValuePair<string, RectangleF>>(); int kayma = 0;
            s = EmojiKod.Desen.Replace(s, m =>
            {
                if (!EmojiYuz.Var(m.Value)) return m.Value;
                yuzler.Add(new KeyValuePair<int, string>(m.Index + kayma, m.Value)); kayma += yerTutan.Length - m.Length;
                return yerTutan;
            });
            bool tamam = false;
            var dc = IntPtr.Zero;
            try
            {
                if (!Hazirla()) return false;
                string aile = f.Name; int kalin = f.Bold ? 700 : 400;
                if (aile.EndsWith(" Semibold")) { aile = aile.Substring(0, aile.Length - 9); kalin = 600; }
                if (Y<BicimYarat>(yazi, 15)(yazi, aile, IntPtr.Zero, kalin, 0, 5, boy, "tr-TR", out bicim) != 0) return false;
                Y<Ayarla>(bicim, 5)(bicim, tekSatir ? 1 : 0);
                if (tekSatir) Y<Ayarla>(bicim, 4)(bicim, 2);   // dikeyde ortala
                var k = new Kirpma { Olcu = 1 };
                if (Y<IsaretYarat>(yazi, 20)(yazi, bicim, out isaret) == 0) Y<KirpmaAyarla>(bicim, 9)(bicim, ref k, isaret);
                if (yuzler.Count > 0)
                {
                    IntPtr duzen;
                    if (Y<DuzenYarat>(yazi, 18)(yazi, s, s.Length, bicim, r.Width, r.Height, out duzen) != 0) return false;
                    try
                    {
                        foreach (var z in yuzler)
                        {
                            float x, y; Yer yer;
                            if (Y<YerBul>(duzen, 65)(duzen, z.Key, 0, out x, out y, out yer) != 0) return false;
                            if (yer.Kirpik != 0) continue;
                            float en = Math.Min(yer.En, yer.Boy);
                            yerler.Add(new KeyValuePair<string, RectangleF>(z.Value, new RectangleF(r.X + yer.Sol, r.Y + yer.Ust + (yer.Boy - en) / 2, yer.En, en)));
                        }
                    }
                    finally { Birak(ref duzen); }
                }
                var bag = new DikI { Sol = r.Left, Ust = r.Top, Sag = r.Right, Alt = r.Bottom };
                dc = g.GetHdc();
                if (Y<DcBagla>(hedef, 57)(hedef, dc, ref bag) != 0) return false;
                var ro = new Renk4(on); var rz = new Renk4(zemin);
                if (Y<FircaYarat>(hedef, 8)(hedef, ref ro, IntPtr.Zero, out firca) != 0) return false;
                var ic = new DikF { Sag = r.Width, Alt = r.Height };
                Y<Basla>(hedef, 48)(hedef);
                Y<Doldur>(hedef, 47)(hedef, ref rz);
                Y<YaziCiz>(hedef, 27)(hedef, s, s.Length, bicim, ref ic, firca, 2 | 4, 0);   // kırp + renkli yazı tipi
                if (Y<Bitir>(hedef, 49)(hedef, IntPtr.Zero, IntPtr.Zero) == 0) { tamam = true; return true; }
                Birak(ref firca); Birak(ref hedef); Birak(ref yazi); denendi = false;   // ekran kartı sıfırlandı: sonraki çizimde yeniden kur
                return false;
            }
            catch { return false; }
            finally
            {
                if (dc != IntPtr.Zero) g.ReleaseHdc(dc);
                Birak(ref firca); Birak(ref isaret); Birak(ref bicim);
                if (tamam && yerler.Count > 0)
                {
                    var durum = g.Save(); g.SetClip(r, System.Drawing.Drawing2D.CombineMode.Intersect);
                    foreach (var z in yerler)
                    {
                        using (var b = new SolidBrush(zemin)) g.FillRectangle(b, RectangleF.Inflate(z.Value, 0, 2));
                        EmojiYuz.Ciz(g, z.Key, new RectangleF(z.Value.X + (z.Value.Width - z.Value.Height) / 2, z.Value.Y, z.Value.Height, z.Value.Height));
                    }
                    g.Restore(durum);
                }
            }
        }

        // Ayrıntı görünümündeki listede emojili hücreleri (ve seçili satırı) program çizer
        public static void Listeye(ListView lv)
        {
            lv.OwnerDraw = true;
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(lv, true, null);
            lv.DrawColumnHeader += (o, e) => { if (!Tema.Koyu) e.DrawDefault = true; };
            lv.DrawSubItem += (o, e) =>
            {
                bool secili = e.Item.Selected; string s = e.SubItem.Text;
                if (!secili && !Var(s)) { e.DrawDefault = true; return; }
                var r = e.Bounds;
                if (e.ColumnIndex == 0) r.Width = lv.Columns[0].Width;   // 0. sütunda Bounds bütün satırdır
                bool etkin = secili && lv.Focused;
                Color zemin = !secili ? lv.BackColor : Tema.Koyu ? (etkin ? Color.FromArgb(0, 84, 153) : Color.FromArgb(70, 76, 86)) : etkin ? SystemColors.Highlight : SystemColors.Control;
                Color on = !secili ? e.Item.ForeColor : Tema.Koyu ? Color.White : etkin ? SystemColors.HighlightText : SystemColors.ControlText;
                using (var b = new SolidBrush(zemin)) e.Graphics.FillRectangle(b, r);
                var ic = new Rectangle(r.X + (e.ColumnIndex == 0 ? 4 : 6), r.Y, r.Width - 8, r.Height);
                if (Var(s) && Yaz(e.Graphics, s, lv.Font, ic, on, zemin, true)) return;
                TextRenderer.DrawText(e.Graphics, EmojiKod.Duz(s), lv.Font, ic, on, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            };
        }
    }

    // ================= YouTube Data API v3 =================
    class YtHata : Exception
    {
        public readonly string Neden; public readonly bool Kalici;
        public YtHata(string mesaj, string neden, bool kalici) : base(mesaj) { Neden = neden; Kalici = kalici; }
    }

    static class YouTube
    {
        const string Api = "https://www.googleapis.com/youtube/v3/";

        // Bağlantıdan 11 karakterlik video kimliği: watch?v=, youtu.be/, /live/, /embed/, /shorts/ ya da kimliğin kendisi
        public static string VideoId(string s)
        {
            s = (s ?? "").Trim();
            if (Regex.IsMatch(s, "^[A-Za-z0-9_-]{11}$")) return s;
            var m = Regex.Match(s, @"(?:[?&]v=|youtu\.be/|/live/|/embed/|/shorts/|/video/)([A-Za-z0-9_-]{11})(?![A-Za-z0-9_-])");
            return m.Success ? m.Groups[1].Value : null;
        }

        public static string HataMetni(string neden, string mesaj)
        {
            switch (neden ?? "")
            {
                case "keyInvalid": return Dil.T("API anahtarı geçersiz. Anahtarı yeniden kopyalayın.", "The API key is invalid. Copy the key again.", "Der API-Schlüssel ist ungültig. Schlüssel neu kopieren.");
                case "accessNotConfigured":
                case "SERVICE_DISABLED": return Dil.T("Google Cloud projenizde \"YouTube Data API v3\" etkin değil. Kılavuzdaki adımlarla etkinleştirin.", "\"YouTube Data API v3\" is not enabled in your Google Cloud project. Enable it as described in the manual.", "\"YouTube Data API v3\" ist im Google-Cloud-Projekt nicht aktiviert. Wie im Handbuch beschrieben aktivieren.");
                case "quotaExceeded": return Dil.T("Bugünkü YouTube kotası doldu. Kota her gün Almanya saatiyle 09:00'da sıfırlanır.", "Today's YouTube quota is used up. It resets at midnight Pacific time.", "Das heutige YouTube-Kontingent ist aufgebraucht. Es wird um 9:00 Uhr (MEZ) zurückgesetzt.");
                case "liveChatEnded": return Dil.T("Bu yayının canlı sohbeti sona erdi.", "This stream's live chat has ended.", "Der Live-Chat dieses Streams ist beendet.");
                case "liveChatDisabled": return Dil.T("Bu yayında canlı sohbet kapalı.", "Live chat is disabled for this stream.", "Der Live-Chat ist für diesen Stream deaktiviert.");
                case "liveChatNotFound": return Dil.T("Canlı sohbet bulunamadı.", "Live chat not found.", "Live-Chat nicht gefunden.");
                case "forbidden": return Dil.T("YouTube bu sohbeti okumaya izin vermedi (özel ya da yalnızca üyelere açık yayın olabilir).", "YouTube does not allow reading this chat (private or members-only stream?).", "YouTube erlaubt das Lesen dieses Chats nicht (privater Stream oder nur für Mitglieder?).");
                case "videoNotFound": return Dil.T("Video bulunamadı. Bağlantıyı kontrol edin; yayın \"Herkese açık\" ya da \"Liste dışı\" olmalı.", "Video not found. Check the link; the stream must be public or unlisted.", "Video nicht gefunden. Link prüfen; der Stream muss öffentlich oder nicht gelistet sein.");
                case "sohbetYok": return Dil.T("Bu videoda açık bir canlı sohbet yok. Yayın başlamamış, bitmiş ya da canlı yayın değil.", "This video has no active live chat. The stream hasn't started, has ended or isn't a live stream.", "Dieses Video hat keinen aktiven Live-Chat. Der Stream hat nicht begonnen, ist beendet oder kein Livestream.");
            }
            return string.IsNullOrEmpty(mesaj) ? (neden ?? "?") : mesaj;
        }

        static object Getir(string yol)
        {
            var r = Guncelleme.Istek(Api + yol, 15000);
            r.Accept = "application/json";
            try
            {
                using (var y = r.GetResponse())
                using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) return Json.Coz(s.ReadToEnd());
            }
            catch (WebException ex)
            {
                var h = ex.Response as HttpWebResponse;
                if (h == null) throw;
                string govde = "";
                try { using (var s = new StreamReader(h.GetResponseStream(), Encoding.UTF8)) govde = s.ReadToEnd(); } catch { }
                string neden = null, mesaj = null;
                try
                {
                    var j = Json.Coz(govde);
                    var e = Json.Dizi(j, "error.errors");
                    if (e.Count > 0) neden = Json.Yazi(e[0], "reason");
                    foreach (var d in Json.Dizi(j, "error.details")) { var rr = Json.Yazi(d, "reason"); if (!string.IsNullOrEmpty(rr)) { neden = neden ?? rr; if (rr == "API_KEY_INVALID") neden = "keyInvalid"; if (rr == "SERVICE_DISABLED") neden = "accessNotConfigured"; } }
                    mesaj = Json.Yazi(j, "error.message");
                }
                catch { }
                if (neden == null && (int)h.StatusCode == 400 && (mesaj ?? "").Contains("API key")) neden = "keyInvalid";
                bool gecici = neden == "rateLimitExceeded" || neden == "backendError" || (int)h.StatusCode >= 500;
                throw new YtHata(HataMetni(neden, mesaj ?? h.StatusDescription), neden ?? ((int)h.StatusCode).ToString(), !gecici);
            }
        }

        // Videonun etkin canlı sohbet kimliği ve başlığı
        public static string SohbetBul(string anahtar, string videoId, out string baslik)
        {
            var j = Getir("videos?part=snippet,liveStreamingDetails&id=" + Uri.EscapeDataString(videoId) + "&key=" + Uri.EscapeDataString(anahtar));
            var items = Json.Dizi(j, "items");
            if (items.Count == 0) throw new YtHata(HataMetni("videoNotFound", null), "videoNotFound", true);
            baslik = Json.Yazi(items[0], "snippet.title") ?? "";
            var id = Json.Yazi(items[0], "liveStreamingDetails.activeLiveChatId");
            if (string.IsNullOrEmpty(id)) throw new YtHata(HataMetni("sohbetYok", null), "sohbetYok", true);
            return id;
        }

        // Yeni mesajlar; sayfa: bir önceki yanıtın nextPageToken'ı
        public static List<Yorum> Mesajlar(string anahtar, string sohbet, ref string sayfa, out int bekle, out bool bitti)
        {
            var j = Getir("liveChat/messages?part=snippet,authorDetails&maxResults=200&liveChatId=" + Uri.EscapeDataString(sohbet)
                          + (string.IsNullOrEmpty(sayfa) ? "" : "&pageToken=" + Uri.EscapeDataString(sayfa)) + "&key=" + Uri.EscapeDataString(anahtar));
            return MesajlariOku(j, ref sayfa, out bekle, out bitti);
        }

        public static List<Yorum> MesajlariOku(object j, ref string sayfa, out int bekle, out bool bitti)
        {
            var l = new List<Yorum>();
            sayfa = Json.Yazi(j, "nextPageToken") ?? sayfa;
            double ms; bekle = double.TryParse(Json.Yazi(j, "pollingIntervalMillis") ?? "", System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out ms) ? (int)ms : 5000;
            bitti = !string.IsNullOrEmpty(Json.Yazi(j, "offlineAt"));
            foreach (var it in Json.Dizi(j, "items"))
            {
                string tip = Json.Yazi(it, "snippet.type") ?? "";
                if (tip != "textMessageEvent" && tip != "superChatEvent") continue;
                string metin = tip == "superChatEvent" ? (Json.Yazi(it, "snippet.superChatDetails.userComment") ?? "") : (Json.Yazi(it, "snippet.displayMessage") ?? Json.Yazi(it, "snippet.textMessageDetails.messageText") ?? "");
                metin = EmojiKod.Cevir(Regex.Replace(metin.Replace('\n', ' ').Replace('\r', ' '), @"\s+", " ").Trim());
                if (metin == "") continue;
                DateTime z;
                if (!DateTime.TryParse(Json.Yazi(it, "snippet.publishedAt") ?? "", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AdjustToUniversal, out z)) z = DateTime.UtcNow;
                l.Add(new Yorum
                {
                    Id = Json.Yazi(it, "id") ?? Guid.NewGuid().ToString(),
                    Ad = (Json.Yazi(it, "authorDetails.displayName") ?? "").Trim().TrimStart('@'),
                    Metin = metin,
                    Tutar = tip == "superChatEvent" ? (Json.Yazi(it, "snippet.superChatDetails.amountDisplayString") ?? "") : "",
                    Zaman = z.ToLocalTime()
                });
            }
            return l;
        }
    }

    // Yorumları arka planda okur. Form dil / tema değişince yeniden açılsa da çalışmaya devam eder.
    static class YorumIzleyici
    {
        public const int EnAzBekleme = 10000;   // 10 sn: günlük kota (10.000 birim, istek başına 5) yaklaşık 5,5 saat yayına yeter
        static readonly object kilit = new object();
        static readonly List<Yorum> gelen = new List<Yorum>();
        static readonly HashSet<string> kimlikler = new HashSet<string>();
        public static readonly HashSet<string> Gizli = new HashSet<string>();
        static int nesil;
        public static volatile int Surum;
        public static volatile bool Calisiyor, Hatali;
        public static volatile string Durum = "", Baslik = "";

        public static List<Yorum> Liste() { lock (kilit) return gelen.ToList(); }

        public static void Ekle(IEnumerable<Yorum> l)
        {
            lock (kilit)
            {
                foreach (var y in l) if (kimlikler.Add(y.Id)) gelen.Add(y);
                if (gelen.Count > 1000) { foreach (var y in gelen.Take(gelen.Count - 1000)) kimlikler.Remove(y.Id); gelen.RemoveRange(0, gelen.Count - 1000); }
            }
            Surum++;
        }

        public static void Temizle() { lock (kilit) { gelen.Clear(); kimlikler.Clear(); Gizli.Clear(); } Surum++; }

        static void Yaz(string t, bool hata) { Durum = t; Hatali = hata; Surum++; }

        public static void Durdur()
        {
            lock (kilit) nesil++;
            if (Calisiyor) { Calisiyor = false; Yaz(Dil.T("Durduruldu.", "Stopped.", "Angehalten."), false); }
        }

        public static void Baslat(string anahtar, string adres)
        {
            int benim;
            lock (kilit) benim = ++nesil;
            Calisiyor = true;
            Yaz(Dil.T("Bağlanıyor…", "Connecting…", "Verbinde…"), false);
            new Thread(() => Dongu(benim, anahtar, adres)) { IsBackground = true }.Start();
        }

        static bool Gecerli(int benim) { lock (kilit) return benim == nesil; }

        static bool Bekle(int benim, int ms)
        {
            for (int t = 0; t < ms; t += 250) { if (!Gecerli(benim)) return false; Thread.Sleep(250); }
            return Gecerli(benim);
        }

        static void Bitir(int benim, string t)
        {
            if (!Gecerli(benim)) return;
            Calisiyor = false;
            Yaz(t, true);
        }

        static void Dongu(int benim, string anahtar, string adres)
        {
            string vid = YouTube.VideoId(adres);
            if (vid == null) { Bitir(benim, Dil.T("Bağlantıda video bulunamadı. YouTube Studio'daki yayın bağlantısını yapıştırın (örn. youtube.com/live/… ya da youtube.com/watch?v=…).", "No video in the link. Paste the stream link from YouTube Studio (e.g. youtube.com/live/… or youtube.com/watch?v=…).", "Kein Video im Link. Den Stream-Link aus YouTube Studio einfügen (z. B. youtube.com/live/… oder youtube.com/watch?v=…).")); return; }
            if (string.IsNullOrEmpty(anahtar)) { Bitir(benim, Dil.T("Önce YouTube API anahtarını girin (\"Anahtar nasıl alınır?\").", "Enter the YouTube API key first (\"How to get a key?\").", "Zuerst den YouTube-API-Schlüssel eingeben (\"Wie bekomme ich einen Schlüssel?\").")); return; }
            string sohbet = null, sayfa = null;
            int hata = 0;
            while (Gecerli(benim))
            {
                try
                {
                    if (sohbet == null)
                    {
                        string b;
                        sohbet = YouTube.SohbetBul(anahtar, vid, out b);
                        Baslik = b;
                    }
                    int bekle; bool bitti;
                    var l = YouTube.Mesajlar(anahtar, sohbet, ref sayfa, out bekle, out bitti);
                    if (!Gecerli(benim)) return;
                    Ekle(l);
                    hata = 0;
                    if (bitti) { Bitir(benim, Dil.T("Yayın sona erdi; yeni yorum gelmeyecek.", "The stream has ended; no new comments.", "Der Stream ist beendet; keine neuen Kommentare.")); return; }
                    Yaz(string.Format(Dil.T("● Bağlı: {0} · son kontrol {1}", "● Connected: {0} · last check {1}", "● Verbunden: {0} · letzte Prüfung {1}"), Baslik, DateTime.Now.ToString("HH:mm:ss")), false);
                    if (!Bekle(benim, Math.Max(bekle, EnAzBekleme))) return;
                }
                catch (YtHata ex)
                {
                    if (ex.Kalici) { Bitir(benim, ex.Message); return; }
                    if (!Gecerli(benim)) return;
                    Yaz(Dil.T("YouTube meşgul, biraz sonra yeniden denenecek…", "YouTube is busy, retrying shortly…", "YouTube ist ausgelastet, neuer Versuch gleich…"), false);
                    if (!Bekle(benim, 30000)) return;
                }
                catch (Exception ex)
                {
                    if (!Gecerli(benim)) return;
                    if (++hata > 20) { Bitir(benim, ex.Message); return; }
                    Yaz(Dil.T("Bağlantı sorunu, yeniden deneniyor: ", "Connection problem, retrying: ", "Verbindungsproblem, neuer Versuch: ") + ex.Message, true);
                    if (!Bekle(benim, 15000)) return;
                }
            }
        }
    }

    // ================= Stream Deck / Bitfocus Companion kontrol adresi =================
    // Basit bir HTTP sunucusu: GET /isimlik/1/gizle gibi adresler programdaki düğmelerin işini yapar.
    static class KontrolSunucu
    {
        static TcpListener dinleyici;
        static int nesil;
        public static Func<string, Dictionary<string, string>, string> Isleyici;   // UI iş parçacığında çalıştırılır
        public static Func<string> Klasor;   // şablon klasörü: /grafik/ altında sunulur (ağdaki başka bilgisayar, tablet, vMix)

        // Bu bilgisayarın yerel ağ adresi (ağdaki diğer cihazlara verilecek adres için)
        public static string YerelIp()
        {
            try
            {
                foreach (var ni in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != System.Net.NetworkInformation.OperationalStatus.Up || ni.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Loopback) continue;
                    var ip = ni.GetIPProperties();
                    if (ip.GatewayAddresses.Count == 0) continue;
                    foreach (var u in ip.UnicastAddresses)
                        if (u.Address.AddressFamily == AddressFamily.InterNetwork) return u.Address.ToString();
                }
                foreach (var a in Dns.GetHostAddresses(Dns.GetHostName()))
                    if (a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)) return a.ToString();
            }
            catch { }
            return "";
        }

        static string Tur(string dosya)
        {
            switch (Path.GetExtension(dosya).ToLowerInvariant())
            {
                case ".html": case ".htm": return "text/html; charset=utf-8";
                case ".js": return "application/javascript; charset=utf-8";
                case ".css": return "text/css; charset=utf-8";
                case ".png": return "image/png";
                case ".jpg": case ".jpeg": return "image/jpeg";
                case ".webp": return "image/webp";
                case ".gif": return "image/gif";
                case ".svg": return "image/svg+xml";
                case ".mp4": return "video/mp4";
                case ".webm": return "video/webm";
                default: return "application/octet-stream";
            }
        }

        // /grafik → /grafik/ (göreli adresler doğru çözülsün); /grafik/<dosya> → şablon klasöründeki dosya (alt klasör yok)
        // Dönüş: true = cevap verildi
        static bool GrafikSun(Stream ns, string hedef)
        {
            int s = hedef.IndexOf('?');
            string yol = s >= 0 ? hedef.Substring(0, s) : hedef, sorgu = s >= 0 ? hedef.Substring(s) : "";
            try { yol = Uri.UnescapeDataString(yol); } catch { }
            if (string.Equals(yol, "/grafik", StringComparison.OrdinalIgnoreCase))
            {
                Yanit(ns, 302, "text/plain; charset=utf-8", new byte[0], "Location: /grafik/" + sorgu + "\r\n");
                return true;
            }
            if (!yol.StartsWith("/grafik/", StringComparison.OrdinalIgnoreCase)) return false;
            string ad = yol.Substring(8);
            if (ad == "") ad = Cikti.SablonAdi;
            string klasor = Klasor == null ? "" : Klasor();
            string dosya = null;
            if (!string.IsNullOrEmpty(klasor) && ad.IndexOfAny(new[] { '/', '\\', ':' }) < 0 && !ad.StartsWith(".") && ad == Path.GetFileName(ad))
                dosya = Path.Combine(klasor, ad);
            if (dosya == null || !File.Exists(dosya))
            {
                Yanit(ns, 404, "text/plain; charset=utf-8", Encoding.UTF8.GetBytes(string.IsNullOrEmpty(klasor) ? "sablon klasoru secilmedi" : "yok: " + ad), "");
                return true;
            }
            byte[] b;
            try { b = File.ReadAllBytes(dosya); }
            catch { Thread.Sleep(60); b = File.ReadAllBytes(dosya); }   // ayarlar.js tam o an yazılıyorsa
            Yanit(ns, 200, Tur(dosya), b, "");
            return true;
        }

        static void Yanit(Stream ns, int kod, string tur, byte[] govde, string ek)
        {
            var bas = Encoding.ASCII.GetBytes("HTTP/1.1 " + kod + (kod == 200 ? " OK" : kod == 302 ? " Found" : kod == 404 ? " Not Found" : " Bad Request") +
                "\r\nContent-Type: " + tur + "\r\n" + ek + "Access-Control-Allow-Origin: *\r\nCache-Control: no-store\r\nContent-Length: " + govde.Length + "\r\nConnection: close\r\n\r\n");
            ns.Write(bas, 0, bas.Length);
            ns.Write(govde, 0, govde.Length);
        }
        public static volatile string Durum = "";
        public static volatile bool Calisiyor;

        public static void Baslat(int port, bool ag)
        {
            Durdur();
            int benim = ++nesil;
            try
            {
                dinleyici = new TcpListener(ag ? IPAddress.Any : IPAddress.Loopback, port);
                dinleyici.Start();
                Calisiyor = true;
                Durum = "";
                var d = dinleyici;
                new Thread(() => Dongu(d, benim)) { IsBackground = true }.Start();
            }
            catch (Exception ex) { Calisiyor = false; Durum = ex.Message; dinleyici = null; }
        }

        public static void Durdur()
        {
            nesil++;
            Calisiyor = false;
            try { if (dinleyici != null) dinleyici.Stop(); } catch { }
            dinleyici = null;
        }

        static void Dongu(TcpListener d, int benim)
        {
            while (benim == nesil)
            {
                TcpClient c;
                try { c = d.AcceptTcpClient(); } catch { return; }
                new Thread(() => Istemci(c)) { IsBackground = true }.Start();
            }
        }

        public static void AdresAyir(string hedef, out string yol, out Dictionary<string, string> q)
        {
            q = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            int s = hedef.IndexOf('?');
            yol = (s >= 0 ? hedef.Substring(0, s) : hedef);
            try { yol = Uri.UnescapeDataString(yol); } catch { }
            yol = yol.Trim('/').ToLowerInvariant();
            if (s >= 0)
                foreach (var parca in hedef.Substring(s + 1).Split('&'))
                {
                    if (parca == "") continue;
                    int e = parca.IndexOf('=');
                    string k = e >= 0 ? parca.Substring(0, e) : parca, v = e >= 0 ? parca.Substring(e + 1) : "";
                    try { q[Uri.UnescapeDataString(k.Replace('+', ' '))] = Uri.UnescapeDataString(v.Replace('+', ' ')); } catch { }
                }
        }

        static void Istemci(TcpClient c)
        {
            using (c)
            {
                try
                {
                    c.ReceiveTimeout = 5000; c.SendTimeout = 5000;
                    var ns = c.GetStream();
                    var oku = new StreamReader(ns, Encoding.UTF8);
                    string ilk = oku.ReadLine() ?? "";
                    while (!string.IsNullOrEmpty(oku.ReadLine())) { }
                    var p = ilk.Split(' ');
                    if (p.Length >= 2 && p[0] == "GET" && GrafikSun(ns, p[1])) return;
                    if (p.Length >= 2 && p[0] == "GET" && IkonSun(ns, p[1])) return;
                    string yanit, tur = "text/plain";
                    int kod = 200;
                    if (p.Length < 2 || (p[0] != "GET" && p[0] != "POST")) { kod = 400; yanit = "?"; }
                    else
                    {
                        string yol; Dictionary<string, string> q;
                        AdresAyir(p[1], out yol, out q);
                        if (yol == "favicon.ico") { kod = 404; yanit = ""; }
                        else
                        {
                            var f = Isleyici;
                            yanit = f == null ? "kapali" : f(yol, q);
                            if (yanit == null) { kod = 404; yanit = "bilinmeyen komut: /" + yol; }
                            else if (yanit.StartsWith("<!doctype", StringComparison.OrdinalIgnoreCase)) tur = "text/html";
                        }
                    }
                    var govde = Encoding.UTF8.GetBytes(yanit);
                    var bas = Encoding.ASCII.GetBytes("HTTP/1.1 " + kod + (kod == 200 ? " OK" : kod == 404 ? " Not Found" : " Bad Request") +
                        "\r\nContent-Type: " + tur + "; charset=utf-8\r\nAccess-Control-Allow-Origin: *\r\nCache-Control: no-store\r\nContent-Length: " + govde.Length + "\r\nConnection: close\r\n\r\n");
                    ns.Write(bas, 0, bas.Length);
                    ns.Write(govde, 0, govde.Length);
                }
                catch { }
            }
        }

        // Kontrol paneli ana ekrana / kısayola eklenince görünen simgeler ve web uygulaması bildirimi
        static readonly Dictionary<string, string> Ikonlar = new Dictionary<string, string>
        {
            { "favicon.ico", "panel-32.png" }, { "ikon-32.png", "panel-32.png" },
            { "apple-touch-icon.png", "panel-180.png" }, { "apple-touch-icon-precomposed.png", "panel-180.png" },
            { "ikon-192.png", "panel-192.png" }, { "ikon-512.png", "panel-512.png" },
        };

        public static string Manifest()
        {
            return "{\"name\":\"vMix Panel\",\"short_name\":\"vMix Panel\",\"start_url\":\"/\",\"scope\":\"/\",\"display\":\"standalone\"," +
                "\"background_color\":\"#0b1424\",\"theme_color\":\"#0b1424\",\"icons\":[" +
                "{\"src\":\"/ikon-192.png\",\"sizes\":\"192x192\",\"type\":\"image/png\"}," +
                "{\"src\":\"/ikon-512.png\",\"sizes\":\"512x512\",\"type\":\"image/png\"}," +
                "{\"src\":\"/apple-touch-icon.png\",\"sizes\":\"180x180\",\"type\":\"image/png\"}]}";
        }

        public static byte[] IkonVerisi(string yol)
        {
            string ad;
            if (!Ikonlar.TryGetValue(yol, out ad)) return null;
            using (var st = Assembly.GetExecutingAssembly().GetManifestResourceStream(ad))
            {
                if (st == null) return null;
                var ms = new MemoryStream(); st.CopyTo(ms); return ms.ToArray();
            }
        }

        static bool IkonSun(Stream ns, string hedef)
        {
            string yol; Dictionary<string, string> q;
            AdresAyir(hedef, out yol, out q);
            byte[] govde; string tur;
            if (yol == "manifest.webmanifest") { govde = Encoding.UTF8.GetBytes(Manifest()); tur = "application/manifest+json; charset=utf-8"; }
            else { govde = IkonVerisi(yol); tur = "image/png"; }
            if (govde == null) return false;
            var bas = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: " + tur + "\r\nAccess-Control-Allow-Origin: *\r\nCache-Control: max-age=86400\r\nContent-Length: " + govde.Length + "\r\nConnection: close\r\n\r\n");
            ns.Write(bas, 0, bas.Length);
            ns.Write(govde, 0, govde.Length);
            return true;
        }

        // Programdaki "Kontrol adresleri" listesi ve kök sayfa için
        public static string[][] Komutlar()
        {
            return new[]
            {
                new[] { "isimlik/1/gizle", Dil.T("1. konuğun isimliğini gizle (1–6; goster, gizle, degistir)", "Hide guest 1 strap (1–6; goster, gizle, degistir)", "Bauchbinde Gast 1 ausblenden (1–6; goster, gizle, degistir)") },
                new[] { "isimlik/1/goster", Dil.T("1. konuğun isimliğini göster", "Show guest 1 strap", "Bauchbinde Gast 1 zeigen") },
                new[] { "isimlik/hepsi/gizle", Dil.T("Bütün isimlikleri gizle", "Hide all straps", "Alle Bauchbinden ausblenden") },
                new[] { "isimlik/hepsi/goster", Dil.T("Bütün isimlikleri göster", "Show all straps", "Alle Bauchbinden zeigen") },
                new[] { "kart/goster", Dil.T("Soru kartı sekmesindeki metni göster (?ad=…&metin=… ile de olur)", "Show the text from the Question card tab (or ?ad=…&metin=…)", "Text aus dem Reiter Fragekarte zeigen (oder ?ad=…&metin=…)") },
                new[] { "kart/kaldir", Dil.T("Soru kartını kaldır", "Remove the question card", "Fragekarte entfernen") },
                new[] { "canli/degistir", Dil.T("CANLI rozetini aç / kapat (goster, gizle, degistir)", "Toggle the LIVE badge (goster, gizle, degistir)", "LIVE-Badge umschalten (goster, gizle, degistir)") },
                new[] { "abone/dongu/degistir", Dil.T("Abone videosu döngüsünü aç / kapat", "Toggle subscribe video loop", "Abo-Video-Schleife umschalten") },
                new[] { "abone/ses/degistir", Dil.T("Abone videosunun sesini aç / kapat (goster, gizle, degistir)", "Toggle subscribe video sound", "Ton des Abo-Videos umschalten") },
                new[] { "abone/ver", Dil.T("Abone videosunu şimdi oynat", "Play the subscribe video now", "Abo-Video jetzt abspielen") },
                new[] { "kayan/degistir", Dil.T("Kayan yazıyı aç / kapat (goster, gizle, degistir)", "Toggle the ticker (goster, gizle, degistir)", "Laufschrift umschalten (goster, gizle, degistir)") },
                new[] { "hazir/1", Dil.T("1. hazır ayarı yükle ve yayına gönder (hazir/<ad> ya da sıra no)", "Load preset 1 and send to air (hazir/<name> or number)", "Vorlage 1 laden und senden (hazir/<Name> oder Nummer)") },
                new[] { "gonder", Dil.T("Yayına gönder (F5 ile aynı)", "Send to air (same as F5)", "Auf Sendung (wie F5)") },
                new[] { "grafik/", Dil.T("Grafiği tarayıcıda göster (ağdaki başka bilgisayar / vMix için: \"Ağdan erişim\" açık, adres http://<bu PC'nin IP'si>:port/grafik/)", "Show the graphic in a browser (other computers / vMix on the network: enable \"Network access\", use http://<this PC's IP>:port/grafik/)", "Grafik im Browser zeigen (andere Rechner / vMix im Netz: \"Netzwerkzugriff\" an, http://<IP dieses PCs>:Port/grafik/)") },
            };
        }
    }

    // Durumu Bitfocus Companion'ın değişkenlerine bildirir: tuşlar açık / kapalıya göre renk alabilsin.
    // Companion HTTP API: POST /api/custom-variable/<ad>/value?value=<değer> (eski sürümler: GET /set/custom-variable/<ad>?value=)
    static class CompanionDurum
    {
        static readonly object kilit = new object();
        static readonly Dictionary<string, string> son = new Dictionary<string, string>();
        static string sonAdres = "";
        static DateTime tamGonderim = DateTime.MinValue, bekle = DateTime.MinValue;
        static bool calisiyor;
        public static volatile string Durum = "";
        public static volatile bool Bagli;

        public static readonly string[] Adlar = { "isimlik1", "isimlik2", "isimlik3", "isimlik4", "isimlik5", "isimlik6", "canli", "kayan", "kart", "ust", "yer", "saat", "hazirAd", "kayanSure", "bosYer", "nabiz", "hazirBekliyor" };

        // 1 = ekranda / açık, 0 = kapalı
        // hazirAd / soruAd: programda seçili hazır ayar ve soru (döner düğmeler); nabiz: program açık mı (tuşlar griye döner)
        public static Dictionary<string, string> Degerler(Ayar a, bool kartAcik, string hazirAd = "", string soruAd = "", long nabiz = 0, bool hazirBekliyor = false)
        {
            var d = new Dictionary<string, string>();
            for (int i = 0; i < Ayar.EnFazla; i++) d["isimlik" + (i + 1)] = i < a.Sayi && a.K[i].Goster ? "1" : "0";
            d["canli"] = a.CanliGoster ? "1" : "0";
            d["kayan"] = a.KayanGoster ? "1" : "0";
            d["kart"] = kartAcik ? "1" : "0";
            d["ust"] = a.UstGoster ? "1" : "0";
            d["yer"] = a.YerGoster ? "1" : "0";
            d["saat"] = a.SaatGoster ? "1" : "0";
            d["hazirAd"] = hazirAd ?? "";
            d["kayanSure"] = a.KayanSure + Dil.T(" sn", " s", " s");
            d["bosYer"] = Dsf.BosAdlar()[Math.Max(0, Math.Min(4, a.BosYer))];
            d["nabiz"] = nabiz.ToString();
            d["hazirBekliyor"] = hazirBekliyor ? "1" : "0";   // v4.2: döner düğmeyle seçilen hazır ayar henüz yüklenmedi
            return d;
        }

        // Değişenleri arka planda gönderir; yarım dakikada bir hepsini yeniden (Companion yeniden açılmış olabilir)
        public static void Bildir(Ayar a, bool kartAcik, string hazirAd = "", string soruAd = "", long nabiz = 0, bool hazirBekliyor = false)
        {
            if (!a.CompanionAcik) { Bagli = false; Durum = ""; return; }
            var d = Degerler(a, kartAcik, hazirAd, soruAd, nabiz, hazirBekliyor);
            List<KeyValuePair<string, string>> degisen;
            string adres;
            lock (kilit)
            {
                if (calisiyor || DateTime.Now < bekle) return;
                if (sonAdres != a.CompanionAdres || DateTime.Now - tamGonderim > TimeSpan.FromSeconds(30)) { son.Clear(); sonAdres = a.CompanionAdres; tamGonderim = DateTime.Now; }
                degisen = d.Where(kv => { string v; return !son.TryGetValue(kv.Key, out v) || v != kv.Value; }).ToList();
                if (degisen.Count == 0) return;
                calisiyor = true;
                adres = sonAdres;
            }
            new Thread(() => Gonder(adres, degisen)) { IsBackground = true }.Start();
        }

        static void Gonder(string temel, List<KeyValuePair<string, string>> l)
        {
            try
            {
                var eksik = new List<string>();
                foreach (var kv in l)
                {
                    int s = Yaz(temel, kv.Key, kv.Value);
                    if (s == -1)
                    {
                        Bagli = false;
                        Durum = Dil.T("Companion'a bağlanılamadı (açık mı? adres: ", "Could not reach Companion (running? address: ", "Companion nicht erreichbar (läuft es? Adresse: ") + temel + ")";
                        lock (kilit) bekle = DateTime.Now.AddSeconds(10);
                        return;
                    }
                    if (s == 404) eksik.Add(kv.Key);
                    lock (kilit) son[kv.Key] = kv.Value;   // eksik değişkeni her yarım dakikada bir yeniden dener
                }
                Bagli = true;
                Durum = eksik.Count == 0 ? Dil.T("Companion'a bağlı", "Connected to Companion", "Mit Companion verbunden")
                    : Dil.T("Companion'da şu değişkenler yok: ", "Missing in Companion: ", "In Companion fehlen: ") + string.Join(", ", eksik);
            }
            finally { lock (kilit) calisiyor = false; }
        }

        // 200 → 200; değişken / adres yok → 404; bağlantı yok → -1
        static int Yaz(string temel, string ad, string deger)
        {
            temel = temel.TrimEnd('/');
            int kod = Istek("POST", temel + "/api/custom-variable/" + Uri.EscapeDataString(ad) + "/value?value=" + Uri.EscapeDataString(deger));
            if (kod == 404 || kod == 405) { int eski = Istek("GET", temel + "/set/custom-variable/" + Uri.EscapeDataString(ad) + "?value=" + Uri.EscapeDataString(deger)); if (eski >= 200 && eski < 300) return 200; }
            return kod >= 200 && kod < 300 ? 200 : kod;
        }

        static int Istek(string yontem, string url)
        {
            try
            {
                var r = (HttpWebRequest)WebRequest.Create(url);
                r.Method = yontem; r.Proxy = null; r.Timeout = 1500; r.ReadWriteTimeout = 1500; r.KeepAlive = false;
                if (yontem == "POST") { r.ContentType = "text/plain"; r.ContentLength = 0; }
                using (var c = (HttpWebResponse)r.GetResponse()) return (int)c.StatusCode;
            }
            catch (WebException ex)
            {
                var c = ex.Response as HttpWebResponse;
                return c != null ? (int)c.StatusCode : -1;
            }
            catch { return -1; }
        }
    }

    // ================= Kayan yazıya dış kaynaklar (RSS, TCMB döviz kurları) =================
    // Arka planda 10 dakikada bir okunur; okunanlar kayan yazının sonuna eklenir.
    static class Kaynak
    {
        static readonly object kilit = new object();
        static readonly AutoResetEvent uyan = new AutoResetEvent(false);
        static Thread is_;
        static bool rssAcik, dovizAcik; static string rssAdres = "";
        static List<string> rssOgeler = new List<string>(); static string dovizMetin = "";
        public static volatile int Surum;
        public static string Durum = "";

        public static void Ayarla(bool rss, string adres, bool doviz)
        {
            lock (kilit)
            {
                bool degisti = rss != rssAcik || (adres ?? "") != rssAdres || doviz != dovizAcik;
                rssAcik = rss; rssAdres = adres ?? ""; dovizAcik = doviz;
                if (!degisti && is_ != null) return;
                if (!rssAcik) rssOgeler = new List<string>();
                if (!dovizAcik) dovizMetin = "";
                if (!rssAcik && !dovizAcik) Durum = "";
            }
            Surum++;
            if (is_ == null && (rss || doviz)) { is_ = new Thread(Dongu) { IsBackground = true }; is_.Start(); }
            else uyan.Set();
        }

        // Kayan yazıya eklenecekler (ayar kapalıysa boş)
        public static List<string> Ogeler(Ayar a)
        {
            var l = new List<string>();
            lock (kilit)
            {
                if (a.KaynakDoviz && dovizMetin != "") l.Add(dovizMetin);
                if (a.KaynakRss) l.AddRange(rssOgeler);
            }
            return l;
        }

        // v3.1 boş yer kutusu: [başlık, satır, satır…]; döviz ya da RSS seçili değilse boş
        public static List<string> Kutu(Ayar a)
        {
            var l = new List<string>();
            lock (kilit)
            {
                if (a.BosYer == 1 && dovizMetin != "")
                {
                    int i = dovizMetin.IndexOf(": ");
                    l.Add(i > 0 ? dovizMetin.Substring(0, i) : "");
                    l.AddRange((i > 0 ? dovizMetin.Substring(i + 2) : dovizMetin).Split(new[] { "  •  " }, StringSplitOptions.RemoveEmptyEntries));
                }
                else if (a.BosYer == 2 && rssOgeler.Count > 0) { l.Add(Dil.T("HABERLER", "NEWS", "NACHRICHTEN")); l.AddRange(rssOgeler); }
            }
            return l;
        }

        static void Dongu()
        {
            while (true)
            {
                bool r, d; string adres;
                lock (kilit) { r = rssAcik; d = dovizAcik; adres = rssAdres; }
                var notlar = new List<string>();
                List<string> yeniRss = null; string yeniDoviz = null;
                if (r && adres != "")
                    try { yeniRss = RssOku(Indir(adres)); notlar.Add("RSS: " + yeniRss.Count + Dil.T(" başlık", " headlines", " Schlagzeilen")); }
                    catch (Exception ex) { notlar.Add("RSS: " + Dil.T("okunamadı", "failed", "Fehler") + " (" + ex.Message + ")"); }
                if (d)
                    try { yeniDoviz = DovizMetni(Indir("https://www.tcmb.gov.tr/kurlar/today.xml")); notlar.Add(Dil.T("Döviz: güncel", "Rates: up to date", "Kurse: aktuell")); }
                    catch (Exception ex) { notlar.Add(Dil.T("Döviz: okunamadı", "Rates: failed", "Kurse: Fehler") + " (" + ex.Message + ")"); }
                lock (kilit)
                {
                    if (yeniRss != null && rssAcik) rssOgeler = yeniRss;
                    if (yeniDoviz != null && dovizAcik) dovizMetin = yeniDoviz;
                    Durum = notlar.Count == 0 ? "" : DateTime.Now.ToString("HH:mm") + "  ·  " + string.Join("  ·  ", notlar);
                }
                Surum++;
                uyan.WaitOne(TimeSpan.FromMinutes(10));
            }
        }

        static string Indir(string adres)
        {
            if (!adres.StartsWith("http", StringComparison.OrdinalIgnoreCase)) adres = "https://" + adres;
            var r = Guncelleme.Istek(adres, 15000);
            using (var c = r.GetResponse())
            using (var m = new MemoryStream())
            {
                c.GetResponseStream().CopyTo(m);
                var b = m.ToArray();
                string t = Encoding.UTF8.GetString(b);
                var e = Regex.Match(t, "^\\s*<\\?xml[^>]*encoding=[\"']([^\"']+)", RegexOptions.IgnoreCase);
                if (e.Success && !e.Groups[1].Value.Equals("utf-8", StringComparison.OrdinalIgnoreCase))
                    try { t = Encoding.GetEncoding(e.Groups[1].Value).GetString(b); } catch { }
                return t;
            }
        }

        static string Temiz(string s)
        {
            s = Regex.Replace(s ?? "", "<!\\[CDATA\\[(.*?)\\]\\]>", "$1", RegexOptions.Singleline);
            s = Regex.Replace(s, "<[^>]+>", " ");
            s = WebUtility.HtmlDecode(WebUtility.HtmlDecode(s));
            return Regex.Replace(s, "\\s+", " ").Trim();
        }

        // RSS 2.0 <item><title> ya da Atom <entry><title>; en fazla 10 başlık
        public static List<string> RssOku(string xml)
        {
            var l = new List<string>();
            foreach (Match m in Regex.Matches(xml, "<(item|entry)[\\s>].*?</\\1>", RegexOptions.Singleline | RegexOptions.IgnoreCase))
            {
                var t = Regex.Match(m.Value, "<title[^>]*>(.*?)</title>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
                string b = t.Success ? Temiz(t.Groups[1].Value) : "";
                if (b != "" && !l.Contains(b)) l.Add(b);
                if (l.Count >= 10) break;
            }
            return l;
        }

        // TCMB today.xml: USD, EUR, GBP döviz satış ve EUR/USD paritesi
        public static string DovizMetni(string xml)
        {
            Func<string, double> kur = kod =>
            {
                var m = Regex.Match(xml, "<Currency[^>]*CurrencyCode=\"" + kod + "\"[^>]*>.*?<ForexSelling>([0-9.]+)</ForexSelling>", RegexOptions.Singleline);
                double v; return m.Success && double.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v) ? v : 0;
            };
            double usd = kur("USD"), eur = kur("EUR"), gbp = kur("GBP");
            if (usd <= 0 || eur <= 0) throw new Exception(Dil.T("kur bulunamadı", "no rates", "keine Kurse"));
            var c = Dil.K == 1 ? System.Globalization.CultureInfo.InvariantCulture : new System.Globalization.CultureInfo("tr-TR");
            var p = new List<string> { "USD " + usd.ToString("N2", c), "EUR " + eur.ToString("N2", c) };
            if (gbp > 0) p.Add("GBP " + gbp.ToString("N2", c));
            p.Add("EUR/USD " + (eur / usd).ToString("N4", c));
            return Dil.T("Döviz (TCMB, TL): ", "FX (CBRT, TRY): ", "Devisen (TCMB, TRY): ") + string.Join("  •  ", p);
        }
    }

    // v8.0: Windows açılınca başlat (yalnız bu kullanıcı, HKCU Run)
    static class WindowsBaslat
    {
        const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run", Onayli = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
        internal static string Ad = "Technoscope vMix Panel";
        public const string Arg = "--acilis";   // programı Windows'un açtığını belli eder
        static string Kayitli()
        {
            using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Run)) return k == null ? null : k.GetValue(Ad) as string;
        }
        public static bool Acik { get { try { return Kayitli() != null; } catch { return false; } } }
        // Kayıttaki satırdan exe yolu: "C:\...\program.exe" --acilis
        internal static string Yol(string v) { v = v.Trim(); int i = v.StartsWith("\"") ? v.IndexOf('"', 1) : -1; return i > 0 ? v.Substring(1, i - 1) : v; }
        public static void Ayarla(bool ac)
        {
            using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Run))
                if (ac) k.SetValue(Ad, "\"" + Application.ExecutablePath + "\" " + Arg); else k.DeleteValue(Ad, false);
            // Görev Yöneticisi'nden kapatılmışsa işaret yeniden açar
            if (ac) using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Onayli, true)) if (k != null) k.DeleteValue(Ad, false);
        }
        // Güncelleme exe'nin adını değiştirir: kayıt eski ya da artık olmayan dosyayı gösteriyorsa bu exe'ye çevrilir
        public static void Duzelt(string eski)
        {
            try
            {
                var v = Kayitli(); if (v == null) return;
                var yol = Yol(v);
                if (!File.Exists(yol) || eski != null && string.Equals(yol, eski, StringComparison.OrdinalIgnoreCase)) Ayarla(true);
            }
            catch { }
        }
    }

    static class Guncelleme
    {
        const string Repo = "Technoscope-Tv/Technoscope-Tv-vmix-panel";
        static readonly object kilit = new object();
        static bool soruldu, indiriliyor;
        static string yeniSurum, zipAdres, sayfaAdres;
        static Action bulundu;

        internal static bool TestModu()
        {
            foreach (var a in Environment.GetCommandLineArgs()) if (a == "--selftest" || a == "--ekran") return true;
            return false;
        }

        // Yeni sürüm açılınca eskisini siler (eski program kapanana kadar birkaç saniye dener)
        public static void EskiyiSil()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "--eskisini-sil");
            if (!TestModu()) WindowsBaslat.Duzelt(i >= 0 && i + 1 < args.Length ? args[i + 1] : null);
            if (i < 0 || i + 1 >= args.Length) return;
            string eski = args[i + 1];
            if (string.Equals(Path.GetFullPath(eski), Path.GetFullPath(Application.ExecutablePath), StringComparison.OrdinalIgnoreCase)) return;
            new Thread(() =>
            {
                KisayollariDuzelt(eski, Application.ExecutablePath);
                try { KisayoluAdlandir(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)); } catch { }
                for (int k = 0; k < 60; k++)
                {
                    try { if (!File.Exists(eski)) return; File.Delete(eski); return; }
                    catch { Thread.Sleep(500); }
                }
            }) { IsBackground = true }.Start();
        }

        // v3.15: güncellemeden sonra masaüstündeki kısayollar yeni exe'yi göstersin.
        // Hedefi eski exe olan ya da aynı klasörde artık olmayan eski bir sürümü (Technoscope_vMix_Panel_vX.Y.exe) gösteren kısayollar çevrilir.
        static void KisayollariDuzelt(string eski, string yeni)
        {
            try
            {
                var t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null) return;
                string yeniTam = Path.GetFullPath(yeni), eskiTam = Path.GetFullPath(eski), klasor = Path.GetDirectoryName(yeniTam);
                Func<string, string> kok = ad => Regex.Replace(Path.GetFileNameWithoutExtension(ad), @"_v\d+(\.\d+)*(_yeni)?$", "", RegexOptions.IgnoreCase);
                string urun = kok(yeniTam);
                Func<string, bool> eskiMi = h =>
                {
                    if (string.IsNullOrEmpty(h)) return false;
                    string tam = Path.GetFullPath(h);
                    if (string.Equals(tam, yeniTam, StringComparison.OrdinalIgnoreCase)) return false;
                    if (string.Equals(tam, eskiTam, StringComparison.OrdinalIgnoreCase)) return true;
                    return string.Equals(Path.GetDirectoryName(tam), klasor, StringComparison.OrdinalIgnoreCase)
                        && tam.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && urun != "" && string.Equals(kok(tam), urun, StringComparison.OrdinalIgnoreCase) && !File.Exists(tam);
                };
                object kabuk = Activator.CreateInstance(t);
                try
                {
                    foreach (var d in new[] { Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory) })
                    {
                        if (string.IsNullOrEmpty(d) || !Directory.Exists(d)) continue;
                        foreach (var dosya in Directory.GetFiles(d, "*.lnk"))
                        {
                            object k = null;
                            try
                            {
                                k = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, kabuk, new object[] { dosya });
                                var kt = k.GetType();
                                string hedef = kt.InvokeMember("TargetPath", BindingFlags.GetProperty, null, k, null) as string;
                                if (!eskiMi(hedef)) continue;
                                kt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, k, new object[] { yeniTam });
                                kt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, k, new object[] { klasor });
                                string ikon = kt.InvokeMember("IconLocation", BindingFlags.GetProperty, null, k, null) as string ?? "";
                                int virgul = ikon.LastIndexOf(',');
                                string ikonDosya = virgul >= 0 ? ikon.Substring(0, virgul) : ikon;
                                if (ikonDosya.Trim() == "" || eskiMi(ikonDosya.Trim()))
                                    kt.InvokeMember("IconLocation", BindingFlags.SetProperty, null, k, new object[] { yeniTam + ",0" });
                                kt.InvokeMember("Save", BindingFlags.InvokeMethod, null, k, null);
                            }
                            catch { }   // ortak masaüstü yönetici izni ister; olmazsa geç
                            finally { if (k != null) try { Marshal.ReleaseComObject(k); } catch { } }
                        }
                    }
                }
                finally { try { Marshal.ReleaseComObject(kabuk); } catch { } }
            }
            catch { }
        }

        // v7.0: kısayolun adı yalnız "vMix Panel"; eski adlı kısayol yeni ada çevrilir, ikisi de varsa eskisi silinir
        internal static void KisayoluAdlandir(string klasor)
        {
            string eski = Path.Combine(klasor, "Technoscope vMix Panel.lnk"), yeni = Path.Combine(klasor, AnaForm.KisaAd + ".lnk");
            if (!File.Exists(eski)) return;
            if (File.Exists(yeni)) File.Delete(eski); else File.Move(eski, yeni);
        }

        // v3.16: masaüstünde "vMix Panel" adlı kısayol; varsa yeni exe'ye çevrilir (ikincisi açılmaz)
        public static string MasaustuKisayolu()
        {
            var t = Type.GetTypeFromProgID("WScript.Shell");
            if (t == null) throw new Exception("WScript.Shell");
            string exe = Path.GetFullPath(Application.ExecutablePath);
            string masaustu = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), yol = Path.Combine(masaustu, AnaForm.KisaAd + ".lnk");
            KisayoluAdlandir(masaustu);
            object kabuk = Activator.CreateInstance(t), k = null;
            try
            {
                k = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, kabuk, new object[] { yol });
                var kt = k.GetType();
                kt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, k, new object[] { exe });
                kt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, k, new object[] { Path.GetDirectoryName(exe) });
                kt.InvokeMember("IconLocation", BindingFlags.SetProperty, null, k, new object[] { exe + ",0" });
                kt.InvokeMember("Description", BindingFlags.SetProperty, null, k, new object[] { AnaForm.KisaAd });
                kt.InvokeMember("Save", BindingFlags.InvokeMethod, null, k, null);
            }
            finally
            {
                if (k != null) try { Marshal.ReleaseComObject(k); } catch { }
                try { Marshal.ReleaseComObject(kabuk); } catch { }
            }
            return yol;
        }

        // Başlıktaki "by Kamil Özgen · Technoscope" yazısının yerine bağlantıyı koyar
        public static void Bagla(Form f, Label by, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (TestModu() || by.Parent == null) return;
            var lnk = new LinkLabel
            {
                AutoSize = true, Location = by.Location, BackColor = by.BackColor, Font = new Font(by.Font, FontStyle.Bold),
                LinkColor = Color.FromArgb(255, 204, 51), ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Visible = false
            };
            by.Parent.Controls.Add(lnk);
            lnk.BringToFront();
            Action goster = () =>
            {
                if (lnk.IsDisposed || yeniSurum == null) return;
                lnk.Text = string.Format(Dil.T("Yeni sürüm v{0} hazır · Güncelle", "New version v{0} available · Update", "Neue Version v{0} verfügbar · Aktualisieren"), yeniSurum);
                lnk.Visible = true;
                by.Visible = false;
            };
            lnk.LinkClicked += (o, e) => Tikla(f, lnk, mesgul, baslik, mesgulYazi);
            if (yeniSurum != null) { goster(); return; }
            Action bul = () =>
            {
                try
                {
                    if (f.IsDisposed) return;
                    if (f.IsHandleCreated) f.BeginInvoke(goster);
                    else f.HandleCreated += (o, e) => f.BeginInvoke(goster);
                }
                catch { }
            };
            lock (kilit) bulundu += bul;
            f.FormClosed += (o, e) => { lock (kilit) bulundu -= bul; };
            if (soruldu) return;
            soruldu = true;
            new Thread(Sor) { IsBackground = true }.Start();
        }

        internal static HttpWebRequest Istek(string adres, int sure)
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
            var r = (HttpWebRequest)WebRequest.Create(adres);
            r.UserAgent = "Technoscope-Tools";
            r.Timeout = sure;
            r.ReadWriteTimeout = sure;
            return r;
        }

        static void Sor()
        {
            try { Bak(); }
            catch { } // İnternet yoksa sessizce geç
        }

        // true: yeni sürüm var; false: güncel; GitHub'a ulaşılamazsa hata fırlatır
        static bool Bak()
        {
            var r = Istek("https://api.github.com/repos/" + Repo + "/releases/latest", 8000);
            r.Accept = "application/vnd.github+json";
            string j;
            using (var y = r.GetResponse())
            using (var s = new StreamReader(y.GetResponseStream(), Encoding.UTF8)) j = s.ReadToEnd();
            var m = Regex.Match(j, "\"tag_name\"\\s*:\\s*\"v?(\\d+)\\.(\\d+)");
            if (!m.Success) throw new Exception("tag_name");
            int maj = int.Parse(m.Groups[1].Value), min = int.Parse(m.Groups[2].Value);
            var bu = Assembly.GetExecutingAssembly().GetName().Version;
            if (maj < bu.Major || (maj == bu.Major && min <= bu.Minor)) return false;
            var z = Regex.Match(j, "\"browser_download_url\"\\s*:\\s*\"([^\"]+\\.zip)\"");
            var h = Regex.Match(j, "\"html_url\"\\s*:\\s*\"([^\"]+/releases/tag/[^\"]+)\"");
            zipAdres = z.Success ? z.Groups[1].Value : null;
            sayfaAdres = h.Success ? h.Groups[1].Value : "https://github.com/" + Repo + "/releases/latest";
            yeniSurum = maj + "." + min;
            Action a;
            lock (kilit) a = bulundu;
            if (a != null) a();
            return true;
        }

        // v5.23: program açıkken elle denetleme (başlıktaki bağlantı)
        public static void Denetle(Form f, Control btn, string baslik)
        {
            if (indiriliyor || TestModu()) return;
            string yazi = btn.Text;
            btn.Enabled = false;
            btn.Text = Dil.T("Denetleniyor…", "Checking…", "Wird geprüft…");
            new Thread(() =>
            {
                bool yeni = false; string hata = null;
                try { yeni = Bak(); }
                catch (Exception ex) { hata = ex.Message; }
                try
                {
                    f.BeginInvoke((Action)(() =>
                    {
                        if (btn.IsDisposed) return;
                        btn.Text = yazi; btn.Enabled = true;
                        if (hata != null) MessageBox.Show(f, Dil.T("Güncelleme denetlenemedi:\n", "Could not check for updates:\n", "Die Update-Prüfung ist fehlgeschlagen:\n") + hata, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else if (!yeni) MessageBox.Show(f, Dil.T("Güncel sürümdesiniz: v", "You have the latest version: v", "Sie haben die neueste Version: v") + Assembly.GetExecutingAssembly().GetName().Version.ToString(2), baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else Tikla(f, btn, null, baslik, "");
                    }));
                }
                catch { }
            }) { IsBackground = true }.Start();
        }

        static void SayfayiAc()
        {
            try { Process.Start(new ProcessStartInfo(sayfaAdres ?? "https://github.com/" + Repo + "/releases/latest") { UseShellExecute = true }); } catch { }
        }

        static bool Yazilabilir(string klasor)
        {
            try
            {
                string t = Path.Combine(klasor, ".technoscope-yazma-testi");
                File.WriteAllText(t, "x");
                File.Delete(t);
                return true;
            }
            catch { return false; }
        }

        static void Tikla(Form f, Control lnk, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            if (indiriliyor) return;
            if (mesgul != null && mesgul()) { MessageBox.Show(f, mesgulYazi, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            string exe = Application.ExecutablePath, klasor = Path.GetDirectoryName(exe);
            if (zipAdres == null || !Yazilabilir(klasor))
            {
                MessageBox.Show(f, Dil.T("Program bu klasöre yeni sürümü yazamıyor. Sürüm sayfası tarayıcıda açılacak; yeni zip dosyasını oradan indirin.",
                                         "The program cannot write the new version to this folder. The release page will open in your browser; download the new zip there.",
                                         "Das Programm kann die neue Version nicht in diesen Ordner schreiben. Die Release-Seite wird im Browser geöffnet; dort die neue Zip-Datei herunterladen."),
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                SayfayiAc();
                return;
            }
            if (MessageBox.Show(f, string.Format(Dil.T("{0} v{1} indirilip bu klasöre konsun mu?\n\nProgram kapanır, yeni sürüm açılır ve eski exe silinir. Ayarlarınız korunur.",
                                                       "Download {0} v{1} into this folder?\n\nThe program closes, the new version opens and the old exe is deleted. Your settings are kept.",
                                                       "{0} v{1} herunterladen und in diesen Ordner legen?\n\nDas Programm schließt sich, die neue Version startet und die alte exe wird gelöscht. Ihre Einstellungen bleiben erhalten."), baslik, yeniSurum),
                    baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            indiriliyor = true;
            string eskiYazi = lnk.Text;
            lnk.Text = Dil.T("Yeni sürüm indiriliyor…", "Downloading new version…", "Neue Version wird geladen…");
            lnk.Enabled = false;
            new Thread(() =>
            {
                string yeniExe = null, hata = null;
                try
                {
                    var ms = new MemoryStream();
                    using (var y = Istek(zipAdres, 30000).GetResponse())
                    using (var s = y.GetResponseStream()) s.CopyTo(ms);
                    ms.Position = 0;
                    using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
                    {
                        var g = zip.Entries.FirstOrDefault(e => e.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase));
                        if (g == null) throw new Exception(Dil.T("Zip dosyasında program bulunamadı.", "No program found in the zip file.", "Kein Programm in der Zip-Datei gefunden."));
                        string hedef = Path.Combine(klasor, g.Name);
                        if (string.Equals(hedef, exe, StringComparison.OrdinalIgnoreCase))
                            hedef = Path.Combine(klasor, Path.GetFileNameWithoutExtension(g.Name) + "_yeni.exe");
                        string gecici = hedef + ".indiriliyor";
                        using (var es = g.Open())
                        using (var fs = File.Create(gecici)) es.CopyTo(fs);
                        if (File.Exists(hedef)) File.Delete(hedef);
                        File.Move(gecici, hedef);
                        yeniExe = hedef;
                    }
                }
                catch (Exception ex) { hata = ex.Message; }
                try { f.BeginInvoke((Action)(() => Bitti(f, lnk, eskiYazi, yeniExe, hata, exe, mesgul, baslik, mesgulYazi))); } catch { }
            }) { IsBackground = true }.Start();
        }

        static void Bitti(Form f, Control lnk, string eskiYazi, string yeniExe, string hata, string exe, Func<bool> mesgul, string baslik, string mesgulYazi)
        {
            indiriliyor = false;
            if (!lnk.IsDisposed) { lnk.Text = eskiYazi; lnk.Enabled = true; }
            if (yeniExe == null)
            {
                if (MessageBox.Show(f, Dil.T("Yeni sürüm indirilemedi:\n", "The new version could not be downloaded:\n", "Die neue Version konnte nicht geladen werden:\n") + hata +
                        Dil.T("\n\nSürüm sayfası tarayıcıda açılsın mı?", "\n\nOpen the release page in the browser?", "\n\nRelease-Seite im Browser öffnen?"),
                        baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) SayfayiAc();
                return;
            }
            if (mesgul != null && mesgul())
            {
                MessageBox.Show(f, mesgulYazi + "\n\n" + Dil.T("Yeni sürüm indirildi: ", "The new version was downloaded: ", "Die neue Version wurde geladen: ") + yeniExe,
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try { Process.Start(new ProcessStartInfo(yeniExe, "--eskisini-sil \"" + exe + "\"") { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(yeniExe) }); }
            catch (Exception ex)
            {
                MessageBox.Show(f, Dil.T("Yeni sürüm açılamadı:\n", "The new version could not be started:\n", "Die neue Version konnte nicht gestartet werden:\n") + ex.Message + "\n\n" + yeniExe,
                    baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Application.Exit();
        }
    }

    static class Program
    {
        public static bool Yeniden;
        public static Point? SonKonum;
        public static int SonSekme, SonAlt = -1;
        public static bool TusAcik;   // dil / tema değişirken tuş penceresi açıktı
        public static bool Acilista;  // Windows açılışında saatin yanında başlanacak
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--selftest") return KendiniSina(args.Length > 1 ? args[1] : "selftest.txt");
            if (args.Length > 0 && args[0] == "--ekran") return EkranGoruntusu(args);
            // v9.0: program ikinci kez açılmaz; açık olan pencere öne gelir
            if (!AnaForm.IlkKopya(args)) return 0;
            Dil.Yukle(AnaForm.AyarDosyasi);
            try { if (Environment.OSVersion.Version.Major >= 6) SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Tema.Yukle(AnaForm.AyarDosyasi);
            Acilista = Tema.AcilisTepsi && Array.IndexOf(args, WindowsBaslat.Arg) >= 0;
            Guncelleme.EskiyiSil();
            // Beklenmeyen hata: sessizce kapanmak yerine ne olduğunu göster
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (o, e) => HataGoster(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (o, e) => HataGoster(e.ExceptionObject as Exception);
            try { do { Yeniden = false; Application.Run(new AnaForm()); } while (Yeniden); }
            catch (Exception ex) { HataGoster(ex); return 1; }
            return 0;
        }

        static void HataGoster(Exception ex)
        {
            string metin = ex == null ? "?" : ex.ToString();
            try { File.WriteAllText(Path.Combine(Path.GetDirectoryName(AnaForm.AyarDosyasi), "VmixKonukPaneli-hata.txt"), DateTime.Now + "\r\n" + metin, Encoding.UTF8); } catch { }
            try { Clipboard.SetText(metin); } catch { }
            MessageBox.Show(Dil.T("Beklenmeyen bir hata oldu. Hata metni panoya kopyalandı; lütfen bize gönderin.\r\n\r\n", "An unexpected error occurred. The error text was copied to the clipboard; please send it to us.\r\n\r\n", "Ein unerwarteter Fehler ist aufgetreten. Der Fehlertext wurde in die Zwischenablage kopiert; bitte senden Sie ihn uns.\r\n\r\n") + metin,
                AnaForm.Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Derleme sırasında çalışan otomatik test
        static int KendiniSina(string dosya)
        {
            var sb = new StringBuilder(); bool ok = true;
            Action<bool, string> kontrol = (sart, ad) => { sb.AppendLine((sart ? "OK   " : "HATA ") + ad); if (!sart) ok = false; };
            string tmp = Path.Combine(Path.GetTempPath(), "technoscope-vmix-test-" + Guid.NewGuid().ToString("N").Substring(0, 8));
            try
            {
                Dil.K = 0;
                kontrol(AnaForm.TepsiyeGider(CloseReason.UserClosing, true, false, false) && !AnaForm.TepsiyeGider(CloseReason.UserClosing, false, false, false)
                    && !AnaForm.TepsiyeGider(CloseReason.ApplicationExitCall, true, false, false) && !AnaForm.TepsiyeGider(CloseReason.UserClosing, true, true, false)
                    && !AnaForm.TepsiyeGider(CloseReason.UserClosing, true, false, true), "Çarpı yalnız seçiliyken saatin yanına küçültür");
                var eskiAd = WindowsBaslat.Ad; WindowsBaslat.Ad = "Technoscope vMix Panel (test)";
                WindowsBaslat.Ayarla(true); bool acik = WindowsBaslat.Acik; WindowsBaslat.Ayarla(false);
                kontrol(acik && !WindowsBaslat.Acik && WindowsBaslat.Yol("\"C:\\a b\\x.exe\" --acilis") == "C:\\a b\\x.exe", "Windows ile başlat açılıp kapanır");
                WindowsBaslat.Ad = eskiAd;
                var tekAd = "TechnoscopeVmixPanel.Sinama." + Guid.NewGuid().ToString("N");
                kontrol(AnaForm.TekKopyaAl(tekAd) && !AnaForm.TekKopyaAl(tekAd), "İkinci kopya anlaşılır");
                kontrol(Cikti.Js("a\"b\\c\nd</script>") == "\"a\\\"b\\\\c\\nd\\u003c/script>\"", "JS dizesi kaçışları");
                kontrol(Cikti.Js("ÇĞİÖŞÜ çğıöşü ß ä") == "\"ÇĞİÖŞÜ çğıöşü ß ä\"", "Türkçe / Almanca karakterler korunur");
                kontrol(Cikti.Hex("0b1a34", "#000000") == "#0B1A34" && Cikti.Hex("#fa0", "#000000") == "#FFAA00" && Cikti.Hex("mavi", "#123456") == "#123456", "Renk kodu okuma");

                // Yerleşimler: her konuk sayısı için seçenek var, toplamlar doğru, pencereler sahnede ve üst üste binmiyor
                bool yer = true; string yerHata = "";
                for (int n = 1; n <= Ayar.EnFazla; n++)
                    foreach (var s in Yerlesim.Secenekler(n))
                        for (int o = 0; o <= 3; o++)
                        {
                            var p = Yerlesim.Hesapla(s, o % 2, o >= 2);
                            if (p.Any(w => w.Icerde != (o >= 2) || (w.Icerde && w.Kg != 0))) { yer = false; yerHata = n + ":" + Yerlesim.Metin(s) + " içeride"; }
                            if (s.Sum() != n || p.Count != n) { yer = false; yerHata = n + ":" + Yerlesim.Metin(s); }
                            foreach (var w in p)
                                if (w.X < 47.9 || w.Y < 85.9 || w.X + w.W > 1872.1 || w.Y + w.H + w.Kg + w.Kh > 911.1 || w.W < 100 || w.H < 50) { yer = false; yerHata = n + ":" + Yerlesim.Metin(s) + "/" + o; }
                            for (int i = 0; i < p.Count; i++)
                                for (int j = i + 1; j < p.Count; j++)
                                {
                                    var A1 = new RectangleF((float)p[i].X, (float)p[i].Y, (float)p[i].W, (float)(p[i].H + p[i].Kg + p[i].Kh));
                                    var A2 = new RectangleF((float)p[j].X, (float)p[j].Y, (float)p[j].W, (float)(p[j].H + p[j].Kg + p[j].Kh));
                                    A1.Inflate(-1, -1);
                                    if (A1.IntersectsWith(A2)) { yer = false; yerHata = n + ":" + Yerlesim.Metin(s) + " üst üste"; }
                                }
                        }
                kontrol(yer && Yerlesim.Secenekler(5).Count >= 2 && Yerlesim.Secenekler(9).Count == 1 && Ayar.EnFazla == 6, "Yerleşimler 1–6 konuk" + (yer ? "" : " (" + yerHata + ")"));
                kontrol(Yerlesim.Metin(Yerlesim.Gecerli("4,4", 5)) == "5" && Yerlesim.Metin(Yerlesim.Gecerli("2,3", 5)) == "2,3", "Uymayan yerleşim düzeltilir");
                // ---- İsimlik yeri ----
                kontrol(!Yerlesim.Icerde(0, 9) && Yerlesim.Icerde(1, 1) && !Yerlesim.Icerde(2, 4) && Yerlesim.Icerde(2, 5), "İsimlik yeri: otomatik 5+ konukta içeride");
                var alt3 = Yerlesim.Hesapla(new[] { 3 }, 0, false)[0]; var ic3 = Yerlesim.Hesapla(new[] { 3 }, 0, true)[0];
                kontrol(Math.Abs(ic3.Y + ic3.H + ic3.Kh - (alt3.Y + alt3.H + alt3.Kg + alt3.Kh)) < 0.02 && ic3.H > alt3.H && ic3.Kg == 0 && Math.Abs(alt3.W - 589.33) < 0.02 && Math.Abs(alt3.H - 727) < 0.02, "1–3 konuk alanı doldurur; içeride kamera isimliğin üstünde biter");
                bool hep169 = true, sec = Yerlesim.Secenekler(3).Count == 1 && Yerlesim.Secenekler(4).Count == 1 && Yerlesim.Secenekler(6).Count == 1 && Yerlesim.Secenekler(6).All(x => x.Length == 2);
                for (int n = 1; n <= Ayar.EnFazla; n++) foreach (var sx in Yerlesim.Secenekler(n).Where(x => x.Length > 1)) foreach (var w in Yerlesim.Hesapla(sx, 0, false)) if (Math.Abs(w.W / w.H - 16.0 / 9) > 0.01) hep169 = false;
                kontrol(hep169 && sec && Yerlesim.Metin(Yerlesim.Gecerli("2,1", 3)) == "3" && Yerlesim.Metin(Yerlesim.Gecerli("2,2", 4)) == "4" && Math.Abs(Yerlesim.Hesapla(new[] { 5 }, 1, false)[0].H - 727) < 0.02 && Yerlesim.Metin(Yerlesim.Gecerli("2,2,2", 6)) == "3,3", "Bütün pencereler 16:9, yayvan düzenler yok");
                var ic169 = Yerlesim.Hesapla(new[] { 3, 2 }, 1, true);
                kontrol(ic169.All(w => Math.Abs(w.W / w.H - 16.0 / 9) < 0.01), "İçeride 16:9 pencereler");
                // ---- DSF: 3 düzen × 1–5 konuk; hepsi 16:9, sahnede, üst üste binmez, videoyla çakışmaz (tam ekran hariç) ----
                bool dsfOk = true; string dsfHata = "";
                for (int dz = 0; dz < 3; dz++)
                    for (int dn = 1; dn <= Dsf.EnFazla; dn++)
                    {
                        Pencere dv; Pencere? dbp; var dl = Dsf.Hesapla(dn, dz, out dv, out dbp);
                        if ((dbp != null) != (dn == 5)) { dsfOk = false; dsfHata = dn + " boş yer"; }
                        if (dbp != null) { var db = dbp.Value; var rb = new RectangleF((float)db.X, (float)db.Y, (float)db.W, (float)db.H); rb.Inflate(-1, -1); if (dl.Any(w => rb.IntersectsWith(new RectangleF((float)w.X, (float)w.Y, (float)w.W, (float)(w.H + w.Kg + w.Kh)))) || rb.IntersectsWith(new RectangleF((float)dv.X, (float)dv.Y, (float)dv.W, (float)dv.H))) { dsfOk = false; dsfHata = dn + " boş yer çakışıyor"; } }
                        if (dl.Count != dn || Math.Abs(dv.W / dv.H - 16.0 / 9) > 0.01) { dsfOk = false; dsfHata = dz + "/" + dn + " sayı/video"; }
                        var kutular = dl.Select(w => new RectangleF((float)w.X, (float)w.Y, (float)w.W, (float)(w.H + w.Kg + w.Kh))).ToList();
                        foreach (var w in dl)
                            if (w.W < 100 || w.H < 100 || w.X < 47.9 || w.Y < 85.9 || w.X + w.W > 1872.1 || w.Y + w.H + w.Kg + w.Kh > 911.1) { dsfOk = false; dsfHata = dz + "/" + dn + " pencere"; }
                        for (int i = 0; i < kutular.Count; i++)
                        {
                            var r1 = kutular[i]; r1.Inflate(-1, -1);
                            if (r1.IntersectsWith(new RectangleF((float)dv.X, (float)dv.Y, (float)dv.W, (float)dv.H))) { dsfOk = false; dsfHata = dz + "/" + dn + " video"; }
                            for (int j = i + 1; j < kutular.Count; j++) if (r1.IntersectsWith(kutular[j])) { dsfOk = false; dsfHata = dz + "/" + dn + " üst üste"; }
                        }
                    }
                var dsfA = new Ayar { Sayi = 6, DsfDuzen = 1 };
                string dsfJs = Cikti.AyarlarJs(dsfA, null);
                kontrol(dsfOk && dsfJs.Contains("\"dsf\": { \"duzen\": \"orta\", \"bos\": null") && Regex.Matches(dsfJs.Substring(0, dsfJs.IndexOf("\"konuklarSabit\"")), "\"kh\": 54").Count == 6 && Cikti.Sablon().Contains("[?&](video|dsf)"), "Konuklar + Video düzenleri ve çıkışı (&video)" + (dsfOk ? "" : " (" + dsfHata + ")"));
                // v3.1: video ortada; 4: 2 + 2, 5: 3 + 2 + boş yer (sağ altta), 6: 3 + 3; sütunlar videoyla hizalı
                bool ortaOk = true;
                foreach (int on in new[] { 4, 5, 6 })
                {
                    Pencere ov; Pencere? ob; var ol = Dsf.Hesapla(on, 0, out ov, out ob);
                    int sol = ol.Count(w => w.X + w.W <= ov.X + 0.01), sag = ol.Count(w => w.X >= ov.X + ov.W - 0.01), sira = on == 4 ? 2 : 3;
                    var son = ol[sira - 1];
                    if (sol != sira || sag != on - sira || Math.Abs(ol[0].Y - ov.Y) > 0.05 || Math.Abs(son.Y + son.H + son.Kg + son.Kh - (ov.Y + ov.H)) > 0.05) ortaOk = false;
                    if (on == 5 && (ob == null || Math.Abs(ob.Value.Y + ob.Value.H - (ov.Y + ov.H)) > 0.05 || ob.Value.X < ov.X + ov.W)) ortaOk = false;
                }
                var bj = Cikti.AyarlarJs(new Ayar { Sayi = 5, BosYer = 1 }, null);
                kontrol(ortaOk && bj.Contains("\"bosYer\": { \"tur\": \"doviz\"") && bj.Contains("\"duzen\": \"orta\", \"bos\": { \"x\"") && Cikti.Sablon().Contains("id=\"bosKutu\"") && !Cikti.Sablon().Contains("kjSigdir") && Cikti.Sablon().Contains("0.31 * var(--name-scale));"), "Video ortada: 2+2, 3+2+boş yer, 3+3; boş yer içeriği; isim boyutu yalnızca ayardan");
                {
                    Pencere kv; Pencere? kbz; var kaz = new Ayar();
                    var kpl = Dsf.Hesapla(kaz, 6, out kv, out kbz);
                    var km = VmixApi.KatmanKomutlari(kpl, kv, 2, kaz.Kamera);
                    var kn = VmixApi.KatmanKomutlari(Yerlesim.Sabit(kaz, 3), null, 1, kaz.Kamera);
                    kontrol(km.Count == 21 && km[18][0] == "SetLayer" && km[18][1] == "7,7" && km[19][0] == "SetLayer7Rectangle" && km[20][0] == "SetLayer7Crop" && !km[20][1].Contains(";") && km[2][1].Split(',').Length == 4 && kn.Count == 9 && kn[6][1] == "3,3", "vMix'e ekle: kamera katmanları (giriş i → Layer i, video n+1)");
                    kontrol(VmixApi.KatmanKomutlari(kpl, kv, 2, kaz.Kamera, false).Count == 14 && !VmixApi.KatmanKomutlari(kpl, kv, 2, kaz.Kamera, false).Any(x => x[0] == "SetLayer"), "Biçim değişince: yalnızca yer / boyut / kırpma");
                }
                string vpr;
                var vg = VmixApi.Coz("<vmix><version>27</version><inputs><input key=\"aa-1\" number=\"1\" type=\"Capture\" title=\"Kamera 1\" shortTitle=\"K1\">Kamera 1</input><input key=\"bb-2\" number=\"2\" type=\"Browser\" title=\"Panel &amp; video\">x</input></inputs><overlays/><active>2</active></vmix>", out vpr);
                kontrol(vg.Count == 2 && vg[1].Ad == "Panel & video" && vg[0].No == 1 && vpr == "bb-2" && VmixApi.Kok("") == "http://127.0.0.1:8088/api/" && VmixApi.Kok("192.168.1.5") == "http://192.168.1.5:8088/api/" && VmixApi.Kok("http://10.0.0.2:8090/") == "http://10.0.0.2:8090/api/", "vMix API: giriş listesi, programdaki giriş, adres");
                var ia = new Ayar { Sayi = 5, Duzen = "3,2", IsimlikYeri = 2 };
                string ijs = Cikti.AyarlarJs(ia, null);
                ia.IsimlikYeri = 0;
                kontrol(ijs.Contains("\"isimlikYeri\": \"icerde\"") && ijs.Contains("\"kg\": 0 }") && Cikti.AyarlarJs(ia, null).Contains("\"isimlikYeri\": \"alt\"") && Cikti.AyarlarJs(ia, null).Contains("\"kg\": 8 }"), "İsimlik yeri şablona gider");
                ia.IsimlikYeri = 1;
                var ipk = Yerlesim.Hesapla(ia)[0];
                var iv = Cikti.Katman(ipk, 2, 1920, 1080);
                kontrol(Math.Abs(iv.Y + iv.CY2 * iv.Zoom - (ipk.Y + ipk.H) * 2) < 1.5 && Cikti.Konumlar(ia).Contains("Y " + Cikti.Sayi(ipk.Y * 2)), "İçeride: vMix Crop değerleri yeni pencereye göre");

                var a = new Ayar();
                a.K[0].Ad = "Ayşe Demir"; a.K[0].Unvan = "Ses \"Mühendisi\"";
                a.K[1].Ad = "MEHMET KAYA"; a.K[1].Goster = false;
                a.K[2].Ad = "KAMİL ÖZGEN"; a.K[2].Unvan = "Senior Broadcast Engineer";
                a.Baslik = "YAYIN TEKNOLOJİLERİ"; a.Kayan = "ABONE OLUN • @TECHNOSCOPE_TV"; a.KayanSure = 40;
                a.Yer = "Bad Kreuznach"; a.YerGoster = true; a.Cozunurluk = 1; a.Logo = 1;
                a.Renk[3] = "#3b0a2a"; a.IsimFont = "Montserrat"; a.IsimBoyutu = 120; a.UnvanBoyutu = 140;
                var js = Cikti.AyarlarJs(a, null);
                kontrol(js.Contains("window.VMIX_CONFIG = {") && js.TrimEnd().EndsWith("};"), "ayarlar.js biçimi");
                kontrol(js.Contains("{ \"isim\": \"Ayşe Demir\", \"unvan\": \"Ses \\\"Mühendisi\\\"\", \"goster\": true },"), "Konuk 1 yazıldı (küçük harf korunur)");
                kontrol(js.Contains("{ \"isim\": \"MEHMET KAYA\", \"unvan\": \"\", \"goster\": false },"), "Konuk 2 gizli");
                kontrol(Regex.Matches(js.Substring(0, js.IndexOf("\"konuklarSabit\"")), "\\{ \"isim\": ").Count == 3 && Regex.Matches(js.Substring(0, js.IndexOf("\"konuklarSabit\"")), "\"kh\": ").Count == 6, "3 konuk, 3 pencere (+ 3 video düzeni)");
                kontrol(js.Contains("\"cozunurluk\": \"1080p\"") && js.Contains("\"kayanYaziSure\": 40") && js.Contains("\"logoTipi\": \"banner\""), "Çözünürlük / hız / logo");
                kontrol(js.Contains("\"yerBilgisi\": \"Bad Kreuznach\", \"yerGoster\": true"), "Yer bilgisi");
                kontrol(js.Contains("\"cerceve\": { \"kalinlik\": 2, \"radius\": 14, \"kose\": true, \"parlama\": true }") && js.Contains("\"pencere\": \"#00A8FF\""), "Pencere çerçevesi ayarları");
                kontrol(js.Contains("\"kj\": \"#3B0A2A\"") && js.Contains("\"isimYaziTipi\": \"Montserrat\"") && js.Contains("\"isimBoyutu\": 120"), "Renkler / yazı tipi / boyut");
                a.Sayi = 9; a.Duzen = "3,3"; a.Oran = 1;
                js = Cikti.AyarlarJs(a, null);
                kontrol(Regex.Matches(js.Substring(0, js.IndexOf("\"konuklarSabit\"")), "\\{ \"isim\": ").Count == 6 && !js.Contains(","+"\n  ]"), "En fazla 6 konuk (9 istense de 6, 2 sıra)");
                a.Sayi = 3; a.Duzen = "3"; a.Oran = 0;
                a.Logo = 2;
                kontrol(Cikti.AyarlarJs(a, null).Contains("\"logoTipi\": \"yuvarlak\""), "Kendi logo dosyası yoksa yuvarlak logoya döner");

                string s0 = Cikti.Sablon();
                kontrol(s0 != null && s0.Contains("ayarlar.js?v=") && s0.Contains("window.VMIX_CONFIG") && s0.Contains("data:image/png;base64,") && s0.Contains("pencereler"), "Şablon programın içinde");
                kontrol(s0 != null && !s0.Contains("localStorage") && !s0.Contains("editor-drawer") && !s0.Contains("text-transform: uppercase"), "Şablonda eski panel ve zorunlu büyük harf yok");
                kontrol(s0 != null && Cikti.GoogleFontlari.All(f => s0.Contains("\"" + f + "\"")), "Yazı tipi listesi şablonla aynı");

                a.Klasor = tmp;
                string logo = Path.Combine(tmp, "kaynak", "logom.png");
                Directory.CreateDirectory(Path.GetDirectoryName(logo));
                using (var bmp = new Bitmap(8, 8)) bmp.Save(logo, System.Drawing.Imaging.ImageFormat.Png);
                a.OzelLogo = logo; a.OzelSekil = 1;
                Cikti.Yaz(a);
                kontrol(File.Exists(Path.Combine(tmp, Cikti.SablonAdi)) && !Cikti.Eski(tmp), "Şablon klasöre kuruldu");
                string yazilan = File.ReadAllText(Path.Combine(tmp, Cikti.AyarAdi), Encoding.UTF8);
                kontrol(yazilan.Contains("\"logoTipi\": \"ozel\"") && yazilan.Contains("\"ozelLogoYolu\": \"ozel_logo.png?v=") && yazilan.Contains("\"ozelLogoSekli\": \"banner\""), "Kendi logom kopyalandı");
                var bayt = File.ReadAllBytes(Path.Combine(tmp, Cikti.AyarAdi));
                kontrol(!(bayt.Length > 2 && bayt[0] == 0xEF && bayt[1] == 0xBB), "ayarlar.js BOM'suz UTF-8");
                a.K[0].Ad = "DEĞİŞTİ";
                Cikti.Yaz(a);
                kontrol(File.ReadAllText(Path.Combine(tmp, Cikti.AyarAdi), Encoding.UTF8).Contains("DEĞİŞTİ") && !File.Exists(Path.Combine(tmp, Cikti.AyarAdi + ".yaziliyor")), "Üzerine güvenli yazma");
                File.WriteAllText(Path.Combine(tmp, Cikti.EskiSablonAdi), "eski ad", Encoding.UTF8);
                kontrol(Cikti.Eski(tmp), "Eski adlı şablon da kontrol edilir");
                Cikti.SablonKur(tmp);
                kontrol(!Cikti.Eski(tmp) && File.ReadAllText(Path.Combine(tmp, Cikti.EskiSablonAdi), Encoding.UTF8) == Cikti.Sablon(), "Eski adlı şablon da güncellenir");
                File.WriteAllText(Path.Combine(tmp, Cikti.SablonAdi), "eski", Encoding.UTF8);
                kontrol(Cikti.Eski(tmp), "Eski şablon fark edilir");
                kontrol(Cikti.Url(tmp).StartsWith("file:///") && Cikti.Url(tmp).EndsWith(Cikti.SablonAdi + "?vmix"), "vMix adresi (?vmix)");
                kontrol(Cikti.Sablon().Contains("/[?&]vmix\\b/i.test(location.search)"), "Şablon: boyut uyarısı yalnızca vMix adresinde");
                var pa0 = Yerlesim.Hesapla(a)[0]; var pd0 = Yerlesim.Hesapla(new Ayar())[0];
                kontrol(Cikti.Konumlar(a).Contains("X " + Cikti.Sayi(pa0.X) + "   Y " + Cikti.Sayi(pa0.Y)) && Cikti.Konumlar(new Ayar()).Contains("X " + Cikti.Sayi(pd0.X * 2) + "   Y " + Cikti.Sayi(pd0.Y * 2)), "Pencere konumları (çıkış pikseli)");
                // vMix katmanı: kırpılan görüntü pencereye tam oturur (4K, 3 konuk, 1. pencere)
                // Kırpma hesabını sınamak için 16:9 olmayan bir pencere (eski "Alanı doldur" boyutu)
                var pk = new Pencere { X = 48, Y = 86, W = 589.33, H = 727, Kh = 88, Kg = 10 };
                bool katmanOk = true;
                foreach (var kc in new[] { new[] { 1920, 1080 }, new[] { 3840, 2160 }, new[] { 4096, 2160 }, new[] { 1280, 720 }, new[] { 1080, 1920 } })
                {
                    var v = Cikti.Katman(pk, 2, kc[0], kc[1]);
                    double sol = v.X + v.CX1 * v.Zoom, ust = v.Y + v.CY1 * v.Zoom, sag = v.X + v.CX2 * v.Zoom, alt = v.Y + v.CY2 * v.Zoom;
                    if (Math.Abs(sol - pk.X * 2) > 1.5 || Math.Abs(ust - pk.Y * 2) > 1.5 || Math.Abs(sag - (pk.X + pk.W) * 2) > 1.5 || Math.Abs(alt - (pk.Y + pk.H) * 2) > 1.5
                        || v.CX1 < 0 || v.CY1 < 0 || v.CX2 > kc[0] || v.CY2 > kc[1] || Math.Abs(v.W / v.H - (double)kc[0] / kc[1]) > 0.001) katmanOk = false;
                }
                int kw0, kh0;
                bool xmlOk = true;
                foreach (var kc in new[] { new[] { 1920, 1080 }, new[] { 3840, 2160 }, new[] { 1280, 720 } })
                    foreach (int olc in new[] { 1, 2 })
                    {
                        var v = Cikti.Katman(pk, olc, kc[0], kc[1]);
                        var x = new System.Xml.XmlDocument(); x.LoadXml(Cikti.VmixXml(v, kc[0], kc[1], olc).Replace("encoding=\"utf-16\"", ""));
                        Func<string, double> g = yol => double.Parse(x.SelectSingleNode(yol).InnerText, System.Globalization.CultureInfo.InvariantCulture);
                        var cl = x.SelectNodes("/MatrixPosition/Clipping/float");
                        double z = g("/MatrixPosition/ZoomX"), px = g("/MatrixPosition/PanX"), py = g("/MatrixPosition/PanY");
                        double cw = 1920.0 * olc, ch = 1080.0 * olc, w = z * cw, h = z * ch, cx = cw / 2 + px * cw / 2, cy = ch / 2 - py * ch / 2;
                        double c0 = double.Parse(cl[0].InnerText, System.Globalization.CultureInfo.InvariantCulture), c2 = double.Parse(cl[2].InnerText, System.Globalization.CultureInfo.InvariantCulture);
                        double sol = cx - w / 2 + c0 * w, sag = cx - w / 2 + c2 * w, ust = cy - h / 2, alt = cy + h / 2;
                        if (Math.Abs(sol - pk.X * olc) > 1.5 || Math.Abs(sag - (pk.X + pk.W) * olc) > 1.5 || Math.Abs(ust - pk.Y * olc) > 1.5 || Math.Abs(alt - (pk.Y + pk.H) * olc) > 1.5 || cl.Count != 4) xmlOk = false;
                    }
                kontrol(xmlOk && Cikti.OnAltiyaDokuz(3840, 2160) && !Cikti.OnAltiyaDokuz(4096, 2160), "vMix Paste metni (MatrixPosition) pencereye oturur");
                kontrol(katmanOk && Cikti.KameraCoz("4096 × 2160", out kw0, out kh0) && kw0 == 4096 && kh0 == 2160 && !Cikti.KameraCoz("abc", out kw0, out kh0), "vMix katman değerleri (Move + Crop)");

                a.Liste.Add(new Konuk { Ad = "AYŞE DEMİR", Unvan = "Ses Mühendisi" });
                a.Liste.Add(new Konuk { Ad = "A|B", Unvan = "x|y" });
                a.Otomatik = true; a.Baslik = "çok\nsatır"; a.Kamera[2] = "4096x2160"; a.CerceveKalinlik = 6; a.CerceveRadius = 0; a.KoseVurgu = false; a.Renk[9] = "#FF0000"; a.Sayi = 5; a.Duzen = "2,3"; a.Oran = 1; a.DsfDuzen = 2; a.K[5].Ad = "ALTI"; a.VmixAdres = "192.168.1.5:8088"; a.NormalGirisAnahtar = "aa-1"; a.VideoGirisAnahtar = "bb-2"; a.VideoGirisAd = "Panel & video";
                string ayarDosya = Path.Combine(tmp, "ayar.txt");
                Depo.Kaydet(ayarDosya, a);
                var b = Depo.Yukle(ayarDosya);
                kontrol(b.K[0].Ad == "DEĞİŞTİ" && b.K[0].Unvan == "Ses \"Mühendisi\"" && !b.K[1].Goster && b.K[5].Ad == "ALTI" && b.KayanSure == 40, "Ayar kaydet / yükle: konuklar");
                kontrol(b.Sayi == 5 && b.Duzen == "2,3" && b.Oran == 1 && b.DsfDuzen == 2 && b.VmixAdres == "192.168.1.5:8088" && b.NormalGirisAnahtar == "aa-1" && b.VideoGirisAnahtar == "bb-2" && b.VideoGirisAd == "Panel & video", "Ayar kaydet / yükle: yerleşim, vMix girişleri");
                kontrol(b.Renk[3] == "#3B0A2A" && b.IsimFont == "Montserrat" && b.IsimBoyutu == 120 && b.UnvanBoyutu == 140 && b.Kamera[2] == "4096x2160" && b.Kamera[0] == "1920x1080"
                    && b.CerceveKalinlik == 6 && b.CerceveRadius == 0 && !b.KoseVurgu && b.Parlama && b.Renk[9] == "#FF0000", "Ayar kaydet / yükle: görünüm, çerçeve ve kameralar");
                kontrol(b.Liste.Count == 2 && b.Liste[0].Ad == "AYŞE DEMİR" && b.Liste[1].Ad == "A/B" && b.Liste[1].Unvan == "x|y", "Ayar kaydet / yükle: konuk listesi");

                kontrol(Cikti.Sablon().Contains("id=\"boyutUyari\"") && Cikti.Sablon().Contains("function boyutKontrol"), "Şablon yanlış giriş boyutunu uyarır");
                // ---- Soru kartı, kayan yazı boyutu, kontrol adresi ----
                var ka = new Ayar { KayanBoyutu = 130, KayanGoster = false, KartGoster = true, KartAd = "Zeynep", KartMetin = "Soru \"x\"", KartYoutube = true, KartBitis = 1234567890123, KontrolPort = 9100, KontrolAg = true, KontrolAcik = false, KartSure = 0, SoruBoyutu = 170 };
                string kjs = Cikti.AyarlarJs(ka, null);
                kontrol(kjs.Contains("\"kayanGoster\": false, \"kayanBoyutu\": 130,") && kjs.Contains("\"soruKarti\": { \"goster\": true, \"ad\": \"Zeynep\", \"metin\": \"Soru \\\"x\\\"\", \"youtube\": true, \"bitis\": 1234567890123 },"), "Soru kartı ve kayan yazı ayarları şablona gider");
                ka.KartMetin = "";
                kontrol(Cikti.AyarlarJs(ka, null).Contains("\"soruKarti\": { \"goster\": false,"), "Boş soru kartı gösterilmez");
                Depo.Kaydet(ayarDosya, ka);
                var kb = Depo.Yukle(ayarDosya);
                kontrol(new Ayar().KontrolPort == 8090 && Depo.Coz(new[] { "N|kontrolPort|8099" }).KontrolPort == 8090 && Depo.Coz(new[] { "N|kontrolPort|8099" }).PortTasindi
                    && Depo.Coz(new[] { "N|kontrolPort|8088" }).KontrolPort == 8090 && !Depo.Coz(new[] { "N|kontrolPort|9100" }).PortTasindi, "Kontrol portu: 8099 / 8088 (vMix) 8090'a taşınır");
                { var bo = new Ayar { Baslik = "   ORTA  BAŞLIK" }; kontrol(Cikti.AyarlarJs(bo, null).Contains("\"yayinBasligi\": \"   ORTA  BAŞLIK\"") && Cikti.Sablon().Contains("white-space: pre;"), "Gündem başlığında boşluklar korunur"); }
                { var bo2 = new Ayar { Baslik = "X", BaslikOrtada = true }; kontrol(Cikti.AyarlarJs(bo2, null).Contains("\"baslikOrtada\": true") && !Cikti.AyarlarJs(new Ayar(), null).Contains("\"baslikOrtada\": true") && Cikti.Sablon().Contains(".topic-text.ortada"), "Gündem başlığı ortada (etiket solda)"); }
                { var kr = new Ayar { KaynakRss = true }; kontrol(Cikti.AyarlarJs(kr, null).Contains("\"kayanKaynak\": \"rss,\"") && Cikti.AyarlarJs(new Ayar(), null).Contains("\"kayanKaynak\": \",\"") && Cikti.Sablon().Contains("kaynakAnahtar !== sonKaynak"), "RSS / döviz kapanınca kayan yazı hemen yenilenir"); }
                kontrol(kb.KayanBoyutu == 130 && !kb.KayanGoster && kb.KontrolPort == 9100 && kb.KontrolAg && !kb.KontrolAcik && kb.KartSure == 0 && kb.SoruBoyutu == 170 && !kb.KartGoster && Cikti.AyarlarJs(kb, null).Contains("\"soruBoyutu\": 170"), "Ayar kaydet / yükle: kart, kayan yazı, kontrol");
                string ky; Dictionary<string, string> kq;
                KontrolSunucu.AdresAyir("/Kart/Goster?ad=Ay%C5%9Fe&metin=Merhaba+d%C3%BCnya&youtube", out ky, out kq);
                kontrol(ky == "kart/goster" && kq["ad"] == "Ayşe" && kq["metin"] == "Merhaba dünya" && kq.ContainsKey("youtube"), "Kontrol adresi çözümlenir");
                KontrolSunucu.AdresAyir("/isimlik/2/gizle", out ky, out kq);
                kontrol(ky == "isimlik/2/gizle" && kq.Count == 0 && KontrolSunucu.Komutlar().Length >= 10, "Kontrol komutları");
                kontrol(Cikti.Sablon().Contains("id=\"soruKart\"") && Cikti.Sablon().Contains("--ticker-scale"), "Şablonda soru kartı ve kayan yazı boyutu");
                string sb0 = Cikti.Sablon();
                int bant = sb0.IndexOf("<div class=\"bottom-bar\""), kartYer = sb0.IndexOf("id=\"soruKart\"");
                kontrol(bant > 0 && kartYer > bant && sb0.Contains("kart-acik") && sb0.Contains("--topic-scale") && sb0.Contains("kj-card.icerde"), "Şablon: soru kartı alt bantta, gündem boyutu, isimlik içeride");
                kontrol(Cikti.AyarlarJs(new Ayar { GundemBoyutu = 140 }, null).Contains("\"gundemBoyutu\": 140"), "Gündem boyutu şablona gider");
                kontrol(Cikti.AyarlarJs(new Ayar { UnvanBoyutu = 150 }, null).Contains("\"unvanBoyutu\": 150") && Cikti.Sablon().Contains("--title-scale"), "Unvan boyutu şablona gider");
                string ss = Cikti.Sablon(), sj = Cikti.AyarlarJs(new Ayar { UnvanYeri = 1 }, null);
                kontrol(ss.Contains("var SABLON_SURUM = \"" + Cikti.SablonSurum + "\"") && !ss.Contains("__SABLON_SURUM__") && sj.Contains("\"sablonSurum\": \"" + Cikti.SablonSurum + "\"") && ss.Contains("function surumKontrol"), "Şablon sürümü: yeni şablon gelince kendini yeniler");
                // ---- Arka plan ----
                kontrol(Cikti.AyarlarJs(new Ayar(), null).Contains("\"tur\": \"seffaf\"") && Cikti.AyarlarJs(new Ayar { ArkaPlan = 1, ArkaRenk1 = "#B71C1C" }, null).Contains("\"tur\": \"renk\", \"renk1\": \"#B71C1C\"")
                    && Cikti.AyarlarJs(new Ayar { ArkaPlan = 2 }, null).Contains("\"tur\": \"gecis\"") && Cikti.AyarlarJs(new Ayar { ArkaPlan = 3, ArkaResim = "yok.jpg" }, null).Contains("\"tur\": \"seffaf\"")
                    && ss.Contains("id=\"arkaPlan\""), "Arka plan şablona gider (resim yoksa şeffaf)");
                string apk = Path.Combine(tmp, "arka-klasor"); Directory.CreateDirectory(apk);
                string apr = Path.Combine(tmp, "kaynak", "studyo.jpg");
                using (var bmp = new Bitmap(8, 4)) bmp.Save(apr, System.Drawing.Imaging.ImageFormat.Jpeg);
                Cikti.Yaz(new Ayar { Klasor = apk, ArkaPlan = 3, ArkaResim = apr });
                kontrol(File.Exists(Path.Combine(apk, "arka_plan.jpg")) && File.ReadAllText(Path.Combine(apk, Cikti.AyarAdi)).Contains("\"resim\": \"arka_plan.jpg?v="), "Arka plan resmi şablon klasörüne kopyalanır");
                var apa = new Ayar { ArkaPlan = 3, ArkaResim = apr, ArkaRenk2 = "#112233" };
                Depo.Kaydet(ayarDosya, apa); var apb = Depo.Yukle(ayarDosya);
                var apd = Depo.DisaAktar(apa, false); var api = Depo.IceAktar(apd.ToArray(), Path.Combine(tmp, "Logolar2"));
                kontrol(apb.ArkaPlan == 3 && apb.ArkaResim == apr && apb.ArkaRenk2 == "#112233" && apd.Any(x => x.StartsWith("G|" + apr + "|")) && api != null && api.ArkaResim == Path.Combine(tmp, "Logolar2", "studyo.jpg") && File.Exists(api.ArkaResim),
                    "Arka plan: kaydet / yükle, dışa aktarırken resim gömülür");
                kontrol(sj.Contains("\"unvanYeri\": \"sag\"") && ss.Contains(".kj-card.unvan-sag") && Cikti.AyarlarJs(new Ayar(), null).Contains("\"unvanYeri\": \"alt\""), "Unvan yeri şablona gider");
                try
                {
                    string gelenYol = null, gelenAd = null;
                    KontrolSunucu.Isleyici = (yol, q) => { gelenYol = yol; q.TryGetValue("ad", out gelenAd); return yol == "bilinmez" ? null : "OK"; };
                    int port = 18000 + new Random().Next(2000);
                    KontrolSunucu.Baslat(port, false);
                    string cevap;
                    using (var wc = new WebClient { Proxy = null }) { wc.Encoding = Encoding.UTF8; cevap = wc.DownloadString("http://127.0.0.1:" + port + "/isimlik/hepsi/gizle?ad=%C3%96zgen"); }
                    string ilkYol = gelenYol, ilkAd = gelenAd;
                    bool bulunamadi = false;
                    try { using (var wc = new WebClient { Proxy = null }) wc.DownloadString("http://127.0.0.1:" + port + "/bilinmez"); }
                    catch (WebException wex) { var hr = wex.Response as HttpWebResponse; bulunamadi = hr != null && (int)hr.StatusCode == 404; }
                    // Grafik sunumu: /grafik/ → şablon klasöründeki dosyalar
                    string gk = Path.Combine(tmp, "grafik-klasor");
                    Directory.CreateDirectory(gk);
                    Cikti.Yaz(new Ayar { Klasor = gk, Baslik = "AĞ" });
                    File.WriteAllText(Path.Combine(tmp, "gizli.txt"), "x");
                    KontrolSunucu.Klasor = () => gk;
                    string html, gjs; int durum302 = 0, gizli = 0;
                    using (var wc = new WebClient { Proxy = null }) { wc.Encoding = Encoding.UTF8; html = wc.DownloadString("http://127.0.0.1:" + port + "/grafik?vmix"); gjs = wc.DownloadString("http://127.0.0.1:" + port + "/grafik/ayarlar.js?v=1"); }
                    var istek = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:" + port + "/grafik?vmix"); istek.AllowAutoRedirect = false; istek.Proxy = null;
                    try { using (var r = (HttpWebResponse)istek.GetResponse()) durum302 = (int)r.StatusCode == 302 && r.Headers["Location"] == "/grafik/?vmix" ? 1 : 0; } catch (WebException wex) { var hr = wex.Response as HttpWebResponse; durum302 = hr != null && (int)hr.StatusCode == 302 ? 1 : 0; }
                    foreach (var kotu in new[] { "/grafik/..%5Cgizli.txt", "/grafik/../gizli.txt", "/grafik/%2E%2E%2Fgizli.txt", "/grafik/C:%5Cwindows%5Cwin.ini" })
                        try { using (var wc = new WebClient { Proxy = null }) if (wc.DownloadString("http://127.0.0.1:" + port + kotu) != "x") gizli++; }
                        catch (WebException wex) { var hr = wex.Response as HttpWebResponse; if (hr == null || (int)hr.StatusCode == 404 || (int)hr.StatusCode == 400) gizli++; }
                    KontrolSunucu.Klasor = null;
                    KontrolSunucu.Durdur();
                    KontrolSunucu.Isleyici = null;
                    kontrol(cevap == "OK" && ilkYol == "isimlik/hepsi/gizle" && ilkAd == "Özgen" && bulunamadi, "Kontrol sunucusu istek alır");
                    kontrol(html.Contains("id=\"soruKart\"") && gjs.Contains("\"yayinBasligi\": \"AĞ\"") && durum302 == 1, "Ağ grafiği: /grafik/ şablonu ve ayarlar.js'i sunar");
                    kontrol(gizli == 4, "Ağ grafiği: klasör dışına çıkılamaz");
                }
                catch (Exception ex) { kontrol(false, "Kontrol sunucusu: " + ex.Message); }
                // ---- Kontrol paneli ----
                var pa = new Ayar { Sayi = 2 }; pa.K[0].Ad = "Ayşe \"D\""; pa.K[1].Goster = false; pa.Hazirlar.Add(new Hazir { Ad = "Pazar" });
                string dj = AnaForm.DurumJson(pa, true), panel = AnaForm.KontrolPaneli();
                kontrol(dj.Contains("\"gecis\":0") && !panel.Contains("\"duzen/video\"") && dj.Contains("\"vmixWeb\":\"http://127.0.0.1:8088/\"") && panel.Contains("id=\"vmixWeb\""), "Kontrol paneli: düzen geçişi yok (v3.0), vMix kısayolları");
                kontrol(dj.Contains("\"konuklar\":[{\"ad\":\"Ayşe \\\"D\\\"\",\"unvan\":\"\",\"goster\":true},{\"ad\":\"\",\"unvan\":\"\",\"goster\":false}]") && dj.Contains("\"kart\":true") && dj.Contains("\"hazirlar\":[\"Pazar\"]"), "Kontrol paneli durum bilgisi");
                kontrol(panel.StartsWith("<!doctype html>") && panel.Contains("fetch(\"/durum\"") && !panel.Contains("\"isimlik/hepsi/gizle\"") && !panel.Contains("/degistir\")); });") && panel.Contains("button.acik { background: #d62d3a; }") && !panel.Contains("/*T*/{}") && panel.Contains("\"kartGoster\":"), "Kontrol paneli sayfası");
                kontrol(dj.Contains("\"ustGoster\":true") && dj.Contains("\"yerGoster\":true") && dj.Contains("\"saat\":true") && dj.Contains("\"kartSure\":15") && !panel.Contains("konukForm") && panel.Contains("id=\"kartYt\"") && panel.Contains("fetch(\"/yorumlar\"") && panel.Contains("duzeltAc(\"yorum/kart\"") && panel.Contains("/yorum/oneri?id="), "Kontrol paneli: üst etiket, yer, saat, kart ayarları");
                kontrol(panel.Contains("id=\"ytBaslat\"") && !panel.Contains("yorum/sayi") && !panel.Contains("yorum/ekle") && !panel.Contains("kart/sonraki") && !panel.Contains("id=\"ytGoster\"") && !panel.Contains("\"yorumlar/degistir\""), "Kontrol paneli: yorum alma var, kayan yazıya yorum yok");
                kontrol(panel.Contains("apple-touch-icon.png") && panel.Contains("manifest.webmanifest") && KontrolSunucu.IkonVerisi("apple-touch-icon.png") != null && KontrolSunucu.IkonVerisi("ikon-512.png") != null && KontrolSunucu.IkonVerisi("favicon.ico") != null && KontrolSunucu.Manifest().Contains("ikon-512.png"), "Kontrol paneli: kısayol simgeleri");
                kontrol(dj.Contains("\"baslik\":\"\"") && dj.Contains("\"kayanSure\":28") && dj.Contains("\"kayanGoster\":true") && dj.Contains("\"kayan\":true"), "Kontrol paneli yazı alanları");

                // ---- Companion tuş renkleri: durum değişkenlere gider ----
                try
                {
                    var ca = new Ayar { Sayi = 3, CanliGoster = false, CompanionAcik = true };
                    ca.K[1].Goster = false;
                    var cd = CompanionDurum.Degerler(ca, true);
                    kontrol(cd["isimlik1"] == "1" && cd["isimlik2"] == "0" && cd["isimlik3"] == "1" && cd["isimlik4"] == "0" && cd["canli"] == "0" && cd["kart"] == "1" && cd.Count == CompanionDurum.Adlar.Length && CompanionDurum.Adlar.All(cd.ContainsKey), "Companion değişkenleri");
                    var sahte = new TcpListener(IPAddress.Loopback, 0); sahte.Start();
                    int sp = ((IPEndPoint)sahte.LocalEndpoint).Port;
                    var gelen = new List<string>();
                    var sahteIs = new Thread(() =>
                    {
                        try
                        {
                            while (true)
                            {
                                using (var c = sahte.AcceptTcpClient())
                                {
                                    var ns = c.GetStream(); var r = new StreamReader(ns);
                                    string ilk = r.ReadLine() ?? ""; while (!string.IsNullOrEmpty(r.ReadLine())) { }
                                    lock (gelen) gelen.Add(ilk);
                                    bool yok = ilk.Contains("/kart");
                                    var y = Encoding.ASCII.GetBytes(yok ? "HTTP/1.1 404 Not Found\r\nContent-Length: 0\r\nConnection: close\r\n\r\n" : "HTTP/1.1 200 OK\r\nContent-Length: 2\r\nConnection: close\r\n\r\nok");
                                    ns.Write(y, 0, y.Length);
                                }
                            }
                        }
                        catch { }
                    }) { IsBackground = true };
                    sahteIs.Start();
                    ca.CompanionAdres = "http://127.0.0.1:" + sp;
                    CompanionDurum.Bildir(ca, false);
                    for (int i = 0; i < 60 && (gelen.Count < 20 || CompanionDurum.Durum == ""); i++) Thread.Sleep(100);
                    Thread.Sleep(200);
                    string[] g; lock (gelen) g = gelen.ToArray();
                    kontrol(g.Contains("POST /api/custom-variable/isimlik2/value?value=0 HTTP/1.1") && g.Contains("POST /api/custom-variable/isimlik1/value?value=1 HTTP/1.1")
                        && g.Any(x => x.StartsWith("GET /set/custom-variable/kart?value=0")) && CompanionDurum.Bagli && CompanionDurum.Durum.Contains("kart"), "Companion'a POST; eksik değişken bildirilir");
                    int once; lock (gelen) once = gelen.Count;
                    CompanionDurum.Bildir(ca, false); Thread.Sleep(300);
                    int sonra; lock (gelen) sonra = gelen.Count;
                    ca.K[0].Goster = false;
                    CompanionDurum.Bildir(ca, false);
                    for (int i = 0; i < 30 && gelen.Count == sonra; i++) Thread.Sleep(100);
                    Thread.Sleep(200);
                    lock (gelen) g = gelen.Skip(sonra).ToArray();
                    kontrol(sonra == once && g.Length == 1 && g[0].StartsWith("POST /api/custom-variable/isimlik1/value?value=0"), "Companion'a yalnızca değişen gider");
                    sahte.Stop();
                    ca.CompanionAdres = "http://127.0.0.1:1";
                    CompanionDurum.Bildir(ca, false);
                    for (int i = 0; i < 40 && CompanionDurum.Bagli; i++) Thread.Sleep(100);
                    kontrol(!CompanionDurum.Bagli && CompanionDurum.Durum.Length > 0, "Companion kapalıyken sessizce geçer");
                }
                catch (Exception ex) { kontrol(false, "Companion: " + ex.Message); }
                var cmp = new Ayar { CompanionAcik = false, CompanionAdres = "http://10.0.0.5:8000" };
                Depo.Kaydet(ayarDosya, cmp); var cmp2 = Depo.Yukle(ayarDosya);
                kontrol(!cmp2.CompanionAcik && cmp2.CompanionAdres == "http://10.0.0.5:8000" && !new Ayar().CompanionAcik && Depo.HazirAnahtari("companionAdres"), "Companion ayarları kaydedilir, hazır ayara girer");

                // ---- Sıfırlama ve yeni yayında yorum temizliği ----
                var sh = new Ayar { SonHazir = "Pazar" }; Depo.Kaydet(ayarDosya, sh);
                kontrol(Depo.Yukle(ayarDosya).SonHazir == "Pazar" && !Depo.HazirOlustur(sh, "x").D.ContainsKey("sonHazir"), "Son yüklenen hazır ayar hatırlanır, hazır ayara girmez");

                var sf = new Ayar();
                kontrol(sf.YtAnahtar == "" && sf.YtAdres == "" && sf.Liste.Count == 0 && sf.Klasor == "", "Sıfır ayarda kişisel bilgi yok");
                // ---- YouTube yorumları ----
                List<int[]> yzYer;
                kontrol(Yazim.Kurallar("  merhaba   dünya !!!!  nasılsınız ??? harika :) ") == "merhaba dünya! nasılsınız? harika :)" && Yazim.Duzelt("", out yzYer) == "", "Yazım düzeltme: basit kurallar");
                kontrol(YouTube.VideoId("https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=5s") == "dQw4w9WgXcQ" && YouTube.VideoId("https://youtu.be/dQw4w9WgXcQ?si=x") == "dQw4w9WgXcQ"
                    && YouTube.VideoId("https://www.youtube.com/live/dQw4w9WgXcQ?feature=share") == "dQw4w9WgXcQ" && YouTube.VideoId(" dQw4w9WgXcQ ") == "dQw4w9WgXcQ"
                    && YouTube.VideoId("https://studio.youtube.com/video/dQw4w9WgXcQ/livestreaming") == "dQw4w9WgXcQ"
                    && YouTube.VideoId("https://www.youtube.com/@Technoscope_Tv") == null && YouTube.VideoId("") == null, "YouTube bağlantısından video kimliği");
                string ornekJson = "{ \"kind\": \"youtube#liveChatMessageListResponse\", \"nextPageToken\": \"SAYFA2\", \"pollingIntervalMillis\": 3000, \"items\": ["
                    + "{ \"id\": \"m1\", \"snippet\": { \"type\": \"textMessageEvent\", \"publishedAt\": \"2026-12-04T19:05:00.123Z\", \"displayMessage\": \"Merhaba \\\"dünya\\\"\\n\\u00e7ok   güzel 👏\" }, \"authorDetails\": { \"displayName\": \"@ahmet\" } },"
                    + "{ \"id\": \"m2\", \"snippet\": { \"type\": \"newSponsorEvent\", \"displayMessage\": \"üye oldu\" }, \"authorDetails\": { \"displayName\": \"X\" } },"
                    + "{ \"id\": \"m3\", \"snippet\": { \"type\": \"superChatEvent\", \"displayMessage\": \"€5,00 from Z: Teşekkürler\", \"superChatDetails\": { \"amountDisplayString\": \"€5,00\", \"userComment\": \"Teşekkürler\" } }, \"authorDetails\": { \"displayName\": \"Zeynep\" } },"
                    + "{ \"id\": \"m4\", \"snippet\": { \"type\": \"textMessageEvent\", \"displayMessage\": \"   \" }, \"authorDetails\": { \"displayName\": \"Boş\" } }"
                    + "], \"pageInfo\": { \"totalResults\": 4, \"resultsPerPage\": 4 }, \"ok\": true, \"yok\": null, \"sayi\": -1.5e2 }";
                string syf = null; int bek; bool bitti;
                var mj = YouTube.MesajlariOku(Json.Coz(ornekJson), ref syf, out bek, out bitti);
                kontrol(mj.Count == 2 && mj[0].Id == "m1" && mj[0].Ad == "ahmet" && mj[0].Metin == "Merhaba \"dünya\" çok güzel 👏" && mj[0].Zaman.Year == 2026
                    && mj[1].Ad == "Zeynep" && mj[1].Metin == "Teşekkürler" && mj[1].Tutar == "€5,00" && syf == "SAYFA2" && bek == 3000 && !bitti
                    && Json.Yazi(Json.Coz(ornekJson), "sayi") == "-150", "YouTube canlı sohbet yanıtı okunur");
                kontrol(EmojiKod.Cevir("Merhaba :face-blue-smiling: selam") == "Merhaba :face-blue-smiling: selam" && EmojiKod.Duz("Merhaba :face-blue-smiling: selam") == "Merhaba 😊 selam" && EmojiKod.Cevir(":hand-pink-waving::face-fuchsia-poop-shape:") == "👋💩"
                    && EmojiKod.Cevir("selam :_uyeEmojisi: x") == "selam x" && EmojiKod.Cevir(":_uye:") == "(emoji)" && EmojiKod.Cevir(":renk-bilinmeyen-sey: a") == "a"
                    && EmojiKod.Cevir("saat 20:30:45, not:sonuc:iyi :) 👏 http://a.b:80/") == "saat 20:30:45, not:sonuc:iyi :) 👏 http://a.b:80/", "v5.6: YouTube emoji kodları");
                string ej = EmojiYuz.Js(new[] { "a :face-blue-smiling: :face-blue-smiling: :hand-pink-waving:" });
                kontrol(ej.StartsWith("{\"face-blue-smiling\":\"data:image/svg+xml;base64,") && ej.Split(new[] { "data:" }, StringSplitOptions.None).Length == 2 && EmojiYuz.Js(new[] { "x" }) == "{}"
                    && new[] { "face-red-droopy-eyes", "face-purple-crying", "face-orange-frowning", "face-fuchsia-tongue-out", "eyes-pink-heart-shape", "face-turquoise-drinking-coffee" }.All(EmojiYuz.Var)
                    && Cikti.AyarlarJs(new Ayar { KartMetin = ":face-blue-smiling:" }, null).Contains("\"emojiler\": {\"face-blue-smiling\""), "v5.6: kendi yüz çizimlerimiz");
                kontrol(Yazim.Duzelt(":face-blue-smiling: slm", out yzYer).StartsWith(":face-blue-smiling: "), "v5.6: yazım önerisi emoji kodunu bozmaz");
                using (var eb = new Bitmap(60, 30)) using (var eg = Graphics.FromImage(eb)) using (var ef = new Font("Segoe UI", 14f))
                {
                    bool cizdi = EmojiCizim.Yaz(eg, "😂", ef, new Rectangle(0, 0, 60, 30), Color.White, Color.Black, true); int renkli = 0;
                    for (int ex = 0; ex < 60; ex++) for (int ey = 0; ey < 30; ey++) { var c = eb.GetPixel(ex, ey); if (c.R - c.B > 80) renkli++; }
                    kontrol(!cizdi || renkli > 20, "v5.6: renkli emoji çizimi (" + (cizdi ? renkli + " renkli nokta" : "bu Windows'ta yok") + ")");
                }
                YouTube.MesajlariOku(Json.Coz("{\"offlineAt\":\"2026-12-04T20:00:00Z\",\"items\":[]}"), ref syf, out bek, out bitti);
                kontrol(bitti && syf == "SAYFA2", "Yayın bitince durur");
                kontrol(YouTube.HataMetni("quotaExceeded", "x") != "x" && YouTube.HataMetni("baskaBirSey", "mesaj") == "mesaj", "YouTube hata metinleri");
                var ya = new Ayar { Kayan = "ANA" };
                // ---- v3.0 ----
                var rss = Kaynak.RssOku("<rss><channel><title>Kanal</title><item><title><![CDATA[Bir &amp; iki]]></title></item><item><title>Üç</title></item></channel></rss>");
                var atom = Kaynak.RssOku("<feed><entry><title type=\"text\">A</title></entry></feed>");
                kontrol(rss.Count == 2 && rss[0] == "Bir & iki" && rss[1] == "Üç" && atom.Count == 1 && atom[0] == "A", "RSS / Atom başlıkları");
                string dvz = Kaynak.DovizMetni("<Tarih_Date><Currency CrossOrder=\"0\" Kod=\"USD\" CurrencyCode=\"USD\"><Unit>1</Unit><ForexSelling>34.5000</ForexSelling></Currency><Currency Kod=\"EUR\" CurrencyCode=\"EUR\"><ForexSelling>37.2600</ForexSelling></Currency><Currency CurrencyCode=\"GBP\"><ForexSelling>43.10</ForexSelling></Currency></Tarih_Date>");
                kontrol(dvz.Contains("USD") && dvz.Contains("EUR") && dvz.Contains("GBP") && dvz.Contains("EUR/USD") && (dvz.Contains("1,08") || dvz.Contains("1.08")), "TCMB döviz metni: " + dvz);
                var hsl = Depo.HazirSablonlar();
                var rs = new Ayar(); Depo.SablonUygula(rs, hsl[1]);
                var rk = Depo.SablonOlustur(rs, "Benim"); rs.RenkSablonlari.Add(rk);
                kontrol(hsl.Count == 6 && rs.Renk[0] == "#FF3B4E" && rk.D.ContainsKey("isimFont") && !rk.D.ContainsKey("k0ad") && Depo.Coz(Depo.Satirlar(rs)).RenkSablonlari.Count == 1, "Renk şablonları: 6 hazır, kaydet / yükle");
                // v4.7: hazır çıkışlara ayrı isim / unvan boyutu; kayıtta yoksa genel boyut alınır
                var bz = new Ayar { IsimBoyutu = 120 }; bz.SabitIsim[1] = 85; bz.SabitUnvan[5] = 70;
                var bzJs = Cikti.AyarlarJs(bz, null, null, null);
                var bzEski = Depo.Satirlar(new Ayar { IsimBoyutu = 130, UnvanBoyutu = 90 }).Where(x => !x.Contains("sabitIsim") && !x.Contains("sabitUnvan")).ToList();
                var bzOku = Depo.Coz(bzEski); var bzGeri = Depo.Coz(Depo.Satirlar(bz));
                kontrol(bzJs.Contains("\"isimBoyutu\": 85, \"unvanBoyutu\": 100, \"pencereler\"") && bzJs.Contains("\"isimBoyutu\": 100, \"unvanBoyutu\": 70, \"duzen\"") && bzOku.SabitIsim[7] == 130 && bzOku.SabitUnvan[0] == 90 && bzGeri.SabitIsim[1] == 85 && bzGeri.SabitUnvan[5] == 70, "v4.7 çıkışa göre isim / unvan boyutu");
                // v4.8: hazır çıkışlara ayrı isimlik yeri ve unvan yeri; kayıtta yoksa genel ayardan
                var iy = new Ayar(); iy.SabitIsimlik[2] = 1; iy.SabitUnvanYeri[1] = 1; iy.SabitUnvanYeri[7] = 1;
                var iyJs = Cikti.AyarlarJs(iy, null, null, null);
                var iyEski = Depo.Coz(Depo.Satirlar(new Ayar { IsimlikYeri = 2, UnvanYeri = 1 }).Where(x => !x.Contains("sabitIsimlik") && !x.Contains("sabitUnvanYeri")).ToList());
                var iyGeri = Depo.Coz(Depo.Satirlar(iy));
                kontrol(iyJs.Contains("\"5\": { \"icerde\": true, \"unvanYeri\": \"alt\"") && iyJs.Contains("\"4\": { \"icerde\": false, \"unvanYeri\": \"sag\"") && iyJs.Contains("\"video\": { \"unvanYeri\": \"sag\"")
                    && Yerlesim.Sabit(iy, 5)[0].Kg == 0 && Yerlesim.Sabit(iy, 4)[0].Kg > 0 && iyEski.SabitIsimlik[2] == 1 && iyEski.SabitIsimlik[1] == 0 && iyEski.SabitUnvanYeri[4] == 1
                    && iyGeri.SabitIsimlik[2] == 1 && iyGeri.SabitUnvanYeri[7] == 1 && iyGeri.SabitUnvanYeri[0] == 0 && Cikti.Sablon().Contains("sbu.unvanYeri"), "v4.8 çıkışa göre isimlik yeri / unvan yeri");
                var vt = Depo.Coz(Depo.Satirlar(new Ayar { VideoTekIcerde = true, VideoTekCercevesiz = true }));
                kontrol(vt.VideoTekIcerde && vt.VideoTekCercevesiz && Cikti.AyarlarJs(vt, null).Contains("\"icerde\": true, \"cercevesiz\": true } }"), "v6.0 1 konuk + video: isimlik yeri ve çerçeve");
                // v5.0: unvan alttayken isim kaydırma, çıkışa göre
                var ik = new Ayar(); ik.SabitIsimKaydir[1] = 7; ik.SabitIsimKaydir[6] = -3; ik.SabitUnvanKaydir[1] = 2; ik.SabitAralik[1] = -4; ik.SabitSol[1] = 12;
                var ikJs = Cikti.AyarlarJs(ik, null, null, null); var ikGeri = Depo.Coz(Depo.Satirlar(ik));
                kontrol(ikJs.Contains("\"unvanYeri\": \"alt\", \"isimKaydir\": 7, \"unvanKaydir\": 2, \"aralik\": -4, \"solBosluk\": 12,") && ikGeri.SabitSol[1] == 12 && ikGeri.SabitAralik[1] == -4 && ikGeri.SabitUnvanKaydir[1] == 2 && ikJs.Contains("\"isimKaydir\": -3,") && ikGeri.SabitIsimKaydir[1] == 7 && ikGeri.SabitIsimKaydir[6] == -3 && ikGeri.SabitIsimKaydir[0] == 0
                    && Cikti.Sablon().Contains("--isim-kaydir") && Cikti.Sablon().Contains("--sol-bosluk"), "v5.1 unvan alttayken isim / unvan / aralık / soldan");
                // v5.3: saat dilimi
                {
                    var sd = new Ayar { Saat1 = "JP", Saat2 = "elle", Saat2Ad = "NY", Saat2Fark = -300 };
                    var sdb = Depo.Coz(Depo.Satirlar(sd));
                    var se = Depo.Coz(Depo.Satirlar(new Ayar()).Where(x => !x.Contains("|saat1") && !x.Contains("|saat2")).Concat(new[] { "N|saatDilimi|3" }).ToList());
                    kontrol(Cikti.AyarlarJs(sd, null).Contains("\"saat1\": { \"etiket\": \"JP\", \"dilim\": \"Asia/Tokyo\" }, \"saat2\": { \"etiket\": \"NY\", \"fark\": -300 }")
                        && Cikti.AyarlarJs(new Ayar(), null).Contains("\"saat1\": null, \"saat2\": null") && sdb.Saat1 == "JP" && sdb.Saat2 == "elle" && sdb.Saat2Ad == "NY" && sdb.Saat2Fark == -300
                        && se.Saat1 == "TR" && se.Saat2 == "DE" && SaatUlke.Liste.Length >= 30 && Cikti.Sablon().Contains("cfg.saat2"), "v5.4 saat: 1. ve 2. saat, elle, v5.3'ten çeviri");
                }
                var v3js = Cikti.AyarlarJs(new Ayar { Sayi = 2, EkLogoGoster = true, CanliKonum = 3, YerKonum = 0, GundemBoyutu = 220, EtiketBoyutu = 180 }, null, null, "ek_logo.png?v=1");
                kontrol(v3js.Contains("\"sabit\": {") && v3js.Contains("\"6\": {") && v3js.Contains("\"konuklarSabit\": [") && v3js.Contains("\"ekLogo\": { \"goster\": true, \"yol\": \"ek_logo.png?v=1\"") && v3js.Contains("\"canli\": \"sag-alt\"") && v3js.Contains("\"yer\": \"sol-ust\"") && v3js.Contains("\"etiketBoyutu\": 180") && v3js.Contains("\"gundemBoyutu\": 220"), "v3.0 ayarlar.js: hazır çıkışlar, ek logo, rozetler, gündem boyutları");
                kontrol(Cikti.Sablon().Contains("[?&]k=([1-6])") && Cikti.Sablon().Contains("koseSagAlt") && Cikti.Sablon().Contains("hizDegistir") && Cikti.Sablon().Contains("id=\"ekLogo\""), "v3.0 şablon: hazır çıkış, köşeler, hız, ek logo");
                Pencere sv3; Pencere? sb3; var sl3 = Dsf.Hesapla(3, 0, out sv3, out sb3);
                kontrol(Math.Abs(sl3[0].Y - sv3.Y) < 0.05 && Math.Abs(sl3[2].Y + sl3[2].H + sl3[2].Kg + sl3[2].Kh - (sv3.Y + sv3.H)) < 0.05 && Math.Abs(sv3.H - 825) < 0.05, "Video solda, 3 konuk: tam boy, sütun videoyla hizalı");
                Pencere tv4, kv4; Pencere? tb4, kb4; var tl4 = Dsf.Hesapla(4, 2, out tv4, out tb4); var kl4 = Dsf.Hesapla(4, 1, out kv4, out kb4);
                kontrol(Math.Abs(tv4.H - 825) < 0.05 && Math.Abs(kl4[0].W - kl4[0].H) < 0.05 && Dsf.Bicim(new Ayar(), 4) == 1 && Dsf.Bicim(new Ayar(), 5) == 0 && Depo.Coz(Depo.Satirlar(new Ayar { VideoBicim = new[] { 2, 1, 2 } })).VideoBicim[2] == 2, "Videolu pencere biçimi: 4:3 / kare / tam boy, kaydet / yükle");
                ya.YtAdres = "https://youtu.be/dQw4w9WgXcQ"; ya.YtAnahtar = "AIza-test";
                Depo.Kaydet(ayarDosya, ya);
                var yb = Depo.Yukle(ayarDosya);
                kontrol(yb.YtAdres == ya.YtAdres && yb.YtAnahtar == "AIza-test", "Ayar kaydet / yükle: YouTube yorumları");
                kontrol(b.Otomatik && b.Logo == 2 && b.OzelSekil == 1 && b.Cozunurluk == 1 && b.Baslik == "çok satır" && b.Klasor == tmp, "Ayar kaydet / yükle: diğerleri");
                // v1.0 ayar dosyası (3 konuk, renk / yerleşim yok) sorunsuz açılır
                File.WriteAllLines(ayarDosya, new[] { "N|k0ad|ESKİ", "N|k2unvan|Unvan", "N|yerGoster|0" }, Encoding.UTF8);
                b = Depo.Yukle(ayarDosya);
                kontrol(b.K[0].Ad == "ESKİ" && b.K[2].Unvan == "Unvan" && b.Sayi == 3 && b.Duzen == "3" && !b.YerGoster && b.Renk[0] == "#00F0FF" && b.Renk[9] == "#00A8FF" && b.CerceveKalinlik == 2, "v1.0 ayarları okunur");

                // ---- Hazır ayarlar ----
                var ha = new Ayar { Baslik = "Pazar", Kayan = "KAYAN", Sayi = 2, Klasor = @"C:\vmix", YtAnahtar = "AIza-x", GundemBoyutu = 120, IsimlikYeri = 1 };
                ha.K[0].Ad = "Deniz"; ha.Renk[0] = "#112233"; ha.Kamera[0] = "3840x2160";
                var h1 = Depo.HazirOlustur(ha, "Pazar | Sohbeti");
                kontrol(h1.Ad == "Pazar / Sohbeti" && h1.D["k0ad"] == "Deniz" && h1.D["klasor"] == @"C:\vmix" && h1.D["ytAnahtar"] == "AIza-x" && h1.D["k0kamera"] == "3840x2160" && h1.D.ContainsKey("cozunurluk") && h1.D.ContainsKey("companionAdres") && h1.D["gundemBoyutu"] == "120", "Hazır ayar: içerik");
                ha.Hazirlar.Add(h1);
                ha.Hazirlar.Add(Depo.HazirOlustur(new Ayar { Baslik = "İkinci", Sayi = 6 }, "Şükrü Öğle"));
                var hb = new Ayar { Klasor = @"D:\baska", YtAnahtar = "AIza-y" };
                hb.Kamera[0] = "1280x720";
                Depo.HazirUygula(hb, h1);
                kontrol(hb.Baslik == "Pazar" && hb.K[0].Ad == "Deniz" && hb.Sayi == 2 && hb.Renk[0] == "#112233" && hb.IsimlikYeri == 1 && hb.GundemBoyutu == 120
                    && hb.Klasor == @"C:\vmix" && hb.YtAnahtar == "AIza-x" && hb.Kamera[0] == "3840x2160", "Hazır ayar uygulanır; v4.1: klasör, API anahtarı, kamera da");
                var heski = new Hazir { Ad = "eski" }; heski.D["baslik"] = "Eski";   // v4.1 öncesi hazır ayar: içinde olmayan ayarlar değişmez
                var hc2 = new Ayar { Klasor = @"D:\baska", YtAnahtar = "AIza-y", CompanionAdres = "http://10.0.0.5:8000" };
                Depo.HazirUygula(hc2, heski);
                kontrol(hc2.Baslik == "Eski" && hc2.Klasor == @"D:\baska" && hc2.YtAnahtar == "AIza-y" && hc2.CompanionAdres == "http://10.0.0.5:8000", "Eski hazır ayar: içinde olmayan ayarlar değişmez");
                kontrol(Depo.HazirBul(ha.Hazirlar, "pazar / sohbeti") == h1 && Depo.HazirBul(ha.Hazirlar, "2").Ad == "Şükrü Öğle" && Depo.HazirBul(ha.Hazirlar, "şükrü öğle".ToLowerInvariant()) != null
                    && Depo.HazirBul(ha.Hazirlar, "3") == null && Depo.HazirBul(ha.Hazirlar, "") == null, "Hazır ayar adla / numarayla bulunur");
                string ky2; Dictionary<string, string> kq2;
                KontrolSunucu.AdresAyir("/hazir/%C5%9E%C3%BCkr%C3%BC%20%C3%96%C4%9Fle", out ky2, out kq2);
                kontrol(ky2.StartsWith("hazir/") && Depo.HazirBul(ha.Hazirlar, ky2.Substring(6)).Ad == "Şükrü Öğle", "Companion: hazir/<ad> (Türkçe harf, boşluk)");
                Depo.Kaydet(ayarDosya, ha);
                var hc = Depo.Yukle(ayarDosya);
                kontrol(hc.Hazirlar.Count == 2 && hc.Hazirlar[0].Ad == "Pazar / Sohbeti" && hc.Hazirlar[0].D["k0ad"] == "Deniz" && hc.Hazirlar[1].D["sayi"] == "6" && hc.GundemBoyutu == 120 && hc.IsimlikYeri == 1, "Ayar kaydet / yükle: hazır ayarlar, gündem boyutu, isimlik yeri");
                // ---- Dışa / içe aktar ----
                string logo2 = Path.Combine(tmp, "kaynak", "logo2.png");
                using (var bmp = new Bitmap(6, 4)) bmp.Save(logo2, System.Drawing.Imaging.ImageFormat.Png);
                ha.Logo = 2; ha.OzelLogo = logo; ha.Hazirlar[1].D["ozelLogo"] = logo2; ha.Liste.Add(new Konuk { Ad = "Oğuz", Unvan = "Dost" });
                var dis = Depo.DisaAktar(ha, false);
                kontrol(dis[0].StartsWith(Depo.AktarimBasligi + "|") && dis.Contains("N|ytAnahtar|") && !dis.Any(x => x.Contains("AIza-x")) && dis.Count(x => x.StartsWith("G|")) == 2, "Dışa aktar: API anahtarı yok, iki logo gömülü");
                kontrol(Depo.DisaAktar(ha, true).Contains("N|ytAnahtar|AIza-x"), "Dışa aktar: istenirse API anahtarı");
                string logoK = Path.Combine(tmp, "Logolar");
                Directory.CreateDirectory(logoK);
                File.WriteAllText(Path.Combine(logoK, "logom.png"), "başka dosya");
                var ice = Depo.IceAktar(dis.ToArray(), logoK);
                kontrol(ice != null && ice.Baslik == "Pazar" && ice.K[0].Ad == "Deniz" && ice.Liste.Count == 1 && ice.Liste[0].Ad == "Oğuz" && ice.Hazirlar.Count == 2 && ice.YtAnahtar == "" && ice.Kamera[0] == "3840x2160",
                    "İçe aktar: ayarlar, liste, hazır ayarlar");
                kontrol(ice != null && ice.OzelLogo == Path.Combine(logoK, "logom (2).png") && File.ReadAllBytes(ice.OzelLogo).SequenceEqual(File.ReadAllBytes(logo))
                    && ice.Hazirlar[1].D["ozelLogo"] == Path.Combine(logoK, "logo2.png") && File.Exists(ice.Hazirlar[1].D["ozelLogo"]) && File.ReadAllText(Path.Combine(logoK, "logom.png")) == "başka dosya", "İçe aktar: logolar çıkarılır, yollar düzelir, var olan dosya ezilmez");
                kontrol(Depo.IceAktar(dis.ToArray(), logoK).OzelLogo == ice.OzelLogo, "İçe aktar: aynı logo ikinci kez kopyalanmaz");
                kontrol(Depo.IceAktar(new[] { "N|baslik|x" }, logoK) == null && Depo.IceAktar(new string[0], logoK) == null, "Yabancı dosya içe aktarılmaz");

                // ---- v6.3: vMix tuşları ----
                var ta = new Ayar(); ta.Tus.Sutun = 5; ta.Tus.TusBoy = 72; ta.Tus.Kisayol = "Ctrl+Shift+Q"; ta.Tus.BosGizle = true; ta.Tus.Girisler.Add(new TusAyar.GirisSesi { Key = "g-1", Ad = "Mikrofon | 1" }); ta.Tus.Girisler.Add(new TusAyar.GirisSesi { Key = "g-2", Ad = "AKG" }); ta.Tus.Ses = new HashSet<string> { "master", "c" };
                ta.Tus.T["2,4"] = new VmixTus { Tur = "key", No = 7, Giris = "a-1", Ad = "Logo | sol.png", Yazi = "Reklam | 1", Resim = 5 }; ta.Tus.T["0,1"] = new VmixTus { Tur = "islev", Gecis = "fade", Sure = 750, Resim = 0 };
                var tb = Depo.Coz(Depo.Satirlar(ta)).Tus; var tk = tb.Al("2,4"); var tf = tb.Al("0,1");
                int tm, tv; kontrol(TusPencereAyar.KisayolCoz(tb.Kisayol, out tm, out tv) && tm == 6 && tv == (int)Keys.Q && !TusPencereAyar.KisayolCoz("", out tm, out tv) && tb.TusBoy == 72 && tb.BosGizle, "Tuş penceresi ayarları ve kısayol");
                kontrol(tb.Sutun == 5 && tb.Girisler.Count == 2 && tb.Girisler[0].Ad == "Mikrofon | 1" && tb.Girisler[1].Key == "g-2" && tb.Ses.SetEquals(ta.Tus.Ses) && tk != null && tk.No == 7 && tk.Ad == "Logo | sol.png" && tk.Yazi == "Reklam | 1" && tf.Yazi == "" && tk.Resim == 5 && tf != null && tf.Sure == 750, "vMix tuşları kaydedilip okunur");
                var th = Depo.HazirOlustur(ta, "x");
                var tg = new Ayar(); tg.Tus.TusBoy = 90; tg.Tus.T["5,5"] = new VmixTus { Tur = "onizle" };
                Depo.HazirUygula(tg, Depo.Coz(Depo.Satirlar(new Ayar { Hazirlar = { th } })).Hazirlar[0]);
                kontrol(tg.Tus.Sutun == 5 && tg.Tus.TusBoy == 90 && tg.Tus.Al("5,5") == null && tg.Tus.Al("2,4") != null && tg.Tus.Al("2,4").Yazi == "Reklam | 1" && tg.Tus.Al("2,4").Ad == "Logo | sol.png",
                    "Hazır ayar vMix tuşlarını saklar ve yükler; pencere ayarları değişmez");
                Depo.HazirUygula(tg, Depo.HazirOlustur(new Ayar(), "boş"));
                kontrol(tg.Tus.Al("2,4") != null, "Tuşsuz hazır ayar tuşlara dokunmaz");
                using (var ms = new MemoryStream())
                {
                    using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                    {
                        Action<string, string> yaz = (ad, icerik) => { using (var w = new StreamWriter(zip.CreateEntry(ad).Open(), new UTF8Encoding(true))) w.Write(icerik); };
                        yaz("Profiles/A.sdProfile/manifest.json", "{\"Device\":{\"Model\":\"UI Stream Deck\"},\"Name\":\"p\"}");
                        yaz("Profiles/A.sdProfile/Profiles/B/manifest.json", "{\"Controllers\":[{\"Type\":\"Keypad\",\"Actions\":{" +
                            "\"1,0\":{\"UUID\":\"com.kamil.vmixpanel.vmix.onizle\",\"Settings\":{\"giris\":\"a-1\",\"girisAd\":\"Deniz\"}}," +
                            "\"7,0\":{\"UUID\":\"com.kamil.vmixpanel.vmix.islev\",\"Settings\":{\"gecis\":\"key\",\"giris\":\"l-1\",\"girisAd\":\"Logo.png\",\"yazi\":\"LOGO\",\"resim\":5}}," +
                            "\"5,1\":{\"UUID\":\"com.kamil.vmixpanel.vmix.islev\",\"Settings\":{\"gecis\":\"merge\"}}," +
                            "\"0,2\":{\"UUID\":\"com.kamil.vmixpanel.kayan\",\"Settings\":{}}," +
                            "\"1,2\":{\"UUID\":\"com.kamil.kulaklik.airpods\",\"Settings\":{}}," +
                            "\"2,2\":{\"UUID\":\"com.elgato.streamdeck.soundboard.playaudio\",\"Settings\":{\"path\":\"D:/x/Gulme.mp3\",\"volume\":60}}," +
                            "\"0,5\":{\"UUID\":\"com.elgato.streamdeck.system.sleep\",\"Settings\":{}}}}]}");
                    }
                    ms.Position = 0;
                    var sy = StreamDeckYedek.Oku(ms);
                    kontrol(sy.Count == 1 && sy[0].Aygit == "Virtual Stream Deck" && sy[0].Sutun == 8 && sy[0].Satir == 6 && sy[0].Atlanan == 1 && sy[0].Tuslar.Count == 6 && sy[0].EfektSes == 60 && sy[0].Tuslar.Values.Any(x => x.Tur == "panel" && x.Gecis == "kayan") && sy[0].Tuslar.Values.Any(x => x.Tur == "vm" && x.No == 2) && sy[0].Tuslar.Values.Any(x => x.Tur == "efekt" && x.Giris.EndsWith("Gulme.mp3"))
                        && sy[0].Tuslar["0,1"].Tur == "onizle" && sy[0].Tuslar["0,1"].Ad == "Deniz" && sy[0].Tuslar["0,7"].Tur == "key" && sy[0].Tuslar["0,7"].Yazi == "LOGO" && sy[0].Tuslar["0,7"].Resim == 5
                        && sy[0].Tuslar["1,5"].Gecis == "merge", "Stream Deck yedeğinden vMix tuşları okunur");
                }
                var tn = VmixMotor.Coz("<vmix><recording>False</recording><streaming>True</streaming><fullscreen>True</fullscreen><inputs><input key=\"v-1\" number=\"1\" type=\"Video\" title=\"a.mp4\" state=\"Running\" position=\"5000\" duration=\"65000\" loop=\"True\"/></inputs></vmix>");
                kontrol(!tn.Kayit && tn.Stream && tn.TamEkran && tn.D["giris:v-1"].Oynuyor && tn.D["giris:v-1"].Dongu && tn.D["giris:v-1"].Sure == 65000 && tn.D["giris:v-1"].Konum == 5000
                    && VmixMotor.TusSorgusu(new VmixTus { Tur = "komut", Gecis = "kayit" }, tn) == "?Function=StartRecording" && VmixMotor.TusSorgusu(new VmixTus { Tur = "komut", Gecis = "tamekran" }, tn) == "?Function=Fullscreen"
                    && VmixMotor.TusSorgusu(new VmixTus { Tur = "video", Gecis = "oynat", Giris = "v-1" }, tn) == "?Function=PlayPause&Input=v-1", "Kayıt, stream, tam ekran ve video tuşları");
                var t2s = VmixMotor.Coz("<vmix><streaming channel2=\"True\">True</streaming></vmix>");
                var st2 = new VmixTus { Tur = "komut", Gecis = "stream", Giris = "2" }; var st1 = new VmixTus { Tur = "komut", Gecis = "stream", Giris = "1" };
                kontrol(VmixMotor.TusSorgusu(st2, t2s) == "?Function=StartStreaming&Value=1" && VmixMotor.DurdurSorgusu(st2) == "?Function=StopStreaming&Value=1"
                    && VmixMotor.Durdurulur(st2, t2s) && !VmixMotor.Durdurulur(st1, t2s) && VmixMotor.Durdurulur(st1, tn), "Stream seçimi ve stream başına durum");
                using (var kam = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)))
                {
                    int port = ((IPEndPoint)kam.Client.LocalEndPoint).Port; var gelen = new List<byte[]>();
                    var t2 = new Thread(() => { try { kam.Client.ReceiveTimeout = 3000; for (int i = 0; i < 2; i++) { IPEndPoint kim = null; gelen.Add(kam.Receive(ref kim)); if (i == 1) kam.Send(new byte[] { 0x90, 0x41, 0xFF }, 3, kim); } } catch { } });
                    t2.Start();
                    bool oldu = Ptz.Git(Ptz.Yaz("127.0.0.1", port, 0), 12); t2.Join(4000);
                    kontrol(oldu && gelen.Count == 2 && gelen[1].SequenceEqual(new byte[] { 1, 0, 0, 7, 0, 0, 0, 1, 0x81, 1, 4, 0x3F, 2, 12, 0xFF }), "PTZ: Sony VISCA-IP pozisyon komutu gider");
                }
                var ptzA = new Ayar(); ptzA.Tus.T["0,0"] = new VmixTus { Tur = "ptz", Gecis = "git", No = 25, Giris = Ptz.Yaz("10.0.0.7", 1259, 1), Yazi = "Geniş" };
                var ptzB = Depo.Coz(Depo.Satirlar(ptzA)).Tus.Al("0,0");
                kontrol(ptzB.Tur == "ptz" && ptzB.No == 25 && ptzB.Giris == "10.0.0.7;1259;1" && ptzB.Yazi == "Geniş", "PTZ tuşu kaydedilip okunur");

                var tsur = new Ayar(); tsur.Tus.T["0,0"] = new VmixTus { Tur = "komut", Gecis = "stream", Ad = "@youtube" }; tsur.Tus.T["0,1"] = new VmixTus { Tur = "komut", Gecis = "kayit" };
                using (var iz = new TusIzgara { Al = () => tsur.Tus })
                {
                    iz.Tasi("0,0", "0,1"); bool degisti = tsur.Tus.T["0,1"].Gecis == "stream" && tsur.Tus.T["0,0"].Gecis == "kayit";
                    iz.Tasi("0,1", "1,1"); kontrol(degisti && tsur.Tus.T["1,1"].Ad == "@youtube" && !tsur.Tus.T.ContainsKey("0,1"), "Tuş sürüklenerek taşınır, dolu tuşla yer değiştirir");
                }
                var tsure = VmixMotor.Coz("<vmix><transitions><transition number=\"2\" effect=\"Wipe\" duration=\"700\"/></transitions></vmix>");
                kontrol(VmixMotor.GecisSuresi(new VmixTus { Tur = "islev", Gecis = "wipe" }, tsure) == 700 && VmixMotor.GecisSuresi(new VmixTus { Tur = "islev", Gecis = "wipe", Sure = 300 }, tsure) == 300
                    && VmixMotor.GecisSuresi(new VmixTus { Tur = "islev", Gecis = "fade" }, tsure) == 1000 && VmixMotor.GecisSuresi(new VmixTus { Tur = "islev", Gecis = "cut" }, tsure) == 0, "Geçiş tuşunun süresi");
                var tko = VmixMotor.Coz("<vmix><inputs><input key=\"l-1\" number=\"3\" title=\"Logo\"/></inputs><overlays><overlay number=\"1\" preview=\"True\">3</overlay></overlays></vmix>");
                var kot = new VmixTus { Tur = "keyon", Gecis = "goster", No = 1, Giris = "l-1" };
                kontrol(tko.D["giris:l-1"].KatmanOn.Contains("1") && tko.D["giris:l-1"].Katman.Count == 0 && VmixMotor.TusSorgusu(kot, tko) == "?Function=PreviewOverlayInput1&Input=l-1", "Key ön izleme");
                var kya = VmixMotor.Coz("<vmix><inputs><input key=\"l-1\" number=\"3\" title=\"Logo\"/></inputs><overlays><overlay number=\"1\">3</overlay></overlays></vmix>");
                kontrol(VmixMotor.KeyYayinda(kot, kya) && !VmixMotor.KeyYayinda(kot, tko), "Yayındaki key'e ön izleme dokunmaz");
                var pt = new Ayar(); pt.Tus.T["0,0"] = new VmixTus { Tur = "panel", Gecis = "canli" };
                kontrol(Depo.Coz(Depo.Satirlar(pt)).Tus.Al("0,0").Gecis == "canli", "Panel tuşu kaydedilir");
                var efk = new Ayar(); efk.Tus.EfektCikis = "Hoparlör (X)"; efk.Tus.EfektSes = 60; efk.Tus.T["0,0"] = new VmixTus { Tur = "efekt", Gecis = "cal", Giris = @"D:\a b\Gulme.mp3" };
                var ef2 = Depo.Coz(Depo.Satirlar(efk)).Tus;
                kontrol(ef2.EfektCikis == "Hoparlör (X)" && ef2.EfektSes == 60 && ef2.Al("0,0").Giris == @"D:\a b\Gulme.mp3" && ef2.Al("0,0").Tur == "efekt", "Ses efekti tuşu kaydedilir");
                var vmA = new Ayar(); vmA.Tus.T["0,0"] = new VmixTus { Tur = "vm", Gecis = "dugme", No = 12, Sure = 1, Yazi = "AirPods" };
                var vmB = Depo.Coz(Depo.Satirlar(vmA)).Tus.Al("0,0");
                kontrol(vmB != null && vmB.Tur == "vm" && vmB.No == 12 && vmB.Sure == 1 && vmB.Yazi == "AirPods", "Voicemeeter tuşu kaydedilir");
                var mb = Voicemeeter.Coz("<VBAudioVoicemeeterMacroButtonMap><MacroButton index='2' type='1' ><MB_Name></MB_Name><MB_Bmpfilename>D:\\i\\airpods-yesil.png</MB_Bmpfilename><MB_Bmpfilename_on>D:\\i\\airpods-kirmizi.png</MB_Bmpfilename_on><MB_OnRequest>x = \"A & B\";</MB_OnRequest></MacroButton><MacroButton index='9' type='1' ><MB_Name></MB_Name><MB_OnRequest></MB_OnRequest></MacroButton>");
                kontrol(mb.Count == 1 && mb[0].No == 2 && mb[0].Ad == "airpods" && mb[0].ResimAcik.EndsWith("airpods-kirmizi.png"), "Voicemeeter düğme dosyası okunur (ad, resimler)");
                var pnA = new Ayar(); pnA.Tus.T["0,0"] = new VmixTus { Tur = "panel", Gecis = "hazir", Giris = "Pazar akşamı" }; pnA.Tus.T["0,1"] = new VmixTus { Tur = "panel", Gecis = "aboneoynat" };
                var pnB = Depo.Coz(Depo.Satirlar(pnA)).Tus;
                kontrol(pnB.Al("0,0").Giris == "Pazar akşamı" && pnB.Al("0,1").Gecis == "aboneoynat" && VmixMotor.BasiliIster(pnB.Al("0,0")) && !VmixMotor.BasiliIster(pnB.Al("0,1"))
                    && PanelTus.Kimlikler.All(k => VmixMotor.Ekler.Any(g => g[0] == "panel" && g[1] == k)) && VmixMotor.Ekler.Select(g => g[1]).Distinct().Count() == VmixMotor.Ekler.Length, "Panel tuşları: hazır ayar basılı tutulur, kimlikler tek");
                var yA = new Ayar(); yA.Tus.T["0,0"] = new VmixTus { Tur = "ses", Gecis = "ackapat", Giris = "b-2;a-1", Ad = "Deniz" + VmixMotor.AdAyraci + "Logo" }; yA.Tus.T["0,1"] = new VmixTus { Tur = "altyazi", Gecis = "ca_dil", Giris = "tr", Ad = "Türkçe" }; yA.Tus.T["0,2"] = new VmixTus { Tur = "cihaz", Gecis = "cgiris", Giris = "{0.0.1.00000000}.{x}", Ad = "Mikrofon (Brio)", Sure = 2 };
                var yB = Depo.Coz(Depo.Satirlar(yA)).Tus;
                var yD = VmixMotor.Coz("<vmix><inputs><input key=\"b-2\" number=\"1\" title=\"Deniz\" volume=\"100\" muted=\"False\"/></inputs></vmix>");
                kontrol(yB.Al("0,0").Giris == "b-2;a-1" && yB.Al("0,0").Ad.Split(VmixMotor.AdAyraci).Length == 2 && yB.Al("0,1").Gecis == "ca_dil" && yB.Al("0,1").Giris == "tr" && yB.Al("0,2").Sure == 2 && yB.Al("0,2").Gecis == "cgiris"
                    && SesCihazi.Kisa(yB.Al("0,2").Ad) == "Brio" && VmixMotor.MikSorgulari(yB.Al("0,0"), yD).SequenceEqual(new[] { "?Function=AudioOff&Input=b-2" }), "Mikrofon, Canlı Altyazı ve ses cihazı tuşları");
                var syA = new Ayar(); syA.Tus.SayfaSayisi(3); syA.Tus.T["0,0"] = new VmixTus { Tur = "sayfa", Gecis = "sayfagit", No = 12 };
                var syB = Depo.Coz(Depo.Satirlar(syA)).Tus.Al("0,0");
                kontrol(VmixMotor.Ekler.Count(g => g[0] == "sayfa") == 4, "Sayfa tuşu işlevleri");
                kontrol(syB != null && syB.Tur == "sayfa" && syB.No == 12 && syB.Gecis == "sayfagit", "Sayfa tuşu kaydedilir");
                var siA = new Ayar(); siA.Tus.T["0,0"] = new VmixTus { Tur = "sistem", Gecis = "smetin", Giris = "a|b\r\nİyi %20" }; siA.Tus.T["0,1"] = new VmixTus { Tur = "sistem", Gecis = "skisayol", Giris = "Ctrl+Shift+S" };
                var siB = Depo.Coz(Depo.Satirlar(siA)).Tus;
                kontrol(siB.Al("0,0").Giris == "a|b\r\nİyi %20" && Sistem.Kodlar(siB.Al("0,1").Giris).SequenceEqual(new[] { 0x11, 0x10, (int)Keys.S }) && Sistem.Kodlar("Ctrl").Count == 0 && Sistem.Adres("technoscope.tv") == "https://technoscope.tv"
                    && Sistem.Liste.All(x => VmixMotor.Ekler.Any(g => g[0] == "sistem" && g[1] == x[0])), "Sistem tuşları kaydedilir, kısayol ve adres çözülür");
                var pe = new Rectangle(100, 0, 1200, 900);
                kontrol(PencereYeri.Alan("wsag", pe, "") == new Rectangle(700, 0, 600, 900) && PencereYeri.Alan("wortay13", pe, "") == new Rectangle(100, 300, 1200, 300)
                    && PencereYeri.Alan("wozel", pe, "DISPLAY2;10,20,300,200") == new Rectangle(110, 20, 300, 200) && PencereYeri.EkranNo("\\\\.\\DISPLAY3") == 3 && PencereYeri.Alan("wozel", pe, "DISPLAY2").IsEmpty, "Pencere konumu tuşları yeri hesaplar");
                var sdm = new MemoryStream();
                using (var zip = new ZipArchive(sdm, ZipArchiveMode.Create, true))
                {
                    Action<string, string> koy = (ad, metin) => { using (var w = new StreamWriter(zip.CreateEntry(ad).Open())) w.Write(metin); };
                    koy("Profiles/P.sdProfile/manifest.json", "{\"Device\":{\"Model\":\"UI Stream Deck\"},\"Pages\":{\"Pages\":[\"aa\",\"bb\"]}}");
                    koy("Profiles/P.sdProfile/Profiles/AA/manifest.json", "{\"Controllers\":[{\"Type\":\"Keypad\",\"Actions\":{\"0,0\":{\"UUID\":\"com.elgato.streamdeck.profile.openchild\",\"Settings\":{\"ProfileUUID\":\"cc\"}},\"1,0\":{\"UUID\":\"com.elgato.streamdeck.system.hotkey\",\"Settings\":{\"Hotkeys\":[{\"KeyModifiers\":9,\"VKeyCode\":83},{\"KeyModifiers\":0,\"VKeyCode\":-1}]}}}}]}");
                    koy("Profiles/P.sdProfile/Profiles/BB/manifest.json", "{\"Controllers\":[{\"Type\":\"Keypad\",\"Actions\":{\"0,0\":{\"UUID\":\"com.elgato.streamdeck.page.goto\",\"Settings\":{\"PageIndex\":1}}}}]}");
                    koy("Profiles/P.sdProfile/Profiles/CC/manifest.json", "{\"Controllers\":[{\"Type\":\"Keypad\",\"Actions\":{\"0,0\":{\"UUID\":\"com.elgato.streamdeck.profile.backtoparent\",\"Settings\":{}}}}]}");
                }
                sdm.Position = 0; var sdt = StreamDeckYedek.Oku(sdm)[0];
                kontrol(sdt.Butun != null && sdt.Butun.Count == 3 && sdt.Butun[0].Tuslar["0,0"].No == 3 && sdt.Butun[0].Tuslar["0,1"].Giris == "Shift+Win+S" && sdt.Butun[1].Tuslar["0,0"].No == 1 && sdt.Butun[2].Tuslar["0,0"].No == 1, "Stream Deck yedeğinin bütün sayfaları ve klasörleri sırasıyla alınır");
                var pkd = Path.Combine(Path.GetTempPath(), "tpanel-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(pkd);
                var pses = Path.Combine(pkd, "gulme.mp3"); File.WriteAllText(pses, "x");
                var pkA = new Ayar(); pkA.Tus.T["0,0"] = new VmixTus { Tur = "efekt", Gecis = "cal", Giris = pses }; pkA.Tus.T["0,1"] = new VmixTus { Tur = "sistem", Gecis = "smetin", Giris = "a|b\nc" };
                TusPaket.Yaz(pkA.Tus, Path.Combine(pkd, "a.tpanel")); File.Delete(pses);
                var pb = TusPaket.Oku(Path.Combine(pkd, "a.tpanel"), Path.Combine(pkd, "acik"));
                kontrol(File.Exists(pb.Al("0,0").Giris) && pb.Al("0,0").Giris != pses && pb.Al("0,1").Giris == "a|b\nc" && pkA.Tus.Al("0,0").Giris == pses, "Panel yedeği dosyalarıyla birlikte alınır ve açılır");
                try { Directory.Delete(pkd, true); } catch { }
                var hal = CanliAltyazi.Coz("{\"surum\":1,\"calisiyor\":true,\"kaynak\":\"giris\",\"dil\":{\"kod\":\"tr\",\"ad\":\"Türkçe\"},\"diller\":[{\"kod\":\"tr\",\"ad\":\"Türkçe\"}],\"kayitlar\":[\"Ders\"]}");
                kontrol(hal.Calisiyor && !hal.Serit && hal.Kaynak == "giris" && hal.DilAd == "Türkçe" && hal.Diller.Count == 1 && hal.Kayitlar[0] == "Ders", "Canlı Altyazı durumu okunur");
                var sfA = new Ayar(); sfA.Tus.T["0,0"] = new VmixTus { Tur = "onizle" }; sfA.Tus.SayfaSayisi(3); sfA.Tus.Sayfa = 2; sfA.Tus.T["0,0"] = new VmixTus { Tur = "vm", Gecis = "dugme", No = 3, Yazi = "AKG" };
                var sfB = Depo.Coz(Depo.Satirlar(sfA)).Tus;
                var sfC = new Ayar(); Depo.HazirUygula(sfC, Depo.HazirOlustur(sfA, "s"));
                var ssA = new TusAyar(); ssA.SayfaSayisi(3); ssA.Sayfa = 1; ssA.Ses.Add("a");
                var ssB = new Ayar(); foreach (var x in ssA.Satirlar()) { var p = x.Split(new[] { '|' }, 3); ssB.Tus.Oku(p[1], p[2]); }
                var ssC = new TusAyar(); ssC.Oku("sayfaSayisi", "3"); ssC.Oku("s1.k0,0", "onizle|1|cut|0|2||"); ssC.Oku("ses", "master"); ssC.Sayfa = 1; var ssV = ssC.Ses.Contains("master"); ssC.Sayfa = 0;
                ssB.Tus.Sayfa = 1; var ssD = ssB.Tus.Ses.Contains("a"); ssB.Tus.Sayfa = 0;
                kontrol(ssD && ssB.Tus.Ses.Count == 0 && ssV && ssC.Ses.Count == 0, "Ses çubukları sayfaya özel; eski ayar vMix sayfasına geçer");
                var ssS = new TusAyar(); ssS.SayfaSayisi(3); ssS.Sayfalar[0]["0,0"] = new VmixTus { Tur = "sayfa", Gecis = "sayfagit", No = 3 }; ssS.Sayfa = 1; ssS.SayfaSil();
                kontrol(ssS.Sayfalar.Count == 2 && ssS.Sayfalar[0]["0,0"].No == 2, "Sayfa silinince sayfa tuşlarının numarası kayar");
                kontrol(sfB.Sayfalar.Count == 3 && sfB.Sayfa == 2 && sfB.Al("0,0").Yazi == "AKG" && sfB.Sayfalar[0]["0,0"].Tur == "onizle" && sfC.Tus.Sayfalar.Count == 3 && sfC.Tus.Sayfalar[2]["0,0"].Yazi == "AKG", "Tuş sayfaları kaydedilir, hazır ayara girer");
                var tw = new Ayar(); tw.Tus.T["0,0"] = new VmixTus { Tur = "komut", Gecis = "stream" }; tw.Tus.T["0,1"] = new VmixTus { Tur = "video", Gecis = "dongu", Giris = "v-1" };
                var tx = Depo.Coz(Depo.Satirlar(tw)).Tus;
                kontrol(tx.Al("0,0").Gecis == "stream" && tx.Al("0,1").Tur == "video" && tx.Al("0,1").Gecis == "dongu", "Yeni tuş türleri kaydedilip okunur");

                var ts = VmixMotor.Coz("<vmix><inputs><input key=\"a-1\" number=\"1\" type=\"Image\" title=\"Logo.png\"/><input key=\"b-2\" number=\"2\" type=\"VideoCall\" title=\"Deniz Call 4135686839\" callPassword=\"4135686839\" volume=\"6.25\" gainDb=\"3\" muted=\"True\"/><input key=\"c-3\" number=\"3\" type=\"Image\" title=\"Aynı\"/><input key=\"d-4\" number=\"4\" type=\"Image\" title=\"Aynı\"/></inputs><overlays><overlay number=\"7\">1</overlay></overlays><preview>2</preview><active>1</active><transitions><transition number=\"2\" effect=\"Zoom\" duration=\"300\"/></transitions><audio><master volume=\"100\" muted=\"False\"/></audio></vmix>");
                kontrol(ts.D["giris:b-2"].Yuzde == 50 && ts.D["giris:b-2"].Gain == 3 && ts.D["giris:b-2"].Sessiz && ts.D["giris:b-2"].Onizlemede && ts.D["giris:a-1"].Yayinda && ts.D["giris:a-1"].Yuzde == -1 && ts.D["giris:a-1"].Katman.Contains("7") && ts.D["master"].Yuzde == 100, "vMix durumu okunur");
                bool tbir; kontrol(VmixMotor.Bul(ts, "eski", "Deniz Call 111222333", false, out tbir) == "giris:b-2" && VmixMotor.Bul(ts, "eski", "Aynı", false, out tbir) == null && tbir, "Giriş yeniden eklenince isminden bulunur, aynı isimde iki giriş varsa seçilmez");
                kontrol(VmixMotor.TusSorgusu(new VmixTus { Tur = "onizle", Giris = "yok", Ad = "Aynı" }, ts) == null && VmixMotor.TusSorgusu(new VmixTus { Tur = "key", No = 7, Giris = "a-1" }, ts) == "?Function=OverlayInput7&Input=a-1" && VmixMotor.TusSorgusu(new VmixTus { Tur = "yayin", Giris = "a-1" }, ts) == "?Function=CutDirect&Input=a-1"
                    && VmixMotor.TusSorgusu(tf, ts) == "?Function=Fade&Duration=750" && VmixMotor.TusSorgusu(new VmixTus { Tur = "islev", Gecis = "zoom" }, ts) == "?Function=Transition2" && VmixMotor.TusSorgusu(new VmixTus { Tur = "islev", Gecis = "wipe" }, ts) == "?Function=Wipe&Duration=1000", "vMix tuş komutları");
                kontrol(VmixMotor.SesSorgusu("a", false, 40) == "?Function=SetBusAVolume&Value=40" && VmixMotor.SesSorgusu("master", true, 6) == "?Function=SetMasterGain&Value=6" && VmixMotor.SesSorgusu("giris:b-2", false, 5) == "?Function=SetVolume&Value=5&Input=b-2", "vMix ses komutları");
                foreach (var kod in Dil.Kodlar)
                {
                    var kmd = Kilavuz.Md(kod);
                    var html = kmd == null ? "" : Kilavuz.Html(kmd);
                    var eksik = new[] { "hizli", "vmix", "konuklar", "yayin", "gorunum", "logo", "yorumlar", "kart", "tuslar", "companion", "hazir", "yedek", "sorunlar" }.Where(x => !html.Contains("id=\"" + x + "\"")).ToList();
                    kontrol(kmd != null && eksik.Count == 0, "Kılavuz gömülü (" + kod + ")" + (eksik.Count > 0 ? " eksik: " + string.Join(",", eksik) : ""));
                }
            }
            catch (Exception ex) { kontrol(false, "İstisna: " + ex); }
            try { Directory.Delete(tmp, true); } catch { }
            sb.AppendLine(ok ? "SONUC: BASARILI" : "SONUC: BASARISIZ");
            try { File.WriteAllText(dosya, sb.ToString(), Encoding.UTF8); } catch { }
            Console.Write(sb.ToString());
            return ok ? 0 : 1;
        }

        // Web sitesi için örnek verili ekran görüntüsü:  --ekran dosya.png tr|en|de acik|koyu [sekme]
        static int EkranGoruntusu(string[] a)
        {
            try
            {
                Dil.K = Math.Max(0, Array.IndexOf(Dil.Kodlar, a.Length > 2 ? a[2] : "tr"));
                Tema.Koyu = a.Length > 3 && a[3] == "koyu";
                int sekme = 0; if (a.Length > 4) int.TryParse(a[4], out sekme);
                int alt = -1; if (a.Length > 5) int.TryParse(a[5], out alt);
                SonAlt = alt;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                AnaForm.Demo = true;
                SonSekme = sekme;
                using (var f = new AnaForm { StartPosition = FormStartPosition.Manual, Location = new Point(0, 0), ShowInTaskbar = false })
                {
                    f.Show();
                    for (int i = 0; i < 30; i++) { Application.DoEvents(); Thread.Sleep(20); }
                    int ol; if (a.Length > 6 && int.TryParse(a[6], out ol) && ol != 100) { f.OlcekAyarla(ol / 100f, true); for (int i = 0; i < 10; i++) { Application.DoEvents(); Thread.Sleep(20); } }
                    Form ck = sekme == 8 ? f.TusOrnek(alt == 1) : f;   // alt 1: ayrı tuş penceresi
                    f.CizimeHazirla(); ck.Refresh(); Application.DoEvents();
                    var tp = ck as TusPencere;
                    if (tp != null) { using (var b = new Bitmap(tp.Width, tp.Height)) { using (var g = Graphics.FromImage(b)) tp.Ciz(g); b.Save(a[1], System.Drawing.Imaging.ImageFormat.Png); } f.Close(); return 0; }   // katmanlı pencere DrawToBitmap ile alınamaz
                    using (var tum = new Bitmap(ck.Width, ck.Height))
                    {
                        ck.DrawToBitmap(tum, new Rectangle(Point.Empty, ck.Size));
                        var ic = ck.PointToScreen(Point.Empty);
                        var kayma = new Point(ic.X - ck.Left, ic.Y - ck.Top);
                        using (var b = tum.Clone(new Rectangle(kayma, ck.ClientSize), tum.PixelFormat))
                            b.Save(a[1], System.Drawing.Imaging.ImageFormat.Png);
                    }
                    f.Close();
                }
                return 0;
            }
            catch (Exception ex) { Console.WriteLine(ex); return 1; }
        }
    }

    // ================= Ana pencere =================
    class AnaForm : Form
    {
        static readonly Color Koyu = Tema.Baslik;
        static readonly Color AcikMavi = Color.FromArgb(150, 200, 255);
        static Color Zemin { get { return Tema.Zemin; } }
        static Color Metin { get { return Tema.Metin; } }
        static Color Turuncu { get { return Tema.Koyu ? Color.FromArgb(255, 190, 90) : Color.FromArgb(190, 110, 0); } }
        static readonly Color Mavi = Tema.Mavi;

        public static bool Demo; // ekran görüntüsü için örnek veri
        protected override void OnLoad(EventArgs e) { Tema.Uygula(this); SekmeBoya(); base.OnLoad(e); if (Demo) DemoDoldur(); }
        internal static readonly string AyarDosyasi = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Technoscope", "VmixKonukPaneli.txt");
        public static string Baslik { get { return "Technoscope vMix Panel"; } }
        public const string KisaAd = "vMix Panel";   // v7.0: ana pencerenin ve masaüstü kısayolunun adı

        const string YouTubeAdres = "https://www.youtube.com/@Technoscope_Tv";
        const string InstagramAdres = "https://www.instagram.com/technoscope_tv/";
        const string FacebookAdres = "https://www.facebook.com/profile.php?id=61595733611951";
        const string GitHubAdres = "https://github.com/Technoscope-Tv/Technoscope-Tv-vmix-panel";
        const string MailAdres = "info@technoscopetv.com";

        Ayar A = new Ayar();
        bool yukleniyor, degisti;
        readonly TextBox[] txtAd = new TextBox[Ayar.EnFazla], txtUnvan = new TextBox[Ayar.EnFazla];
        readonly ComboBox[] cmbListe = new ComboBox[Ayar.EnFazla];
        readonly CheckBox[] chkGoster = new CheckBox[Ayar.EnFazla];
        readonly Control[][] satir = new Control[Ayar.EnFazla][];
        readonly TextBox[] txtRenk = new TextBox[Ayar.RenkAnahtar.Length];
        readonly Button[] btnRenk = new Button[Ayar.RenkAnahtar.Length];
        CheckBox chkBaslikOrta;
        TextBox txtEtiket, txtBaslik, txtKayan, txtUst, txtCanli, txtYer, txtKlasor, txtUrl;
        NumericUpDown nudSure, nudSayi, nudBoyut, nudKalinlik, nudRadius;
        CheckBox chkUst, chkCanli, chkSaat, chkYer, chkOto, chkKose, chkParlama;
        ComboBox[] cmbSaat = new ComboBox[2];
        int[] saatOnceki = new int[2];
        string[] saatElleAd = { "", "" };
        int[] saatElleFark = new int[2];
        ComboBox cmbBos;
        Action<int> cikisAltSec, gorunumBolumSec;
        Action bosYerTazele = () => { };   // v3.14: Çıkışlar alt sekmelerindeki "Boş yer" kutuları ve önizlemeler (Stream Deck'ten değişince)   // ekran görüntüsü için alt sekme seçimi
        // Kaynaklar: kayan yazı için seçilenler + videolu çıkışın boş yeri döviz / RSS ise onlar
        void KaynakAyarla() { Kaynak.Ayarla(A.KaynakRss || A.BosYer == 2, A.RssAdres, A.KaynakDoviz || A.BosYer == 1); }
        // Önizlemede boş yer kutusu
        void BosCiz(Graphics g, float k, Pencere? bp)
        {
            if (bp == null) return;
            var b = bp.Value;
            using (var f = new SolidBrush(Color.FromArgb(60, 70, 40))) g.FillRectangle(f, (float)b.X * k, (float)b.Y * k, (float)b.W * k, (float)b.H * k);
            using (var pn = new Pen(Color.FromArgb(230, 180, 60), 1f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash }) g.DrawRectangle(pn, (float)b.X * k, (float)b.Y * k, (float)b.W * k, (float)b.H * k);
            using (var yz = new SolidBrush(Color.White)) using (var ft = new Font("Segoe UI", 7.5f))
                g.DrawString(Dsf.BosAdlar()[Math.Max(0, Math.Min(4, A.BosYer))], ft, yz, new RectangleF((float)b.X * k + 3, (float)b.Y * k + 3, (float)b.W * k - 6, (float)b.H * k - 6));
        }
        Panel dsfOnizleme;
        ComboBox cmbDuzen, cmbOran, cmbLogo, cmbSekil, cmbCoz, cmbIsimFont, cmbUnvanFont, cmbBilgiFont;
        Button btnLogoSec, btnGonder;
        Label lblLogo, lblDurum, lblAltDurum;
        PictureBox onizleme;
        readonly List<Button> sekmeler = new List<Button>();
        readonly List<Panel> sayfalar = new List<Panel>();
        int sekme;
        System.Windows.Forms.Timer gecikme, yorumSaati;
        TextBox txtYtAdres, txtYtAnahtar, txtKartAd, txtKartMetin;
        CheckBox chkKartYt, chkKayan;
        NumericUpDown nudKartSure, nudKayanBoyut, nudSoruBoyut;
        Label lblKart, lblKontrol;
        internal static AnaForm Etkin;
        internal Ayar Ayarlar { get { return A; } }
        Button btnYtBaslat;
        Label lblYtDurum;
        ListView lvGelen;
        int yorumSurum = -1;
        readonly ToolTip ipucu = new ToolTip();
        ComboBox cmbIsimlik, cmbHazir;
        NumericUpDown nudGundemBoyut, nudUnvanBoyut, nudEtiketBoyut;
        ComboBox cmbUnvanYeri, cmbArka;
        TextBox txtArka1, txtArka2;
        Button btnArka1, btnArka2, btnArkaResim;
        Label lblArka;
        bool sonIcerde;
        // İsimlik yeri değişince: "vMix'e kopyala"ya basılana kadar alt satırda kalan turuncu uyarı
        bool konumUyarisi;
        string uyariMetni = "";
        Color altRenk;
        System.Windows.Forms.Timer uyariZaman;

        public AnaForm()
        {
            Text = KisaAd;
            // v5.1: pencere kenardan çekilerek büyütülüp küçültülür; içerik orantılı ölçeklenir
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            if (Program.SonKonum.HasValue) { StartPosition = FormStartPosition.Manual; Location = Program.SonKonum.Value; }
            else StartPosition = FormStartPosition.CenterScreen;
            BackColor = Zemin;
            Font = new Font("Segoe UI", 9.5f);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(980, 690);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // ---- Başlık ----
            var header = new Panel { Location = new Point(0, 0), Size = new Size(980, 118), BackColor = Koyu, Tag = "baslik" };
            Controls.Add(header);
            var pic = new PictureBox { Location = new Point(16, 11), Size = new Size(96, 96), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Koyu };
            try
            {
                var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
                if (s != null) pic.Image = Image.FromStream(s);
            }
            catch { }
            header.Controls.Add(pic);
            var cmbDil = new ComboBox { Location = new Point(864, 12), Size = new Size(102, 24), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9f) };
            cmbDil.Items.AddRange(Dil.Adlar);
            cmbDil.SelectedIndex = Dil.K;
            cmbDil.SelectedIndexChanged += (o, e) =>
            {
                if (cmbDil.SelectedIndex == Dil.K) return;
                Dil.K = cmbDil.SelectedIndex;
                YenidenAc();
            };
            header.Controls.Add(cmbDil);
            header.Controls.Add(Tema.Dugmesi(new Point(828, 12), YenidenAc));
            var btnYardim = new Button
            {
                Text = "?", Location = new Point(792, 12), Size = new Size(30, 24), Tag = "sabit", FlatStyle = FlatStyle.Flat, BackColor = Tema.Baslik, ForeColor = Color.White,
                Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), TabStop = false
            };
            btnYardim.FlatAppearance.BorderColor = Color.FromArgb(70, 90, 120);
            ipucu.SetToolTip(btnYardim, Dil.T("Kılavuz (F1)", "Manual (F1)", "Handbuch (F1)"));
            btnYardim.Click += (o, e) => KilavuzForm.Goster(null);
            header.Controls.Add(btnYardim);
            KeyPreview = true;
            KeyDown += (o, e) =>
            {
                if (e.KeyCode == Keys.F1) { e.Handled = true; KilavuzForm.Goster(null); }
                else if (e.KeyCode == Keys.F5 || (e.Control && e.KeyCode == Keys.Enter)) { e.Handled = true; e.SuppressKeyPress = true; Gonder(); }
            };
            SosyalEkle(header, 870);
            header.Controls.Add(new Label { Text = "vMix Panel", Location = new Point(126, 22), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 20f), BackColor = Koyu });
            header.Controls.Add(new Label { Text = Dil.T("1–6 konuklu vMix yayın grafiği · isimler, gündem, kayan yazı, saat, logo", "vMix broadcast graphics for 1–6 guests · names, topic, ticker, clock, logo", "vMix-Sendegrafik für 1–6 Gäste · Namen, Thema, Laufschrift, Uhr, Logo"), Location = new Point(129, 64), AutoSize = true, ForeColor = AcikMavi, Font = new Font("Segoe UI", 10.5f), BackColor = Koyu });
            var lblBy = new Label { Text = "by Kamil Özgen  ·  Technoscope  ·  v" + Assembly.GetExecutingAssembly().GetName().Version.ToString(2), Location = new Point(129, 86), AutoSize = true, ForeColor = Color.FromArgb(120, 140, 170), Font = new Font("Segoe UI", 9f), BackColor = Koyu };
            header.Controls.Add(lblBy);
            Guncelleme.Bagla(this, lblBy, null, Baslik, "");

            // ---- Sekmeler ----
            string[] adlar = { Dil.T("Konuklar", "Guests", "Gäste"), Dil.T("Çıkışlar", "Outputs", "Ausgänge"), Dil.T("Yayın bilgileri", "Broadcast details", "Sendungsangaben"), Dil.T("Görünüm", "Appearance", "Aussehen"), "vMix", Dil.T("YouTube yorumları", "YouTube comments", "YouTube-Kommentare"), Dil.T("Soru kartı", "Question card", "Fragekarte"), Dil.T("Uzaktan kontrol", "Remote control", "Fernsteuerung"), Dil.T("Kontrol paneli", "Control panel", "Steuerpanel") };
            for (int i = 0; i < adlar.Length; i++)
            {
                int k = i;
                var b = new Button { Text = adlar[i], Location = new Point(12 + i * 120, 126), Size = new Size(117, 34), FlatStyle = FlatStyle.Flat, Tag = "sabit", Cursor = Cursors.Hand, Font = new Font("Segoe UI Semibold", 9f), TabStop = false };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (o, e) => SekmeSec(k);
                sekmeler.Add(b); Controls.Add(b);
                var p = new Panel { Location = new Point(12, 160), Size = new Size(956, 432), Visible = false };
                sayfalar.Add(p); Controls.Add(p);
            }
            KonuklarSayfasi(sayfalar[0]);
            DsfSayfasi(sayfalar[1]);
            YayinSayfasi(sayfalar[2]);
            GorunumSayfasi(sayfalar[3]);
            LogoSayfasi(sayfalar[4]);
            YorumlarSayfasi(sayfalar[5]);
            KontrolSayfasi(sayfalar[7]);
            TusSayfasi(sayfalar[8]);
            // v6.44: Kontrol paneli Technoscope Deck programına taşındı; sekme gizli, kayıtlı tuşlar ayar dosyasında korunur
            // v5.4: "Soru kartı" sekmesi kalktı (kart YouTube yorumları sekmesinde); v6.44'te kontrol paneli kalktı: 7 sekme tüm genişliğe yayılır
            sekmeler[6].Visible = false; sekmeler[8].Visible = false;
            for (int i = 0, g = 0; i < sekmeler.Count; i++) { if (i == 6 || i == 8) continue; /* Visible form açılmadan hep false */ sekmeler[i].Location = new Point(12 + g * 137, 126); sekmeler[i].Size = new Size(134, 34); g++; }

            // ---- Gönder ----
            btnGonder = new Button { Text = Dil.T("▶  Yayına gönder   (F5)", "▶  Send to air   (F5)", "▶  Auf Sendung   (F5)"), Location = new Point(12, 594), Size = new Size(280, 44), FlatStyle = FlatStyle.Flat, BackColor = Mavi, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11.5f), Tag = "sabit", Cursor = Cursors.Hand };
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.Click += (o, e) => Gonder();
            Controls.Add(btnGonder);
            chkOto = new CheckBox { Text = Dil.T("Her değişiklikte otomatik gönder", "Send automatically on every change", "Bei jeder Änderung automatisch senden"), Location = new Point(306, 606), AutoSize = true };
            Controls.Add(chkOto);
            lblDurum = new Label { Location = new Point(590, 596), Size = new Size(378, 40), TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI Semibold", 10f), Tag = "sabit", ForeColor = Metin };
            Controls.Add(lblDurum);
            lblAltDurum = new Label
            {
                Location = new Point(16, 642), Size = new Size(948, 20), ForeColor = Color.FromArgb(60, 70, 85),
                Text = Dil.T("Bilgileri girip \"Yayına gönder\"e basın. vMix'teki grafik yaklaşık 1 saniyede değişir; Reload gerekmez.",
                             "Enter the details and press \"Send to air\". The graphic in vMix changes in about 1 second; no Reload needed.",
                             "Angaben eintragen und \"Auf Sendung\" drücken. Die Grafik in vMix ändert sich nach etwa 1 Sekunde; kein Reload nötig.")
            };
            var chkTepsi = new CheckBox { Text = Dil.T("Çarpıya basınca kapanmasın, saatin yanında çalışsın", "Close button keeps it running next to the clock", "Schließen: neben der Uhr weiterlaufen"), Location = new Point(14, 665), AutoSize = true, Checked = Tema.Tepsi };
            chkTepsi.CheckedChanged += (o, e) => { Tema.Tepsi = chkTepsi.Checked; Kaydet(); };
            var chkBaslat = new CheckBox { Text = Dil.T("Windows ile başlat", "Start with Windows", "Mit Windows starten"), Location = new Point(14, 665), AutoSize = true, Checked = WindowsBaslat.Acik };
            chkBaslat.CheckedChanged += (o, e) =>
            {
                try { WindowsBaslat.Ayarla(chkBaslat.Checked); }
                catch (Exception ex) { lblAltDurum.Text = Dil.T("Ayarlanamadı: ", "Could not set: ", "Konnte nicht eingestellt werden: ") + ex.Message; }
            };
            var chkSaat = new CheckBox { Text = Dil.T("Windows açılışında saatin yanında başlasın", "At Windows start, stay next to the clock", "Beim Windows-Start neben der Uhr starten"), Location = new Point(14, 665), AutoSize = true, Checked = Tema.AcilisTepsi };
            chkSaat.CheckedChanged += (o, e) => { Tema.AcilisTepsi = chkSaat.Checked; Kaydet(); };
            Controls.AddRange(new Control[] { chkTepsi, chkBaslat, chkSaat });
            // v10.0: üç kutu tek satırda; yazı genişliği dile göre değişir, formun yazı tipi eklendikten sonra geçerli olur
            chkBaslat.Left = chkTepsi.Left + chkTepsi.PreferredSize.Width + 24;
            chkSaat.Left = chkBaslat.Left + chkBaslat.PreferredSize.Width + 24;
            Controls.Add(lblAltDurum);
            altRenk = lblAltDurum.ForeColor;
            // Uyarı varken başka bir bilgi yazılırsa birkaç saniye sonra uyarı geri gelir
            uyariZaman = new System.Windows.Forms.Timer { Interval = 6000 };
            uyariZaman.Tick += (o, e) => { uyariZaman.Stop(); if (konumUyarisi) lblAltDurum.Text = uyariMetni; };
            lblAltDurum.TextChanged += (o, e) =>
            {
                bool uyari = konumUyarisi && lblAltDurum.Text == uyariMetni;
                if (uyari) { if (lblAltDurum.ForeColor != Turuncu) altRenk = lblAltDurum.ForeColor; lblAltDurum.ForeColor = Turuncu; }
                else if (lblAltDurum.ForeColor == Turuncu) lblAltDurum.ForeColor = altRenk;
                lblAltDurum.Cursor = uyari ? Cursors.Hand : Cursors.Default;
                if (konumUyarisi && !uyari) { uyariZaman.Stop(); uyariZaman.Start(); }
            };
            lblAltDurum.Click += (o, e) => { if (konumUyarisi) KonumlariGoster(); };

            gecikme = new System.Windows.Forms.Timer { Interval = 500 };
            gecikme.Tick += (o, e) => { gecikme.Stop(); Gonder(); };

            if (!Demo) { A = Depo.Yukle(AyarDosyasi); Doldur(); }
            { if (A.SonHazir != "") HazirlariYenile(A.SonHazir); var ilkHazir = SeciliHazir(); yukluHazir = ilkHazir != null ? ilkHazir.Ad : null; if (yukluHazir != null) TabanAl(); YukleBoya(); }
            // Program güncellendiyse klasördeki şablonu da yenile (vMix'teki sayfa yeni sürümü görünce kendini yeniden yükler)
            if (!Demo && !Guncelleme.TestModu() && !string.IsNullOrEmpty(A.Klasor) && Cikti.Eski(A.Klasor))
                try
                {
                    Cikti.SablonKur(A.Klasor); Cikti.Yaz(A);
                    Durum("✓ " + Dil.T("Şablon bu sürüme güncellendi", "Template updated to this version", "Vorlage aktualisiert"), Tema.Yesil);   // v3.17: Doldur()'daki "şablon eski" uyarısı kalmasın
                    lblAltDurum.Text = Dil.T("Şablon bu sürüme güncellendi (v", "Template updated to this version (v", "Vorlage auf diese Version aktualisiert (v") + Cikti.SablonSurum + Dil.T("). vMix'teki grafik kendiliğinden yenilenir.", "). The graphic in vMix reloads by itself.", "). Die Grafik in vMix lädt sich selbst neu.");
                }
                catch (Exception ex)
                {
                    lblAltDurum.Text = Dil.T("Şablon kendiliğinden güncellenemedi: ", "The template could not be updated automatically: ", "Vorlage konnte nicht automatisch aktualisiert werden: ") + ex.Message;
                }
            if (A.PortTasindi && !Guncelleme.TestModu())
            {
                A.PortTasindi = false;
                Kaydet();
                Shown += (o, e) => MessageBox.Show(this, Dil.T("Kontrol adresinin portu 8099'dan 8090'a taşındı. 8099 vMix'in kendi TCP API portu ve onunla çakışıyordu.\n\nCompanion'daki Generic HTTP bağlantısında adresi http://localhost:8090/ olarak değiştirin.",
                    "The control address port moved from 8099 to 8090. 8099 is vMix's own TCP API port and clashed with it.\n\nChange the Generic HTTP connection in Companion to http://localhost:8090/.",
                    "Der Port der Steueradresse wurde von 8099 auf 8090 verlegt. 8099 ist der eigene TCP-API-Port von vMix und kollidierte damit.\n\nIn Companion die Generic-HTTP-Verbindung auf http://localhost:8090/ ändern."), Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Etkin = this;
            FormClosed += (o, e) => { if (Etkin == this) Etkin = null; };
            if (KontrolSunucu.Klasor == null)
                KontrolSunucu.Klasor = () => { var f = Etkin; return f == null ? "" : f.A.Klasor; };
            if (KontrolSunucu.Isleyici == null)
                KontrolSunucu.Isleyici = (yol, q) =>
                {
                    var f = Etkin;
                    if (f == null || f.IsDisposed) return "kapali";
                    string r = null;
                    try { f.Invoke((Action)(() => r = f.Komut(yol, q))); } catch { r = "hata"; }
                    return r;
                };
            if (!KontrolSunucu.Calisiyor) KontrolBaslat(); else KontrolDurumu();
            sekme = Program.SonSekme;
            SekmeSec(sekme);

            // Her değişiklik: kaydedilmemiş işareti, otomatik moddaysa kısa gecikmeyle gönder
            EventHandler degis = (o, e) => Degisti();
            foreach (var t in txtAd.Concat(txtUnvan).Concat(new[] { txtEtiket, txtBaslik, txtKayan, txtUst, txtCanli, txtYer })) t.TextChanged += degis;
            foreach (var c in chkGoster.Concat(new[] { chkUst, chkCanli, chkSaat, chkYer })) c.CheckedChanged += degis;
            foreach (var c in cmbSaat) c.SelectedIndexChanged += degis;
            nudSure.ValueChanged += degis;
            nudBoyut.ValueChanged += degis;
            nudKayanBoyut.ValueChanged += degis;
            nudGundemBoyut.ValueChanged += degis;
            nudEtiketBoyut.ValueChanged += degis;
            nudUnvanBoyut.ValueChanged += degis;
            cmbUnvanYeri.SelectedIndexChanged += degis;
            cmbArka.SelectedIndexChanged += (o, e) => { ArkaDurumu(); if (!yukleniyor && cmbArka.SelectedIndex == 3 && (A.ArkaResim == "" || !File.Exists(A.ArkaResim))) ArkaResimSec(); degis(o, e); };
            txtArka1.TextChanged += (o, e) => { ArkaDurumu(); degis(o, e); };
            txtArka2.TextChanged += (o, e) => { ArkaDurumu(); degis(o, e); };
            cmbIsimlik.SelectedIndexChanged += (o, e) => { if (yukleniyor) return; A.IsimlikYeri = cmbIsimlik.SelectedIndex; onizleme.Invalidate(); IsimlikKontrol(); Degisti(); };
            chkKayan.CheckedChanged += degis;
            nudKalinlik.ValueChanged += (o, e) => { onizleme.Invalidate(); Degisti(); };
            nudRadius.ValueChanged += degis;
            chkKose.CheckedChanged += degis;
            chkParlama.CheckedChanged += degis;
            cmbIsimFont.TextChanged += degis;
            cmbUnvanFont.TextChanged += degis;
            cmbBilgiFont.TextChanged += degis;
            chkAbone.CheckedChanged += degis; nudAbone.ValueChanged += degis;
            txtYer.TextChanged += (o, e) => { if (!yukleniyor && txtYer.Text.Trim() != "" && !chkYer.Checked) chkYer.Checked = true; };
            cmbLogo.SelectedIndexChanged += (o, e) => { LogoDurumu(); Degisti(); };
            cmbSekil.SelectedIndexChanged += degis;
            cmbCoz.SelectedIndexChanged += (o, e) => { Degisti(); lblAltDurum.Text = Dil.T("vMix'te bu girişin Width / Height değerleri de ", "Also set Width / Height of this input in vMix to ", "In vMix auch Width / Height dieses Eingangs auf ") + CozYazi() + Dil.T(" olmalı.", ".", " stellen."); };
            nudSayi.ValueChanged += (o, e) => { if (yukleniyor) return; A.Sayi = (int)nudSayi.Value; DuzenleriDoldur(); SatirlariGoster(); onizleme.Invalidate(); IsimlikKontrol(); Degisti(); };
            cmbDuzen.SelectedIndexChanged += (o, e) => { if (yukleniyor) return; DuzenAl(); onizleme.Invalidate(); Degisti(); };
            cmbOran.SelectedIndexChanged += (o, e) => { if (yukleniyor) return; A.Oran = cmbOran.SelectedIndex; onizleme.Invalidate(); Degisti(); };
            chkOto.CheckedChanged += (o, e) => { A.Otomatik = chkOto.Checked; Kaydet(); if (chkOto.Checked && degisti) Gonder(); };

            Shown += (o, e) => OlcekBaslat();
            ResizeBegin += (o, e) => surukleniyor = true;
            ResizeEnd += (o, e) => { surukleniyor = false; OlcekGuncelle(); };
            // v12.0: fareyle çekme dışındaki boyut değişiklikleri de (tam ekrandan dönüş, başka program); Windows işini bitirince uyar
            SizeChanged += (o, e) =>
            {
                if (surukleniyor || olcekleniyor || olcekBekliyor || bazIstemci.Width == 0 || !IsHandleCreated) return;
                olcekBekliyor = true;
                BeginInvoke((Action)(() => { olcekBekliyor = false; OlcekGuncelle(); }));
            };
            FormClosing += (o, e) =>
            {
                Tema.TusAcikti = tusPencere != null && tusPencere.Visible;
                Topla(); Kaydet();
                Program.SonSekme = sekme;
                if (TepsiyeGider(e.CloseReason, Tema.Tepsi, Program.Yeniden, cikiliyor)) { e.Cancel = true; TepsiyeKucult(); return; }
                if (degisti && !Demo && !Program.Yeniden)
                {
                    var c = MessageBox.Show(this, Dil.T("Gönderilmemiş değişiklikler var. Kapatmadan önce yayına gönderilsin mi?", "There are unsent changes. Send them to air before closing?", "Es gibt nicht gesendete Änderungen. Vor dem Schließen senden?"),
                        Baslik, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (c == DialogResult.Cancel) { e.Cancel = true; cikiliyor = false; }
                    else if (c == DialogResult.Yes) Gonder();
                }
            };
            FormClosed += (o, e) => TepsiKaldir();
            TekKopyaBekle();
            if (Program.Acilista)
            {
                Program.Acilista = false; Opacity = 0;   // pencere görünüp kaybolmasın
                Shown += (o, e) => BeginInvoke((Action)(() => { TepsiyeKucult(); Opacity = 1; }));
            }
        }

        // ---- v8.0: saatin yanındaki simge (yalnız ana pencere gizliyken) ----
        NotifyIcon tepsi; bool cikiliyor;
        const string GosterAdi = "TechnoscopeVmixPanel.Goster";
        // Yalnız kullanıcının çarpısı küçültür: güncelleme, Windows'un kapanması ve dil / tema yenilemesi kapatır
        internal static bool TepsiyeGider(CloseReason neden, bool secili, bool yeniliyor, bool cikis) { return secili && neden == CloseReason.UserClosing && !yeniliyor && !cikis; }
        void TepsiyeKucult()
        {
            Hide();
            if (tepsi == null)
            {
                var menu = new ContextMenuStrip();
                menu.Items.Add(Dil.T("Programı aç", "Open", "Öffnen"), null, (o, e) => AnaGoster());
                menu.Items.Add(Dil.T("Çıkış", "Exit", "Beenden"), null, (o, e) =>
                {
                    if (degisti) AnaGoster();   // "gönderilmemiş değişiklikler" sorusu pencereyle birlikte çıksın
                    cikiliyor = true; Close();
                });
                tepsi = new NotifyIcon { Icon = Icon ?? SystemIcons.Application, Text = KisaAd, ContextMenuStrip = menu, Visible = true };
                tepsi.MouseClick += (o, e) => { if (e.Button == MouseButtons.Left) AnaGoster(); };
            }
        }
        void TepsiKaldir()
        {
            if (tepsi != null)
            {
                var menu = tepsi.ContextMenuStrip; tepsi.Visible = false; tepsi.Dispose(); tepsi = null;
                if (menu != null && IsHandleCreated && !IsDisposed) BeginInvoke((Action)menu.Dispose);   // menü kendi tıklaması bitmeden atılmasın
            }
        }
        void AnaGoster()
        {
            Show(); if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate(); TepsiKaldir();
        }
        // v9.0: tek kopya. İlk açılan program işareti tutar; sonradan açılan, onu öne çağırıp kapanır
        static EventWaitHandle tekKopya;
        [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int islem);
        internal static bool TekKopyaAl(string ad)
        {
            bool ilk;
            var h = new EventWaitHandle(false, EventResetMode.AutoReset, ad, out ilk);
            if (ilk) tekKopya = h; else h.Close();
            return ilk;
        }
        // Program açılırken: false dönerse ikinci kopyadır, kapanmalıdır. Güncellemenin açtığı yeni sürüm her zaman devam eder.
        internal static bool IlkKopya(string[] args)
        {
            try
            {
                bool guncelleme = Array.IndexOf(args, "--eskisini-sil") >= 0;
                if (TekKopyaAl(GosterAdi)) return true;
                if (guncelleme) { tekKopya = EventWaitHandle.OpenExisting(GosterAdi); return true; }
                if (args.Length == 0)   // Windows açılışındaki ikinci kopya pencereyi öne getirmez
                {
                    try { AllowSetForegroundWindow(-1); } catch { }
                    using (var h = EventWaitHandle.OpenExisting(GosterAdi)) h.Set();
                }
                return false;
            }
            catch { return true; }
        }
        void TekKopyaBekle()
        {
            if (tekKopya == null) return;
            var saat = new System.Windows.Forms.Timer { Interval = 300 };
            saat.Tick += (o, e) => { if (tekKopya.WaitOne(0)) AnaGoster(); };
            FormClosed += (o, e) => saat.Dispose();
            saat.Start();
        }

        // ---- v5.1: orantılı pencere boyutu ----
        float olcek = 1f, yatay = 1f;   // yatay: tam ekranda içerik enine yayılır (v13.0), pencerede olcek ile aynı
        bool olcekleniyor, surukleniyor, olcekBekliyor;
        Size bazIstemci;
        Font bazFont;
        readonly Dictionary<Control, Rectangle> bazYer = new Dictionary<Control, Rectangle>();
        readonly Dictionary<Control, Font> bazYazi = new Dictionary<Control, Font>();
        readonly Dictionary<ListView, int> bazSutun = new Dictionary<ListView, int>();   // son sütunun ilk eni

        // Enine yayılınca biçimi bozulacaklar: resimler, 16:9 ön izlemeler, kareye yakın düğmeler
        static bool OranSabit(Control c, Rectangle b)
        {
            return c is PictureBox || c is Button && b.Width < b.Height * 1.5f || c is Panel && b.Height > 0 && Math.Abs(b.Width / (float)b.Height - 16f / 9) < 0.01f;
        }

        void OlcekBaslat()
        {
            if (bazIstemci.Width > 0) return;
            bazIstemci = ClientSize; bazFont = Font;   // Windows ekran ölçeği uygulandıktan sonraki hali
            Action<Control> gez = null;
            gez = c => { foreach (Control x in c.Controls) { bazYer[x] = x.Bounds; var lv = x as ListView; if (lv != null && lv.Columns.Count > 0) bazSutun[lv] = lv.Columns[lv.Columns.Count - 1].Width; if (!ReferenceEquals(x.Font, c.Font)) bazYazi[x] = x.Font; gez(x); } };
            gez(this);
            MinimumSize = SizeFromClientSize(new Size((int)(bazIstemci.Width * 0.7f), (int)(bazIstemci.Height * 0.7f)));
            if (Tema.Olcek != 100) OlcekAyarla(Tema.Olcek / 100f, true);
        }

        void OlcekGuncelle()
        {
            if (bazIstemci.Width == 0 || olcekleniyor || WindowState == FormWindowState.Minimized) return;
            float h = Math.Min(ClientSize.Width / (float)bazIstemci.Width, ClientSize.Height / (float)bazIstemci.Height);
            OlcekAyarla(h, WindowState == FormWindowState.Normal);
        }

        public void OlcekAyarla(float hedef, bool pencereyiUydur)
        {
            if (bazIstemci.Width == 0) OlcekBaslat();
            hedef = Math.Max(0.7f, Math.Min(3f, hedef));
            float en = WindowState == FormWindowState.Maximized ? Math.Max(hedef, ClientSize.Width / (float)bazIstemci.Width) : hedef;
            olcekleniyor = true;
            try
            {
                if (Math.Abs(hedef - olcek) > 0.005f || Math.Abs(en - yatay) > 0.0005f)
                {
                    SuspendLayout();
                    Font = new Font(bazFont.FontFamily, bazFont.Size * hedef, bazFont.Style);
                    foreach (var kv in bazYazi) kv.Key.Font = new Font(kv.Value.FontFamily, kv.Value.Size * hedef, kv.Value.Style);
                    foreach (var kv in bazYer)
                    {
                        var b = kv.Value; var c = kv.Key;
                        var yer = new Point((int)Math.Round(b.X * en), (int)Math.Round(b.Y * hedef));
                        if (c.AutoSize && !(c is TextBoxBase)) c.Location = yer;   // yazı kutusunda AutoSize yalnız yüksekliktir
                        else c.Bounds = new Rectangle(yer, new Size((int)Math.Round(b.Width * (OranSabit(c, b) ? hedef : en)), (int)Math.Round(b.Height * hedef)));
                    }
                    foreach (var kv in bazSutun)
                    {
                        int diger = 0; for (int i = 0; i < kv.Key.Columns.Count - 1; i++) diger += kv.Key.Columns[i].Width;
                        kv.Key.Columns[kv.Key.Columns.Count - 1].Width = en > hedef + 0.01f ? Math.Max(kv.Value, kv.Key.ClientSize.Width - diger - SystemInformation.VerticalScrollBarWidth) : kv.Value;
                    }
                    olcek = hedef; yatay = en;
                    ResumeLayout(true);
                    Invalidate(true);
                }
                if (pencereyiUydur) ClientSize = new Size((int)Math.Round(bazIstemci.Width * olcek), (int)Math.Round(bazIstemci.Height * olcek));
                Tema.Olcek = (int)Math.Round(olcek * 100);
            }
            finally { olcekleniyor = false; }
            // v12.0: Windows pencereyi ekrana sığdırmak için küçülttüyse içerik de küçülür
            // (ClientSize atandıktan sonra istenen değeri verir; gerçek boy Size ile bulunur)
            var kenar = SizeFromClientSize(Size.Empty);
            float sigan = Math.Min((Width - kenar.Width) / (float)bazIstemci.Width, (Height - kenar.Height) / (float)bazIstemci.Height);
            if (pencereyiUydur && olcek > 0.7f && sigan < olcek - 0.01f) OlcekAyarla(sigan, true);
        }

        void YenidenAc()
        {
            Topla();
            Kaydet();
            Program.Yeniden = true;
            Program.SonKonum = Location;
            Program.SonSekme = sekme;
            BeginInvoke((Action)Close);
        }

        // ---- Sekme düğmeleri ----
        void SekmeSec(int i)
        {
            if (i == 6) i = 5;   // v5.4: soru kartı YouTube yorumları sekmesinde
            if (i == 8) i = 0;   // v6.44: kontrol paneli artık Technoscope Deck'te
            sekme = Math.Max(0, Math.Min(sayfalar.Count - 1, i));
            for (int k = 0; k < sayfalar.Count; k++) sayfalar[k].Visible = k == sekme;
            if (sekme == 7) KompDurumYaz();
            SekmeBoya();
        }

        void SekmeBoya()
        {
            for (int k = 0; k < sekmeler.Count; k++)
            {
                bool secili = k == sekme;
                sekmeler[k].BackColor = secili ? Tema.Yuzey : (Tema.Koyu ? Color.FromArgb(44, 47, 53) : Color.FromArgb(226, 231, 238));
                sekmeler[k].ForeColor = secili ? (Tema.Koyu ? Color.FromArgb(120, 190, 255) : Mavi) : Tema.Ikincil;
                sekmeler[k].FlatAppearance.MouseOverBackColor = secili ? Tema.Yuzey : (Tema.Koyu ? Color.FromArgb(54, 58, 66) : Color.FromArgb(214, 221, 230));
            }
        }

        static Label Gri(string t, int x, int y) { return new Label { Text = t, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(60, 70, 85) }; }
        static Label Gri(string t, int x, int y, int w, int h) { return new Label { Text = t, Location = new Point(x, y), Size = new Size(w, h), ForeColor = Color.FromArgb(60, 70, 85) }; }

        // ---- Sayfa 1: Konuklar ----
        void KonuklarSayfasi(Panel p)
        {
            p.Controls.Add(new Label { Text = Dil.T("Konuk sayısı", "Guests", "Gäste"), Location = new Point(12, 17), AutoSize = true });
            nudSayi = new NumericUpDown { Location = new Point(112, 14), Size = new Size(52, 26), Minimum = 1, Maximum = Ayar.EnFazla, Value = 3 };
            // v4.8: Yerleşim, Pencere konumları ve küçük resim (ana çıkış) gizli; çıkışlar Çıkışlar sekmesinde
            cmbDuzen = new ComboBox { Location = new Point(256, 14), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };
            cmbOran = new ComboBox { Location = new Point(520, 14), Size = new Size(210, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbOran.Items.AddRange(new object[] { Dil.T("Alanı doldur", "Fill the area", "Fläche füllen"), Dil.T("16:9 kamera oranı", "16:9 camera ratio", "16:9 Kameraformat") });
            ipucu.SetToolTip(cmbOran, Dil.T("16:9: çerçeveler kamera görüntüsüyle aynı oranda olur, vMix'te kırpma gerekmez.", "16:9: frames match the camera picture, no cropping in vMix.", "16:9: Rahmen im Kameraformat, kein Beschneiden in vMix nötig."));
            var btnKonum = new Button { Text = Dil.T("Pencere konumları…", "Window positions…", "Fensterpositionen…"), Location = new Point(12, 52), Size = new Size(170, 30), FlatStyle = FlatStyle.System, Visible = false };
            ipucu.SetToolTip(btnKonum, Dil.T("vMix'te kameraları yerleştirmek için her pencerenin piksel konumu", "Pixel position of each window for placing cameras in vMix", "Pixelposition jedes Fensters zum Platzieren der Kameras in vMix"));
            btnKonum.Click += (o, e) => KonumlariGoster();
            ipucu.SetToolTip(nudSayi, Dil.T("Konuk sayısını değiştirince pencereler kendiliğinden yerleşir.", "Changing the number of guests arranges the windows automatically.", "Beim Ändern der Gästezahl ordnen sich die Fenster automatisch an."));
            // Hazır yayın ayarları
            p.Controls.Add(new Label { Text = Dil.T("Hazır ayar", "Preset", "Vorlage"), Location = new Point(12, 58), AutoSize = true });
            cmbHazir = new ComboBox { Location = new Point(92, 54), Size = new Size(140, 26), DropDownWidth = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            ipucu.SetToolTip(cmbHazir, Dil.T("Kayıtlı yayın ayarları: konuklar, başlık, kayan yazı, renkler, logo, düzen", "Saved broadcast setups: guests, topic, ticker, colours, logo, layout", "Gespeicherte Sendungsvorlagen: Gäste, Thema, Laufschrift, Farben, Logo, Anordnung"));
            var btnHazirUygula = new Button { Text = Dil.T("Yükle", "Load", "Laden"), Location = new Point(238, 52), Size = new Size(72, 30), FlatStyle = FlatStyle.System };
            btnHazirYukle = btnHazirUygula;
            cmbHazir.SelectedIndexChanged += (o, e) => YukleBoya();
            // v3.12: Güncelle = seçili hazır ayarın üzerine yaz (sorar); Farklı kaydet… = yeni adla
            var btnHazirGuncelle = new Button { Text = Dil.T("Güncelle", "Update", "Aktualisieren"), Location = new Point(314, 52), Size = new Size(80, 30), FlatStyle = FlatStyle.System };
            btnHazirGuncelleRef = btnHazirGuncelle;
            var btnHazirKaydet = new Button { Text = Dil.T("Farklı kaydet…", "Save as…", "Speichern unter…"), Location = new Point(398, 52), Size = new Size(112, 30), FlatStyle = FlatStyle.System };
            var btnHazirSil = new Button { Text = Dil.T("Sil", "Delete", "Löschen"), Location = new Point(514, 52), Size = new Size(54, 30), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnHazirUygula, Dil.T("Seçili hazır ayarı forma yükle (yayına \"Yayına gönder\" ile gider)", "Load the selected preset into the form (goes to air with \"Send to air\")", "Gewählte Vorlage laden (geht mit \"Auf Sendung\" auf Sendung)"));
            ipucu.SetToolTip(btnHazirKaydet, Dil.T("Şu anki konukları, yazıları, renkleri, logoyu ve düzeni bir adla sakla", "Save the current guests, texts, colours, logo and layout under a name", "Aktuelle Gäste, Texte, Farben, Logo und Anordnung unter einem Namen speichern"));
            btnHazirUygula.Click += (o, e) => HazirUygula();
            ipucu.SetToolTip(btnHazirGuncelle, Dil.T("Seçili hazır ayarın üzerine şu anki ayarları yaz", "Overwrite the selected preset with the current settings", "Gewählte Vorlage mit den aktuellen Einstellungen überschreiben"));
            btnHazirKaydet.Click += (o, e) => HazirKaydet();
            btnHazirGuncelle.Click += (o, e) => HazirGuncelle();
            btnHazirSil.Click += (o, e) => HazirSil();
            p.Controls.AddRange(new Control[] { cmbHazir, btnHazirUygula, btnHazirGuncelle, btnHazirKaydet, btnHazirSil });
            onizleme = new PictureBox { Location = new Point(758, 8), Size = new Size(186, 105), BackColor = Color.FromArgb(40, 44, 52), Tag = "sabit", Visible = false };
            onizleme.Paint += OnizlemeCiz;
            p.Controls.AddRange(new Control[] { nudSayi, cmbDuzen, btnKonum, onizleme });   // cmbOran: "Alanı doldur" kalktı, gösterilmez

            int y0 = 122;
            p.Controls.Add(Gri(Dil.T("İsim", "Name", "Name"), 36, y0));
            p.Controls.Add(Gri(Dil.T("Unvan", "Title", "Funktion"), 312, y0));
            p.Controls.Add(Gri(Dil.T("Konuk listesinden seç", "Pick from guest list", "Aus Gästeliste wählen"), 588, y0));
            for (int i = 0; i < Ayar.EnFazla; i++)
            {
                int k = i, y = y0 + 22 + i * 31;
                var no = new Label { Text = (i + 1).ToString(), Location = new Point(14, y + 3), AutoSize = true, Font = new Font("Segoe UI Semibold", 10f) };
                txtAd[i] = new TextBox { Location = new Point(36, y), Size = new Size(268, 26) };
                txtUnvan[i] = new TextBox { Location = new Point(312, y), Size = new Size(268, 26) };
                cmbListe[i] = new ComboBox { Location = new Point(588, y), Size = new Size(218, 26), DropDownStyle = ComboBoxStyle.DropDownList };
                var bEkle = new Button { Text = "+", Location = new Point(812, y - 1), Size = new Size(30, 27), FlatStyle = FlatStyle.System };
                var bSil = new Button { Text = "−", Location = new Point(844, y - 1), Size = new Size(30, 27), FlatStyle = FlatStyle.System };
                chkGoster[i] = new CheckBox { Location = new Point(898, y + 4), Size = new Size(20, 20), Checked = true };
                ipucu.SetToolTip(bEkle, Dil.T("Bu konuğu listeye kaydet", "Save this guest to the list", "Diesen Gast in der Liste speichern"));
                ipucu.SetToolTip(bSil, Dil.T("Seçili kişiyi listeden sil", "Remove the selected person from the list", "Ausgewählte Person aus der Liste löschen"));
                cmbListe[i].SelectionChangeCommitted += (o, e) => ListedenSec(k);
                bEkle.Click += (o, e) => ListeyeEkle(k);
                bSil.Click += (o, e) => ListedenSil(k);
                satir[i] = new Control[] { no, txtAd[i], txtUnvan[i], cmbListe[i], bEkle, bSil };   // isimlik aç / kapat: kontrol paneli
                p.Controls.AddRange(satir[i]);
            }
        }

        void DuzenleriDoldur()
        {
            var s = Yerlesim.Secenekler(A.Sayi);
            var simdiki = Yerlesim.Gecerli(A.Duzen, A.Sayi);
            bool eski = yukleniyor; yukleniyor = true;
            cmbDuzen.Items.Clear();
            foreach (var x in s) cmbDuzen.Items.Add(Yerlesim.Ad(x));
            cmbDuzen.SelectedIndex = Math.Max(0, s.FindIndex(x => x.SequenceEqual(simdiki)));
            cmbDuzen.Enabled = s.Count > 1;
            yukleniyor = eski;
            DuzenAl();
        }

        void DuzenAl()
        {
            var s = Yerlesim.Secenekler(A.Sayi);
            A.Duzen = Yerlesim.Metin(s[Math.Max(0, Math.Min(s.Count - 1, cmbDuzen.SelectedIndex))]);
        }

        void SatirlariGoster()
        {
            for (int i = 0; i < Ayar.EnFazla; i++) foreach (var c in satir[i]) c.Visible = i < A.Sayi;
        }

        // Yerleşimin küçük resmi (seçili renklerle)
        void OnizlemeCiz(object o, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float k = onizleme.Width / 1920f;
            Func<int, Color> renk = i => { try { return ColorTranslator.FromHtml(Cikti.Hex(txtRenk[i] == null ? A.Renk[i] : txtRenk[i].Text, Ayar.RenkVarsayilan[i])); } catch { return Color.Gray; } };
            using (var zemin = new System.Drawing.Drawing2D.LinearGradientBrush(onizleme.ClientRectangle, Color.FromArgb(58, 64, 74), Color.FromArgb(34, 38, 46), 90f))
                g.FillRectangle(zemin, onizleme.ClientRectangle);
            int sayi = (int)nudSayi.Value;
            bool icerde = Yerlesim.Icerde(Math.Max(0, cmbIsimlik.SelectedIndex), sayi);
            var p = Yerlesim.Hesapla(Yerlesim.Gecerli(A.Duzen, sayi), cmbOran.SelectedIndex < 0 ? 0 : cmbOran.SelectedIndex, icerde);
            using (var cer = new Pen(renk(9), Math.Max(1f, (float)nudKalinlik.Value * k * 2)))
            using (var kj = new SolidBrush(renk(3)))
            using (var serit = new SolidBrush(renk(4)))
                foreach (var w in p)
                {
                    var r = new RectangleF((float)w.X * k, (float)(w.Y + w.H + w.Kg) * k, (float)w.W * k, Math.Max(2f, w.Kh * k));
                    g.FillRectangle(kj, r);
                    g.FillRectangle(serit, r.X, r.Y, 1.5f, r.Height);
                    // İçeride: çerçeve kamerayı ve isimliği birlikte sarar
                    g.DrawRectangle(cer, (float)w.X * k, (float)w.Y * k, (float)w.W * k, (float)(w.H + (w.Icerde ? w.Kh : 0)) * k);
                }
            using (var bant = new SolidBrush(renk(2)))
            using (var cer = new Pen(renk(1)))
            {
                var r = new RectangleF(48 * k, 944 * k, 1824 * k, 112 * k);
                g.FillRectangle(bant, r); g.DrawRectangle(cer, r.X, r.Y, r.Width, r.Height);
            }
        }

        void KonumlariGoster() { KonumlariGoster(false, 0); }
        void KonumlariGoster(bool dsf) { KonumlariGoster(dsf, 0); }

        // dsf: Konuklar + Video çıkışının pencereleri ve en sonda video alanı
        // sabit: 0 = ana çıkış, 3…6 = hazır çıkış (&k=…)
        void KonumlariGoster(bool dsf, int sabit)
        {
            Topla();
            int olcek = A.Cozunurluk == 1 ? 1 : 2, satirH = 104;
            Pencere video = new Pencere(); Pencere? bosK;
            var p = sabit > 0 ? (dsf ? Dsf.Hesapla(A, sabit, out video, out bosK) : Yerlesim.Sabit(A, sabit)) : dsf ? Dsf.Hesapla(A, out video) : Yerlesim.Hesapla(A);
            int sonrakiSabit = sabit;
            int n = p.Count + (dsf ? 1 : 0);
            string sonraki = null;
            int icerikH = n * satirH;
            int gorunur = Math.Min(icerikH, 520);
            using (var f = new Form
            {
                Text = Dil.T("Pencere konumları · vMix katman değerleri", "Window positions · vMix layer values", "Fensterpositionen · vMix-Ebenenwerte"),
                StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false, ClientSize = new Size(1060, 118 + gorunur + 92), Font = Font
            })
            {
                // Sekmeler: Normal / Konuklar + Video
                var bNormal = new Button { Text = Dil.T("Normal", "Normal", "Normal"), Location = new Point(12, 8), Size = new Size(140, 30), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9.5f), Tag = "sabit", Cursor = Cursors.Hand };
                var bDsf = new Button { Text = Dil.T("Konuklar + Video", "Guests + Video", "Gäste + Video"), Location = new Point(156, 8), Size = new Size(140, 30), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9.5f), Tag = "sabit", Cursor = Cursors.Hand };
                foreach (var tb in new[] { bNormal, bDsf })
                {
                    bool secili = (tb == bDsf) == dsf;
                    tb.FlatAppearance.BorderSize = 0; tb.BackColor = secili ? Mavi : Color.FromArgb(214, 221, 230); tb.ForeColor = secili ? Color.White : Color.FromArgb(40, 50, 65);
                }
                bNormal.Click += (o, e) => { if (dsf) { sonraki = "normal"; f.Close(); } };   // sonrakiSabit aynı kalır
                bDsf.Click += (o, e) => { if (!dsf) { sonraki = "dsf"; f.Close(); } };
                f.Controls.Add(bNormal); f.Controls.Add(bDsf);
                // Hangi çıkış: ana çıkış ya da 3 / 4 / 5 / 6 konuklu hazır çıkış
                f.Controls.Add(new Label { Text = Dil.T("Çıkış", "Output", "Ausgang"), Location = new Point(316, 14), AutoSize = true });
                var cmbCikis = new ComboBox { Location = new Point(364, 10), Size = new Size(220, 26), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbCikis.Items.Add(Dil.T("Ana çıkış", "Main output", "Hauptausgang"));
                foreach (int sn in Yerlesim.SabitSayilar) cmbCikis.Items.Add(Dil.T("Hazır çıkış · ", "Preset output · ", "Fester Ausgang · ") + sn + Dil.T(" konuk", " guests", " Gäste"));
                cmbCikis.SelectedIndex = sabit > 0 ? Array.IndexOf(Yerlesim.SabitSayilar, sabit) + 1 : 0;
                cmbCikis.SelectedIndexChanged += (o, e) => { int si = cmbCikis.SelectedIndex; int yeni = si > 0 ? Yerlesim.SabitSayilar[si - 1] : 0; if (yeni != sabit) { sonrakiSabit = yeni; sonraki = dsf ? "dsf" : "normal"; f.Close(); } };
                f.Controls.Add(cmbCikis);
                f.Controls.Add(new Label
                {
                    Location = new Point(12, 50), Size = new Size(1036, 60), ForeColor = Color.FromArgb(60, 70, 85),
                    Text = Dil.T("En kolayı: \"vMix'e kopyala\"ya basın, vMix'te grafik girişinin Position sekmesinde katmanı seçip Paste'e basın. Ya da sayıya tıklayınca sadece o sayı kopyalanır; vMix'te ilgili kutuya yapıştırın (Ctrl+V). Move değerleri: grafik girişi → Layers → katmanı seçin → Move. Crop değerleri: Position → Cropping açık. Çıkış: ",
                                 "Easiest: press \"Copy for vMix\", then in vMix on the graphic input's Position tab pick the layer and press Paste. Or choose each guest's camera resolution; clicking a number copies just that number; paste it into the matching box in vMix (Ctrl+V). Move values: graphic input → Layers → select the layer → Move. Crop values: Position → Cropping on. Output: ",
                                 "Am einfachsten: \"Für vMix kopieren\" drücken, dann in vMix im Reiter Position des Grafik-Eingangs die Ebene wählen und Paste drücken. Oder: Kameraauflösung je Gast wählen; ein Klick auf eine Zahl kopiert nur diese Zahl; in vMix ins passende Feld einfügen (Strg+V). Move-Werte: Grafik-Eingang → Layers → Ebene wählen → Move. Crop-Werte: Position → Cropping an. Ausgabe: ")
                           + (olcek == 2 ? "3840 × 2160" : "1920 × 1080")
                });
                var liste = new Panel { Location = new Point(0, 116), Size = new Size(1060, gorunur), AutoScroll = icerikH > gorunur };
                f.Controls.Add(liste);
                var kopyaIpucu = new ToolTip();
                for (int i = 0; i < n; i++)
                {
                    int k = i, y = i * satirH;
                    bool vid = i >= p.Count;
                    Pencere pk = vid ? video : p[i];
                    string ad = vid ? "" : A.K[i].Ad.Trim();
                    liste.Controls.Add(new Label { Text = vid ? "Video" : Dil.T("Konuk ", "Guest ", "Gast ") + (i + 1) + (ad != "" ? " · " + ad : ""), Location = new Point(12, y + 6), Size = new Size(200, 22), Font = new Font("Segoe UI Semibold", 10f), AutoEllipsis = true });
                    var cmb = new ComboBox { Location = new Point(12, y + 32), Size = new Size(150, 26), DropDownStyle = ComboBoxStyle.DropDown, Text = vid ? "1920 × 1080" : A.Kamera[i].Replace("x", " × ") };
                    cmb.Items.AddRange(new object[] { "1920 × 1080", "3840 × 2160", "4096 × 2160", "1280 × 720", "2560 × 1440", "1080 × 1920" });
                    ipucu.SetToolTip(cmb, Dil.T("vMix'teki kamera girişinin çözünürlüğü (listede yoksa yazın, örn. 2048 × 1080)", "Resolution of the camera input in vMix (type it if not listed, e.g. 2048 × 1080)", "Auflösung des Kameraeingangs in vMix (eintippen, falls nicht in der Liste, z. B. 2048 × 1080)"));
                    liste.Controls.Add(new Label { Text = Dil.T("kamera", "camera", "Kamera"), Location = new Point(166, y + 35), AutoSize = true, ForeColor = Color.FromArgb(60, 70, 85) });
                    liste.Controls.Add(new Label { Text = "Layers → Move", Location = new Point(240, y + 10), Size = new Size(120, 22), Font = new Font("Segoe UI Semibold", 9f) });
                    liste.Controls.Add(new Label { Text = "Position → Crop", Location = new Point(240, y + 46), Size = new Size(120, 22), Font = new Font("Segoe UI Semibold", 9f) });
                    string[] adlar = { "X", "Y", "Width", "Height", "X1", "Y1", "X2", "Y2" };
                    var dugme = new Button[8];
                    for (int j = 0; j < 8; j++)
                    {
                        dugme[j] = new Button { Location = new Point(364 + (j % 4) * 130, y + 6 + (j / 4) * 36), Size = new Size(124, 30), FlatStyle = FlatStyle.System, Font = new Font("Consolas", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
                        var d = dugme[j]; string etiket = adlar[j];
                        d.Click += (o, e) =>
                        {
                            var deger = (string)d.Tag;
                            if (string.IsNullOrEmpty(deger)) return;
                            try { Clipboard.SetText(deger); } catch { return; }
                            d.Text = "✓ " + Dil.T("kopyalandı", "copied", "kopiert");
                            var t = new System.Windows.Forms.Timer { Interval = 900 };
                            t.Tick += (o2, e2) => { t.Stop(); t.Dispose(); if (!d.IsDisposed) d.Text = etiket + "  " + (string)d.Tag; };
                            t.Start();
                        };
                        kopyaIpucu.SetToolTip(d, Dil.T("Tıkla: bu sayıyı kopyala", "Click: copy this number", "Klick: diese Zahl kopieren"));
                        liste.Controls.Add(d);
                    }
                    var bilgi = new Label { Location = new Point(12, y + 66), Size = new Size(1020, 20), ForeColor = Color.FromArgb(60, 70, 85), Font = new Font("Segoe UI", 8.5f) };
                    liste.Controls.Add(bilgi);
                    string vmixYazi = Dil.T("vMix'e kopyala", "Copy for vMix", "Für vMix kopieren");
                    var btnVmix = new Button { Text = vmixYazi, Location = new Point(886, y + 6), Size = new Size(150, 66), FlatStyle = FlatStyle.Flat, BackColor = Mavi, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10f), Tag = "sabit", Cursor = Cursors.Hand };
                    btnVmix.FlatAppearance.BorderSize = 0;
                    string xml = null;
                    btnVmix.Click += (o, e) =>
                    {
                        if (xml == null) return;
                        try { Clipboard.SetText(xml); } catch { return; }
                        UyariKaldir();
                        btnVmix.Text = "✓ " + Dil.T("kopyalandı", "copied", "kopiert");
                        var t = new System.Windows.Forms.Timer { Interval = 1100 };
                        t.Tick += (o2, e2) => { t.Stop(); t.Dispose(); if (!btnVmix.IsDisposed) btnVmix.Text = vmixYazi; };
                        t.Start();
                    };
                    liste.Controls.Add(btnVmix);
                    Action yaz = () =>
                    {
                        int kw, kh;
                        if (!Cikti.KameraCoz(cmb.Text, out kw, out kh))
                        {
                            foreach (var d in dugme) { d.Tag = ""; d.Text = "–"; d.Enabled = false; }
                            xml = null; btnVmix.Enabled = false; btnVmix.BackColor = Color.FromArgb(150, 160, 175);
                            bilgi.Text = Dil.T("Çözünürlüğü genişlik × yükseklik olarak yazın, örn. 1920 × 1080", "Type the resolution as width × height, e.g. 1920 × 1080", "Auflösung als Breite × Höhe eingeben, z. B. 1920 × 1080");
                            return;
                        }
                        if (!vid) A.Kamera[k] = kw + "x" + kh;
                        var v = Cikti.Katman(pk, olcek, kw, kh);
                        string[] deg = { Cikti.Sayi(v.X), Cikti.Sayi(v.Y), Cikti.Sayi(v.W), Cikti.Sayi(v.H), v.CX1.ToString(), v.CY1.ToString(), v.CX2.ToString(), v.CY2.ToString() };
                        for (int j = 0; j < 8; j++) { dugme[j].Tag = deg[j]; dugme[j].Text = adlar[j] + "  " + deg[j]; dugme[j].Enabled = true; }
                        bool ok169 = Cikti.OnAltiyaDokuz(kw, kh);
                        xml = ok169 ? Cikti.VmixXml(v, kw, kh, olcek) : null;
                        btnVmix.Enabled = ok169; btnVmix.BackColor = ok169 ? Mavi : Color.FromArgb(150, 160, 175);
                        ipucu.SetToolTip(btnVmix, ok169 ? Dil.T("vMix: grafik girişi → Position → katmanı seç → Paste", "vMix: graphic input → Position → pick the layer → Paste", "vMix: Grafik-Eingang → Position → Ebene wählen → Paste")
                                                        : Dil.T("Tek tuş sadece 16:9 kameralarda. Kamerayı vMix'te 3840 × 2160 ya da 1920 × 1080 yapın; ya da sayıları tek tek kopyalayın.", "One-click only for 16:9 cameras. Set the camera to 3840 × 2160 or 1920 × 1080 in vMix, or copy the numbers one by one.", "Ein Klick nur bei 16:9-Kameras. Kamera in vMix auf 3840 × 2160 oder 1920 × 1080 stellen oder Zahlen einzeln kopieren."));
                        bilgi.Text = (ok169 ? "" : "⚠ " + Dil.T("16:9 değil: tek tuş kapalı, kamerayı 3840 × 2160 / 1920 × 1080 yapın. ", "Not 16:9: one-click off, set the camera to 3840 × 2160 / 1920 × 1080. ", "Nicht 16:9: Ein-Klick aus, Kamera auf 3840 × 2160 / 1920 × 1080 stellen. ")) + Dil.T("Pencere: ", "Window: ", "Fenster: ") + "X " + Cikti.Sayi(v.FX) + " · Y " + Cikti.Sayi(v.FY) + " · " + Cikti.Sayi(v.FW) + " × " + Cikti.Sayi(v.FH)
                                   + "   ·   Zoom " + v.Zoom.ToString("0.###", System.Globalization.CultureInfo.CurrentCulture);
                    };
                    cmb.TextChanged += (o, e) => yaz();
                    yaz();
                    liste.Controls.Add(cmb);
                    if (i < n - 1) liste.Controls.Add(new Label { Location = new Point(12, y + satirH - 6), Size = new Size(1024, 1), BackColor = Color.FromArgb(210, 216, 224), Tag = "sabit" });
                }
                int alt = 118 + gorunur + 10;
                f.Controls.Add(new Label
                {
                    Location = new Point(12, alt), Size = new Size(640, 40), ForeColor = Color.FromArgb(60, 70, 85),
                    Text = Dil.T("Kamera pencereye tam oturur; taşan kısım kenarlardan eşit kırpılır. vMix'te Layers 1 = Konuk 1 olmak zorunda değil; doğru kameranın katmanını seçin.",
                                 "The camera fits the window exactly; the overflow is cropped equally from the edges. Layer 1 in vMix doesn't have to be Guest 1; pick the layer that holds the right camera.",
                                 "Die Kamera passt genau ins Fenster; der Überstand wird gleichmäßig beschnitten. Ebene 1 in vMix muss nicht Gast 1 sein; die Ebene mit der richtigen Kamera wählen.")
                });
                var kapat = new Button { Text = Dil.T("Kapat", "Close", "Schließen"), Location = new Point(948, alt + 44), Size = new Size(100, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.OK };
                f.Controls.Add(kapat);
                f.AcceptButton = kapat;
                Tema.Uygula(f);
                f.ShowDialog(this);
                Kaydet();
            }
            if (sonraki != null) KonumlariGoster(sonraki == "dsf", sonrakiSabit);
        }

        // ---- Sayfa 2: Yayın bilgileri ----
        void YayinSayfasi(Panel p)
        {
            Func<string, int, Label> etiket = (t, y) => { var l = new Label { Text = t, Location = new Point(14, y + 3), Size = new Size(170, 22) }; p.Controls.Add(l); return l; };
            etiket(Dil.T("Gündem etiketi", "Topic label", "Themen-Label"), 16);
            txtEtiket = new TextBox { Location = new Point(190, 16), Size = new Size(140, 26) };
            // v5.7: yayın bilgilerinin (gündem, kayan yazı, üst etiket, CANLI, saat, yer) yazı tipi: Google Fonts + bilgisayarda kurulu yazı tipleri
            p.Controls.Add(new Label { Text = Dil.T("Yazı tipi", "Font", "Schrift"), Location = new Point(360, 19), AutoSize = true });
            cmbBilgiFont = new ComboBox { Location = new Point(440, 16), Size = new Size(260, 26), DropDownStyle = ComboBoxStyle.DropDown, MaxDropDownItems = 20 };
            {
                var fl = new List<string>(Cikti.GoogleFontlari);
                try { using (var kf = new System.Drawing.Text.InstalledFontCollection()) foreach (var ff in kf.Families) if (!fl.Contains(ff.Name)) fl.Add(ff.Name); } catch { }
                cmbBilgiFont.Items.AddRange(fl.ToArray());
            }
            ipucu.SetToolTip(cmbBilgiFont, Dil.T("Gündem, kayan yazı, üst etiket, CANLI, saat ve yer bilgisinin yazı tipi. Kurulu bir yazı tipi vMix bilgisayarında da kurulu olmalı.", "Font for topic, ticker, top label, LIVE, clock and location. An installed font must also be installed on the vMix computer.", "Schrift für Thema, Laufschrift, oberes Label, LIVE, Uhr und Ort. Installierte Schriften auch auf dem vMix-Rechner."));
            p.Controls.Add(cmbBilgiFont);
            etiket(Dil.T("Gündem başlığı", "Topic", "Thema"), 52);
            txtBaslik = new TextBox { Location = new Point(190, 52), Size = new Size(600, 26) };
            // v4.5: gündem başlığını ortaya al (etiket hep solda); boşluklar ayrıca korunur
            chkBaslikOrta = new CheckBox { Text = Dil.T("Ortaya al", "Centre", "Zentrieren"), Location = new Point(804, 54), AutoSize = true };
            chkBaslikOrta.CheckedChanged += (o, e) => { if (yukleniyor) return; A.BaslikOrtada = chkBaslikOrta.Checked; Degisti(); };
            p.Controls.Add(chkBaslikOrta);
            etiket(Dil.T("Kayan yazı", "Ticker", "Laufschrift"), 88);
            txtKayan = new TextBox { Location = new Point(190, 88), Size = new Size(600, 26) };
            chkKayan = new CheckBox { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(804, 90), AutoSize = true, Checked = true };
            p.Controls.Add(chkKayan);
            etiket(Dil.T("Kayan yazı hızı", "Ticker speed", "Laufschrift-Tempo"), 124);
            nudSure = new NumericUpDown { Location = new Point(190, 124), Size = new Size(64, 26), Minimum = 5, Maximum = 300, Value = 28 };
            p.Controls.Add(Gri(Dil.T("saniyede bir tur (küçük = hızlı)", "seconds per pass (smaller = faster)", "Sekunden pro Durchlauf (kleiner = schneller)"), 262, 127));
            // v5.9: abone videosu (yeşil perde arkası saydam olur), saatin yerinde arada bir
            chkAbone = new CheckBox { Text = Dil.T("Abone videosu", "Subscribe video", "Abo-Video"), Location = new Point(560, 126), AutoSize = true };
            var btnAboneAyar = new Button { Text = Dil.T("Ayarla…", "Set up…", "Einrichten…"), Location = new Point(672, 123), Size = new Size(76, 28), FlatStyle = FlatStyle.System };
            btnAboneAyar.Click += (o, e) => AbonePenceresi();
            var btnAboneVer = new Button { Text = Dil.T("▶ Yayına ver", "▶ Show now", "▶ Zeigen"), Location = new Point(751, 123), Size = new Size(94, 28), FlatStyle = FlatStyle.System };
            btnAboneVer.Click += (o, e) => AboneVer();
            nudAbone = new NumericUpDown { Location = new Point(848, 124), Size = new Size(50, 26), Minimum = 1, Maximum = 120, Value = 5 };
            p.Controls.Add(Gri(Dil.T("dk", "min", "Min"), 902, 127));
            ipucu.SetToolTip(chkAbone, Dil.T("Seçilen video, yanındaki dakikada bir saatin yerinde baştan sona oynar (Ayarla… penceresinden sesli / sessiz). Yeşil perde saydam olur.", "The chosen video plays in place of the clock every N minutes (sound on / off under Set up…). Green screen becomes transparent.", "Das Video läuft alle N Minuten anstelle der Uhr (Ton unter Einrichten…). Greenscreen wird transparent."));
            ipucu.SetToolTip(btnAboneAyar, Dil.T("Video seç, büyüklüğünü ve yerini ayarla", "Choose the video, set its size and position", "Video wählen, Größe und Position einstellen"));
            ipucu.SetToolTip(btnAboneVer, Dil.T("Videoyu şimdi bir kez yayında oynatır", "Plays the video on air once, now", "Spielt das Video jetzt einmal ab"));
            ipucu.SetToolTip(nudAbone, Dil.T("Kaç dakikada bir oynasın", "Every how many minutes", "Alle wie viele Minuten"));
            p.Controls.AddRange(new Control[] { chkAbone, btnAboneAyar, btnAboneVer, nudAbone });
            etiket(Dil.T("Üst etiket", "Top label", "Oberes Label"), 172);
            txtUst = new TextBox { Location = new Point(190, 172), Size = new Size(420, 26) };
            chkUst = new CheckBox { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(624, 174), AutoSize = true };
            etiket(Dil.T("CANLI rozeti", "LIVE badge", "LIVE-Badge"), 208);
            txtCanli = new TextBox { Location = new Point(190, 208), Size = new Size(140, 26) };
            chkCanli = new CheckBox { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(342, 210), AutoSize = true };
            etiket(Dil.T("Saat ve tarih", "Clock and date", "Uhr und Datum"), 244);
            chkSaat = new CheckBox { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(190, 246), AutoSize = true };
            // v5.3: saatin ülkesi (yaz / kış saati kendiliğinden)
            // v5.4: 1. saat ve 2. saat: ülke listesi + "Elle…" (ad + GMT farkı); yaz / kış saati ülkede kendiliğinden
            for (int no = 0; no < 2; no++)
            {
                var c = new ComboBox { Location = new Point(no == 0 ? 342 : 524, 242), Size = new Size(176, 26), DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 20 };
                c.Items.Add(no == 0 ? Dil.T("Bu bilgisayarın saati", "This computer's time", "Uhrzeit dieses Rechners") : Dil.T("2. saat yok", "No 2nd clock", "Keine 2. Uhr"));
                for (int i = 0; i < SaatUlke.Liste.Length; i++) c.Items.Add(SaatUlke.Ad(i));
                c.Items.Add(Dil.T("Elle…", "Custom…", "Eigene…"));
                c.SelectedIndex = 0;
                int k = no;
                c.SelectionChangeCommitted += (o, e) =>
                {
                    if (cmbSaat[k].SelectedIndex == cmbSaat[k].Items.Count - 1 && !SaatElleSor(k)) { cmbSaat[k].SelectedIndex = saatOnceki[k]; return; }
                    saatOnceki[k] = cmbSaat[k].SelectedIndex;
                };
                ipucu.SetToolTip(c, no == 0 ? Dil.T("1. saat: hangi ülkenin saati", "1st clock: which country's time", "1. Uhr: Uhrzeit welches Landes")
                    : Dil.T("2. saat: yanında ikinci bir ülkenin saati (iki saat varken ülke kısaltmaları da görünür)", "2nd clock: a second country's time beside it (with two clocks the country codes show)", "2. Uhr: daneben die Uhrzeit eines zweiten Landes (bei zwei Uhren erscheinen die Länderkürzel)"));
                cmbSaat[no] = c; p.Controls.Add(c);
            }
            etiket(Dil.T("Yer bilgisi", "Location", "Ort"), 280);
            txtYer = new TextBox { Location = new Point(190, 280), Size = new Size(420, 26) };
            chkYer = new CheckBox { Text = Dil.T("Göster", "Show", "Zeigen"), Location = new Point(624, 282), AutoSize = true };
            p.Controls.Add(Gri(Dil.T("Saatin altında görünür, örn. İstanbul ya da Stüdyo 2", "Shown under the clock, e.g. London or Studio 2", "Erscheint unter der Uhr, z. B. Mainz oder Studio 2"), 190, 310));
            p.Controls.AddRange(new Control[] { txtEtiket, txtBaslik, txtKayan, nudSure, txtUst, chkUst, txtCanli, chkCanli, chkSaat, txtYer, chkYer });
            // Rozetlerin ekrandaki yeri
            p.Controls.Add(Gri(Dil.T("Ekrandaki yeri", "Position on screen", "Position im Bild"), 700, 152));
            Func<int, string, ComboBox> konum = (y, kendi) =>
            {
                var c = new ComboBox { Location = new Point(700, y), Size = new Size(170, 26), DropDownStyle = ComboBoxStyle.DropDownList };
                c.Items.AddRange(new object[] { Dil.T("Sol üst", "Top left", "Oben links"), Dil.T("Sağ üst", "Top right", "Oben rechts") });
                if (kendi != null) c.Items.Add(kendi);
                c.SelectedIndexChanged += (o, e) => Degisti();
                p.Controls.Add(c); return c;
            };
            cmbUstYer = konum(172, null);
            cmbCanliYer = konum(208, null);
            cmbSaatYer = konum(244, Dil.T("Alt bantta (sağda)", "In the bottom bar (right)", "In der Leiste (rechts)"));
            cmbSaatYer.Visible = false;   // v3.3: saat ve tarih her zaman alt bantta, sağda
            cmbYerYer = konum(280, Dil.T("Saatin altında", "Under the clock", "Unter der Uhr"));

            // Kayan yazıya dış kaynak
            etiket(Dil.T("Kayan yazıya ekle", "Add to ticker", "Zur Laufschrift"), 340);
            chkRss = new CheckBox { Text = "RSS", Location = new Point(190, 342), AutoSize = true };
            txtRss = new TextBox { Location = new Point(262, 340), Size = new Size(528, 26) };
            ipucu.SetToolTip(txtRss, Dil.T("RSS adresi, örn. https://www.trthaber.com/manset_articles.rss. Başlıklar 10 dakikada bir okunur.", "RSS address. Headlines are read every 10 minutes.", "RSS-Adresse. Schlagzeilen werden alle 10 Minuten gelesen."));
            chkDoviz = new CheckBox { Text = Dil.T("Döviz kurları (TCMB: USD, EUR, GBP / TL ve EUR/USD paritesi)", "Exchange rates (CBRT: USD, EUR, GBP / TRY and EUR/USD)", "Wechselkurse (TCMB: USD, EUR, GBP / TRY und EUR/USD)"), Location = new Point(190, 372), AutoSize = true };
            lblKaynak = Gri("", 190, 400); lblKaynak.AutoSize = false; lblKaynak.Size = new Size(740, 20); lblKaynak.AutoEllipsis = true; lblKaynak.Tag = "sabit";
            p.Controls.Add(lblKaynak);
            EventHandler kaynakDegisti = (o, e) =>
            {
                if (yukleniyor) return;
                A.KaynakRss = chkRss.Checked; A.RssAdres = txtRss.Text.Trim(); A.KaynakDoviz = chkDoviz.Checked;
                KaynakAyarla();
                Degisti();
            };
            chkRss.CheckedChanged += kaynakDegisti; chkDoviz.CheckedChanged += kaynakDegisti; txtRss.Leave += kaynakDegisti;
            p.Controls.AddRange(new Control[] { chkRss, txtRss, chkDoviz });
            var kaynakSaati = new System.Windows.Forms.Timer { Interval = 1000 };
            int kaynakSurum = -1;
            kaynakSaati.Tick += (o, e) =>
            {
                if (kaynakSurum == Kaynak.Surum) return;
                bool ilk = kaynakSurum == -1;
                kaynakSurum = Kaynak.Surum;
                lblKaynak.Text = Kaynak.Durum;
                // Yeni kaynak verisi: gönderilmemiş değişiklik yoksa hemen yayına gider, varsa bir sonraki gönderimle
                if (!ilk && !Demo && !degisti && !string.IsNullOrEmpty(A.Klasor) && (A.KaynakRss || A.KaynakDoviz || A.BosYer == 1 || A.BosYer == 2)) Gonder();
            };
            kaynakSaati.Start();
            FormClosed += (o, e) => kaynakSaati.Stop();
        }
        CheckBox chkRss, chkDoviz, chkAbone; TextBox txtRss; NumericUpDown nudAbone; Label lblKaynak;
        ComboBox cmbUstYer, cmbCanliYer, cmbSaatYer, cmbYerYer;

        // ---- Sayfa 3: Görünüm ----
        void GorunumSayfasi(Panel p)
        {
            // v3.1: iki bölüm: "Renkler ve yazı" ve "Logo ve arka plan" (sağ üstteki düğmelerle)
            var dis = p;
            var renkP = new Panel { Location = new Point(0, 0), Size = dis.Size };
            var logoP = new Panel { Location = new Point(0, 0), Size = dis.Size, Visible = false };
            dis.Controls.Add(renkP); dis.Controls.Add(logoP);
            var bolumler = new List<Button>();
            Action<int> bolumSec = k =>
            {
                for (int j = 0; j < bolumler.Count; j++) { bool sc = j % 2 == k; bolumler[j].BackColor = sc ? Mavi : Color.FromArgb(214, 221, 230); bolumler[j].ForeColor = sc ? Color.White : Color.FromArgb(40, 50, 65); }
                renkP.Visible = k == 0; logoP.Visible = k == 1;
            };
            string[] bAd = { Dil.T("Renkler ve yazı", "Colours and text", "Farben und Schrift"), Dil.T("Logo ve arka plan", "Logo and background", "Logo und Hintergrund") };
            // Düğmeler iki bölümün de içinde (üst üste binen panellerde görünür kalsınlar)
            for (int j = 0; j < 4; j++)
            {
                int k = j % 2;
                var b = new Button { Text = bAd[k], Location = new Point(636 + k * 160, 2), Size = new Size(156, 28), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 8.5f), Tag = "sabit", Cursor = Cursors.Hand, TabStop = false };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (o, e) => bolumSec(k);
                bolumler.Add(b); (j < 2 ? renkP : logoP).Controls.Add(b);
            }
            bolumSec(0);
            gorunumBolumSec = bolumSec;
            LogoArkaSayfasi(logoP);
            p = renkP;
            string[] adlar =
            {
                Dil.T("Vurgu (köşeler, saat)", "Accent (corners, clock)", "Akzent (Ecken, Uhr)"),
                Dil.T("Çerçeveler ve çizgiler", "Frames and lines", "Rahmen und Linien"),
                Dil.T("Bant arka planı", "Bar background", "Leistenhintergrund"),
                Dil.T("İsim bandı arka planı", "Name strap background", "Bauchbinde Hintergrund"),
                Dil.T("İsim bandı şeridi", "Name strap stripe", "Bauchbinde Streifen"),
                Dil.T("İsim yazısı", "Name text", "Namensschrift"),
                Dil.T("Unvan yazısı", "Title text", "Funktionsschrift"),
                Dil.T("Kayan yazı", "Ticker text", "Laufschrift"),
                Dil.T("CANLI noktası", "LIVE dot", "LIVE-Punkt"),
                Dil.T("Pencere çerçevesi", "Window frame", "Fensterrahmen")
            };
            p.Controls.Add(new Label { Text = Dil.T("Renkler", "Colours", "Farben"), Location = new Point(12, 12), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            p.Controls.Add(Gri(Dil.T("Renk kodu yazın (örn. #00A8FF) ya da kutuya tıklayıp seçin", "Type a colour code (e.g. #00A8FF) or click the box to pick", "Farbcode eingeben (z. B. #00A8FF) oder Feld anklicken"), 12, 36));
            for (int i = 0; i < adlar.Length; i++)
            {
                int k = i, y = 58 + i * 33;
                p.Controls.Add(new Label { Text = adlar[i], Location = new Point(12, y + 4), Size = new Size(196, 22) });
                btnRenk[i] = new Button { Location = new Point(212, y), Size = new Size(34, 27), FlatStyle = FlatStyle.Flat, Tag = "sabit", Cursor = Cursors.Hand, TabStop = false };
                btnRenk[i].FlatAppearance.BorderColor = Color.FromArgb(120, 130, 145);
                txtRenk[i] = new TextBox { Location = new Point(252, y + 1), Size = new Size(86, 26), CharacterCasing = CharacterCasing.Upper, MaxLength = 7, Font = new Font("Consolas", 10f) };
                btnRenk[i].Click += (o, e) => RenkSec(k);
                txtRenk[i].TextChanged += (o, e) => RenkYazildi(k);
                txtRenk[i].Leave += (o, e) => { txtRenk[k].Text = Cikti.Hex(txtRenk[k].Text, A.Renk[k]); };
                p.Controls.Add(btnRenk[i]); p.Controls.Add(txtRenk[i]);
            }
            // Renk şablonu: hazır şablonlar + kullanıcının kaydettikleri (renkler, yazı tipleri, çerçeve)
            int ys = 58 + 10 * 33 + 4;
            cmbSablon = new ComboBox { Location = new Point(12, ys + 2), Size = new Size(170, 26), DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 16 };
            ipucu.SetToolTip(cmbSablon, Dil.T("Renk şablonu: renkler, yazı tipleri ve pencere çerçevesi. ★ olanlar programla gelir.", "Colour template: colours, fonts and window frame. ★ = built in.", "Farbvorlage: Farben, Schriften und Fensterrahmen. ★ = mitgeliefert."));
            var btnSCagir = new Button { Text = Dil.T("Çağır", "Recall", "Abrufen"), Location = new Point(188, ys), Size = new Size(70, 30), FlatStyle = FlatStyle.System };
            var btnSKaydet = new Button { Text = Dil.T("Kaydet…", "Save…", "Speichern…"), Location = new Point(262, ys), Size = new Size(84, 30), FlatStyle = FlatStyle.System };
            var btnSSil = new Button { Text = Dil.T("Sil", "Delete", "Löschen"), Location = new Point(350, ys), Size = new Size(56, 30), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnSKaydet, Dil.T("Şu anki renkleri, yazı tiplerini ve çerçeveyi bir adla sakla", "Save the current colours, fonts and frame under a name", "Aktuelle Farben, Schriften und Rahmen unter einem Namen speichern"));
            btnSCagir.Click += (o, e) => SablonCagir();
            btnSKaydet.Click += (o, e) => SablonKaydet();
            btnSSil.Click += (o, e) => SablonSil();
            p.Controls.AddRange(new Control[] { cmbSablon, btnSCagir, btnSKaydet, btnSSil });
            SablonlariYenile(null);

            int x = 420;
            p.Controls.Add(new Label { Text = Dil.T("Yazı tipleri", "Fonts", "Schriften"), Location = new Point(x, 12), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            p.Controls.Add(new Label { Text = Dil.T("İsim yazı tipi", "Name font", "Namensschrift"), Location = new Point(x, 46), AutoSize = true });
            cmbIsimFont = new ComboBox { Location = new Point(x + 150, 42), Size = new Size(260, 26), DropDownStyle = ComboBoxStyle.DropDown };
            p.Controls.Add(new Label { Text = Dil.T("Unvan yazı tipi", "Title font", "Funktionsschrift"), Location = new Point(x, 78), AutoSize = true });
            cmbUnvanFont = new ComboBox { Location = new Point(x + 150, 74), Size = new Size(260, 26), DropDownStyle = ComboBoxStyle.DropDown };
            foreach (var c in new[] { cmbIsimFont, cmbUnvanFont }) { c.Items.AddRange(Cikti.GoogleFontlari); c.MaxDropDownItems = 14; }
            // v4.8: isim / unvan boyutu ve yeri Çıkışlar sekmesinde, her çıkışa ayrı; buradakiler gizli (ana çıkış için saklanır)
            nudBoyut = new NumericUpDown { Location = new Point(x + 150, 106), Size = new Size(64, 26), Minimum = 50, Maximum = 200, Increment = 5, Value = 100, Visible = false };
            p.Controls.Add(new Label { Text = Dil.T("Kayan yazı boyutu", "Ticker size", "Laufschriftgröße"), Location = new Point(x, 110), AutoSize = true });
            nudKayanBoyut = new NumericUpDown { Location = new Point(x + 150, 106), Size = new Size(64, 26), Minimum = 60, Maximum = 150, Increment = 10, Value = 100 };
            p.Controls.Add(Gri("%", x + 220, 110));
            p.Controls.Add(new Label { Text = Dil.T("Gündem yazısı", "Topic text size", "Thementext"), Location = new Point(x, 142), AutoSize = true });
            nudGundemBoyut = new NumericUpDown { Location = new Point(x + 150, 138), Size = new Size(64, 26), Minimum = 60, Maximum = 250, Increment = 10, Value = 100 };
            p.Controls.Add(new Label { Text = Dil.T("Gündem etiketi", "Topic label size", "Themen-Label"), Location = new Point(x, 174), AutoSize = true });
            nudEtiketBoyut = new NumericUpDown { Location = new Point(x + 150, 170), Size = new Size(64, 26), Minimum = 60, Maximum = 250, Increment = 10, Value = 100 };
            p.Controls.Add(Gri("%", x + 220, 174));
            ipucu.SetToolTip(nudEtiketBoyut, Dil.T("\"GÜNDEM\" etiketinin boyutu (gündem yazısından ayrı)", "Size of the \"TOPIC\" label (separate from the topic text)", "Größe des \"THEMA\"-Labels"));
            p.Controls.Add(nudEtiketBoyut);
            p.Controls.Add(Gri("%", x + 220, 142));
            nudUnvanBoyut = new NumericUpDown { Location = new Point(x + 410, 138), Size = new Size(64, 26), Minimum = 50, Maximum = 200, Increment = 5, Value = 100, Visible = false };
            p.Controls.Add(nudUnvanBoyut);
            ipucu.SetToolTip(nudUnvanBoyut, Dil.T("İsimlikteki unvan yazısının boyutu. Rengi: soldaki \"Unvan yazısı\".", "Size of the title line in the name strap. Colour: \"Title text\" on the left.", "Größe der Funktionszeile. Farbe: links."));
            ipucu.SetToolTip(nudGundemBoyut, Dil.T("Gündem başlığı ile kayan yazı birlikte banda sığmazsa ikisi de orantılı küçülür.", "If topic and ticker don't fit the bar together, both shrink proportionally.", "Passen Thema und Laufschrift nicht zusammen in die Leiste, werden beide anteilig kleiner."));
            p.Controls.AddRange(new Control[] { nudKayanBoyut, nudGundemBoyut });
            p.Controls.Add(new Label
            {
                Location = new Point(x, 202), Size = new Size(516, 36), ForeColor = Color.FromArgb(60, 70, 85),
                Text = Dil.T("Yazı tipleri Google Fonts'tan yüklenir; kurulu bir yazı tipi de yazılabilir (vMix bilgisayarında da kurulu olmalı).",
                             "Fonts load from Google Fonts; an installed font also works (must be installed on the vMix computer too).",
                             "Schriften kommen von Google Fonts; installierte Schriften gehen auch (auch auf dem vMix-Rechner).")
            });
            p.Controls.AddRange(new Control[] { cmbIsimFont, cmbUnvanFont, nudBoyut });

            p.Controls.Add(new Label { Text = Dil.T("Pencere çerçevesi", "Window frame", "Fensterrahmen"), Location = new Point(x, 240), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            p.Controls.Add(new Label { Text = Dil.T("Kalınlık", "Thickness", "Stärke"), Location = new Point(x, 268), AutoSize = true });
            nudKalinlik = new NumericUpDown { Location = new Point(x + 150, 264), Size = new Size(64, 26), Minimum = 0, Maximum = 20, Value = 2 };
            p.Controls.Add(Gri("px  (0 = " + Dil.T("çerçeve yok", "no frame", "kein Rahmen") + ")", x + 220, 268));
            p.Controls.Add(new Label { Text = Dil.T("Köşe yuvarlaklığı", "Corner radius", "Eckenradius"), Location = new Point(x, 298), AutoSize = true });
            nudRadius = new NumericUpDown { Location = new Point(x + 150, 294), Size = new Size(64, 26), Minimum = 0, Maximum = 80, Value = 14 };
            p.Controls.Add(Gri("px  (0 = " + Dil.T("köşeli", "square", "eckig") + ")", x + 220, 298));
            cmbIsimlik = new ComboBox { Location = new Point(x + 150, 324), Size = new Size(300, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };
            cmbIsimlik.Items.AddRange(new object[] { Dil.T("Pencerenin altında", "Below the window", "Unter dem Fenster"), Dil.T("Çerçevenin içinde", "Inside the frame", "Im Rahmen"), Dil.T("Otomatik (5+ konukta içeride)", "Automatic (inside with 5+ guests)", "Automatisch (ab 5 Gästen im Rahmen)") });
            ipucu.SetToolTip(cmbIsimlik, Dil.T("Çerçevenin içinde: çerçeve kamerayı ve isimliği birlikte sarar, kamera isimliğin üstünde biter. Değiştirince vMix'teki kamera değerlerini yeniden yapıştırın.", "Inside the frame: the frame wraps camera and name strap together; the camera ends above the strap. After changing, paste the camera values into vMix again.", "Im Rahmen: der Rahmen umschließt Kamera und Bauchbinde; die Kamera endet über der Bauchbinde. Nach dem Ändern die Kamerawerte in vMix neu einfügen."));
            cmbUnvanYeri = new ComboBox { Location = new Point(x + 150, 354), Size = new Size(300, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };
            cmbUnvanYeri.Items.AddRange(new object[] { Dil.T("İsmin altında", "Below the name", "Unter dem Namen"), Dil.T("İsmin sağında (aynı satır)", "Right of the name (same line)", "Rechts vom Namen (eine Zeile)") });
            p.Controls.Add(cmbUnvanYeri);
            chkKose = new CheckBox { Text = Dil.T("Köşe vurguları", "Corner accents", "Eckakzente"), Location = new Point(x, 330), AutoSize = true };
            chkParlama = new CheckBox { Text = Dil.T("Parlama", "Glow", "Leuchten"), Location = new Point(x + 150, 330), AutoSize = true };
            p.Controls.Add(Gri(Dil.T("Renk: soldaki \"Pencere çerçevesi\". Değerler 1080p ölçeğinde; 4K'da iki katı çizilir.", "Colour: \"Window frame\" on the left. Values in 1080p scale; drawn twice as large in 4K.", "Farbe: \"Fensterrahmen\" links. Werte im 1080p-Maßstab; in 4K doppelt so groß."), x, 360));
            p.Controls.AddRange(new Control[] { nudKalinlik, nudRadius, cmbIsimlik, chkKose, chkParlama });
        }

        void RenkYazildi(int i)
        {
            string h = Cikti.Hex(txtRenk[i].Text, null);
            if (h != null)
            {
                btnRenk[i].BackColor = ColorTranslator.FromHtml(h);
                txtRenk[i].ForeColor = Tema.Metin;
                if (!yukleniyor) { A.Renk[i] = h; onizleme.Invalidate(); Degisti(); }
            }
            else txtRenk[i].ForeColor = Tema.Kirmizi;
        }

        // ---- Arka plan ----
        void ArkaDurumu()
        {
            if (cmbArka == null) return;
            int t = Math.Max(0, cmbArka.SelectedIndex);
            Func<string, Color> renk = h => { try { return ColorTranslator.FromHtml(Cikti.Hex(h, "#000000")); } catch { return Color.Black; } };
            btnArka1.BackColor = renk(txtArka1.Text); btnArka2.BackColor = renk(txtArka2.Text);
            btnArka1.Enabled = txtArka1.Enabled = t == 1 || t == 2;
            btnArka2.Enabled = txtArka2.Enabled = t == 2;
            txtArka1.ForeColor = Cikti.Hex(txtArka1.Text, "") == "" ? Color.Red : Tema.Metin;
            txtArka2.ForeColor = Cikti.Hex(txtArka2.Text, "") == "" ? Color.Red : Tema.Metin;
            lblArka.Text = t == 3 ? (A.ArkaResim != "" ? "🖼 " + Path.GetFileName(A.ArkaResim) + (File.Exists(A.ArkaResim) ? "" : Dil.T("  (dosya bulunamadı)", "  (file not found)", "  (Datei nicht gefunden)")) : Dil.T("Resim seçilmedi", "No image chosen", "Kein Bild gewählt"))
                : t == 0 ? Dil.T("Hazır renge tıklayınca düz renge geçer (Shift + tık: geçişin 2. rengi).", "Click a swatch for a solid colour (Shift + click: gradient colour 2).", "Farbfeld anklicken für Einfarbig (Umschalt + Klick: Verlaufsfarbe 2).")
                : Dil.T("Kameralar grafiğin üstünde olduğu için arka plan onları etkilemez.", "Cameras sit above the graphic, so the background doesn't affect them.", "Kameras liegen über der Grafik; der Hintergrund stört sie nicht.");
        }

        void ArkaRenkSec(TextBox t)
        {
            using (var d = new ColorDialog { FullOpen = true, AnyColor = true })
            {
                try { d.Color = ColorTranslator.FromHtml(Cikti.Hex(t.Text, "#000000")); } catch { }
                if (d.ShowDialog(this) != DialogResult.OK) return;
                t.Text = string.Format("#{0:X2}{1:X2}{2:X2}", d.Color.R, d.Color.G, d.Color.B);
            }
        }

        void ArkaResimSec()
        {
            using (var d = new OpenFileDialog { Title = Dil.T("Arka plan resmi seç", "Choose background image", "Hintergrundbild wählen"), Filter = Dil.T("Resimler", "Images", "Bilder") + " (*.png;*.jpg;*.jpeg;*.webp;*.gif)|*.png;*.jpg;*.jpeg;*.webp;*.gif" })
            {
                if (!string.IsNullOrEmpty(A.ArkaResim)) try { d.InitialDirectory = Path.GetDirectoryName(A.ArkaResim); } catch { }
                if (d.ShowDialog(this) != DialogResult.OK) { ArkaDurumu(); return; }
                A.ArkaResim = d.FileName;
                if (cmbArka.SelectedIndex != 3) cmbArka.SelectedIndex = 3;
                ArkaDurumu();
                Kaydet();
                Degisti();
            }
        }

        void RenkSec(int i)
        {
            using (var d = new ColorDialog { FullOpen = true, AnyColor = true })
            {
                try { d.Color = ColorTranslator.FromHtml(Cikti.Hex(txtRenk[i].Text, A.Renk[i])); } catch { }
                if (d.ShowDialog(this) != DialogResult.OK) return;
                txtRenk[i].Text = string.Format("#{0:X2}{1:X2}{2:X2}", d.Color.R, d.Color.G, d.Color.B);
            }
        }

        // ---- Sayfa 4: vMix ----
        // ---- Sayfa 6: Soru kartı ----
        // v5.4: soru kartı YouTube yorumları sekmesinin sağında: önizleme, düzenleme, Ver / Kaldır / Boş kart
        Panel kartOnizleme;
        string sonKartYorum = "";
        bool yorumYenileniyor;

        void KartBolumu(Panel p)
        {
            p.Controls.Add(new Label { Text = Dil.T("Soru kartı", "Question card", "Fragekarte"), Location = new Point(604, 106), AutoSize = true, Font = new Font("Segoe UI Semibold", 10f) });
            kartOnizleme = new Panel { Location = new Point(604, 130), Size = new Size(340, 96), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(30, 36, 46) };
            kartOnizleme.Paint += (o, e) => KartOnizlemeCiz(e.Graphics);
            ipucu.SetToolTip(kartOnizleme, Dil.T("Kartın yaklaşık görünümü. Ekrana \"Ver\" ile gelir.", "Approximate look of the card. \"Show\" puts it on screen.", "Ungefähres Aussehen der Karte. \"Zeigen\" bringt sie auf den Bildschirm."));
            p.Controls.Add(new Label { Text = Dil.T("İsim", "Name", "Name"), Location = new Point(604, 236), AutoSize = true });
            txtKartAd = new TextBox { Location = new Point(660, 232), Size = new Size(284, 26) };
            txtKartMetin = new TextBox { Location = new Point(604, 264), Size = new Size(340, 58), Multiline = true, ScrollBars = ScrollBars.Vertical };
            ipucu.SetToolTip(txtKartMetin, Dil.T("Kartta görünecek soru / yorum. Vermeden önce düzeltebilirsiniz.", "Question / comment on the card. You can correct it before showing.", "Frage / Kommentar auf der Karte. Vor dem Zeigen korrigierbar."));
            chkKartYt = new CheckBox { Text = Dil.T("YouTube simgesiyle", "With YouTube icon", "Mit YouTube-Symbol"), Location = new Point(604, 328), AutoSize = true };
            p.Controls.Add(new Label { Text = Dil.T("Süre", "Time", "Dauer"), Location = new Point(604, 360), AutoSize = true });
            nudKartSure = new NumericUpDown { Location = new Point(646, 356), Size = new Size(60, 26), Minimum = 0, Maximum = 600, Value = 15 };
            p.Controls.Add(Gri(Dil.T("sn", "s", "s"), 710, 360));
            ipucu.SetToolTip(nudKartSure, Dil.T("Ekranda kalma süresi (saniye). 0 = ben kaldırana kadar.", "Time on screen (seconds). 0 = until I remove it.", "Anzeigedauer (Sekunden). 0 = bis ich sie entferne."));
            nudKartSure.ValueChanged += (o, e) => { if (!yukleniyor) { A.KartSure = (int)nudKartSure.Value; Kaydet(); } };
            p.Controls.Add(new Label { Text = Dil.T("Yazı", "Text", "Text"), Location = new Point(752, 360), AutoSize = true });
            nudSoruBoyut = new NumericUpDown { Location = new Point(794, 356), Size = new Size(60, 26), Minimum = 60, Maximum = 200, Increment = 10, Value = 100 };
            p.Controls.Add(Gri("%", 858, 360));
            ipucu.SetToolTip(nudSoruBoyut, Dil.T("Soru kartının yazı boyutu. Yazı sığmazsa sığacak kadar küçülür.", "Question card text size. Shrinks if it does not fit.", "Textgröße der Fragekarte. Wird kleiner, wenn er nicht passt."));
            nudSoruBoyut.ValueChanged += (o, e) => { if (!yukleniyor) { A.SoruBoyutu = (int)nudSoruBoyut.Value; Degisti(); } };
            var btnVer = new Button { Text = Dil.T("▣  Ver", "▣  Show", "▣  Zeigen"), Location = new Point(604, 392), Size = new Size(110, 34), FlatStyle = FlatStyle.Flat, BackColor = Mavi, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9.5f), Tag = "sabit", Cursor = Cursors.Hand };
            btnVer.FlatAppearance.BorderSize = 0;
            btnVer.Click += (o, e) => KartGoster(txtKartAd.Text.Trim(), txtKartMetin.Text.Trim(), chkKartYt.Checked);
            var btnKartKaldir = new Button { Text = Dil.T("Kaldır", "Remove", "Entfernen"), Location = new Point(720, 392), Size = new Size(100, 34), FlatStyle = FlatStyle.System };
            btnKartKaldir.Click += (o, e) => KartKaldir();
            var btnBos = new Button { Text = Dil.T("Boş kart", "Blank card", "Leere Karte"), Location = new Point(826, 392), Size = new Size(118, 34), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnBos, Dil.T("Kendi sorunuzu yazmak için kutuları boşaltır", "Clears the boxes to type your own question", "Leert die Felder für eine eigene Frage"));
            btnBos.Click += (o, e) => { sonKartYorum = ""; lvGelen.SelectedItems.Clear(); txtKartAd.Text = ""; txtKartMetin.Text = ""; chkKartYt.Checked = false; txtKartAd.Focus(); };
            lblKart = new Label { Location = new Point(162, 398), Size = new Size(426, 22), Tag = "sabit", ForeColor = Tema.Ikincil, AutoEllipsis = true };
            foreach (Control c in new Control[] { txtKartAd, txtKartMetin }) c.TextChanged += (o, e) => kartOnizleme.Invalidate();
            chkKartYt.CheckedChanged += (o, e) => kartOnizleme.Invalidate();
            p.Controls.AddRange(new Control[] { kartOnizleme, txtKartAd, txtKartMetin, chkKartYt, nudKartSure, nudSoruBoyut, btnVer, btnKartKaldir, btnBos, lblKart });
            KartDurumu();
        }

        // Gelen yorumlardan birine tıklanınca karta yükle (liste yenilenince yeniden seçilmesi yazılanı bozmaz)
        void YorumuKartaYukle()
        {
            if (yorumYenileniyor || lvGelen.SelectedItems.Count == 0) return;
            var y = (Yorum)lvGelen.SelectedItems[0].Tag;
            if (y == null || y.Id == sonKartYorum) return;
            sonKartYorum = y.Id;
            txtKartAd.Text = y.Ad; txtKartMetin.Text = y.Metin; chkKartYt.Checked = true;
        }

        void KartOnizlemeCiz(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            Func<int, Color> rk = i => { try { return ColorTranslator.FromHtml(A.Renk[i]); } catch { return ColorTranslator.FromHtml(Ayar.RenkVarsayilan[i]); } };
            var r = new Rectangle(8, 8, kartOnizleme.ClientSize.Width - 16, kartOnizleme.ClientSize.Height - 16);
            using (var b = new SolidBrush(rk(3))) g.FillRectangle(b, r);
            using (var b = new SolidBrush(rk(4))) g.FillRectangle(b, r.X, r.Y, 4, r.Height);
            using (var pn = new Pen(Color.FromArgb(120, rk(1)))) g.DrawRectangle(pn, r);
            string ad = txtKartAd.Text.Trim(), metin = txtKartMetin.Text.Trim();
            int x = r.X + 12;
            if (chkKartYt.Checked)
            {
                using (var b = new SolidBrush(Color.FromArgb(255, 0, 0))) g.FillRectangle(b, x, r.Y + 9, 18, 13);
                using (var b = new SolidBrush(Color.White)) g.FillPolygon(b, new[] { new Point(x + 7, r.Y + 12), new Point(x + 7, r.Y + 19), new Point(x + 13, r.Y + 15) });
                x += 24;
            }
            using (var f = new Font("Segoe UI Semibold", 9f)) using (var b = new SolidBrush(rk(6)))
                if (!EmojiCizim.Var(ad) || !EmojiCizim.Yaz(g, ad, f, new Rectangle(x + 2, r.Y + 6, r.Right - x - 8, 18), rk(6), rk(3), true))
                g.DrawString(ad == "" ? Dil.T("(isim yok)", "(no name)", "(kein Name)") : EmojiKod.Duz(ad), f, b, new RectangleF(x, r.Y + 6, r.Right - x - 6, 18), new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap });
            using (var f = new Font("Segoe UI", 9f)) using (var b = new SolidBrush(metin == "" ? Color.Gray : rk(5)))
                if (!EmojiCizim.Var(metin) || !EmojiCizim.Yaz(g, metin.Replace("\r", " ").Replace("\n", " "), f, new Rectangle(r.X + 14, r.Y + 28, r.Width - 22, r.Height - 32), rk(5), rk(3), false))
                g.DrawString(metin == "" ? Dil.T("Bir yoruma tıklayın ya da yazın", "Click a comment or type", "Kommentar anklicken oder tippen") : EmojiKod.Duz(metin.Replace("\r", " ").Replace("\n", " ")), f, b,
                    new RectangleF(r.X + 12, r.Y + 28, r.Width - 20, r.Height - 32), new StringFormat { Trimming = StringTrimming.EllipsisWord });
        }

        static long SimdiMs() { return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds; }

        internal bool KartAcik() { return A.KartGoster && A.KartMetin != "" && (A.KartBitis == 0 || SimdiMs() < A.KartBitis); }

        void KartDurumu()
        {
            if (lblKart == null) return;
            if (!KartAcik()) { lblKart.Text = Dil.T("Kart ekranda değil.", "The card is not on screen.", "Die Karte ist nicht auf dem Bildschirm."); lblKart.ForeColor = Tema.Ikincil; return; }
            string kalan = A.KartBitis == 0 ? "" : "  ·  " + Math.Max(0, (A.KartBitis - SimdiMs() + 999) / 1000) + Dil.T(" sn kaldı", " s left", " s übrig");
            lblKart.Text = "● " + Dil.T("Ekranda: ", "On screen: ", "Auf Sendung: ") + (A.KartAd != "" ? A.KartAd + ": " : "") + EmojiKod.Duz(A.KartMetin.Replace("\r", " ").Replace("\n", " ")) + kalan;
            lblKart.ForeColor = Tema.Yesil;
        }

        internal bool KartGoster(string ad, string metin, bool youtube)
        {
            metin = (metin ?? "").Trim();
            if (metin == "") { Durum(Dil.T("Soru kartı için bir metin yazın.", "Type a text for the question card.", "Text für die Fragekarte eingeben."), Turuncu); return false; }
            yukleniyor = true;
            txtKartAd.Text = ad ?? ""; txtKartMetin.Text = metin; chkKartYt.Checked = youtube;
            yukleniyor = false;
            A.KartAd = (ad ?? "").Trim(); A.KartMetin = metin; A.KartYoutube = youtube; A.KartGoster = true;
            A.KartSure = (int)nudKartSure.Value;
            A.KartBitis = A.KartSure > 0 ? SimdiMs() + A.KartSure * 1000L : 0;
            Gonder();
            KartDurumu();
            return true;
        }

        internal void KartKaldir()
        {
            A.KartGoster = false; A.KartBitis = 0;
            Gonder();
            KartDurumu();
        }

        // ---- Stream Deck / Companion komutları (UI iş parçacığında) ----
        internal string Komut(string yol, Dictionary<string, string> q)
        {
            var p = yol.Split('/');
            Func<bool, string, bool> durum = (simdiki, islem) => islem == "goster" ? true : islem == "gizle" ? false : !simdiki;
            Func<string, bool> gecerli = islem => islem == "goster" || islem == "gizle" || islem == "degistir";
            if (yol == "") return KontrolPaneli();
            if (yol == "komutlar") return KontrolSayfasi();
            if (yol == "durum") { VmixTazele(); return DurumJson(A, KartAcik(), GecisDurumu(), yukluHazir); }
            // ---- Stream Deck döner düğmeleri: hazır ayar, kayan yazı hızı, soru kartı, boş yer ----
            if (p.Length == 2 && p[0] == "hazir" && (p[1] == "sonraki" || p[1] == "onceki" || p[1] == "uygula"))
            {
                if (cmbHazir.Items.Count == 0) return "hazir ayar yok";
                if (p[1] == "uygula") { var h = SeciliHazir(); if (h == null) return "hazir ayar yok"; HazirYukle(h, false); Gonder(); return "OK"; }
                int n = cmbHazir.Items.Count, i = cmbHazir.SelectedIndex < 0 ? 0 : cmbHazir.SelectedIndex;
                cmbHazir.SelectedIndex = (i + (p[1] == "sonraki" ? 1 : n - 1)) % n;
                return "OK";
            }
            if (p.Length == 3 && p[0] == "abone" && p[1] == "dongu" && gecerli(p[2]))
            {
                if (string.IsNullOrEmpty(A.AboneVideo) || !File.Exists(A.AboneVideo)) return "abone videosu secilmemis";
                A.AboneDongu = durum(A.AboneDongu, p[2]); if (aboneTazele != null) aboneTazele(); Gonder(); return "OK";
            }
            if (p.Length == 3 && p[0] == "abone" && p[1] == "ses" && gecerli(p[2]))
            {
                A.AboneSes = durum(A.AboneSes, p[2]); if (aboneTazele != null) aboneTazele(); Gonder(); return "OK";
            }
            if (p.Length == 2 && p[0] == "abone" && p[1] == "ver")
            {
                if (string.IsNullOrEmpty(A.AboneVideo) || !File.Exists(A.AboneVideo)) return "abone videosu secilmemis";
                AboneVer(); return "OK";
            }
            if (p.Length == 2 && p[0] == "kayan" && (p[1] == "hizli" || p[1] == "yavas"))
            {
                yukleniyor = true; nudSure.Value = Math.Max(nudSure.Minimum, Math.Min(nudSure.Maximum, nudSure.Value + (p[1] == "hizli" ? -2 : 2))); yukleniyor = false;
                Gonder(); return "OK";   // CANLI tuşu gibi: otomatik gönder kapalı olsa da hemen yayına
            }
            if (p.Length == 2 && p[0] == "bosyer" && (p[1] == "sonraki" || p[1] == "onceki"))
            {
                int i = (Math.Max(0, Math.Min(4, A.BosYer)) + (p[1] == "sonraki" ? 1 : 4)) % 5;
                A.BosYer = i;
                if (cmbBos != null) { yukleniyor = true; cmbBos.SelectedIndex = i; yukleniyor = false; }
                bosYerTazele();
                if (!Demo) KaynakAyarla();
                Gonder(); return "OK";   // CANLI tuşu gibi: otomatik gönder kapalı olsa da hemen yayına
            }
            // ---- vMix'te normal düzen ↔ video düzeni (programdaki geçiş düğmesinin aynısı) ----
            if (p.Length == 2 && p[0] == "duzen" && (p[1] == "video" || p[1] == "normal" || p[1] == "degistir"))
            {
                string h = DuzenGec(p[1]);
                return h == null ? "OK" : h;
            }
            if (yol == "gonder") { Gonder(); return "OK"; }
            // ---- YouTube yorumları (kontrol paneli): gelenleri kayan yazıya ekle / kartta göster / gizle, kayan yazıdakileri çıkar ----
            if (yol == "yorumlar") return YorumlarJson();
            if (p.Length == 2 && p[0] == "yorum")
            {
                string id;
                q.TryGetValue("id", out id); id = id ?? "";
                if (p[1] == "baslat" || p[1] == "durdur")
                {
                    string adres;
                    if (p[1] == "baslat" && q.TryGetValue("adres", out adres) && adres.Trim() != "") txtYtAdres.Text = adres.Trim();
                    if (p[1] == "baslat" && YouTube.VideoId(txtYtAdres.Text.Trim()) == null) return Dil.T("yayın bağlantısı yok", "no stream link", "kein Stream-Link");
                    if (YorumIzleyici.Calisiyor != (p[1] == "baslat")) btnYtBaslat.PerformClick();
                    return "OK";
                }
                var y = YorumIzleyici.Liste().FirstOrDefault(x => x.Id == id);
                if (y == null) return "yorum yok";
                if (p[1] == "oneri")
                {
                    List<int[]> yerler;
                    string oneri = Yazim.Duzelt(y.Metin, out yerler);
                    return "{\"ad\":" + Cikti.Js(y.Ad) + ",\"asil\":" + Cikti.Js(y.Metin) + ",\"metin\":" + Cikti.Js(oneri) + ",\"denetci\":" + (Yazim.DenetciVar ? "true" : "false")
                         + ",\"yerler\":[" + string.Join(",", yerler.Select(w => "[" + w[0] + "," + w[1] + "]")) + "]}";
                }
                // Kontrol panelinde düzeltilen metin ve isim (verilmezse gelen yorum olduğu gibi)
                string dm, da;
                if (q.TryGetValue("metin", out dm) && dm.Trim() != "") { y = y.Kopya(); y.Metin = dm.Replace("\r", " ").Replace("\n", " ").Trim(); if (q.TryGetValue("ad", out da)) y.Ad = da.Replace("\r", " ").Replace("\n", " ").Trim(); }
                if (p[1] == "kart") return KartGoster(y.Ad, y.Metin, true) ? "OK" : "metin yok";
                if (p[1] == "gizle") { YorumIzleyici.Gizli.Add(y.Id); YorumlariYenile(); return "OK"; }
            }
            if (yol == "ayarla")
            {
                // Kontrol panelindeki yazılar: yalnızca gönderilen alanlar değişir, sonra yayına gider
                string v; int n;
                Action<string, TextBox> yaz = (k, tb) => { if (q.TryGetValue(k, out v)) tb.Text = v.Replace("\r", " ").Replace("\n", " ").Trim(); };
                yukleniyor = true;
                try
                {
                    yaz("gundemEtiketi", txtEtiket); yaz("baslik", txtBaslik); yaz("kayanYazi", txtKayan); yaz("kayan", txtKayan); yaz("yer", txtYer);
                    yaz("ust", txtUst); yaz("canliEtiketi", txtCanli);
                    if (q.TryGetValue("kayanSure", out v) && int.TryParse(v, out n)) nudSure.Value = Math.Max(nudSure.Minimum, Math.Min(nudSure.Maximum, n));
                    for (int i = 0; i < Ayar.EnFazla; i++) { yaz("k" + (i + 1) + "ad", txtAd[i]); yaz("k" + (i + 1) + "unvan", txtUnvan[i]); }
                }
                finally { yukleniyor = false; }
                Gonder();
                return "OK";
            }
            if (p.Length == 3 && p[0] == "isimlik" && gecerli(p[2]))
            {
                int n;
                yukleniyor = true;
                if (p[1] == "hepsi") for (int i = 0; i < Ayar.EnFazla; i++) chkGoster[i].Checked = durum(chkGoster[i].Checked, p[2]);
                else if (int.TryParse(p[1], out n) && n >= 1 && n <= Ayar.EnFazla) chkGoster[n - 1].Checked = durum(chkGoster[n - 1].Checked, p[2]);
                else { yukleniyor = false; return null; }
                yukleniyor = false;
                Gonder(); return "OK";
            }
            if (p.Length == 2 && gecerli(p[1]) && (p[0] == "canli" || p[0] == "kayan" || p[0] == "ust" || p[0] == "yer" || p[0] == "saat"))
            {
                var c = p[0] == "canli" ? chkCanli : p[0] == "kayan" ? chkKayan : p[0] == "ust" ? chkUst : p[0] == "yer" ? chkYer : chkSaat;
                yukleniyor = true; c.Checked = durum(c.Checked, p[1]); yukleniyor = false;
                Gonder(); return "OK";
            }
            if (p[0] == "hazir" && (p.Length == 2 || (p.Length == 1 && q.ContainsKey("ad"))))
            {
                string ad = p.Length == 2 ? p[1] : q["ad"];
                var h = Depo.HazirBul(A.Hazirlar, ad);
                if (h == null) return "hazir ayar yok: " + ad;
                HazirYukle(h, false);
                Gonder();
                return "OK";
            }
            if (p.Length == 2 && p[0] == "kart")
            {
                string ad, metin;
                if (p[1] == "kaldir" || p[1] == "gizle") { KartKaldir(); return "OK"; }
                if (p[1] == "goster")
                {
                    string sure; int sn;
                    if (q.TryGetValue("sure", out sure) && int.TryParse(sure, out sn)) nudKartSure.Value = Math.Max(nudKartSure.Minimum, Math.Min(nudKartSure.Maximum, sn));
                    if (q.TryGetValue("metin", out metin)) { q.TryGetValue("ad", out ad); return KartGoster(ad, metin, q.ContainsKey("youtube")) ? "OK" : "metin yok"; }
                    return KartGoster(txtKartAd.Text.Trim(), txtKartMetin.Text.Trim(), chkKartYt.Checked) ? "OK" : "metin yok";
                }
            }
            return null;
        }

        string KontrolAdresi() { return "http://localhost:" + A.KontrolPort + "/"; }


        // Kontrol panelinin yorum listesi: son 40 gelen yorum (yeniden eskiye)
        string YorumlarJson()
        {
            var l = YorumIzleyici.Liste().Where(y => !YorumIzleyici.Gizli.Contains(y.Id)).Reverse().Take(40).ToList();
            var sb = new StringBuilder("{\"calisiyor\":").Append(YorumIzleyici.Calisiyor ? "true" : "false")
                .Append(",\"adres\":").Append(Cikti.Js(A.YtAdres)).Append(",\"anahtar\":").Append(A.YtAnahtar != "" ? "true" : "false")
                .Append(",\"durum\":").Append(Cikti.Js(YorumIzleyici.Durum)).Append(",\"gelen\":[");
            for (int i = 0; i < l.Count; i++)
                sb.Append(i > 0 ? "," : "").Append("{\"id\":").Append(Cikti.Js(l[i].Id)).Append(",\"saat\":").Append(Cikti.Js(l[i].Zaman.ToString("HH:mm")))
                  .Append(",\"ad\":").Append(Cikti.Js(l[i].Ad)).Append(",\"metin\":").Append(Cikti.Js(l[i].Metin)).Append(",\"tutar\":").Append(Cikti.Js(l[i].Tutar)).Append("}");
            return sb.Append("],\"emojiler\":").Append(EmojiYuz.Js(l.Select(x => x.Metin))).Append("}").ToString();
        }

        // Kontrol panelinin her saniye okuduğu durum (Companion'ın eski "durum" alanları da korunur)
        internal static string DurumJson(Ayar a, bool kartAcik, int gecis = 0, string yuklu = null)
        {
            string vk = VmixApi.Kok(a.VmixAdres);
            var sb = new StringBuilder("{\"surum\":").Append(Cikti.Js(Cikti.SablonSurum)).Append(",\"gecis\":").Append(gecis)
                .Append(",\"vmixWeb\":").Append(Cikti.Js(vk.Substring(0, vk.Length - 4))).Append(",\"konukSayisi\":").Append(a.Sayi)
                .Append(",\"canli\":").Append(a.CanliGoster ? "true" : "false").Append(",\"kayan\":").Append(a.KayanGoster ? "true" : "false")
                .Append(",\"kart\":").Append(kartAcik ? "true" : "false")
                .Append(",\"kayanGoster\":").Append(a.KayanGoster ? "true" : "false").Append(",\"kayanYazi\":").Append(Cikti.Js(a.Kayan)).Append(",\"kayanSure\":").Append(a.KayanSure)
                .Append(",\"gundemEtiketi\":").Append(Cikti.Js(a.GundemEtiketi)).Append(",\"baslik\":").Append(Cikti.Js(a.Baslik)).Append(",\"yer\":").Append(Cikti.Js(a.Yer))
                .Append(",\"ust\":").Append(Cikti.Js(a.UstEtiket)).Append(",\"canliEtiketi\":").Append(Cikti.Js(a.CanliEtiketi))
                .Append(",\"ustGoster\":").Append(a.UstGoster ? "true" : "false").Append(",\"yerGoster\":").Append(a.YerGoster ? "true" : "false").Append(",\"abone\":").Append(string.IsNullOrEmpty(a.AboneVideo) ? "false" : "true").Append(",\"aboneDongu\":").Append(a.AboneDongu ? "true" : "false").Append(",\"saat\":").Append(a.SaatGoster ? "true" : "false")
                .Append(",\"aboneSes\":").Append(a.AboneSes ? "true" : "false").Append(",\"yukluHazir\":").Append(Cikti.Js(yuklu ?? ""))
                .Append(",\"kartSure\":").Append(a.KartSure)
                .Append(",\"konuklar\":[");
            for (int i = 0; i < a.Sayi; i++)
                sb.Append(i > 0 ? "," : "").Append("{\"ad\":").Append(Cikti.Js(a.K[i].Ad)).Append(",\"unvan\":").Append(Cikti.Js(a.K[i].Unvan)).Append(",\"goster\":").Append(a.K[i].Goster ? "true" : "false").Append("}");
            sb.Append("],\"hazirlar\":[");
            for (int i = 0; i < a.Hazirlar.Count; i++) sb.Append(i > 0 ? "," : "").Append(Cikti.Js(a.Hazirlar[i].Ad));
            return sb.Append("]}").ToString();
        }

        // Telefon / tablet / bilgisayar için kontrol paneli (gömülü kontrol-paneli.html): açık = kırmızı (ekranda), kapalı = yeşil
        internal static string KontrolPaneli()
        {
            string html;
            using (var st = Assembly.GetExecutingAssembly().GetManifestResourceStream("kontrol-paneli.html"))
            using (var r = new StreamReader(st, Encoding.UTF8)) html = r.ReadToEnd();
            var t = new List<string[]>
            {
                new[] { "konuklar", "İsimlikler", "Name straps", "Bauchbinden" },
                new[] { "yayin", "Yayın", "Show", "Sendung" },
                new[] { "hazir", "Hazır ayarlar", "Presets", "Vorlagen" },
                new[] { "yazilar", "Yazılar", "Texts", "Texte" },
                new[] { "gundemEtiketi", "Gündem etiketi", "Topic label", "Themen-Label" },
                new[] { "baslik", "Gündem başlığı", "Topic", "Thema" },
                new[] { "kayan", "Kayan yazı", "Ticker", "Laufschrift" },
                new[] { "hiz", "Kayan yazı süresi (az = hızlı)", "Ticker duration (less = faster)", "Laufschrift-Dauer (weniger = schneller)" },
                new[] { "saniye", "sn", "s", "s" },
                new[] { "yer", "Yer bilgisi", "Location", "Ort" },
                new[] { "ust", "Üst etiket", "Top label", "Oberes Label" },
                new[] { "canliEtiketi", "CANLI yazısı", "LIVE text", "LIVE-Text" },
                new[] { "ustGoster", "Üst etiket", "Top label", "Oberes Label" },
                new[] { "yerGoster", "Yer bilgisi", "Location", "Ort" },
                new[] { "saat", "Saat ve tarih", "Clock and date", "Uhr und Datum" },
                new[] { "kartYoutube", "YouTube simgesi", "YouTube icon", "YouTube-Symbol" },
                new[] { "kartSure", "Ekranda kalma (sn, 0 = süresiz)", "On air for (s, 0 = until removed)", "Anzeigedauer (s, 0 = unbegrenzt)" },
                new[] { "kartKaldir", "Kartı kaldır", "Remove card", "Karte entfernen" },
                new[] { "gonder", "Yazıları yayına gönder", "Send texts to air", "Texte auf Sendung" },
                new[] { "gonderildi", "Gönderildi", "Sent", "Gesendet" },
                new[] { "degisiklikYok", "Değişiklik yok", "No changes", "Keine Änderungen" },
                new[] { "hata", "Gönderilemedi", "Not sent", "Nicht gesendet" },
                new[] { "kart", "Soru kartı", "Question card", "Fragekarte" },
                new[] { "kartAd", "Soran (isteğe bağlı)", "Asked by (optional)", "Fragesteller (optional)" },
                new[] { "kartMetin", "Soru", "Question", "Frage" },
                new[] { "kartGoster", "Kartı ekranda göster", "Show card on air", "Karte zeigen" },
                new[] { "ekranda", "EKRANDA", "ON AIR", "AUF SENDUNG" },
                new[] { "kapali", "KAPALI", "OFF", "AUS" },
                new[] { "hepsiGoster", "Hepsini göster", "Show all", "Alle zeigen" },
                new[] { "hepsiGizle", "Hepsini gizle", "Hide all", "Alle ausblenden" },
                new[] { "canli", "CANLI rozeti", "LIVE badge", "LIVE-Badge" },
                new[] { "aboneVer", "▶ Abone videosu", "▶ Subscribe video", "▶ Abo-Video" },
                new[] { "aboneDongu", "Abone videosu döngü", "Subscribe video loop", "Abo-Video Schleife" },
                new[] { "simdiVer", "yayına ver", "show now", "zeigen" },
                new[] { "vmixKisayol", "vMix kısayolları", "vMix shortcuts", "vMix-Shortcuts" },
                new[] { "videoGec", "Video düzenine geç ▶", "Switch to video layout ▶", "Zur Video-Anordnung ▶" },
                new[] { "normalDon", "◀ Normal düzene dön", "◀ Back to normal layout", "◀ Zurück zur normalen Anordnung" },
                new[] { "videoda", "Video düzeni yayında", "Video layout on air", "Video-Anordnung auf Sendung" },
                new[] { "normalde", "Normal düzen yayında", "Normal layout on air", "Normale Anordnung auf Sendung" },
                new[] { "yorumlar", "YouTube yorumları", "YouTube comments", "YouTube-Kommentare" },
                new[] { "yuklensin", "yüklenip yayına gönderilsin mi?", "load and send to air?", "laden und senden?" },
                new[] { "bagli", "● bağlı", "● connected", "● verbunden" },
                new[] { "kopuk", "● program kapalı ya da ağ yok", "● program closed or no network", "● Programm geschlossen oder kein Netz" },
                new[] { "not", "Kırmızı = ekranda, yeşil = kapalı. Dokununca değişir. Yazılar \"Yayına gönder\" ile gider.", "Red = on air, green = off. Tap to toggle. Texts go with \"Send\".", "Rot = auf Sendung, grün = aus. Antippen schaltet um. Texte gehen mit \"Senden\"." },
                new[] { "komutlar", "Komut adresleri", "Command addresses", "Befehlsadressen" },
                new[] { "ytBaslik", "YouTube yorumları", "YouTube comments", "YouTube-Kommentare" },
                new[] { "ytKapali", "Yorum alma kapalı. Yayın bağlantısını yapıştırıp \"Yorumları al\"a basın.", "Comment fetching is off. Paste the stream link and press \"Get comments\".", "Kommentarabruf ist aus. Stream-Link einfügen und \"Kommentare holen\" drücken." },
                new[] { "gelenYorumlar", "Gelen yorumlar", "Incoming comments", "Eingehende Kommentare" },
                new[] { "karttaGoster", "Kartta göster", "Show on card", "Auf Karte" },
                new[] { "gizle", "Gizle", "Hide", "Ausblenden" },
                new[] { "yorumYok", "Henüz yorum yok.", "No comments yet.", "Noch keine Kommentare." },
                new[] { "ytAdres", "Yayın bağlantısı", "Stream link", "Stream-Link" },
                new[] { "ytBaslat", "▶ Yorumları al", "▶ Get comments", "▶ Kommentare holen" },
                new[] { "ytDurdur", "■ Durdur", "■ Stop", "■ Stoppen" },
                new[] { "ytAnahtarYok", "API anahtarı programda girilmeli.", "The API key must be entered in the program.", "Der API-Schlüssel muss im Programm eingegeben werden." },
                new[] { "kayandaGoster", "Kayan yazıda göster", "Show in ticker", "In Laufschrift zeigen" },
                new[] { "dzAd", "İsim", "Name", "Name" },
                new[] { "dzAsil", "Gelen yorum", "Original", "Original" },
                new[] { "dzOneri", "Düzeltme önerisi", "Suggested correction", "Korrekturvorschlag" },
                new[] { "dzMetin", "Yayına gidecek (elle değiştirebilirsiniz)", "Goes on air (you can edit it)", "Geht auf Sendung (bearbeitbar)" },
                new[] { "dzUygula", "Düzeltmeyi uygula", "Apply correction", "Korrektur übernehmen" },
                new[] { "dzIptal", "İptal", "Cancel", "Abbrechen" },
                new[] { "dzSari", "Sarı kelimeler yalnızca öneridir. Kullanmak için \"Düzeltmeyi uygula\"ya basın.", "Yellow words are only suggestions. Press \"Apply correction\" to use them.", "Gelbe Wörter sind nur Vorschläge. Zum Übernehmen \"Korrektur übernehmen\" drücken." },
                new[] { "dzDegisiklikYok", "Düzeltilecek bir şey bulunamadı.", "Nothing to correct.", "Nichts zu korrigieren." },
                new[] { "dzDenetciYok", "Windows yazım denetleyicisi bu dil için yüklü değil; yalnızca basit düzeltmeler yapıldı.", "Windows spell checker is not installed for this language; only simple fixes were made.", "Die Windows-Rechtschreibprüfung ist für diese Sprache nicht installiert; nur einfache Korrekturen." },
            };
            var sb = new StringBuilder("{");
            for (int i = 0; i < t.Count; i++) sb.Append(i > 0 ? "," : "").Append(Cikti.Js(t[i][0])).Append(":").Append(Cikti.Js(Dil.T(t[i][1], t[i][2], t[i][3])));
            return html.Replace("<html>", "<html lang=\"" + Dil.Kodlar[Dil.K] + "\">").Replace("/*T*/{}", sb.Append("}").ToString());
        }

        string KontrolSayfasi()
        {
            var sb = new StringBuilder("<!doctype html><meta charset=utf-8><title>vMix Panel</title><style>body{font:15px Segoe UI,sans-serif;background:#0b1424;color:#e6eef8;margin:24px}a{color:#4fc3ff}td{padding:4px 14px 4px 0}</style><h2>vMix Panel · Stream Deck / Companion</h2><table>");
            foreach (var k in KontrolSunucu.Komutlar())
                sb.Append("<tr><td><a href=\"/").Append(k[0]).Append("\">").Append(KontrolAdresi()).Append(k[0]).Append("</a></td><td>").Append(System.Security.SecurityElement.Escape(k[1])).Append("</td></tr>");
            for (int i = 0; i < A.Hazirlar.Count; i++)
            {
                string yol = "hazir/" + Uri.EscapeDataString(A.Hazirlar[i].Ad);
                sb.Append("<tr><td><a href=\"/").Append(yol).Append("\">").Append(System.Security.SecurityElement.Escape(KontrolAdresi() + "hazir/" + A.Hazirlar[i].Ad)).Append("</a></td><td>")
                  .Append(System.Security.SecurityElement.Escape(Dil.T("Hazır ayar ", "Preset ", "Vorlage ") + (i + 1))).Append("</td></tr>");
            }
            return sb.Append("</table>").ToString();
        }

        void KontrolBaslat()
        {
            if (Demo || Guncelleme.TestModu()) return;
            if (A.KontrolAcik) KontrolSunucu.Baslat(A.KontrolPort, A.KontrolAg); else KontrolSunucu.Durdur();
            KontrolDurumu();
        }

        void KontrolDurumu()
        {
            if (lblKontrol == null) return;
            if (Demo) { lblKontrol.Text = "● " + Dil.T("Kontrol adresi: ", "Control address: ", "Steueradresse: ") + KontrolAdresi(); lblKontrol.ForeColor = Tema.Yesil; return; }
            if (!A.KontrolAcik) { lblKontrol.Text = Dil.T("Kontrol adresi kapalı.", "Control address is off.", "Steueradresse ist aus."); lblKontrol.ForeColor = Tema.Ikincil; }
            else if (KontrolSunucu.Calisiyor)
            {
                string ip = A.KontrolAg ? KontrolSunucu.YerelIp() : "";
                lblKontrol.Text = "● " + Dil.T("Kontrol adresi: ", "Control address: ", "Steueradresse: ") + KontrolAdresi()
                    + (ip != "" ? "  ·  " + Dil.T("Ağ grafiği: ", "Network graphic: ", "Netzwerk-Grafik: ") + "http://" + ip + ":" + A.KontrolPort + "/grafik/?vmix" : "");
                lblKontrol.ForeColor = Tema.Yesil;
            }
            else { lblKontrol.Text = Dil.T("Kontrol adresi açılamadı: ", "Control address could not open: ", "Steueradresse nicht verfügbar: ") + KontrolSunucu.Durum; lblKontrol.ForeColor = Tema.Kirmizi; }
        }

        Label lblComp;
        Action ayarKutulariniYaz = () => { };   // v4.1: sayfalar ayar dosyası yüklenmeden kurulur; Doldur() bu kutuları dosyadaki değerle yeniler

        void KompDurumYaz()
        {
            if (lblComp == null) return;
            lblComp.Text = (CompanionDurum.Durum != "" ? "● " + CompanionDurum.Durum + "\n" : "") + Dil.T("Değişkenler: isimlik1 … isimlik6, canli, kayan, yorumlar, kart, ust, yer, saat (1 = açık, 0 = kapalı). Ayrıntı: kılavuz → Stream Deck tuş renkleri.", "Variables: isimlik1 … isimlik6, canli, kayan, yorumlar, kart, ust, yer, saat (1 = on, 0 = off). Details: manual → Stream Deck button colours.", "Variablen: isimlik1 … isimlik6, canli, kayan, yorumlar, kart, ust, yer, saat (1 = an, 0 = aus). Details: Handbuch → Stream-Deck-Tastenfarben.");
        }

        // vMix'te programdaki giriş (anahtar); geçiş düğmesi ve kontrol paneli bunu gösterir
        string programda = "";
        DateTime programdaZaman = DateTime.MinValue;
        bool programdaOkunuyor;
        Action gecisDugmeYaz;

        // 0 girişler seçilmemiş, 1 normal düzen (ya da başka giriş) yayında, 2 video düzeni yayında
        int GecisDurumu()
        {
            if (A.NormalGirisAnahtar == "" || A.VideoGirisAnahtar == "" || A.NormalGirisAnahtar == A.VideoGirisAnahtar) return 0;
            return programda != "" && programda == A.VideoGirisAnahtar ? 2 : 1;
        }

        // Kontrol paneli durumu sorarken programdaki girişi vMix'ten en fazla 2 sn'de bir, arka planda tazeler
        void VmixTazele()
        {
            if (Demo || GecisDurumu() == 0 || programdaOkunuyor || (DateTime.UtcNow - programdaZaman).TotalSeconds < 2) return;
            programdaOkunuyor = true;
            string adres = A.VmixAdres;
            ThreadPool.QueueUserWorkItem(_ =>
            {
                string pr = null;
                try { VmixApi.Girisler(adres, out pr); } catch { }
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        programdaOkunuyor = false; programdaZaman = DateTime.UtcNow;
                        if (pr != null && pr != programda) { programda = pr; if (gecisDugmeYaz != null) gecisDugmeYaz(); }
                    }));
                }
                catch { programdaOkunuyor = false; }
            });
        }

        // yon: "video", "normal" ya da "degistir". Başarılıysa null, değilse hata metni (UI iş parçacığında çağrılır)
        internal string DuzenGec(string yon)
        {
            if (GecisDurumu() == 0)
            {
                string m = Dil.T("Önce \"Konuklar + Video\" sekmesinde \"Girişleri vMix'ten al\"a basın, sonra normal düzen ve video düzeni girişlerini seçin.", "First press \"Get inputs from vMix\" on the \"Guests + Video\" tab, then pick the normal and the video layout inputs.", "Zuerst im Reiter \"Gäste + Video\" \"Eingänge aus vMix holen\" drücken, dann die Eingänge für normale und Video-Anordnung wählen.");
                lblAltDurum.Text = m; return m;
            }
            string adres = A.VmixAdres, hedef, hedefAd;
            try
            {
                if (yon == "degistir") { string pr; VmixApi.Girisler(adres, out pr); programda = pr; yon = pr == A.VideoGirisAnahtar ? "normal" : "video"; }
                bool video = yon == "video";
                hedef = video ? A.VideoGirisAnahtar : A.NormalGirisAnahtar; hedefAd = video ? A.VideoGirisAd : A.NormalGirisAd;
                VmixApi.Gec(adres, hedef);
            }
            catch (Exception ex)
            {
                string m = Dil.T("vMix'e bağlanılamadı (", "Could not reach vMix (", "vMix nicht erreichbar (") + VmixApi.Kok(adres) + "): " + ex.Message;
                lblAltDurum.Text = m; return m;
            }
            programda = hedef; programdaZaman = DateTime.UtcNow;
            if (gecisDugmeYaz != null) gecisDugmeYaz();
            lblAltDurum.Text = Dil.T("vMix'te programa alındı: ", "Now on air in vMix: ", "In vMix auf Sendung: ") + hedefAd;
            return null;
        }

        // ---- Sayfa 2: Konuklar + Video: video + konuklar, normal düzenden ayrı ikinci çıkış (&video) ve vMix'te geçiş düğmesi ----
        void DsfSayfasi(Panel dis)
        {
            // v3.0 "Çıkışlar": alt sekmeler. "Video" = ana videolu çıkış (&video), diğerleri 8 hazır çıkış (&k=…)
            // v3.3: "Ana video" alt sekmesi kalktı; yalnızca 8 hazır çıkış. Eski ana panel kurulur ama gösterilmez.
            var ana = new Panel { Location = new Point(0, 36), Size = new Size(956, 396), Visible = false };
            var sab = new Panel { Location = new Point(0, 36), Size = new Size(956, 396) };
            dis.Controls.Add(ana); dis.Controls.Add(sab);
            var altlar = new List<Button>();
            var etiketler = new List<string>();
            var altIdx = new List<int>();   // v5.8: düğme sırası → çıkış dizisi sırası (Yerlesim.Idx)
            foreach (bool v in new[] { false, true }) foreach (int sn in Yerlesim.SabitSayilar) { etiketler.Add(v ? sn + " + video" : sn + Dil.T(" konuk", " guests", " Gäste")); altIdx.Add(Yerlesim.Idx(sn, v)); }
            Action<int> sabitGoster = SabitSayfasi(sab);
            Action<int> altSec = null;
            altSec = k =>
            {
                for (int j = 0; j < altlar.Count; j++) { bool sc = j == k; altlar[j].BackColor = sc ? Mavi : Color.FromArgb(214, 221, 230); altlar[j].ForeColor = sc ? Color.White : Color.FromArgb(40, 50, 65); }
                sabitGoster(altIdx[Math.Max(0, Math.Min(altIdx.Count - 1, k))]);
            };
            for (int j = 0; j < etiketler.Count; j++)
            {
                int k = j;
                var b = new Button { Text = etiketler[j], Location = new Point(4 + j * 79, 4), Size = new Size(76, 28), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 8.5f), Tag = "sabit", Cursor = Cursors.Hand, TabStop = false };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (o, e) => altSec(k);
                altlar.Add(b); dis.Controls.Add(b);
            }
            altSec(0);
            cikisAltSec = altSec;
            Panel p = ana;
            p.Controls.Add(new Label { Text = Dil.T("Konuklar + Video", "Guests + Video", "Gäste + Video"), Location = new Point(12, 12), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            p.Controls.Add(Gri(Dil.T("Video oynarken konuklar küçük pencerelerde konuşur. Bu ikinci bir grafik çıkışıdır: vMix'te ayrı bir Web Browser girişi açın, kameraları ve videoyu ona yerleştirin. Normal düzen ve onun crop'ları değişmez. 3, 4, 5 ve 6 konuk için hazır çıkışlar: \"8 hazır çıkış…\". İsimler, gündem, kayan yazı, saat, CANLI ve logo iki çıkışta ortaktır.",
                                   "Guests talk in small windows while a video plays. This is a second graphic output: add a separate Web Browser input in vMix and place the cameras and the video on it. The normal layout and its crops stay as they are. Preset outputs for 3, 4, 5 and 6 guests: \"8 preset outputs…\". Names, topic, ticker, clock, LIVE and logo are shared.",
                                   "Gäste sprechen in kleinen Fenstern, während ein Video läuft. Das ist ein zweiter Grafikausgang: in vMix einen eigenen Web-Browser-Eingang anlegen und Kameras und Video darauf platzieren. Die normale Anordnung und ihre Crops bleiben. Feste Ausgänge für 3, 4, 5 und 6 Gäste: \"8 feste Ausgänge…\". Namen, Thema, Laufschrift, Uhr, LIVE und Logo sind gemeinsam."), 12, 40, 930, 58));
            p.Controls.Add(new Label { Text = Dil.T("Boş yerde", "Empty slot", "Freier Platz"), Location = new Point(14, 110), AutoSize = true });
            cmbBos = new ComboBox { Location = new Point(110, 106), Size = new Size(300, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBos.Items.AddRange(Dsf.BosAdlar());
            cmbBos.SelectedIndex = Math.Max(0, Math.Min(4, A.BosYer));
            ipucu.SetToolTip(cmbBos, Dil.T("5 konukta sağ sütunda bir yer boş kalır; orada ne görüneceğini seçin. Döviz ve RSS için Yayın bilgileri sekmesindeki RSS adresi kullanılır.", "With 5 guests one slot in the right column stays free; choose what shows there. RSS uses the address in Broadcast details.", "Bei 5 Gästen bleibt rechts ein Platz frei; wählen Sie den Inhalt. RSS nutzt die Adresse unter Sendungsangaben."));
            cmbBos.SelectedIndexChanged += (o, e) => { dsfOnizleme.Invalidate(); if (yukleniyor) return; A.BosYer = cmbBos.SelectedIndex; bosYerTazele(); if (!Demo) KaynakAyarla(); Degisti(); };
            // v3.1: 4–6 konukta pencere biçimi (konuk sayısına göre; hazır çıkışlarla ortak)
            p.Controls.Add(new Label { Text = Dil.T("Pencereler", "Windows", "Fenster"), Location = new Point(14, 146), AutoSize = true });
            var cmbBicim = new ComboBox { Location = new Point(110, 142), Size = new Size(320, 26), DropDownStyle = ComboBoxStyle.DropDownList, DropDownWidth = 440 };
            bool bicimDolduruluyor = false;
            cmbBicim.SelectedIndexChanged += (o, e) =>
            {
                if (bicimDolduruluyor || yukleniyor || cmbBicim.SelectedIndex < 0 || Dsf.Sayi(A) < 4) return;
                A.VideoBicim[Dsf.Sayi(A) - 4] = cmbBicim.SelectedIndex; dsfOnizleme.Invalidate(); Degisti();
            };
            p.Controls.Add(cmbBicim);
            var lblSayi = Gri("", 14, 176, 410, 20);
            var btnKonum = new Button { Text = Dil.T("Pencere konumları…", "Window positions…", "Fensterpositionen…"), Location = new Point(14, 200), Size = new Size(220, 30), FlatStyle = FlatStyle.System };
            btnKonum.Click += (o, e) => KonumlariGoster(true);
            dsfOnizleme = new Panel { Location = new Point(440, 104), Size = new Size(384, 216), BorderStyle = BorderStyle.FixedSingle };
            dsfOnizleme.Paint += (o, e) =>
            {
                var g = e.Graphics; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                float k = dsfOnizleme.ClientSize.Width / 1920f;
                g.Clear(Color.FromArgb(46, 52, 62));
                Pencere v; Pencere? bos;
                var pl = Dsf.Hesapla(A, Dsf.Sayi(A), out v, out bos);
                BosCiz(g, k, bos);
                using (var vb = new SolidBrush(Color.FromArgb(70, 90, 120))) g.FillRectangle(vb, (float)v.X * k, (float)v.Y * k, (float)v.W * k, (float)v.H * k);
                using (var yz = new SolidBrush(Color.White)) using (var ft = new Font("Segoe UI Semibold", 8.5f))
                    g.DrawString("VIDEO", ft, yz, (float)(v.X + 16) * k + 4, (float)(v.Y + 16) * k + 4);
                using (var cer = new Pen(Color.FromArgb(0, 168, 255), 1.5f)) using (var kj = new SolidBrush(Color.FromArgb(12, 28, 54))) using (var ic = new SolidBrush(Color.FromArgb(36, 44, 56)))
                    foreach (var w in pl)
                    {
                        g.FillRectangle(ic, (float)w.X * k, (float)w.Y * k, (float)w.W * k, (float)w.H * k);
                        g.DrawRectangle(cer, (float)w.X * k, (float)w.Y * k, (float)w.W * k, (float)w.H * k);
                        g.FillRectangle(kj, (float)w.X * k, (float)(w.Y + w.H + w.Kg) * k, (float)w.W * k, (float)w.Kh * k);
                    }
                using (var bant = new SolidBrush(Color.FromArgb(11, 26, 52))) g.FillRectangle(bant, 48 * k, 944 * k, 1824 * k, 112 * k);
            };
            p.Controls.Add(new Label { Text = Dil.T("vMix adresi (video düzeni)", "vMix address (video layout)", "vMix-Adresse (Video-Anordnung)"), Location = new Point(14, 236), AutoSize = true, Font = new Font("Segoe UI Semibold", 9.5f) });
            var txtDsfUrl = new TextBox { Location = new Point(14, 258), Size = new Size(320, 26), ReadOnly = true };
            var btnDsfUrl = new Button { Text = Dil.T("Kopyala", "Copy", "Kopieren"), Location = new Point(340, 256), Size = new Size(86, 30), FlatStyle = FlatStyle.System };
            btnDsfUrl.Click += (o, e) => { if (txtDsfUrl.Text != "") try { Clipboard.SetText(txtDsfUrl.Text); } catch { } };
            p.Controls.Add(new Label { Text = Dil.T("Ağdan (başka bilgisayardaki vMix)", "From the network (vMix on another computer)", "Über das Netzwerk (vMix auf anderem Rechner)"), Location = new Point(14, 298), AutoSize = true, Font = new Font("Segoe UI Semibold", 9.5f) });
            var txtDsfAg = new TextBox { Location = new Point(14, 320), Size = new Size(320, 26), ReadOnly = true };
            var btnDsfAg = new Button { Text = Dil.T("Kopyala", "Copy", "Kopieren"), Location = new Point(340, 318), Size = new Size(86, 30), FlatStyle = FlatStyle.System };
            btnDsfAg.Click += (o, e) => { if (txtDsfAg.Text != "") try { Clipboard.SetText(txtDsfAg.Text); } catch { } };
            p.Controls.Add(Gri(Dil.T("vMix → Add Input → Web Browser → URL; Width / Height normal girişle aynı.", "vMix → Add Input → Web Browser → URL; Width / Height as the normal input.", "vMix → Add Input → Web Browser → URL; Width / Height wie beim normalen Eingang."), 14, 356, 420, 36));

            // ---- vMix'te geçiş: v3.0'da programdan kaldırıldı (Kamil vMix kısayollarıyla geçiyor); denetimler forma eklenmez ----
            var txtVmix = new TextBox { Location = new Point(600, 328), Size = new Size(150, 24), Text = A.VmixAdres };
            ayarKutulariniYaz += () => txtVmix.Text = A.VmixAdres;
            var btnGetir = new Button { Text = Dil.T("Girişleri vMix'ten al", "Get inputs from vMix", "Eingänge aus vMix holen"), Location = new Point(756, 326), Size = new Size(180, 28), FlatStyle = FlatStyle.System };
            var cmbNormal = new ComboBox { Location = new Point(560, 362), Size = new Size(232, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            var cmbVideo = new ComboBox { Location = new Point(560, 396), Size = new Size(232, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            var btnGecis = new Button { Location = new Point(800, 360), Size = new Size(136, 62), FlatStyle = FlatStyle.Flat, BackColor = Mavi, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9.5f), Tag = "sabit", Cursor = Cursors.Hand };
            btnGecis.FlatAppearance.BorderSize = 0;
            ipucu.SetToolTip(txtVmix, Dil.T("vMix'in adresi ve Web Controller portu (vMix → Settings → Web Controller; varsayılan 8088). vMix başka bilgisayardaysa onun IP'si.", "vMix address and Web Controller port (vMix → Settings → Web Controller; default 8088). If vMix runs on another computer, its IP.", "vMix-Adresse und Web-Controller-Port (vMix → Settings → Web Controller; Standard 8088). Läuft vMix auf einem anderen Rechner, dessen IP."));
            bool girisDolduruluyor = false;
            Action dugmeYaz = () =>
            {
                bool videoda = GecisDurumu() == 2;
                btnGecis.Text = videoda ? Dil.T("◀  Normal düzene dön", "◀  Back to normal layout", "◀  Zurück zur normalen Anordnung") : Dil.T("Video düzenine geç  ▶", "Switch to video layout  ▶", "Zur Video-Anordnung  ▶");
            };
            Action<ComboBox, List<VmixApi.Giris>, string, string> listeKoy = (cmb, l, anahtar, ad) =>
            {
                cmb.Items.Clear();
                foreach (var g in l) cmb.Items.Add(g);
                if (anahtar != "")
                {
                    int i = l.FindIndex(x => x.Anahtar == anahtar);
                    if (i < 0) { cmb.Items.Insert(0, new VmixApi.Giris { Anahtar = anahtar, Ad = ad != "" ? ad : anahtar }); i = 0; }
                    cmb.SelectedIndex = i;
                }
            };
            Action<List<VmixApi.Giris>> listeleriKoy = l =>
            {
                girisDolduruluyor = true;
                listeKoy(cmbNormal, l, A.NormalGirisAnahtar, A.NormalGirisAd);
                listeKoy(cmbVideo, l, A.VideoGirisAnahtar, A.VideoGirisAd);
                girisDolduruluyor = false;
                dugmeYaz();
            };
            // vMix'ten girişleri ve programdaki girişi okur (arka planda); sessiz = hata olursa alt satıra yazma
            Action<bool, Action> getir = null;
            getir = (sessiz, sonra) =>
            {
                if (Demo) return;
                string adres = A.VmixAdres;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    List<VmixApi.Giris> l = null; string pr = "", hata = null;
                    try { l = VmixApi.Girisler(adres, out pr); } catch (Exception ex) { hata = ex.Message; }
                    try
                    {
                        BeginInvoke((Action)(() =>
                        {
                            if (l != null) { programda = pr; programdaZaman = DateTime.UtcNow; listeleriKoy(l); if (sonra != null) sonra(); }
                            else if (!sessiz) lblAltDurum.Text = Dil.T("vMix'e bağlanılamadı (", "Could not reach vMix (", "vMix nicht erreichbar (") + VmixApi.Kok(adres) + "): " + hata;
                        }));
                    }
                    catch { }
                });
            };
            Action<ComboBox, bool> secildi = (cmb, video) =>
            {
                if (girisDolduruluyor) return;
                var g = cmb.SelectedItem as VmixApi.Giris;
                if (g == null) return;
                if (video) { A.VideoGirisAnahtar = g.Anahtar; A.VideoGirisAd = g.Ad; } else { A.NormalGirisAnahtar = g.Anahtar; A.NormalGirisAd = g.Ad; }
                Kaydet(); dugmeYaz();
                if (A.NormalGirisAnahtar != "" && A.NormalGirisAnahtar == A.VideoGirisAnahtar)
                    lblAltDurum.Text = Dil.T("Normal düzen ve video düzeni için iki ayrı giriş seçin.", "Pick two different inputs for the normal and the video layout.", "Für normale und Video-Anordnung zwei verschiedene Eingänge wählen.");
            };
            cmbNormal.SelectedIndexChanged += (o, e) => secildi(cmbNormal, false);
            cmbVideo.SelectedIndexChanged += (o, e) => secildi(cmbVideo, true);
            // v4.0: kutudan çıkmadan program kapatılsa da adres kaybolmasın
            txtVmix.TextChanged += (o, e) => { string v = txtVmix.Text.Trim(); if (v == "") v = "127.0.0.1:8088"; if (v != A.VmixAdres) { A.VmixAdres = v; Kaydet(); } };
            txtVmix.Leave += (o, e) =>
            {
                string v = txtVmix.Text.Trim(); if (v == "") v = "127.0.0.1:8088";
                if (v != A.VmixAdres) { A.VmixAdres = v; Kaydet(); }
                txtVmix.Text = v;
            };
            btnGetir.Click += (o, e) =>
            {
                string v = txtVmix.Text.Trim(); if (v == "") v = "127.0.0.1:8088";
                if (v != A.VmixAdres) { A.VmixAdres = v; Kaydet(); }
                getir(false, () => lblAltDurum.Text = Dil.T("vMix girişleri alındı: ", "vMix inputs loaded: ", "vMix-Eingänge geladen: ") + cmbNormal.Items.Count);
            };
            btnGecis.Click += (o, e) =>
            {
                if (Demo) return;
                btnGecis.Enabled = false;
                try { string h = DuzenGec("degistir"); if (h != null) lblAltDurum.Text = h; }
                finally { btnGecis.Enabled = true; }
            };
            gecisDugmeYaz = dugmeYaz;
            if (Demo)
            {
                var ornek = new List<VmixApi.Giris> {
                    new VmixApi.Giris { Anahtar = "n", No = 3, Ad = "Technoscope_vMix_Panel.html?vmix" },
                    new VmixApi.Giris { Anahtar = "v", No = 4, Ad = "Technoscope_vMix_Panel.html?vmix&video" } };
                A.NormalGirisAnahtar = "n"; A.VideoGirisAnahtar = "v";
                listeleriKoy(ornek);
            }
            else listeleriKoy(new List<VmixApi.Giris>());

            Action yaz = () =>
            {
                lblSayi.Text = A.Sayi > Dsf.EnFazla
                    ? Dil.T("Bu düzen 1–6 konuk içindir; ilk 6 konuk gösterilir.", "This layout is for 1–6 guests; the first 6 are shown.", "Diese Anordnung ist für 1–6 Gäste; die ersten 6 werden gezeigt.")
                    : Dil.T("Konuk sayısı: ", "Guests: ", "Gäste: ") + A.Sayi + Dil.T(" (Konuklar sekmesinden)", " (from the Guests tab)", " (aus dem Reiter Gäste)");
                bicimDolduruluyor = true;
                cmbBicim.Items.Clear();
                int bn = Dsf.Sayi(A);
                if (bn >= 4) { cmbBicim.Items.AddRange(Dsf.BicimAdlari(bn)); cmbBicim.SelectedIndex = Dsf.Bicim(A, bn); }
                else { cmbBicim.Items.Add(Dil.T("1–3 konukta tek biçim (tam boy video)", "1–3 guests: one format (full-height video)", "1–3 Gäste: ein Format (Video volle Höhe)")); cmbBicim.SelectedIndex = 0; }
                cmbBicim.Enabled = bn >= 4;
                bicimDolduruluyor = false;
                txtDsfUrl.Text = string.IsNullOrEmpty(A.Klasor) ? "" : Cikti.Url(A.Klasor) + "&video";
                string ip = KontrolSunucu.YerelIp();
                txtDsfAg.Text = ip != "" ? "http://" + ip + ":" + A.KontrolPort + "/grafik/?vmix&video" : "http://localhost:" + A.KontrolPort + "/grafik/?vmix&video";
                txtVmix.Text = A.VmixAdres;
                dsfOnizleme.Invalidate();
            };
            yaz();
            dis.VisibleChanged += (o, e) => { if (dis.Visible) yaz(); };
            p.Controls.AddRange(new Control[] { cmbBos, lblSayi, btnKonum, dsfOnizleme, txtDsfUrl, btnDsfUrl, txtDsfAg, btnDsfAg });
        }

        // ---- Sayfa 7: Kontrol paneli (uzaktan kontrol, Stream Deck / Companion); değişiklikler kendiliğinden kaydedilir ----
        void KontrolSayfasi(Panel p)
        {
            var btnAc = new Button { Text = Dil.T("Uzaktan kontrolü aç", "Open remote control", "Fernsteuerung öffnen"), Location = new Point(12, 10), Size = new Size(220, 34), FlatStyle = FlatStyle.Flat, BackColor = Mavi, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10f), Tag = "sabit", Cursor = Cursors.Hand };
            btnAc.FlatAppearance.BorderSize = 0;
            btnAc.Click += (o, e) => { try { Process.Start(KontrolAdresi()); } catch { } };
            lblKontrol = new Label { Location = new Point(244, 18), Size = new Size(700, 20), Tag = "sabit", ForeColor = Tema.Ikincil, AutoEllipsis = true };
            var chkAcik = new CheckBox { Text = Dil.T("Kontrol adresini aç", "Enable control address", "Steueradresse aktivieren"), Location = new Point(14, 56), AutoSize = true, Checked = A.KontrolAcik };
            p.Controls.Add(new Label { Text = "Port", Location = new Point(260, 58), AutoSize = true });
            var nudPort = new NumericUpDown { Location = new Point(300, 54), Size = new Size(90, 26), Minimum = 1024, Maximum = 65535, Value = Math.Max(1024, Math.Min(65535, A.KontrolPort)) };
            var lblPort = new Label { Location = new Point(400, 58), Size = new Size(544, 20), Tag = "sabit", ForeColor = Tema.Kirmizi, AutoEllipsis = true };
            var aciklama = new Label
            {
                Location = new Point(14, 86), Size = new Size(930, 56),
                Text = Dil.T("Companion'da \"Generic HTTP\" bağlantısı ekleyin, temel adres olarak aşağıdaki adresi yazın. Her tuşa \"GET\" eylemi koyup komutu (örn. isimlik/1/gizle) girin. Komutlar yayına hemen gider. Windows güvenlik duvarı izin isteyebilir; Companion başka bilgisayardaysa \"localhost\" yerine bu bilgisayarın IP adresini yazın.",
                             "In Companion add a \"Generic HTTP\" connection with the address below as base URL. Give each button a \"GET\" action with a command (e.g. isimlik/1/gizle). Commands go to air immediately. Windows Firewall may ask for permission; if Companion runs on another computer, use this computer's IP instead of \"localhost\".",
                             "In Companion eine \"Generic HTTP\"-Verbindung mit der Adresse unten als Basis-URL anlegen. Jeder Taste eine \"GET\"-Aktion mit einem Befehl geben (z. B. isimlik/1/gizle). Befehle gehen sofort auf Sendung. Die Windows-Firewall fragt eventuell; läuft Companion auf einem anderen Rechner, die IP dieses Rechners statt \"localhost\" verwenden.")
            };
            var lv = new ListView { Location = new Point(14, 144), Size = new Size(930, 172), View = View.Details, FullRowSelect = true, HeaderStyle = ColumnHeaderStyle.Nonclickable };
            lv.Columns.Add(Dil.T("Adres", "Address", "Adresse"), 380); lv.Columns.Add(Dil.T("Ne yapar", "What it does", "Funktion"), 520);
            Action doldur = () =>
            {
                lv.Items.Clear();
                foreach (var k in KontrolSunucu.Komutlar()) lv.Items.Add(new ListViewItem(new[] { "http://localhost:" + A.KontrolPort + "/" + k[0], k[1] }));
                for (int i = 0; i < A.Hazirlar.Count; i++) lv.Items.Add(new ListViewItem(new[] { "http://localhost:" + A.KontrolPort + "/hazir/" + (i + 1), Dil.T("Hazır ayar: ", "Preset: ", "Vorlage: ") + A.Hazirlar[i].Ad }));
                string ip = KontrolSunucu.YerelIp();
                if (ip != "")
                    for (int si = Yerlesim.SabitSayilar.Length - 1; si >= 0; si--)
                    {
                        int sn = Yerlesim.SabitSayilar[si];
                        lv.Items.Insert(0, new ListViewItem(new[] { "http://" + ip + ":" + A.KontrolPort + "/grafik/?vmix&video&k=" + sn, Dil.T("Hazır çıkış: ", "Preset output: ", "Fester Ausgang: ") + sn + Dil.T(" konuk + video", " guests + video", " Gäste + Video") }));
                        lv.Items.Insert(0, new ListViewItem(new[] { "http://" + ip + ":" + A.KontrolPort + "/grafik/?vmix&k=" + sn, Dil.T("Hazır çıkış: ", "Preset output: ", "Fester Ausgang: ") + sn + Dil.T(" konuk", " guests", " Gäste") }));
                    }
                if (ip != "")
                    lv.Items.Insert(0, new ListViewItem(new[] { "http://" + ip + ":" + A.KontrolPort + "/grafik/?vmix", Dil.T("Grafik: ağdaki başka bilgisayarın vMix'i için Web Browser adresi", "Graphic: Web Browser address for vMix on another computer", "Grafik: Web-Browser-Adresse für vMix auf einem anderen Rechner") }));
            };
            doldur();
            p.VisibleChanged += (o, e) => { if (p.Visible) doldur(); };   // hazır ayarlar değişmiş olabilir
            Action kopyala = () => { if (lv.SelectedItems.Count > 0) try { Clipboard.SetText(lv.SelectedItems[0].Text); } catch { } };
            var btnKopya = new Button { Text = Dil.T("Seçili adresi kopyala", "Copy selected address", "Gewählte Adresse kopieren"), Location = new Point(14, 322), Size = new Size(200, 30), FlatStyle = FlatStyle.System };
            btnKopya.Click += (o, e) => kopyala();
            lv.DoubleClick += (o, e) => kopyala();
            // vMix adresi: panelin altındaki gömülü vMix web sayfası (kısayollar) bu adresi kullanır
            p.Controls.Add(new Label { Text = Dil.T("vMix adresi (kısayol sayfası)", "vMix address (shortcut page)", "vMix-Adresse (Shortcut-Seite)"), Location = new Point(420, 328), AutoSize = true });
            var txtVmixK = new TextBox { Text = A.VmixAdres, Location = new Point(640, 324), Size = new Size(304, 26) };
            ipucu.SetToolTip(txtVmixK, Dil.T("vMix'in adresi ve Web Controller portu (vMix → Settings → Web Controller; varsayılan 8088)", "vMix address and Web Controller port (default 8088)", "vMix-Adresse und Web-Controller-Port (Standard 8088)"));
            txtVmixK.TextChanged += (o, e) => { string v = txtVmixK.Text.Trim(); if (v == "") v = "127.0.0.1:8088"; if (v != A.VmixAdres) { A.VmixAdres = v; Kaydet(); } };
            txtVmixK.Leave += (o, e) =>
            {
                string v = txtVmixK.Text.Trim(); if (v == "") v = "127.0.0.1:8088";
                if (v != A.VmixAdres) { A.VmixAdres = v; Kaydet(); }
                txtVmixK.Text = v;
            };
            p.Controls.Add(txtVmixK);
            var chkComp = new CheckBox { Text = Dil.T("Durumu Companion'a bildir (tuş renkleri)", "Report status to Companion (button colours)", "Status an Companion melden (Tastenfarben)"), Location = new Point(14, 362), AutoSize = true, Checked = A.CompanionAcik };
            p.Controls.Add(new Label { Text = Dil.T("Companion adresi", "Companion address", "Companion-Adresse"), Location = new Point(420, 364), AutoSize = true });
            var txtComp = new TextBox { Text = A.CompanionAdres, Location = new Point(560, 360), Size = new Size(384, 26) };
            ayarKutulariniYaz += () => { txtVmixK.Text = A.VmixAdres; txtComp.Text = A.CompanionAdres; chkComp.Checked = A.CompanionAcik; KompDurumYaz(); };
            lblComp = new Label { Location = new Point(14, 394), Size = new Size(930, 36), ForeColor = Color.FromArgb(60, 70, 85) };
            KompDurumYaz();

            chkAcik.CheckedChanged += (o, e) => { A.KontrolAcik = chkAcik.Checked; Kaydet(); KontrolBaslat(); };
            nudPort.ValueChanged += (o, e) =>
            {
                int yeni = (int)nudPort.Value;
                if (Ayar.VmixPortu(yeni)) { lblPort.Text = Dil.T("8088 ve 8099 vMix'in kendi portları. Başka bir port seçin, örn. 8090.", "8088 and 8099 are vMix's own ports. Choose another, e.g. 8090.", "8088 und 8099 sind Ports von vMix. Bitte einen anderen wählen, z. B. 8090."); return; }
                lblPort.Text = "";
                A.KontrolPort = yeni; Kaydet(); KontrolBaslat(); doldur();
            };
            chkComp.CheckedChanged += (o, e) => { A.CompanionAcik = chkComp.Checked; Kaydet(); KompDurumYaz(); };
            txtComp.TextChanged += (o, e) =>
            {
                string ca = txtComp.Text.Trim();
                if (ca != "" && !ca.StartsWith("http", StringComparison.OrdinalIgnoreCase)) ca = "http://" + ca;
                ca = ca == "" ? "http://127.0.0.1:8000" : ca;
                if (ca != A.CompanionAdres) { A.CompanionAdres = ca; Kaydet(); }
            };
            txtComp.Leave += (o, e) =>
            {
                string ca = txtComp.Text.Trim();
                if (ca != "" && !ca.StartsWith("http", StringComparison.OrdinalIgnoreCase)) ca = "http://" + ca;
                A.CompanionAdres = ca == "" ? "http://127.0.0.1:8000" : ca;
                txtComp.Text = A.CompanionAdres; Kaydet();
            };
            p.Controls.AddRange(new Control[] { btnAc, lblKontrol, chkAcik, nudPort, lblPort, aciklama, lv, btnKopya, chkComp, txtComp, lblComp });
        }

        // ---- Sayfa 5: YouTube yorumları ----
        void YorumlarSayfasi(Panel p)
        {
            p.Controls.Add(new Label { Text = Dil.T("Canlı yayın bağlantısı", "Live stream link", "Livestream-Link"), Location = new Point(14, 15), Size = new Size(172, 22) });
            txtYtAdres = new TextBox { Location = new Point(190, 12), Size = new Size(440, 26) };
            btnYtBaslat = new Button { Location = new Point(640, 10), Size = new Size(170, 30), FlatStyle = FlatStyle.Flat, BackColor = Mavi, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9.5f), Tag = "sabit", Cursor = Cursors.Hand };
            btnYtBaslat.FlatAppearance.BorderSize = 0;
            btnYtBaslat.Click += (o, e) =>
            {
                if (YorumIzleyici.Calisiyor) YorumIzleyici.Durdur();
                else
                {
                    Topla(); Kaydet();
                    if (YouTube.VideoId(A.YtAdres) != YouTube.VideoId(sonYtAdres)) YorumIzleyici.Temizle();
                    sonYtAdres = A.YtAdres;
                    YorumIzleyici.Baslat(A.YtAnahtar, A.YtAdres);
                }
                YorumlariYenile();
            };
            p.Controls.Add(new Label { Text = Dil.T("YouTube API anahtarı", "YouTube API key", "YouTube-API-Schlüssel"), Location = new Point(14, 51), Size = new Size(172, 22) });
            txtYtAnahtar = new TextBox { Location = new Point(190, 48), Size = new Size(300, 26), UseSystemPasswordChar = true };
            var lnkAnahtar = new LinkLabel { Text = Dil.T("Anahtar nasıl alınır?", "How to get a key?", "Wie bekomme ich einen Schlüssel?"), Location = new Point(500, 52), AutoSize = true, LinkColor = Mavi };
            lnkAnahtar.LinkClicked += (o, e) => KilavuzForm.Goster("yorumlar");
            txtYtAdres.Leave += (o, e) => { A.YtAdres = txtYtAdres.Text.Trim(); Kaydet(); };
            txtYtAnahtar.Leave += (o, e) => { A.YtAnahtar = txtYtAnahtar.Text.Trim(); Kaydet(); };
            txtYtAdres.TextChanged += (o, e) => { string v = txtYtAdres.Text.Trim(); if (v != A.YtAdres) { A.YtAdres = v; Kaydet(); } };
            txtYtAnahtar.TextChanged += (o, e) => { string v = txtYtAnahtar.Text.Trim(); if (v != A.YtAnahtar) { A.YtAnahtar = v; Kaydet(); } };
            lblYtDurum = new Label { Location = new Point(190, 80), Size = new Size(754, 20), Tag = "sabit", ForeColor = Tema.Ikincil, AutoEllipsis = true };

            p.Controls.Add(new Label { Text = Dil.T("Gelen yorumlar (en yenisi üstte)", "Incoming comments (newest on top)", "Eingehende Kommentare (neueste oben)"), Location = new Point(12, 106), AutoSize = true, Font = new Font("Segoe UI Semibold", 10f) });
            lvGelen = new ListView { Location = new Point(12, 130), Size = new Size(576, 252), View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = true, HeaderStyle = ColumnHeaderStyle.Nonclickable };
            lvGelen.Columns.Add(Dil.T("Saat", "Time", "Zeit"), 56);
            lvGelen.Columns.Add(Dil.T("Kim", "From", "Von"), 140);
            lvGelen.Columns.Add(Dil.T("Yorum", "Comment", "Kommentar"), 356);
            // v5.4: yoruma tıklayınca sağdaki karta yüklenir (soru listesi kalktı)
            lvGelen.SelectedIndexChanged += (o, e) => YorumuKartaYukle();
            EmojiCizim.Listeye(lvGelen);
            lvGelen.KeyDown += (o, e) => { if (e.KeyCode == Keys.Delete) { e.Handled = true; YorumGizle(); } };
            var btnGizle = new Button { Text = Dil.T("Listeden çıkar", "Remove from list", "Aus Liste entfernen"), Location = new Point(12, 390), Size = new Size(140, 32), FlatStyle = FlatStyle.System };
            btnGizle.Click += (o, e) => YorumGizle();
            ipucu.SetToolTip(lvGelen, Dil.T("Tıklayın: yorum sağdaki karta gelir, düzeltip \"Ver\" ile ekrana verin. Delete: listeden çıkar.", "Click: the comment goes to the card on the right; correct it and \"Show\". Delete: remove from list.", "Klicken: Kommentar kommt auf die Karte rechts; korrigieren und \"Zeigen\". Entf: aus der Liste entfernen."));
            p.Controls.AddRange(new Control[] { txtYtAdres, btnYtBaslat, txtYtAnahtar, lnkAnahtar, lblYtDurum, lvGelen, btnGizle });
            KartBolumu(p);

            yorumSaati = new System.Windows.Forms.Timer { Interval = 500 };
            yorumSaati.Tick += (o, e) =>
            {
                if (yorumSurum != YorumIzleyici.Surum) YorumlariYenile();
                KartDurumu();
                if (!yukleniyor && yukluHazir != null) { Topla(); GuncelleBoya(); }
                if (!Demo && !Guncelleme.TestModu()) CompanionDurum.Bildir(A, KartAcik(), SeciliHazir() != null ? SeciliHazir().Ad : "", "", SimdiMs() / 5000 * 5, HazirBekliyor());
            };
            yorumSaati.Start();
            FormClosed += (o, e) => yorumSaati.Stop();
            YorumlariYenile();
        }

        static string sonYtAdres;

        // ---- İsimlik yeri değişince vMix'teki kamera değerleri de değişir ----
        // sor: değişince "Pencere konumlarını şimdi açayım mı?" diye sorar (Stream Deck'ten gelince sormaz)
        void IsimlikKontrol(bool sor = true)
        {
            bool icerde = Yerlesim.Icerde(Math.Max(0, cmbIsimlik.SelectedIndex), (int)nudSayi.Value);
            if (icerde == sonIcerde) return;
            sonIcerde = icerde;
            return;   // v4.8: ana çıkışın pencere ayarları gizli; uyarı gösterilmez
            string ne = icerde ? Dil.T("İsimlikler artık çerçevenin içinde", "Name straps are now inside the frame", "Bauchbinden jetzt im Rahmen")
                               : Dil.T("İsimlikler artık pencerenin altında", "Name straps are now below the window", "Bauchbinden jetzt unter dem Fenster");
            konumUyarisi = true;
            uyariMetni = "⚠ " + ne + Dil.T(": vMix'teki kamera değerlerini yeniden yapıştırın. Tıklayın → Pencere konumları → \"vMix'e kopyala\".",
                ": paste the camera values into vMix again. Click → Window positions → \"Copy for vMix\".",
                ": Kamerawerte in vMix neu einfügen. Klicken → Fensterpositionen → \"Für vMix kopieren\".");
            uyariZaman.Stop();
            lblAltDurum.Text = uyariMetni;
            if (!sor || Demo || !Visible) return;
            if (MessageBox.Show(this, ne + ".\n\n" + Dil.T("Kamera pencerelerinin boyutu değişti. vMix'teki kamera değerlerini (Position / Crop) yeniden yapıştırmanız gerekiyor.\n\nPencere konumlarını şimdi açayım mı?",
                    "The camera windows changed size. You need to paste the camera values (Position / Crop) into vMix again.\n\nOpen the window positions now?",
                    "Die Kamerafenster haben sich geändert. Die Kamerawerte (Position / Crop) müssen in vMix neu eingefügt werden.\n\nFensterpositionen jetzt öffnen?"),
                    Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                BeginInvoke((Action)KonumlariGoster);
        }

        void UyariKaldir()
        {
            if (!konumUyarisi) return;
            konumUyarisi = false;
            uyariZaman.Stop();
            lblAltDurum.Text = Dil.T("vMix değerleri kopyalandı. Her kamera için vMix'te yapıştırın.", "vMix values copied. Paste them in vMix for each camera.", "vMix-Werte kopiert. In vMix für jede Kamera einfügen.");
        }

        // ---- Hazır yayın ayarları ----
        void HazirlariYenile(string secili)
        {
            if (secili == null && cmbHazir.SelectedItem != null) secili = cmbHazir.SelectedItem.ToString();
            bool eski = yukleniyor; yukleniyor = true;
            cmbHazir.BeginUpdate();
            cmbHazir.Items.Clear();
            foreach (var h in A.Hazirlar) cmbHazir.Items.Add(h.Ad);
            cmbHazir.EndUpdate();
            int i = secili == null ? -1 : A.Hazirlar.FindIndex(h => h.Ad == secili);
            cmbHazir.SelectedIndex = i >= 0 ? i : cmbHazir.Items.Count > 0 ? 0 : -1;
            yukleniyor = eski;
            YukleBoya();
        }

        Hazir SeciliHazir() { int i = cmbHazir.SelectedIndex; return i >= 0 && i < A.Hazirlar.Count ? A.Hazirlar[i] : null; }

        // Sayfa tuşu: numaralı sayfaya ya da sonrakine / öncekine geçer (uçlarda başa döner)
        internal bool SayfaGit(VmixTus t)
        {
            var a = A.Tus; int c = a.Sayfalar.Count;
            int n = t.Gecis == "sayfaileri" ? (a.Sayfa + 1) % c : t.Gecis == "sayfageri" ? (a.Sayfa + c - 1) % c : t.No - 1;
            if (t.Gecis == "sayfano") return true;   // yalnız gösterge
            if (n < 0 || n >= c) return false;
            if (n != a.Sayfa) { a.Sayfa = n; Kaydet(); TuslarYenilendi(); }
            return true;
        }

        internal bool HazirYuklu(string ad) { var h = Depo.HazirBul(A.Hazirlar, ad); return h != null && h.Ad == yukluHazir; }

        // v4.2: seçili hazır ayar yüklü olandan farklıysa "Yükle" turuncu yanar (Stream Deck'te de: hazirBekliyor)
        Button btnHazirYukle;
        string yukluHazir;
        Color? yukleYazi, guncelleYazi;
        Button btnHazirGuncelleRef;
        bool HazirBekliyor() { var h = SeciliHazir(); return h != null && h.Ad != yukluHazir; }
        // Düğmeyi turuncu yakar / eski haline döndürür; eski görünüm (tema: açık = System, koyu = Flat) olduğu gibi saklanır
        class DugmeGorunum { public FlatStyle Stil; public Color Arka, Yazi, Kenar; public int KenarK; public bool Gorsel; }
        static readonly Dictionary<Button, DugmeGorunum> yanan = new Dictionary<Button, DugmeGorunum>();
        static void TuruncuBoya(Button b, bool yan, ref Color? asil)
        {
            if (b == null) return;
            if (yan)
            {
                if (yanan.ContainsKey(b)) return;
                yanan[b] = new DugmeGorunum { Stil = b.FlatStyle, Arka = b.BackColor, Yazi = b.ForeColor, Kenar = b.FlatAppearance.BorderColor, KenarK = b.FlatAppearance.BorderSize, Gorsel = b.UseVisualStyleBackColor };
                b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
                b.BackColor = Color.FromArgb(232, 137, 12); b.ForeColor = Color.White;
            }
            else
            {
                DugmeGorunum g;
                if (!yanan.TryGetValue(b, out g)) return;
                yanan.Remove(b);
                b.FlatStyle = g.Stil; b.BackColor = g.Arka; b.ForeColor = g.Yazi;
                b.FlatAppearance.BorderColor = g.Kenar; b.FlatAppearance.BorderSize = g.KenarK;
                if (g.Gorsel) b.UseVisualStyleBackColor = true;
            }
        }
        void YukleBoya() { TuruncuBoya(btnHazirYukle, HazirBekliyor(), ref yukleYazi); GuncelleBoya(); }

        // v4.3: yüklü hazır ayardan sonra bir ayar değiştiyse "Güncelle" turuncu yanar (geri alınınca söner)
        bool HazirDegisti()
        {
            var sec = SeciliHazir();
            if (sec == null || yukluHazir == null || sec.Ad != yukluHazir || hazirTaban == null) return false;
            var simdi = Depo.HazirOlustur(A, "x").D;
            foreach (var kv in hazirTaban)
            {
                if (CanliAnahtar(kv.Key)) continue;
                string v;
                if (simdi.TryGetValue(kv.Key, out v) && v != kv.Value) return true;
                if (v == null && kv.Key.StartsWith(Depo.TusOnEki)) return true;   // tuş silindi
            }
            return simdi.Keys.Any(k => k.StartsWith(Depo.TusOnEki) && !hazirTaban.ContainsKey(k));
        }
        // Yükleme / kaydetme anındaki ayarlar (programın düzelttiği değerler yanlış alarm vermesin diye hazır ayarın kendisi değil)
        Dictionary<string, string> hazirTaban;
        void TabanAl() { Topla(); hazirTaban = Depo.HazirOlustur(A, "x").D; }
        // Yayında açılıp kapatılanlar (Stream Deck tuşları / döner düğmeler) ve kendiliğinden bulunan YouTube yayını değişiklik sayılmaz; hazır ayarda yine saklanır
        static readonly string[] CanliAnahtarlar = { "canliGoster", "ustGoster", "yerGoster", "saat", "kayanGoster", "kayanSure", "bosYer" };
        static bool CanliAnahtar(string k) { return CanliAnahtarlar.Contains(k) || System.Text.RegularExpressions.Regex.IsMatch(k, @"^k\d+goster$"); }
        void GuncelleBoya() { TuruncuBoya(btnHazirGuncelleRef, HazirDegisti(), ref guncelleYazi); }

        void HazirUygula()
        {
            var h = SeciliHazir();
            if (h == null) { lblAltDurum.Text = Dil.T("Önce \"Farklı kaydet…\" ile bir hazır ayar oluşturun.", "Create a preset first with \"Save as…\".", "Zuerst mit \"Speichern unter…\" eine Vorlage anlegen."); return; }
            if (degisti && !chkOto.Checked && MessageBox.Show(this, Dil.T("Gönderilmemiş değişiklikler var. Yerine \"", "There are unsent changes. Replace them with \"", "Es gibt nicht gesendete Änderungen. Durch \"") + h.Ad + Dil.T("\" yüklensin mi?", "\"?", "\" ersetzen?"),
                    Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            HazirYukle(h, true);
            Degisti();
            lblAltDurum.Text = Dil.T("Hazır ayar yüklendi: ", "Preset loaded: ", "Vorlage geladen: ") + h.Ad + (chkOto.Checked ? "" : Dil.T(" · yayına göndermek için F5", " · press F5 to send to air", " · F5 zum Senden"));
        }

        // Forma yükler (yayına göndermez); isimlik yeri değiştiyse hatırlatır
        void HazirYukle(Hazir h, bool sor)
        {
            Topla();
            bool once = A.Icerde;
            Depo.HazirUygula(A, h);
            Doldur();
            yukluHazir = h.Ad; TabanAl();
            HazirlariYenile(h.Ad);
            TuslarYenilendi();
            sonIcerde = once;
            IsimlikKontrol(sor);
            Kaydet();
        }

        // v3.12: seçili hazır ayarı şu anki ayarlarla günceller (adı ve listedeki yeri aynı kalır)
        void HazirGuncelle()
        {
            var eski = SeciliHazir();
            if (eski == null) { lblAltDurum.Text = Dil.T("Önce \"Farklı kaydet…\" ile bir hazır ayar oluşturun.", "Create a preset first with \"Save as…\".", "Zuerst mit \"Speichern unter…\" eine Vorlage anlegen."); return; }
            if (MessageBox.Show(this, "\"" + eski.Ad + "\"" + Dil.T(" şu anki ayarlarla güncellensin mi?", " will be overwritten with the current settings. Continue?", " mit den aktuellen Einstellungen überschreiben?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Topla();
            int i = A.Hazirlar.IndexOf(eski);
            var h = Depo.HazirOlustur(A, eski.Ad);
            A.Hazirlar[i] = h;
            Kaydet();
            yukluHazir = h.Ad; TabanAl();
            HazirlariYenile(h.Ad);
            lblAltDurum.Text = Dil.T("Hazır ayar güncellendi: ", "Preset updated: ", "Vorlage aktualisiert: ") + h.Ad;
        }

        void HazirKaydet()
        {
            Topla();
            string ad = Sor(Dil.T("Hazır ayarı kaydet", "Save preset", "Vorlage speichern"), Dil.T("Ad (örn. Pazar sohbeti)", "Name (e.g. Sunday talk)", "Name (z. B. Sonntagsrunde)"), Dil.T("Hazır ayar ", "Preset ", "Vorlage ") + (A.Hazirlar.Count + 1));   // seçili adla açılınca 1'in üstüne yazıyordu
            if (ad == null) return;
            ad = ad.Replace("|", "/").Trim();
            if (ad == "") return;
            int i = A.Hazirlar.FindIndex(x => string.Equals(x.Ad, ad, StringComparison.CurrentCultureIgnoreCase));
            if (i >= 0 && MessageBox.Show(this, "\"" + A.Hazirlar[i].Ad + "\"" + Dil.T(" zaten var. Üzerine yazılsın mı?", " already exists. Overwrite?", " existiert bereits. Überschreiben?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var h = Depo.HazirOlustur(A, ad);
            if (i >= 0) A.Hazirlar[i] = h; else A.Hazirlar.Add(h);
            Kaydet();
            yukluHazir = h.Ad; TabanAl();
            HazirlariYenile(h.Ad);
            lblAltDurum.Text = Dil.T("Hazır ayar kaydedildi: ", "Preset saved: ", "Vorlage gespeichert: ") + h.Ad + "  ·  Stream Deck: hazir/" + (A.Hazirlar.IndexOf(h) + 1);
        }

        // ---- Hazır çıkış alt sekmesi: k = 0…7 (0–3 konuklu 3–6, 4–7 videolu 3–6). Döndürülen eylem seçili çıkışı gösterir. ----
        Action<int> SabitSayfasi(Panel p)
        {
            int secili = 0;
            Func<int> sayi = () => Yerlesim.IdxSayi(secili);
            Func<bool> vid = () => Yerlesim.IdxVideo(secili);
            var baslik = new Label { Location = new Point(12, 8), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) };
            var aciklama = Gri("", 12, 34, 420, 60);
            var lblCmb = new Label { Text = Dil.T("Yerleşim", "Layout", "Anordnung"), Location = new Point(14, 104), AutoSize = true };
            p.Controls.Add(lblCmb);
            var cmb = new ComboBox { Location = new Point(110, 100), Size = new Size(320, 26), DropDownStyle = ComboBoxStyle.DropDownList, DropDownWidth = 440 };
            // v3.6: tek seçenek varsa kapalı (gri) liste yerine düz yazı
            var lblTek = new Label { Location = new Point(110, 104), AutoSize = true, Visible = false };
            p.Controls.Add(lblTek);
            var lblCmb2 = new Label { Text = Dil.T("Boş yerde", "Empty slot", "Freier Platz"), Location = new Point(14, 140), AutoSize = true };
            p.Controls.Add(lblCmb2);
            var cmb2 = new ComboBox { Location = new Point(110, 136), Size = new Size(320, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmb2.Items.AddRange(Dsf.BosAdlar());
            // v6.1: konumlar "vMix'e ekle" ile hep gider; elle yapıştırma ve kamera çözünürlüğü bu bağlantıda
            var btnKonum = new LinkLabel { Text = Dil.T("Elle kurulum ve kamera çözünürlükleri…", "Manual setup and camera resolutions…", "Manuelle Einrichtung und Kameraauflösungen…"), Location = new Point(440, 272), AutoSize = true, LinkColor = Mavi };
            // v4.8: isimlik yeri (videosuz çıkışlar; "Boş yerde" ile aynı satır, o yalnızca videolu 5 konukta) ve unvan yeri bu çıkışa özel
            var lblIsimlikC = new Label { Text = Dil.T("İsimlik yeri", "Name strap", "Bauchbinde"), Location = new Point(14, 140), AutoSize = true };
            var cmbIsimlikC = new ComboBox { Location = new Point(110, 136), Size = new Size(320, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbIsimlikC.Items.AddRange(new object[] { Dil.T("Pencerenin altında", "Below the window", "Unter dem Fenster"), Dil.T("Çerçevenin içinde", "Inside the frame", "Im Rahmen") });
            var lblUnvanYeriC = new Label { Text = Dil.T("Unvan yeri", "Title position", "Funktion"), Location = new Point(14, 180), AutoSize = true };
            var cmbUnvanYeriC = new ComboBox { Location = new Point(110, 176), Size = new Size(320, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            // v5.1: unvan alttayken isim / unvan / aralık / soldan boşluk (piksel), bu çıkışa özel
            var kayAd = new[] { Dil.T("İsim ↕", "Name ↕", "Name ↕"), Dil.T("Unvan ↕", "Title ↕", "Funktion ↕"), Dil.T("Aralık", "Gap", "Abstand"), Dil.T("Soldan", "Left", "Links") };
            var kayIpucu = new[] {
                Dil.T("Sadece ismi taşır (piksel). Artı yukarı, eksi aşağı.", "Moves only the name (pixels). Plus up, minus down.", "Verschiebt nur den Namen (Pixel). Plus nach oben, minus nach unten."),
                Dil.T("Sadece unvanı taşır (piksel). Artı yukarı, eksi aşağı.", "Moves only the title (pixels). Plus up, minus down.", "Verschiebt nur die Funktion (Pixel). Plus nach oben, minus nach unten."),
                Dil.T("İsimle unvan arasındaki boşluk (piksel). Artı açar, eksi daraltır.", "Space between name and title (pixels). Plus wider, minus closer.", "Abstand zwischen Name und Funktion (Pixel). Plus weiter, minus enger."),
                Dil.T("İsim ve unvanın sol kenara uzaklığı (piksel, eklenir).", "Extra distance of name and title from the left edge (pixels).", "Zusätzlicher Abstand von Name und Funktion zum linken Rand (Pixel).") };
            int[] kayMin = { -30, -30, -30, -20 }, kayMax = { 30, 30, 30, 80 };
            int[] kayIsaret = { -1, -1, 1, 1 };   // v5.2 (Kamil): isim / unvan kutusunda artı yukarı; kayıtta ve şablonda artı aşağı kalır
            var lblKay = new Label[4]; var nudKay = new NumericUpDown[4];
            int[] kayX = { 440, 546, 668, 772 }, kayAra = { 46, 62, 46, 54 };
            for (int ki = 0; ki < 4; ki++)
            {
                lblKay[ki] = new Label { Text = kayAd[ki], Location = new Point(kayX[ki], 336), AutoSize = true };
                nudKay[ki] = new NumericUpDown { Location = new Point(kayX[ki] + kayAra[ki], 332), Size = new Size(50, 26), Minimum = kayMin[ki], Maximum = kayMax[ki], Increment = 1, Value = 0 };
                ipucu.SetToolTip(nudKay[ki], kayIpucu[ki] + Dil.T(" Unvan ismin altındayken.", " When the title is below the name.", " Wenn die Funktion unter dem Namen steht."));
                p.Controls.Add(lblKay[ki]); p.Controls.Add(nudKay[ki]);
            }
            Func<int[][]> kayDizi = () => new[] { A.SabitIsimKaydir, A.SabitUnvanKaydir, A.SabitAralik, A.SabitSol };
            Action<bool> kayEtkin = e => { for (int ki = 0; ki < 4; ki++) nudKay[ki].Enabled = lblKay[ki].Enabled = e; };
            cmbUnvanYeriC.Items.AddRange(new object[] { Dil.T("İsmin altında", "Below the name", "Unter dem Namen"), Dil.T("İsmin sağında (aynı satır)", "Right of the name (same line)", "Rechts vom Namen (eine Zeile)") });
            p.Controls.AddRange(new Control[] { lblIsimlikC, cmbIsimlikC, lblUnvanYeriC, cmbUnvanYeriC });
            var chkCerceveV = new CheckBox { Text = Dil.T("Pencere çerçevesi", "Window frame", "Fensterrahmen"), Location = new Point(110, 104), AutoSize = true, Checked = true };
            p.Controls.Add(chkCerceveV);
            p.Controls.Add(new Label { Text = Dil.T("vMix adresi", "vMix address", "vMix-Adresse"), Location = new Point(14, 224), AutoSize = true, Font = new Font("Segoe UI Semibold", 9.5f) });
            var txtUrl = new TextBox { Location = new Point(14, 246), Size = new Size(320, 26), ReadOnly = true };
            var btnUrl = new Button { Text = Dil.T("Kopyala", "Copy", "Kopieren"), Location = new Point(340, 244), Size = new Size(86, 30), FlatStyle = FlatStyle.System };
            p.Controls.Add(new Label { Text = Dil.T("Ağdan (başka bilgisayardaki vMix)", "From the network (vMix on another computer)", "Über das Netzwerk (vMix auf anderem Rechner)"), Location = new Point(14, 286), AutoSize = true, Font = new Font("Segoe UI Semibold", 9.5f) });
            var txtAg = new TextBox { Location = new Point(14, 308), Size = new Size(320, 26), ReadOnly = true };
            var btnAg = new Button { Text = Dil.T("Kopyala", "Copy", "Kopieren"), Location = new Point(340, 306), Size = new Size(86, 30), FlatStyle = FlatStyle.System };
            p.Controls.Add(Gri(Dil.T("vMix → Add Input → Web Browser → URL; Width / Height ana girişle aynı. Her çıkış ayrı bir giriş olur; yayında sadece vMix'te giriş değiştirin.", "vMix → Add Input → Web Browser → URL; Width / Height as the main input. Each output is its own input; on air just switch inputs in vMix.", "vMix → Add Input → Web Browser → URL; Width / Height wie der Haupteingang. Jeder Ausgang ist ein eigener Eingang; in der Sendung nur umschalten."), 14, 346, 420, 60));
            // v3.5: "vMix'e ekle": bu çıkışı vMix'e Web Browser girişi olarak ekler, adını da verir (örn. "5 konuk + video")
            Action konumGuncelle = null;
            var btnEkle = new Button { Text = Dil.T("vMix'e ekle", "Add to vMix", "Zu vMix hinzufügen"), Location = new Point(440, 232), Size = new Size(200, 32), FlatStyle = FlatStyle.System };
            var lblEkle = Gri("", 440, 296, 500, 34);
            // v4.7: bu çıkışa özel isim / unvan boyutu (Görünüm'deki genel boyuttan bağımsız)
            p.Controls.Add(new Label { Text = Dil.T("İsim boyutu", "Name size", "Namensgröße"), Location = new Point(440, 366), AutoSize = true });
            var nudIsim = new NumericUpDown { Location = new Point(530, 362), Size = new Size(60, 26), Minimum = 50, Maximum = 200, Increment = 5, Value = 100 };
            p.Controls.Add(Gri("%", 594, 366));
            p.Controls.Add(new Label { Text = Dil.T("Unvan boyutu", "Title size", "Funktionsgröße"), Location = new Point(630, 366), AutoSize = true });
            var nudUnvan = new NumericUpDown { Location = new Point(730, 362), Size = new Size(60, 26), Minimum = 50, Maximum = 200, Increment = 5, Value = 100 };
            p.Controls.Add(Gri("%", 794, 366));
            ipucu.SetToolTip(nudIsim, Dil.T("Yalnızca bu çıkıştaki isimlerin boyutu. Diğer çıkışlar etkilenmez.", "Name size for this output only. Other outputs are not affected.", "Namensgröße nur für diesen Ausgang. Andere Ausgänge bleiben gleich."));
            ipucu.SetToolTip(nudUnvan, Dil.T("Yalnızca bu çıkıştaki unvanların boyutu. Diğer çıkışlar etkilenmez.", "Title size for this output only. Other outputs are not affected.", "Funktionsgröße nur für diesen Ausgang. Andere Ausgänge bleiben gleich."));
            ipucu.SetToolTip(btnEkle, Dil.T("vMix adresi vMix sekmesinde. vMix aynı bilgisayardaysa yukarıdaki adres, değilse ağ adresi eklenir.", "The vMix address is on the vMix tab. If vMix runs on this computer the address above is added, otherwise the network address.", "Die vMix-Adresse steht im Reiter vMix. Läuft vMix auf diesem Rechner, wird die obere Adresse genutzt, sonst die Netzwerkadresse."));
            var onizleme = new Panel { Location = new Point(440, 4), Size = new Size(384, 216), BorderStyle = BorderStyle.FixedSingle };
            onizleme.Paint += (o, e) =>
            {
                var g = e.Graphics; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                float k = onizleme.ClientSize.Width / 1920f;
                g.Clear(Color.FromArgb(46, 52, 62));
                Pencere v = new Pencere(); Pencere? bos = null;
                var pl = vid() ? Dsf.Hesapla(A, sayi(), out v, out bos) : Yerlesim.Sabit(A, sayi());
                BosCiz(g, k, bos);
                if (vid())
                {
                    using (var vb = new SolidBrush(Color.FromArgb(70, 90, 120))) g.FillRectangle(vb, (float)v.X * k, (float)v.Y * k, (float)v.W * k, (float)v.H * k);
                    using (var yz = new SolidBrush(Color.White)) using (var ft = new Font("Segoe UI Semibold", 8.5f)) g.DrawString("VIDEO", ft, yz, (float)(v.X + 16) * k + 4, (float)(v.Y + 16) * k + 4);
                }
                bool icerde = vid() ? sayi() == 1 && A.VideoTekIcerde : A.SabitIsimlik[Yerlesim.Ni(sayi())] == 1;
                bool cersiz = sayi() == 1 && (!vid() || A.VideoTekCercevesiz);
                using (var cer = new Pen(Color.FromArgb(0, 168, 255), 1.5f)) using (var kj = new SolidBrush(Color.FromArgb(12, 28, 54))) using (var ic = new SolidBrush(Color.FromArgb(36, 44, 56)))
                    foreach (var w in pl)
                    {
                        if (!cersiz) g.FillRectangle(ic, (float)w.X * k, (float)w.Y * k, (float)w.W * k, (float)w.H * k);
                        if (!cersiz) g.DrawRectangle(cer, (float)w.X * k, (float)w.Y * k, (float)w.W * k, (float)w.H * k);
                        g.FillRectangle(kj, (float)w.X * k, (float)(w.Y + w.H + (icerde ? 0 : w.Kg)) * k, (float)w.W * k, (float)w.Kh * k);
                    }
                using (var bant = new SolidBrush(Color.FromArgb(11, 26, 52))) g.FillRectangle(bant, 48 * k, 944 * k, 1824 * k, 112 * k);
            };
            bool dolduruluyor = false;
            Action yaz = () =>
            {
                dolduruluyor = true;
                int n = sayi();
                baslik.Text = n + Dil.T(" konuk", " guests", " Gäste") + (vid() ? " + video" : "");
                aciklama.Text = Dil.T("Bu çıkışta konuk sayısı her zaman ", "This output always shows ", "Dieser Ausgang zeigt immer ") + n + Dil.T(": listedeki ilk ", " guests: the first ", " Gäste: die ersten ") + n + Dil.T(" konuk görünür. İsimler, gündem, kayan yazı, saat, CANLI ve logo bütün çıkışlarda ortaktır.", " in the list. Names, topic, ticker, clock, LIVE and logo are shared by all outputs.", " der Liste. Namen, Thema, Laufschrift, Uhr, LIVE und Logo sind gemeinsam.");
                cmb.Items.Clear();
                // Videolu çıkışın tek düzeni var; yalnızca 5 konukta boş yerin içeriği seçilir
                // Videolu: 4–6 konukta pencere biçimi, 5 konukta ayrıca boş yerin içeriği
                lblCmb.Text = vid() ? Dil.T("Pencereler", "Windows", "Fenster") : Dil.T("Yerleşim", "Layout", "Anordnung");
                lblCmb.Visible = cmb.Visible = !vid() || n >= 4;
                lblCmb2.Visible = cmb2.Visible = vid() && n == 5;
                cmb2.SelectedIndex = Math.Max(0, Math.Min(4, A.BosYer));
                nudIsim.Value = Math.Max(50, Math.Min(200, A.SabitIsim[secili])); nudUnvan.Value = Math.Max(50, Math.Min(200, A.SabitUnvan[secili]));
                lblIsimlikC.Visible = cmbIsimlikC.Visible = !vid() || n == 1;
                chkCerceveV.Visible = vid() && n == 1; chkCerceveV.Checked = !A.VideoTekCercevesiz;
                cmbIsimlikC.SelectedIndex = vid() ? (A.VideoTekIcerde ? 1 : 0) : Math.Max(0, Math.Min(1, A.SabitIsimlik[Yerlesim.Ni(n)])); cmbUnvanYeriC.SelectedIndex = Math.Max(0, Math.Min(1, A.SabitUnvanYeri[secili]));
                for (int ki = 0; ki < 4; ki++) nudKay[ki].Value = Math.Max(nudKay[ki].Minimum, Math.Min(nudKay[ki].Maximum, kayIsaret[ki] * kayDizi()[ki][secili]));
                kayEtkin(cmbUnvanYeriC.SelectedIndex == 0);
                if (vid()) { if (n >= 4) { cmb.Items.AddRange(Dsf.BicimAdlari(n)); cmb.SelectedIndex = Dsf.Bicim(A, n); } }
                else { foreach (var sx in Yerlesim.Secenekler(n)) cmb.Items.Add(Yerlesim.Ad(sx)); cmb.SelectedIndex = Math.Max(0, Math.Min(cmb.Items.Count - 1, A.SabitDuzen[Yerlesim.Ni(n)])); }
                bool tek = cmb.Visible && cmb.Items.Count <= 1;
                lblTek.Text = tek && cmb.Items.Count == 1 ? cmb.Items[0].ToString() : "";
                lblTek.Visible = tek; if (tek) cmb.Visible = false;
                string ek = (vid() ? "&video" : "") + "&k=" + n;
                txtUrl.Text = string.IsNullOrEmpty(A.Klasor) ? "" : Cikti.Url(A.Klasor) + ek;
                string ip = KontrolSunucu.YerelIp();
                txtAg.Text = "http://" + (ip != "" ? ip : "localhost") + ":" + A.KontrolPort + "/grafik/?vmix" + ek;
                onizleme.Invalidate();
                lblEkle.Text = "";
                dolduruluyor = false;
            };
            cmb.SelectedIndexChanged += (o, e) =>
            {
                if (dolduruluyor || cmb.SelectedIndex < 0) return;
                if (vid()) A.VideoBicim[sayi() - 4] = cmb.SelectedIndex; else A.SabitDuzen[Yerlesim.Ni(sayi())] = cmb.SelectedIndex;
                onizleme.Invalidate(); Degisti();
                konumGuncelle();
            };
            cmbIsimlikC.SelectedIndexChanged += (o, e) =>
            {
                if (dolduruluyor || cmbIsimlikC.SelectedIndex < 0) return;
                if (vid()) { if (sayi() != 1) return; A.VideoTekIcerde = cmbIsimlikC.SelectedIndex == 1; }
                else A.SabitIsimlik[Yerlesim.Ni(sayi())] = cmbIsimlikC.SelectedIndex;
                onizleme.Invalidate(); Degisti();
                konumGuncelle();
            };
            chkCerceveV.CheckedChanged += (o, e) => { if (dolduruluyor || !vid() || sayi() != 1) return; A.VideoTekCercevesiz = !chkCerceveV.Checked; onizleme.Invalidate(); Degisti(); };
            cmbUnvanYeriC.SelectedIndexChanged += (o, e) => { kayEtkin(cmbUnvanYeriC.SelectedIndex == 0); if (dolduruluyor || cmbUnvanYeriC.SelectedIndex < 0) return; A.SabitUnvanYeri[secili] = cmbUnvanYeriC.SelectedIndex; Degisti(); };
            for (int ki = 0; ki < 4; ki++) { int kk = ki; nudKay[kk].ValueChanged += (o, e) => { if (dolduruluyor) return; kayDizi()[kk][secili] = kayIsaret[kk] * (int)nudKay[kk].Value; Degisti(); }; }
            nudIsim.ValueChanged += (o, e) => { if (dolduruluyor) return; A.SabitIsim[secili] = (int)nudIsim.Value; Degisti(); };
            nudUnvan.ValueChanged += (o, e) => { if (dolduruluyor) return; A.SabitUnvan[secili] = (int)nudUnvan.Value; Degisti(); };
            cmb2.SelectedIndexChanged += (o, e) =>
            {
                if (dolduruluyor || cmb2.SelectedIndex < 0) return;
                A.BosYer = cmb2.SelectedIndex; if (!Demo) KaynakAyarla(); if (cmbBos != null) cmbBos.SelectedIndex = A.BosYer;
                onizleme.Invalidate(); Degisti();
            };
            bosYerTazele += () =>
            {
                bool once = dolduruluyor; dolduruluyor = true;
                cmb2.SelectedIndex = Math.Max(0, Math.Min(4, A.BosYer));
                dolduruluyor = once;
                onizleme.Invalidate();
            };
            btnKonum.LinkClicked += (o, e) => KonumlariGoster(vid(), sayi());
            btnUrl.Click += (o, e) => { if (txtUrl.Text != "") try { Clipboard.SetText(txtUrl.Text); } catch { } };
            btnAg.Click += (o, e) => { if (txtAg.Text != "") try { Clipboard.SetText(txtAg.Text); } catch { } };
            // v3.8: pencere biçimi / yerleşim değişince vMix'teki bu çıkışın girişini adından bulup kamera katmanlarını sormadan günceller
            konumGuncelle = () =>
            {
                if (Demo) return;
                string adres = A.VmixAdres, ad = baslik.Text;
                Pencere v = new Pencere(); Pencere? bos;
                var pl = vid() ? Dsf.Hesapla(A, sayi(), out v, out bos) : Yerlesim.Sabit(A, sayi());
                var km = VmixApi.KatmanKomutlari(pl, vid() ? (Pencere?)v : null, A.Cozunurluk == 1 ? 1 : 2, A.Kamera, false);
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    string sonuc;
                    try
                    {
                        sonuc = VmixApi.KonumGuncelle(adres, ad, km)
                            ? Dil.T("vMix'te \"", "Updated in vMix: \"", "In vMix aktualisiert: \"") + ad + Dil.T("\" girişinin kamera konumları güncellendi.", "\" camera positions.", "\" Kamerapositionen.")
                            : Dil.T("vMix'te \"", "No \"", "Kein Eingang \"") + ad + Dil.T("\" adlı giriş yok; kamera konumları güncellenmedi.", "\" input in vMix; camera positions not updated.", "\" in vMix; Kamerapositionen nicht aktualisiert.");
                    }
                    catch { sonuc = Dil.T("vMix'e ulaşılamadı; kamera konumları güncellenmedi.", "vMix not reachable; camera positions not updated.", "vMix nicht erreichbar; Kamerapositionen nicht aktualisiert."); }
                    try { BeginInvoke((Action)(() => { lblEkle.Text = sonuc; })); } catch { }
                });
            };
            btnEkle.Click += (o, e) =>
            {
                if (Demo) return;
                string adres = A.VmixAdres, ad = baslik.Text;
                string host = Regex.Replace(VmixApi.Kok(adres), @"^https?://([^/:]+).*$", "$1").ToLowerInvariant();
                bool yerel = host == "127.0.0.1" || host == "localhost" || host == KontrolSunucu.YerelIp() || host == Environment.MachineName.ToLowerInvariant();
                string url = yerel && txtUrl.Text != "" ? txtUrl.Text : txtAg.Text;
                Pencere v = new Pencere(); Pencere? bos;
                var pl = vid() ? Dsf.Hesapla(A, sayi(), out v, out bos) : Yerlesim.Sabit(A, sayi());
                var katmanlar = VmixApi.KatmanKomutlari(pl, vid() ? (Pencere?)v : null, A.Cozunurluk == 1 ? 1 : 2, A.Kamera);
                btnEkle.Enabled = false; lblEkle.Text = Dil.T("vMix'e ekleniyor…", "Adding to vMix…", "Wird zu vMix hinzugefügt…");
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    string sonuc;
                    try
                    {
                        string anahtar = VmixApi.BrowserEkle(adres, url, ad);
                        foreach (var km in katmanlar) VmixApi.Komut(adres, km[0], anahtar, km[1]);
                        sonuc = Dil.T("vMix'e eklendi: \"", "Added to vMix: \"", "Zu vMix hinzugefügt: \"") + ad + Dil.T("\". Girişin Width / Height'ı ana girişle aynı olmalı; değilse grafikte kırmızı uyarı çıkar.", "\". The input's Width / Height must match the main input; otherwise the graphic shows a red warning.", "\". Width / Height des Eingangs wie beim Haupteingang; sonst zeigt die Grafik eine rote Warnung.")
                            + Dil.T(" Kamera konumları gönderildi (giriş 1… → Layer 1…).", " Camera positions sent (input 1… → Layer 1…).", " Kamerapositionen gesendet (Eingang 1… → Ebene 1…).");
                    }
                    catch (Exception ex) { sonuc = Dil.T("vMix'e bağlanılamadı (", "Could not reach vMix (", "vMix nicht erreichbar (") + VmixApi.Kok(adres) + "): " + ex.Message; }
                    try { BeginInvoke((Action)(() => { btnEkle.Enabled = true; lblEkle.Text = sonuc; })); } catch { }
                });
            };
            p.Controls.AddRange(new Control[] { baslik, aciklama, cmb, cmb2, btnKonum, txtUrl, btnUrl, txtAg, btnAg, onizleme, btnEkle, lblEkle, nudIsim, nudUnvan });
            // v3.6: program açılırken ayarlar sonradan yüklendiği için adresler sekme her görününce yeniden yazılır
            p.VisibleChanged += (o, e) => { if (p.Visible) yaz(); };
            return k => { secili = Math.Max(0, Math.Min(11, k)); yaz(); };
        }

        // ---- v5.11: abone videosu: dosya, büyüklük, yer; "Yayına ver" hemen oynatır ----
        void AboneVer()
        {
            if (string.IsNullOrEmpty(A.AboneVideo) || !File.Exists(A.AboneVideo)) { AbonePenceresi(); return; }
            A.AboneSimdi = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
            Gonder();
        }

        Action aboneTazele;   // "Ayarla…" penceresi açıkken dolu
        void AbonePenceresi()
        {
            using (var f = new Form { Text = Dil.T("Abone videosu", "Subscribe video", "Abo-Video"), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(440, 240), Font = bazFont ?? Font, ShowInTaskbar = false })
            {
                var txt = new TextBox { Location = new Point(14, 16), Size = new Size(300, 26), ReadOnly = true, Text = string.IsNullOrEmpty(A.AboneVideo) ? "" : Path.GetFileName(A.AboneVideo) };
                var sec = new Button { Text = Dil.T("Video seç…", "Choose…", "Wählen…"), Location = new Point(320, 15), Size = new Size(106, 28), FlatStyle = FlatStyle.System };
                sec.Click += (o, e) =>
                {
                    using (var d = new OpenFileDialog { Filter = "Video (*.mp4;*.webm)|*.mp4;*.webm" })
                        if (d.ShowDialog(f) == DialogResult.OK) { A.AboneVideo = d.FileName; txt.Text = Path.GetFileName(d.FileName); chkAbone.Checked = true; Degisti(); }
                };
                f.Controls.AddRange(new Control[] { txt, sec });
                Func<int, string, int, int, int, Action<int>, NumericUpDown> kutu = (y, ad, deger, min, max, yaz) =>
                {
                    f.Controls.Add(new Label { Text = ad, Location = new Point(14, y + 3), Size = new Size(270, 22) });
                    var n = new NumericUpDown { Location = new Point(292, y), Size = new Size(84, 26), Minimum = min, Maximum = max, Increment = 1, Value = Math.Max(min, Math.Min(max, deger)) };
                    n.ValueChanged += (o, e) => { yaz((int)n.Value); Degisti(); };
                    f.Controls.Add(n); return n;
                };
                kutu(62, Dil.T("Büyüklük % (kesme)", "Size % (crop)", "Größe % (Beschnitt)"), A.AboneBoyut, 30, 300, v => A.AboneBoyut = v);
                kutu(96, Dil.T("Sağa (+) / sola (−)", "Right (+) / left (−)", "Rechts (+) / links (−)"), A.AboneX, -150, 150, v => A.AboneX = v);
                kutu(130, Dil.T("Yukarı (+) / aşağı (−)", "Up (+) / down (−)", "Hoch (+) / runter (−)"), A.AboneY, -150, 150, v => A.AboneY = v);
                var dongu = new CheckBox { Text = Dil.T("Döngü (sürekli dönsün)", "Loop (play continuously)", "Schleife (ständig)"), Location = new Point(14, 162), AutoSize = true, Checked = A.AboneDongu };
                dongu.CheckedChanged += (o, e) => { if (A.AboneDongu == dongu.Checked) return; A.AboneDongu = dongu.Checked; Gonder(); };
                f.Controls.Add(dongu);
                var ses = new CheckBox { Text = Dil.T("Sesli", "With sound", "Mit Ton"), Location = new Point(230, 162), AutoSize = true, Checked = A.AboneSes };
                ses.CheckedChanged += (o, e) => { if (A.AboneSes == ses.Checked) return; A.AboneSes = ses.Checked; Gonder(); };
                // v5.19: Stream Deck / kontrol paneli değiştirince açık pencerenin tikleri de güncellenir
                aboneTazele = () => { dongu.Checked = A.AboneDongu; ses.Checked = A.AboneSes; };
                f.Controls.Add(ses);
                var ver = new Button { Text = Dil.T("▶ Yayına ver", "▶ Show now", "▶ Zeigen"), Location = new Point(14, 192), Size = new Size(140, 34), FlatStyle = FlatStyle.System };
                ver.Click += (o, e) => { if (!string.IsNullOrEmpty(A.AboneVideo)) AboneVer(); };
                var kapat = new Button { Text = Dil.T("Kapat", "Close", "Schließen"), Location = new Point(320, 192), Size = new Size(106, 34), FlatStyle = FlatStyle.System, DialogResult = DialogResult.OK };
                f.Controls.AddRange(new Control[] { ver, kapat });
                f.AcceptButton = kapat;
                // v5.12: Windows ekran ölçeği %100'den büyükse kutular da büyür (yoksa yazılar sayıların üstüne biniyor)
                f.SuspendLayout(); f.AutoScaleDimensions = new SizeF(96f, 96f); f.AutoScaleMode = AutoScaleMode.Dpi; f.ResumeLayout(true);
                f.ShowDialog(this);
                aboneTazele = null;
            }
        }

        // ---- Ek logo: dosya, köşe, uzaklık, genişlik (1080p ölçeğinde px); değişiklik hemen forma işler ----
        void EkLogoPenceresi()
        {
            using (var f = new Form { Text = Dil.T("Ek logo", "Extra logo", "Zusatzlogo"), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(520, 262), Font = Font, ShowInTaskbar = false })
            {
                var chk = new CheckBox { Text = Dil.T("Ek logoyu göster", "Show extra logo", "Zusatzlogo zeigen"), Location = new Point(14, 14), AutoSize = true, Checked = A.EkLogoGoster };
                var btnDosya = new Button { Text = Dil.T("Dosya seç…", "Choose file…", "Datei wählen…"), Location = new Point(14, 44), Size = new Size(130, 30), FlatStyle = FlatStyle.System };
                var lbl = new Label { Location = new Point(152, 50), Size = new Size(356, 20), AutoEllipsis = true, Tag = "sabit" };
                Action dosyaYaz = () => { lbl.Text = A.EkLogo == "" ? Dil.T("Dosya seçilmedi (PNG önerilir, şeffaf arka planlı)", "No file (transparent PNG recommended)", "Keine Datei (transparentes PNG empfohlen)") : !File.Exists(A.EkLogo) ? Dil.T("Dosya bulunamadı: ", "File not found: ", "Datei nicht gefunden: ") + Path.GetFileName(A.EkLogo) : Path.GetFileName(A.EkLogo); };
                dosyaYaz();
                f.Controls.Add(new Label { Text = Dil.T("Köşe", "Corner", "Ecke"), Location = new Point(14, 92), AutoSize = true });
                var cmb = new ComboBox { Location = new Point(150, 88), Size = new Size(200, 26), DropDownStyle = ComboBoxStyle.DropDownList };
                cmb.Items.AddRange(new object[] { Dil.T("Sol üst", "Top left", "Oben links"), Dil.T("Sağ üst", "Top right", "Oben rechts"), Dil.T("Sol alt", "Bottom left", "Unten links"), Dil.T("Sağ alt", "Bottom right", "Unten rechts") });
                cmb.SelectedIndex = Math.Max(0, Math.Min(3, A.EkLogoKonum));
                f.Controls.Add(new Label { Text = Dil.T("Yandan uzaklık", "From the side", "Seitenabstand"), Location = new Point(14, 126), AutoSize = true });
                var nx = new NumericUpDown { Location = new Point(150, 122), Size = new Size(80, 26), Minimum = -1920, Maximum = 1920, Value = A.EkLogoX };
                f.Controls.Add(new Label { Text = Dil.T("Üstten / alttan", "From top / bottom", "Oben / unten"), Location = new Point(14, 158), AutoSize = true });
                var ny = new NumericUpDown { Location = new Point(150, 154), Size = new Size(80, 26), Minimum = -1080, Maximum = 1080, Value = A.EkLogoY };
                f.Controls.Add(new Label { Text = Dil.T("Genişlik", "Width", "Breite"), Location = new Point(14, 190), AutoSize = true });
                var nw = new NumericUpDown { Location = new Point(150, 186), Size = new Size(80, 26), Minimum = 20, Maximum = 1920, Increment = 10, Value = A.EkLogoW };
                f.Controls.Add(Gri(Dil.T("px, 1080p ölçeğinde (4K'da iki katı). Uzaklık seçilen köşeden ölçülür.", "px in 1080p scale (double in 4K). Distances are measured from the chosen corner.", "px im 1080p-Maßstab (4K doppelt). Abstände von der gewählten Ecke."), 240, 124, 268, 60));
                var kapat = new Button { Text = Dil.T("Kapat", "Close", "Schließen"), Location = new Point(410, 222), Size = new Size(96, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.OK };
                EventHandler degis = (o, e) =>
                {
                    A.EkLogoGoster = chk.Checked; A.EkLogoKonum = cmb.SelectedIndex; A.EkLogoX = (int)nx.Value; A.EkLogoY = (int)ny.Value; A.EkLogoW = (int)nw.Value;
                    Kaydet(); Degisti();
                };
                btnDosya.Click += (o, e) =>
                {
                    using (var d = new OpenFileDialog { Filter = Dil.T("Resim", "Image", "Bild") + "|*.png;*.jpg;*.jpeg;*.webp;*.gif;*.svg" })
                    {
                        if (!string.IsNullOrEmpty(A.EkLogo)) try { d.InitialDirectory = Path.GetDirectoryName(A.EkLogo); } catch { }
                        if (d.ShowDialog(f) != DialogResult.OK) return;
                        A.EkLogo = d.FileName; dosyaYaz();
                        if (!chk.Checked) chk.Checked = true; else degis(null, null);
                    }
                };
                chk.CheckedChanged += degis; cmb.SelectedIndexChanged += degis; nx.ValueChanged += degis; ny.ValueChanged += degis; nw.ValueChanged += degis;
                f.Controls.AddRange(new Control[] { chk, btnDosya, lbl, cmb, nx, ny, nw, kapat });
                f.AcceptButton = kapat; f.CancelButton = kapat;
                Tema.Uygula(f);
                f.ShowDialog(this);
            }
        }

        // ---- vMix tuşları (v6.3): tuşlar bu sekmede ayarlanır, ayrı pencerede çalışır ----
        TusPencere tusPencere;
        Action sayfaListesiYaz;
        System.Windows.Forms.Timer tusSaat;
        Action<bool> tusSayfaYaz = b => { };   // true: ayarlar değişti (açılış, içe aktarma), her şeyi yeniden yaz

        class TusSecim { public string Key, Ad, Yazi; public override string ToString() { return Yazi; } }

        void TusSayfasi(Panel p)
        {
            bool yaziyor = false;
            var btnAc = new Button { Text = Dil.T("Tuş penceresini aç", "Open button window", "Tastenfenster öffnen"), Location = new Point(14, 14), Size = new Size(170, 34), Tag = "sabit", FlatStyle = FlatStyle.Flat, BackColor = Mavi, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9.5f), Cursor = Cursors.Hand };
            btnAc.FlatAppearance.BorderSize = 0;
            btnAc.Click += (o, e) => TusPencereAc();
            var btnPenAyar = new Button { Text = Dil.T("Pencere ayarları…", "Window settings…", "Fenstereinstellungen…"), Location = new Point(194, 14), Size = new Size(170, 34), FlatStyle = FlatStyle.System };
            btnPenAyar.Click += (o, e) => TusAyarAc();
            var izgara = new TusIzgara { Al = () => A.Tus, Ayar = true, Location = new Point(14, 90), Size = new Size(530, 286) };
            var lblSayfa = new Label { Text = Dil.T("Sayfa", "Page", "Seite"), Location = new Point(14, 61), AutoSize = true };
            var sayfaSirasi = new SayfaNumaralari { Location = new Point(56, 57), Size = new Size(340, 27), Cursor = Cursors.Hand, Tag = "sabit" };
            var btnSayfaEkle = new Button { Text = "+", Location = new Point(400, 55), Size = new Size(34, 30), FlatStyle = FlatStyle.System };
            var btnSayfaSil = new Button { Text = Dil.T("Sayfayı sil", "Delete page", "Seite löschen"), Location = new Point(440, 55), Size = new Size(104, 30), FlatStyle = FlatStyle.System };
            sayfaSirasi.Secildi = no => { if (A.Tus.Sayfa == no) return; A.Tus.Sayfa = no; TuslarYenilendi(); TusDegisti(); };
            ipucu.SetToolTip(btnSayfaEkle, Dil.T("Sayfa ekle", "Add page", "Seite hinzufügen"));
            p.Controls.AddRange(new Control[] { lblSayfa, sayfaSirasi, btnSayfaEkle, btnSayfaSil });
            var lblVmix = new Label { Location = new Point(14, 382), Size = new Size(268, 40), Tag = "sabit" };
            var btnYedek = new Button { Text = Dil.T("Stream Deck'ten al…", "From Stream Deck…", "Aus Stream Deck…"), Location = new Point(374, 14), Size = new Size(170, 34), FlatStyle = FlatStyle.System };
            btnYedek.Click += (o, e) => TusYedekAl();
            var btnPaketAl = new Button { Text = Dil.T("Yedek al…", "Back up…", "Sichern…"), Location = new Point(288, 384), Size = new Size(124, 30), FlatStyle = FlatStyle.System };
            var btnPaketYukle = new Button { Text = Dil.T("Yedek yükle…", "Restore…", "Laden…"), Location = new Point(420, 384), Size = new Size(124, 30), FlatStyle = FlatStyle.System };
            btnPaketAl.Click += (o, e) => PaketAl();
            btnPaketYukle.Click += (o, e) => PaketYukle();
            ipucu.SetToolTip(btnPaketAl, Dil.T("Bütün sayfalar, resimler, ses efektleri ve açılan belgeler tek dosyaya", "All pages, pictures, sound effects and opened documents in one file", "Alle Seiten, Bilder, Soundeffekte und Dokumente in einer Datei"));
            p.Controls.AddRange(new Control[] { btnPaketAl, btnPaketYukle });
            sayfaListesiYaz = () =>
            {
                int c = A.Tus.Sayfalar.Count;
                sayfaSirasi.Goster(c, A.Tus.Sayfa);
                btnSayfaSil.Enabled = A.Tus.Sayfalar.Count > 1; btnSayfaEkle.Enabled = A.Tus.Sayfalar.Count < TusAyar.EnCokSayfa;
            };
            btnSayfaEkle.Click += (o, e) => { A.Tus.SayfaSayisi(A.Tus.Sayfalar.Count + 1); A.Tus.Sayfa = A.Tus.Sayfalar.Count - 1; TuslarYenilendi(); TusDegisti(); };
            btnSayfaSil.Click += (o, e) =>
            {
                if (A.Tus.T.Values.Any(t => t.Tur != "") && MessageBox.Show(this, Dil.T("Bu sayfadaki tuşlar silinsin mi?", "Delete the buttons on this page?", "Tasten dieser Seite löschen?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                A.Tus.SayfaSil(); TuslarYenilendi(); TusDegisti();
            };
            ipucu.SetToolTip(btnYedek, Dil.T("Virtual Stream Deck yedeğinden vMix tuşlarını alır", "Imports the vMix buttons from a Virtual Stream Deck backup", "Übernimmt die vMix-Tasten aus einer Virtual-Stream-Deck-Sicherung"));
            p.Controls.AddRange(new Control[] { btnAc, btnPenAyar, btnYedek, izgara, lblVmix });

            // Seçili tuş
            const int x1 = 560, x2 = 690, w2 = 254;
            var lblSecili = new Label { Text = "", Location = new Point(x1, 16), Size = new Size(384, 22), Font = new Font("Segoe UI Semibold", 10f) };
            p.Controls.Add(lblSecili);
            var etiketler = new Dictionary<int, Label>();
            Func<int, string, Label> etiket = (i, t) => { var l = new Label { Text = t, Location = new Point(x1, 45 + i * 28), AutoSize = true }; p.Controls.Add(l); etiketler[i] = l; return l; };
            Func<int, ComboBox> kutu = i => { var c = new ComboBox { Location = new Point(x2, 41 + i * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList }; p.Controls.Add(c); return c; };
            etiket(0, Dil.T("Tuş türü", "Button type", "Tastentyp")); var cmbTur = kutu(0);
            string[] turler = { "", "onizle", "yayin", "islev", "panel", "vm", "altyazi", "cihaz", "sayfa", "sistem", "pencere" };   // Key de Fonksiyon'un içinden seçilir; "pencere" kayıtta "sistem" türüdür
            cmbTur.Items.AddRange(new object[] { Dil.T("Boş", "Empty", "Leer"), "Preview", "Program", Dil.T("Fonksiyon", "Function", "Funktion"), "Panel", "Voicemeeter", Dil.T("Canlı Altyazı", "Live Subtitles", "Live-Untertitel"), Dil.T("Ses cihazı", "Audio device", "Audiogerät"), Dil.T("Sayfa", "Page", "Seite"), Dil.T("Sistem", "System", "System"), Dil.T("Pencere yerleşimi", "Window placement", "Fensterplatz") });
            etiket(1, Dil.T("Fonksiyon", "Function", "Funktion")); var cmbGecis = kutu(1);
            // "Fonksiyon" listesi türe göre dolar: Panel'in tuşları ayrı, vMix işlevleri ayrı. secenekler: (tür, işlev)
            var secenekler = new List<string[]>(); string secenekTuru = null;
            Action<string> gecisDoldur = kategori =>
            {
                if (secenekTuru == kategori) return;
                secenekTuru = kategori; secenekler.Clear(); cmbGecis.Items.Clear();
                Action<string, string, string> ekle = (tur, id, ad) => { secenekler.Add(new[] { tur, id }); cmbGecis.Items.Add(ad); };
                if (kategori == "panel") foreach (var g in VmixMotor.Ekler.Where(x => x[0] == "panel")) ekle(g[0], g[1], PanelTus.UzunAd(g[1]));
                else if (kategori == "altyazi" || kategori == "cihaz" || kategori == "sayfa") foreach (var g in VmixMotor.Ekler.Where(x => x[0] == kategori)) ekle(g[0], g[1], VmixMotor.EkAdi(g[1]));
                else if (kategori == "sistem" || kategori == "pencere") foreach (var g in VmixMotor.Ekler.Where(x => x[0] == "sistem" && Sistem.PencereMi(x[1]) == (kategori == "pencere"))) ekle(g[0], g[1], VmixMotor.EkAdi(g[1]).Replace(Dil.T("Pencere: ", "Window: ", "Fenster: "), ""));
                else
                {
                    ekle("key", "", "Key");
                    foreach (var g in VmixMotor.Gecisler) ekle("islev", g[0], VmixMotor.GecisAdi(g[0]));
                    foreach (var g in VmixMotor.Ekler.Where(x => x[0] != "panel" && x[0] != "vm" && x[0] != "altyazi" && x[0] != "cihaz" && x[0] != "sayfa" && x[0] != "sistem")) ekle(g[0], g[1], VmixMotor.EkAdi(g[1]));
                }
            };
            cmbGecis.DropDownWidth = 260; cmbGecis.MaxDropDownItems = 16;
            Func<string, bool> fonk = tur => tur == "key" || tur == "islev" || tur == "komut" || tur == "video" || tur == "ptz" || tur == "keyon" || tur == "efekt" || tur == "ses";   // "Fonksiyon" altında toplananlar
            Func<string, bool> islevli = tur => fonk(tur) || tur == "panel" || tur == "altyazi" || tur == "cihaz" || tur == "sayfa" || tur == "sistem";
            etiket(2, Dil.T("Giriş", "Input", "Eingang")); var cmbGiris = kutu(2);
            etiket(3, Dil.T("Key / Stinger no", "Key / Stinger no.", "Key-/Stinger-Nr.")); var cmbNo = kutu(3);
            string adIsim = Dil.T("Tuşta yazan isim", "Name on button", "Name auf der Taste"); etiket(4, adIsim);
            var txtYazi = new TextBox { Location = new Point(x2, 41 + 4 * 28), Size = new Size(w2, 26), MaxLength = 30 }; p.Controls.Add(txtYazi);
            ipucu.SetToolTip(txtYazi, Dil.T("Key, Kayıt ve Stream tuşunda yazar (Logo, YouTube Stream…). Boş bırakırsanız KEY 1 ya da AÇIK / KAPALI yazar.", "Shown on Key, Record and Stream buttons (Logo, YouTube Stream…). Leave empty for KEY 1 or ON / OFF.", "Steht auf Key-, Aufnahme- und Stream-Tasten (Logo, YouTube Stream…). Leer lassen für KEY 1 bzw. AN / AUS."));
            etiket(5, Dil.T("Süre (ms)", "Duration (ms)", "Dauer (ms)"));
            var nudSure2 = new NumericUpDown { Location = new Point(x2, 41 + 5 * 28), Size = new Size(80, 26), Minimum = 0, Maximum = 60000, Increment = 100 };
            var lblSure = Gri(Dil.T("0 = vMix'teki süre", "0 = as set in vMix", "0 = wie in vMix"), x2 + 90, 45 + 5 * 28);
            p.Controls.Add(nudSure2); p.Controls.Add(lblSure);
            var cmbLogo = new ComboBox { Location = new Point(x2, 41 + 5 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false, MaxDropDownItems = 12 };
            cmbLogo.Items.Add(Dil.T("Varsayılan", "Default", "Standard"));
            foreach (var h in TusLogo.Hazir) cmbLogo.Items.Add(h[1]);
            cmbLogo.Items.Add(Dil.T("Kendi resmim…", "My own picture…", "Eigenes Bild…"));
            p.Controls.Add(cmbLogo);
            var btnEfekt = new Button { Location = new Point(x2, 40 + 2 * 28), Size = new Size(w2, 27), FlatStyle = FlatStyle.System, Visible = false };
            var cmbCikis = new ComboBox { Location = new Point(x2, 41 + 3 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false, DropDownWidth = 320 };
            var nudEfektSes = new NumericUpDown { Location = new Point(x2, 41 + 6 * 28), Size = new Size(80, 26), Maximum = 100, Value = 100, Increment = 5, Visible = false };
            var lblEfektSes = Gri(Dil.T("çıkış ve ses: tüm efektler", "output and volume: all effects", "Ausgang und Lautstärke: alle"), x2 + 90, 45 + 6 * 28);
            lblEfektSes.Visible = false;
            p.Controls.AddRange(new Control[] { btnEfekt, cmbCikis, nudEfektSes, lblEfektSes });
            var cmbDugme = new ComboBox { Location = new Point(x2, 41 + 2 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false, DropDownWidth = 280 };
            var btnVmDosya = new Button { Location = new Point(x2, 40 + 6 * 28), Size = new Size(w2, 27), FlatStyle = FlatStyle.System, Visible = false, Text = Dil.T("Voicemeeter düğme dosyası…", "Voicemeeter button file…", "Voicemeeter-Tastendatei…") };
            var dugmeNolari = new List<int>();
            var cmbDavranis = new ComboBox { Location = new Point(x2, 41 + 3 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false, DropDownWidth = 260 };
            cmbDavranis.Items.AddRange(new object[] { Dil.T("Seçim (biri seçili)", "Select (one at a time)", "Auswahl (nur eine)"), Dil.T("Aç / kapat", "On / off", "Ein / aus") });
            p.Controls.AddRange(new Control[] { cmbDugme, btnVmDosya, cmbDavranis });
            var btnMik = new Button { Location = new Point(x2, 40 + 2 * 28), Size = new Size(w2, 27), FlatStyle = FlatStyle.System, Visible = false };
            var cmbCihaz = new ComboBox { Location = new Point(x2, 41 + 2 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false, DropDownWidth = 340 };
            var cihazlar = new List<SesCihazi.Aygit>();
            var cmbRol = new ComboBox { Location = new Point(x2, 41 + 3 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };
            cmbRol.Items.AddRange(new object[] { Dil.T("Her şey (önerilen)", "Everything (recommended)", "Alles (empfohlen)"), Dil.T("Sadece genel ses", "General sound only", "Nur allgemeiner Ton"), Dil.T("Sadece aramalar", "Calls only", "Nur Anrufe") });
            var cmbDeger = new ComboBox { Location = new Point(x2, 41 + 3 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false, MaxDropDownItems = 16 };
            var degerler = new List<string[]>();   // kod, ad
            p.Controls.AddRange(new Control[] { btnMik, cmbCihaz, cmbRol, cmbDeger });
            var txtDeger = new TextBox { Location = new Point(x2, 41 + 2 * 28), Size = new Size(w2, 26), Visible = false, MaxLength = 500 };
            var txtKisayol = new KisayolKutusu { Location = new Point(x2, 41 + 2 * 28), Size = new Size(w2, 26), Visible = false };
            var chkWin = new CheckBox { Location = new Point(x2, 43 + 3 * 28), AutoSize = true, Visible = false, Text = Dil.T("Windows tuşu da", "With the Windows key", "Mit Windows-Taste") };
            var btnSec = new Button { Location = new Point(x2, 40 + 3 * 28), Size = new Size(w2 / 2 - 2, 27), FlatStyle = FlatStyle.System, Visible = false };
            var btnKlasor = new Button { Location = new Point(x2 + w2 / 2 + 2, 40 + 3 * 28), Size = new Size(w2 / 2 - 2, 27), FlatStyle = FlatStyle.System, Visible = false, Text = Dil.T("Klasör seç…", "Folder…", "Ordner…") };
            p.Controls.AddRange(new Control[] { txtDeger, txtKisayol, chkWin, btnSec, btnKlasor });
            var cmbEkran = new ComboBox { Location = new Point(x2, 41 + 2 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };
            var ekranlar = new List<int>();
            var btnKonum = new Button { Location = new Point(x2 + w2 / 2 + 2, 40 + 3 * 28), Size = new Size(w2 / 2 - 2, 27), FlatStyle = FlatStyle.System, Visible = false };
            p.Controls.AddRange(new Control[] { cmbEkran, btnKonum });
            etiket(6, Dil.T("Küçük görüntü", "Thumbnail", "Vorschaubild")); var cmbResim = kutu(6);
            int[] sureler = { 0, 1, 2, 5 };
            cmbResim.Items.AddRange(new object[] { Dil.T("Kapalı", "Off", "Aus"), Dil.T("1 saniyede bir", "Every second", "Jede Sekunde"), Dil.T("2 saniyede bir", "Every 2 seconds", "Alle 2 Sekunden"), Dil.T("5 saniyede bir", "Every 5 seconds", "Alle 5 Sekunden") });

            // PTZ tuşunda aynı satırlar kamera ayarlarına dönüşür
            var cmbIp = new ComboBox { Location = new Point(x2, 41 + 2 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDown, Visible = false };
            var nudPoz = new NumericUpDown { Location = new Point(x2, 41 + 3 * 28), Size = new Size(80, 26), Minimum = 0, Maximum = Ptz.EnCok, Visible = false };
            var cmbBag = new ComboBox { Location = new Point(x2, 41 + 5 * 28), Size = new Size(w2, 26), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };
            for (int i = 0; i < 3; i++) cmbBag.Items.Add(Ptz.TurAdi(i));
            var nudPort = new NumericUpDown { Location = new Point(x2, 41 + 6 * 28), Size = new Size(80, 26), Minimum = 1, Maximum = 65535, Value = Ptz.Portlar[0], Visible = false };
            p.Controls.AddRange(new Control[] { cmbIp, nudPoz, cmbBag, nudPort });
            ipucu.SetToolTip(nudPoz, Dil.T("Kamerada (kumandayla) kaydedilmiş pozisyonun numarası", "Number of the preset saved in the camera", "Nummer der in der Kamera gespeicherten Position"));
            ipucu.SetToolTip(cmbBag, Dil.T("Kamera cevap vermezse diğer bağlantı türlerini deneyin", "If the camera does not answer, try the other types", "Antwortet die Kamera nicht, andere Arten probieren"));
            var adlar = new[] { new[] { Dil.T("Giriş", "Input", "Eingang"), Dil.T("Key / Stinger no", "Key / Stinger no.", "Key-/Stinger-Nr."), Dil.T("Süre (ms)", "Duration (ms)", "Dauer (ms)"), Dil.T("Küçük görüntü", "Thumbnail", "Vorschaubild") },
                                new[] { Dil.T("Kamera IP", "Camera IP", "Kamera-IP"), Dil.T("Pozisyon no", "Preset no.", "Positions-Nr."), Dil.T("Bağlantı", "Connection", "Verbindung"), "Port" } };
            int[] satirNo = { 2, 3, 5, 6 };
            Action<VmixTus> ptzYaz = t =>
            {
                bool ptz = t.Tur == "ptz";
                for (int i = 0; i < 4; i++) etiketler[satirNo[i]].Text = adlar[ptz ? 1 : 0][i];
                cmbGiris.Visible = cmbNo.Visible = nudSure2.Visible = lblSure.Visible = cmbResim.Visible = !ptz;
                cmbIp.Visible = nudPoz.Visible = cmbBag.Visible = nudPort.Visible = ptz;
                if (!ptz) return;
                string ip; int port, tur; Ptz.Coz(t.Giris, out ip, out port, out tur);
                cmbIp.Items.Clear();
                foreach (var x in A.Tus.T.Values.Where(v => v.Tur == "ptz").Select(v => v.Giris.Split(';')[0]).Where(v => v != "").Distinct()) cmbIp.Items.Add(x);
                if (cmbIp.Text != ip) cmbIp.Text = ip;
                nudPoz.Value = Math.Max(0, Math.Min(Ptz.EnCok, t.No)); cmbBag.SelectedIndex = tur; nudPort.Value = port;
                txtYazi.Enabled = true;
            };

            // Ses çubukları
            p.Controls.Add(new Label { Text = Dil.T("Ses çubukları", "Audio bars", "Tonregler"), Location = new Point(x1, 250), AutoSize = true, Font = new Font("Segoe UI Semibold", 10f) });
            var chkSes = new CheckBox[TusAyar.Kanallar.Length];
            for (int i = 0; i < chkSes.Length; i++)
            {
                string k = TusAyar.Kanallar[i];
                chkSes[i] = new CheckBox { Text = k == "master" ? "Master" : "Bus " + k.ToUpperInvariant(), Location = new Point(x1 + i % 4 * 96, 274 + i / 4 * 26), AutoSize = true };
                var c = chkSes[i];
                c.CheckedChanged += (o, e) => { if (yaziyor) return; if (c.Checked) A.Tus.Ses.Add(k); else A.Tus.Ses.Remove(k); TusDegisti(); };
                p.Controls.Add(c);
            }
            p.Controls.Add(new Label { Text = Dil.T("Giriş sesleri", "Input audio", "Eingangston"), Location = new Point(x1, 333), AutoSize = true });
            var btnGirisSes = new Button { Location = new Point(x2, 327), Size = new Size(w2, 28), FlatStyle = FlatStyle.System };
            Action girisSesYaz = () => btnGirisSes.Text = A.Tus.Girisler.Count == 0 ? Dil.T("Giriş seç…", "Choose inputs…", "Eingänge wählen…")
                : A.Tus.Girisler.Count == 1 ? VmixMotor.Sade(A.Tus.Girisler[0].Ad, null) : A.Tus.Girisler.Count + Dil.T(" giriş seçili…", " inputs selected…", " Eingänge gewählt…");
            btnGirisSes.Click += (o, e) => { if (GirisSesSec()) { girisSesYaz(); TusDegisti(); } };
            p.Controls.Add(new Label { Text = Dil.T("Tekerlek adımı:  ses %", "Wheel step:  volume %", "Radschritt:  Ton %"), Location = new Point(x1, 367), AutoSize = true });
            var nudSesAdim = new NumericUpDown { Location = new Point(724, 364), Size = new Size(48, 26), Minimum = 1, Maximum = 25, Value = 5 };
            p.Controls.Add(new Label { Text = "gain dB", Location = new Point(792, 367), AutoSize = true });
            var nudGainAdim = new NumericUpDown { Location = new Point(850, 364), Size = new Size(48, 26), Minimum = 1, Maximum = 12, Value = 1 };
            p.Controls.Add(Gri(Dil.T("Tekerlek: ses · Ctrl + tekerlek: gain · Ada tıkla: sessiz / aç", "Wheel: volume · Ctrl + wheel: gain · Click name: mute", "Rad: Ton · Strg + Rad: Gain · Name anklicken: stumm"), x1, 398, 390, 34));
            p.Controls.AddRange(new Control[] { btnGirisSes, nudSesAdim, nudGainAdim });
            ipucu.SetToolTip(cmbResim, Dil.T("Görüntüler yalnızca vMix bu bilgisayardaysa gelir. Fonksiyon tuşunda Preview'deki giriş görünür.", "Pictures only work when vMix runs on this computer. A Function button shows the input in Preview.", "Bilder nur, wenn vMix auf diesem Rechner läuft. Eine Funktionstaste zeigt den Eingang in Preview."));

            // vMix'teki girişleri listeye yazar; seçili giriş vMix'te yoksa en üstte adıyla durur
            Action<ComboBox, string, string, bool> girisYaz = (c, key, ad, sesli) =>
            {
                bool eski = yaziyor; yaziyor = true;
                c.BeginUpdate(); c.Items.Clear(); int sec = -1; var s = VmixMotor.Son;
                if (s.D != null)
                    foreach (var kv in s.D.Where(g => g.Key.StartsWith("giris:") && (!sesli || g.Value.Yuzde >= 0)))
                    {
                        if (kv.Key == "giris:" + key) sec = c.Items.Count;
                        c.Items.Add(new TusSecim { Key = kv.Key.Substring(6), Ad = kv.Value.Ad, Yazi = kv.Value.No + "  ·  " + VmixMotor.Sade(kv.Value.Ad, kv.Value.CagriNo) });
                    }
                if (sec < 0 && key != "") { c.Items.Insert(0, new TusSecim { Key = key, Ad = ad, Yazi = VmixMotor.Sade(ad, null) + (s.D == null ? "" : Dil.T("  (vMix'te yok)", "  (not in vMix)", "  (nicht in vMix)")) }); sec = 0; }
                c.SelectedIndex = sec; c.EndUpdate(); yaziyor = eski;
            };
            Func<VmixTus> secili = () => A.Tus.Al(izgara.Secili);
            Action secimYaz = () =>
            {
                yaziyor = true;
                var t = secili() ?? new VmixTus(); var yer = izgara.Secili.Split(',');
                lblSecili.Text = Dil.T("Seçili tuş: ", "Selected button: ", "Gewählte Taste: ") + (int.Parse(yer[0]) + 1) + Dil.T(". satır, ", ". row, ", ". Zeile, ") + (int.Parse(yer[1]) + 1) + Dil.T(". sütun", ". column", ". Spalte");
                bool stinger = t.Tur == "islev" && t.Gecis == "stinger";
                string tur_ = fonk(t.Tur) ? "islev" : t.Tur == "sistem" && Sistem.PencereMi(t.Gecis) ? "pencere" : t.Tur;
                cmbTur.SelectedIndex = Math.Max(0, Array.IndexOf(turler, tur_));
                bool stream = t.Tur == "komut" && t.Gecis == "stream";
                cmbNo.Items.Clear(); if (stream) cmbNo.Items.Add(Dil.T("Hepsi", "All", "Alle"));
                for (int i = 1; i <= (stream ? VmixMotor.EnCokStream : stinger ? 4 : 8); i++) cmbNo.Items.Add(stream ? "Stream " + i : i.ToString());
                cmbNo.SelectedIndex = stream ? VmixMotor.StreamNo(t) : Math.Min(cmbNo.Items.Count, t.No) - 1;
                gecisDoldur(t.Tur == "panel" || t.Tur == "altyazi" || t.Tur == "cihaz" || t.Tur == "sayfa" || t.Tur == "sistem" ? tur_ : "islev");
                cmbGecis.SelectedIndex = !islevli(t.Tur) ? -1 : secenekler.FindIndex(x => x[0] == t.Tur && (t.Tur == "key" || x[1] == t.Gecis));
                if (txtYazi.Text != t.Yazi) txtYazi.Text = t.Yazi; txtYazi.Enabled = t.Tur == "key" || t.Tur == "keyon" || t.Tur == "komut" || t.Tur == "panel" || t.Tur == "efekt" || t.Tur == "vm" || t.Tur == "ses" || t.Tur == "altyazi" || t.Tur == "cihaz" || t.Tur == "sayfa" || t.Tur == "sistem";
                nudSure2.Value = t.Tur == "cihaz" ? 0 : t.Sure;
                int r = Array.IndexOf(sureler, t.Resim); cmbResim.SelectedIndex = r < 0 ? 2 : r;
                cmbGiris.Enabled = t.GirisIster; cmbNo.Enabled = t.Tur == "key" || t.Tur == "keyon" || stinger || stream; cmbGecis.Enabled = islevli(t.Tur);
                cmbGecis.Visible = etiketler[1].Visible = t.Tur != "vm";
                nudSure2.Enabled = t.Tur == "islev" && !stinger && t.Gecis != "cut"; cmbResim.Enabled = t.Tur != "";
                if (t.Tur == "islev") { cmbGiris.Items.Clear(); cmbGiris.Items.Add("Preview"); cmbGiris.SelectedIndex = 0; }   // geçişler her zaman Preview'deki girişi yayına alır
                else if (t.Tur != "ptz") girisYaz(cmbGiris, t.Giris, t.Ad, false);
                ptzYaz(t);
                if (t.Tur != "ptz") etiketler[3].Text = stream ? "Stream" : adlar[0][1];
                bool efekt = t.Tur == "efekt", komut = t.Tur == "komut" || t.Tur == "panel" || efekt || t.Tur == "vm" || t.Tur == "ses" || t.Tur == "altyazi" || t.Tur == "cihaz" || t.Tur == "sayfa" || t.Tur == "sistem", gecis = t.Tur == "islev";   // komut tuşunda logo süre satırında, geçiş tuşunda ad satırında durur
                cmbLogo.Top = 41 + (gecis ? 4 : 5) * 28; txtYazi.Visible = !gecis;
                etiketler[4].Text = gecis ? "Logo" : adIsim;
                cmbLogo.Visible = komut || gecis;
                int hazir = Array.FindIndex(TusLogo.Hazir, h => h[0] == t.Ad);
                cmbLogo.SelectedIndex = hazir >= 0 ? hazir + 1 : TusLogo.Al(t.Ad) != null ? cmbLogo.Items.Count - 1 : 0;
                if (komut) nudSure2.Visible = lblSure.Visible = false;
                if (t.Tur != "ptz") etiketler[5].Text = komut ? "Logo" : adlar[0][2];
                // Ses efektinde: dosya, çıkış cihazı ve ses düzeyi satırları
                btnEfekt.Visible = cmbCikis.Visible = nudEfektSes.Visible = lblEfektSes.Visible = efekt;
                if (efekt)
                {
                    cmbGiris.Visible = cmbNo.Visible = cmbResim.Visible = false;
                    etiketler[2].Text = Dil.T("Ses dosyası", "Sound file", "Tondatei"); etiketler[3].Text = Dil.T("Ses çıkışı", "Sound output", "Tonausgang"); etiketler[6].Text = Dil.T("Ses %", "Volume %", "Lautstärke %");
                    btnEfekt.Text = t.Giris == "" ? Dil.T("Dosya seç…", "Choose file…", "Datei wählen…") : Path.GetFileName(t.Giris);
                    cmbCikis.Items.Clear(); cmbCikis.Items.Add(Dil.T("Windows varsayılanı", "Windows default", "Windows-Standard"));
                    foreach (var c in Efekt.CikisAdlari()) cmbCikis.Items.Add(c);
                    if (A.Tus.EfektCikis != "" && !cmbCikis.Items.Contains(A.Tus.EfektCikis)) cmbCikis.Items.Add(A.Tus.EfektCikis);
                    cmbCikis.SelectedIndex = Math.Max(0, cmbCikis.Items.IndexOf(A.Tus.EfektCikis));
                    nudEfektSes.Value = A.Tus.EfektSes;
                }
                // Panel: isimlikte hangi konuk, hazır ayarda hangisi
                if (t.Tur == "panel" && (t.Gecis == "isimlik" || t.Gecis == "hazir"))
                {
                    bool isimlik = t.Gecis == "isimlik";
                    etiketler[3].Text = isimlik ? Dil.T("Konuk", "Guest", "Gast") : Dil.T("Hazır ayar", "Preset", "Vorlage");
                    cmbNo.Visible = cmbNo.Enabled = true; cmbNo.Items.Clear();
                    if (isimlik) { cmbNo.Items.Add(Dil.T("Hepsi", "All", "Alle")); for (int i = 1; i <= Ayar.EnFazla; i++) cmbNo.Items.Add(i.ToString()); int n; cmbNo.SelectedIndex = int.TryParse(t.Giris, out n) && n >= 1 && n <= Ayar.EnFazla ? n : 0; }
                    else { foreach (var h in A.Hazirlar) cmbNo.Items.Add(h.Ad); var sh = Depo.HazirBul(A.Hazirlar, t.Giris); cmbNo.SelectedIndex = sh == null ? -1 : A.Hazirlar.IndexOf(sh); }
                }
                // Voicemeeter düğmesinde: kaçıncı düğme ve davranışı
                bool vm = t.Tur == "vm";
                cmbDugme.Visible = btnVmDosya.Visible = cmbDavranis.Visible = vm;
                if (vm)
                {
                    cmbGiris.Visible = cmbNo.Visible = cmbResim.Visible = nudSure2.Visible = lblSure.Visible = false;
                    etiketler[2].Text = Dil.T("Düğme", "Button", "Taste"); etiketler[3].Text = Dil.T("Davranış", "Behavior", "Verhalten"); etiketler[6].Text = "";
                    var liste = Voicemeeter.Dugmeler(A.Tus.VmDosya);
                    dugmeNolari.Clear(); cmbDugme.Items.Clear();
                    foreach (var n in (liste.Count > 0 ? liste.Select(x => x.No) : Enumerable.Range(1, Voicemeeter.EnCok)).Concat(new[] { t.No }).Distinct().OrderBy(x => x))
                    {
                        var vd = liste.FirstOrDefault(x => x.No == n);
                        dugmeNolari.Add(n); cmbDugme.Items.Add(n + (vd != null && vd.Ad != "" ? " · " + vd.Ad : ""));
                    }
                    cmbDugme.SelectedIndex = dugmeNolari.IndexOf(t.No); cmbDavranis.SelectedIndex = t.Sure == 1 ? 1 : 0;
                }
                // Mikrofon tuşu, Canlı Altyazı ve ses cihazı: kendi satırları
                bool mikT = t.Tur == "ses", ca = t.Tur == "altyazi", cih = t.Tur == "cihaz";
                btnMik.Visible = mikT; cmbCihaz.Visible = cmbRol.Visible = cih;
                string komutAdi = ca ? t.Gecis.Substring(3) : "";
                cmbDeger.Visible = komutAdi == "dil" || komutAdi == "hedef" || komutAdi == "kayit";
                if (mikT || ca || cih)
                {
                    cmbGiris.Visible = cmbNo.Visible = cmbResim.Visible = false;
                    etiketler[2].Text = etiketler[3].Text = etiketler[6].Text = "";
                }
                if (mikT)
                {
                    etiketler[2].Text = Dil.T("Mikrofon", "Microphone", "Mikrofon");
                    btnMik.Text = t.Giris == "" ? Dil.T("Giriş seç…", "Choose inputs…", "Eingänge wählen…")
                        : t.Giris.Contains(";") ? t.Giris.Split(';').Length + Dil.T(" giriş seçili…", " inputs selected…", " Eingänge gewählt…") : VmixMotor.Sade(t.Ad, null);
                }
                if (cmbDeger.Visible)
                {
                    bool kayit = komutAdi == "kayit"; var h = CanliAltyazi.Bak();
                    etiketler[3].Text = kayit ? Dil.T("Kayıtlı ayar", "Saved setting", "Einstellung") : Dil.T("Dil", "Language", "Sprache");
                    degerler.Clear();
                    if (!kayit) degerler.Add(new[] { "", Dil.T("Sıradaki (her basışta)", "Next (each press)", "Nächste (je Druck)") });
                    if (h != null) degerler.AddRange(kayit ? h.Kayitlar.Select(x => new[] { x, x }) : h.Diller);
                    string su = kayit ? t.Ad : t.Giris;
                    if (su != "" && !degerler.Any(x => x[0] == su)) degerler.Add(new[] { su, t.Ad });
                    cmbDeger.Items.Clear(); foreach (var x in degerler) cmbDeger.Items.Add(x[1]);
                    if (h == null) { degerler.Add(null); cmbDeger.Items.Add(Dil.T("(liste için Canlı Altyazı açık olmalı)", "(open Live Subtitles for the list)", "(Live-Untertitel für die Liste öffnen)")); }
                    cmbDeger.SelectedIndex = degerler.FindIndex(x => x != null && x[0] == su);
                }
                if (cih)
                {
                    etiketler[2].Text = Dil.T("Cihaz", "Device", "Gerät"); etiketler[3].Text = Dil.T("Ne için", "Use for", "Wofür");
                    cihazlar.Clear(); cihazlar.AddRange(SesCihazi.Liste(t.Gecis == "cgiris"));
                    if (t.Giris != "" && !cihazlar.Any(x => x.Id == t.Giris)) cihazlar.Add(new SesCihazi.Aygit { Id = t.Giris, Ad = t.Ad });
                    cmbCihaz.Items.Clear();
                    foreach (var x in cihazlar) cmbCihaz.Items.Add(x.Ad + (x.Bagli ? "" : Dil.T("  (bağlı değil)", "  (not connected)", "  (nicht verbunden)")));
                    cmbCihaz.SelectedIndex = cihazlar.FindIndex(x => x.Id == t.Giris); cmbRol.SelectedIndex = Math.Max(0, Math.Min(2, t.Sure));
                }
                // Sayfa tuşu: hangi sayfa
                if (t.Tur == "sayfa")
                {
                    cmbGiris.Visible = cmbResim.Visible = false; etiketler[2].Text = etiketler[6].Text = "";
                    bool git = t.Gecis == "sayfagit";
                    cmbNo.Visible = cmbNo.Enabled = git; etiketler[3].Text = git ? Dil.T("Sayfa no", "Page no.", "Seite Nr.") : "";
                    cmbNo.Items.Clear(); for (int i = 1; i <= Math.Max(A.Tus.Sayfalar.Count, t.No); i++) cmbNo.Items.Add(i.ToString());
                    cmbNo.SelectedIndex = t.No - 1;
                }
                // Sistem tuşları: açılacak şey, kısayol ya da metin
                string sis = t.Tur == "sistem" ? t.Gecis : "";
                bool metin = sis == "smetin";
                bool pen = Sistem.PencereMi(sis), ozel = sis == "wozel";
                txtDeger.Visible = sis == "sprogram" || sis == "sdosya" || sis == "sweb" || metin || ozel;
                txtDeger.Top = 41 + (ozel ? 3 : 2) * 28; txtDeger.Width = ozel ? w2 / 2 - 2 : w2;
                cmbEkran.Visible = pen; btnKonum.Visible = ozel; btnKonum.Enabled = true; btnKonum.Text = Dil.T("Al (3 sn sonra)", "Take (in 3 s)", "Holen (in 3 s)");
                txtKisayol.Visible = chkWin.Visible = sis == "skisayol";
                btnSec.Visible = sis == "sprogram" || sis == "sdosya"; btnKlasor.Visible = sis == "sdosya";
                if (sis != "")
                {
                    cmbGiris.Visible = cmbNo.Visible = cmbResim.Visible = false;
                    etiketler[2].Text = sis == "sprogram" ? Dil.T("Program", "Application", "Programm") : sis == "sdosya" ? Dil.T("Dosya / klasör", "File / folder", "Datei / Ordner") : sis == "sweb" ? Dil.T("Adres", "Address", "Adresse")
                        : sis == "skisayol" ? Dil.T("Kısayol (basın)", "Shortcut (press)", "Kürzel (drücken)") : metin ? Dil.T("Metin", "Text", "Text") : "";
                    etiketler[3].Text = etiketler[6].Text = "";
                    if (txtDeger.Multiline != metin) { txtDeger.Multiline = metin; txtDeger.AcceptsReturn = metin; txtDeger.Height = metin ? 54 : 26; }
                    var deger = ozel ? (t.Giris.Contains(",") ? t.Giris.Split(';').Last() : "") : t.Giris;
                    if (txtDeger.Text != deger) txtDeger.Text = deger;
                    if (pen)
                    {
                        etiketler[2].Text = Dil.T("Ekran", "Screen", "Bildschirm");
                        etiketler[3].Text = ozel ? Dil.T("x, y, en, boy", "x, y, width, height", "x, y, Breite, Höhe") : "";
                        int no = PencereYeri.EkranNo(t.Giris);
                        ekranlar = Screen.AllScreens.Select(x => PencereYeri.EkranNo(x.DeviceName)).Where(x => x > 0).Concat(new[] { no }).Where(x => x > 0).Distinct().OrderBy(x => x).ToList();
                        ekranlar.Insert(0, 0);
                        cmbEkran.Items.Clear();
                        foreach (var i in ekranlar) cmbEkran.Items.Add(i == 0 ? Dil.T("Pencerenin olduğu ekran", "The window's screen", "Bildschirm des Fensters") : Dil.T("Ekran ", "Screen ", "Bildschirm ") + i);
                        cmbEkran.SelectedIndex = ekranlar.IndexOf(no);
                    }
                    txtKisayol.Text = t.Giris; chkWin.Checked = t.Giris.Split('+').Contains("Win");
                    btnSec.Text = sis == "sprogram" ? Dil.T("Program seç…", "Choose…", "Wählen…") : Dil.T("Dosya seç…", "File…", "Datei…");
                }
                yaziyor = false;
            };
            Action<Action<VmixTus>> degistir = f =>
            {
                if (yaziyor) return;
                var t = secili(); if (t == null) A.Tus.T[izgara.Secili] = t = new VmixTus();
                f(t); secimYaz(); TusDegisti();
            };
            izgara.SecimDegisti = secimYaz;
            izgara.Tasindi = TusDegisti;
            Action<VmixTus, string> turYaz = (t, yeni) =>
            {
                if (t.Tur == "efekt") t.Giris = "";
                if (t.Tur == "altyazi" || t.Tur == "cihaz" || t.Tur == "ses" && t.Giris.Contains(";")) { t.Giris = ""; t.Ad = ""; }
                if (t.Tur == "cihaz" || yeni == "cihaz" || yeni == "altyazi" || yeni == "sayfa") { t.Giris = ""; t.Ad = ""; t.Sure = 0; }
                if (t.Tur == "sayfa" || yeni == "sayfa") t.No = 1;
                if (t.Tur == "sistem" || yeni == "sistem") { t.Giris = ""; t.Ad = ""; }
                if (yeni == "ses" && !t.GirisIster) { t.Giris = ""; t.Ad = ""; }
                if (t.Tur == "vm" || yeni == "vm") { t.No = 1; t.Sure = 0; }
                if (yeni == "vm") { t.Giris = ""; t.Resim = 0; }
                if (yeni == "islev" || yeni == "komut" || yeni == "ptz" || yeni == "panel" || yeni == "efekt" || yeni == "ses" || yeni == "altyazi" || yeni == "cihaz" || yeni == "sayfa" || yeni == "sistem") t.Resim = 0; else if (t.Tur == "islev" || t.Tur == "komut" || t.Tur == "ptz" || t.Tur == "") t.Resim = 2;
                if (yeni == "ptz") { t.No = 1; string son = A.Tus.T.Values.Where(x => x.Tur == "ptz").Select(x => x.Giris).LastOrDefault() ?? ""; t.Giris = son; t.Ad = ""; }   // son kullanılan kamera hazır gelsin
                else if (t.Tur == "ptz") { t.No = 1; t.Giris = ""; }   // geçiş tuşunda görüntü isteğe bağlı
                if (yeni != "komut" && yeni != "islev" && yeni != "panel" && yeni != "efekt" && yeni != "vm" && yeni != "ses" && yeni != "altyazi" && yeni != "cihaz" && yeni != "sayfa" && yeni != "sistem" && TusLogo.Al(t.Ad) != null) t.Ad = "";
                t.Tur = yeni;
            };
            cmbTur.SelectedIndexChanged += (o, e) => degistir(t =>
            {
                string yeni = turler[cmbTur.SelectedIndex]; if (yeni == "islev" && fonk(t.Tur)) return;
                bool pencereydi = t.Tur == "sistem" && Sistem.PencereMi(t.Gecis);
                if (yeni == "pencere") { if (!pencereydi) { turYaz(t, "sistem"); t.Gecis = "wsol"; t.Giris = ""; t.Ad = ""; } return; }
                if (yeni == "sistem" && pencereydi) { t.Gecis = "sprogram"; t.Giris = ""; t.Ad = ""; return; }
                if (yeni == t.Tur) return;
                turYaz(t, yeni);
                if (yeni == "islev" && !VmixMotor.Gecisler.Any(g => g[0] == t.Gecis)) t.Gecis = "cut";
                if (yeni == "panel") { t.Gecis = "kart"; t.Giris = ""; t.Ad = ""; }
                if (yeni == "vm") { t.Gecis = "dugme"; t.Giris = ""; t.Ad = ""; }
                if (yeni == "altyazi") t.Gecis = "ca_baslat";
                if (yeni == "cihaz") t.Gecis = "ccikis";
                if (yeni == "sayfa") t.Gecis = "sayfagit";
                if (yeni == "sistem") t.Gecis = "sprogram";
            });
            btnMik.Click += (o, e) =>
            {
                var t = secili(); if (t == null) return;
                var s = VmixMotor.Son; var liste = new List<string[]>(); var yazilar = new List<string>(); var isaretli = new HashSet<int>();
                var kimlik = t.Giris == "" ? new string[0] : t.Giris.Split(';'); var ad = t.Ad.Split(VmixMotor.AdAyraci);
                var kalan = kimlik.Select((x, i) => new[] { x, i < ad.Length ? ad[i] : "" }).ToList();
                if (s.D != null)
                    foreach (var kv in s.D.Where(g => g.Key.StartsWith("giris:") && g.Value.Yuzde >= 0))
                    {
                        var eski = kalan.FirstOrDefault(x => "giris:" + x[0] == kv.Key);
                        if (eski != null) { kalan.Remove(eski); isaretli.Add(liste.Count); }
                        liste.Add(new[] { kv.Key.Substring(6), kv.Value.Ad }); yazilar.Add(kv.Value.No + "  ·  " + VmixMotor.Sade(kv.Value.Ad, kv.Value.CagriNo));
                    }
                foreach (var x in kalan) { isaretli.Add(liste.Count); liste.Add(x); yazilar.Add(VmixMotor.Sade(x[1], null) + (s.D == null ? "" : Dil.T("  (vMix'te yok)", "  (not in vMix)", "  (nicht in vMix)"))); }
                if (liste.Count == 0) { MessageBox.Show(this, Dil.T("Giriş listesi için vMix açık ve bağlı olmalı.", "vMix must be open and connected to list the inputs.", "Für die Eingangsliste muss vMix laufen und verbunden sein."), Baslik); return; }
                using (var f = new Form { Text = Dil.T("Mikrofon", "Microphone", "Mikrofon"), ClientSize = new Size(360, 340), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, AutoScaleMode = AutoScaleMode.Dpi })
                {
                    var lb = new CheckedListBox { Location = new Point(12, 12), Size = new Size(336, 272), CheckOnClick = true, IntegralHeight = false };
                    for (int i = 0; i < liste.Count; i++) lb.Items.Add(yazilar[i], isaretli.Contains(i));
                    var tamam = new Button { Text = Dil.T("Tamam", "OK", "OK"), DialogResult = DialogResult.OK, Location = new Point(162, 296), Size = new Size(90, 30) };
                    var vazgec = new Button { Text = Dil.T("Vazgeç", "Cancel", "Abbrechen"), DialogResult = DialogResult.Cancel, Location = new Point(258, 296), Size = new Size(90, 30) };
                    f.Controls.AddRange(new Control[] { lb, tamam, vazgec });
                    f.AcceptButton = tamam; f.CancelButton = vazgec;
                    if (f.ShowDialog(this) != DialogResult.OK) return;
                    var sec = lb.CheckedIndices.Cast<int>().Select(i => liste[i]).ToList();
                    degistir(x => { x.Giris = string.Join(";", sec.Select(y => y[0])); x.Ad = string.Join(VmixMotor.AdAyraci.ToString(), sec.Select(y => y[1])); });
                }
            };
            txtDeger.TextChanged += (o, e) => degistir(t => t.Giris = t.Gecis == "wozel" && t.Tur == "sistem" ? PencereYeri.Yaz(PencereYeri.EkranNo(t.Giris), txtDeger.Text) : txtDeger.Text);
            cmbEkran.SelectedIndexChanged += (o, e) => degistir(t =>
            {
                int i = cmbEkran.SelectedIndex; if (i < 0 || i >= ekranlar.Count) return;
                t.Giris = PencereYeri.Yaz(ekranlar[i], t.Gecis == "wozel" && t.Giris.Contains(",") ? t.Giris.Split(';').Last() : null);
            });
            // 3 saniye içinde yeri alınacak pencereye tıklanır
            btnKonum.Click += (o, e) =>
            {
                var t = secili(); if (t == null) return;
                btnKonum.Enabled = false; btnKonum.Text = Dil.T("Pencereye tıklayın…", "Click the window…", "Fenster anklicken…");
                var say = new System.Windows.Forms.Timer { Interval = 3000 };
                say.Tick += (a1, a2) =>
                {
                    say.Dispose(); btnKonum.Enabled = true; btnKonum.Text = Dil.T("Al (3 sn sonra)", "Take (in 3 s)", "Holen (in 3 s)");
                    var yer = PencereYeri.Simdiki();
                    if (yer != null && secili() == t) degistir(x => x.Giris = yer);
                };
                say.Start();
            };
            Func<string, string> winli = k => (chkWin.Checked ? "Win+" : "") + string.Join("+", k.Split('+').Where(x => x != "Win" && x != "").ToArray());
            txtKisayol.Kaydedildi += k => degistir(t => t.Giris = winli(k));
            chkWin.CheckedChanged += (o, e) => degistir(t => t.Giris = winli(t.Giris));
            btnSec.Click += (o, e) =>
            {
                var t = secili(); if (t == null) return; bool program = t.Gecis == "sprogram";
                using (var d = new OpenFileDialog { Title = program ? Dil.T("Program seçin", "Choose the application", "Programm wählen") : Dil.T("Dosya seçin", "Choose the file", "Datei wählen"), DereferenceLinks = true,
                    Filter = program ? Dil.T("Programlar", "Applications", "Programme") + "|*.exe;*.lnk;*.bat;*.cmd|" + Dil.T("Tüm dosyalar", "All files", "Alle Dateien") + "|*.*" : Dil.T("Tüm dosyalar", "All files", "Alle Dateien") + "|*.*" })
                    if (d.ShowDialog(this) == DialogResult.OK) degistir(x => x.Giris = d.FileName);
            };
            btnKlasor.Click += (o, e) =>
            {
                if (secili() == null) return;
                using (var d = new FolderBrowserDialog()) if (d.ShowDialog(this) == DialogResult.OK) degistir(x => x.Giris = d.SelectedPath);
            };
            cmbCihaz.SelectedIndexChanged += (o, e) => { int i = cmbCihaz.SelectedIndex; if (i >= 0 && i < cihazlar.Count) { var c = cihazlar[i]; degistir(t => { t.Giris = c.Id; t.Ad = c.Ad; }); } };
            cmbCihaz.DropDown += (o, e) => { var t = secili(); if (t != null && t.Tur == "cihaz" && !yaziyor) secimYaz(); };
            cmbRol.SelectedIndexChanged += (o, e) => degistir(t => t.Sure = Math.Max(0, cmbRol.SelectedIndex));
            cmbDeger.SelectedIndexChanged += (o, e) =>
            {
                int i = cmbDeger.SelectedIndex; if (i < 0 || i >= degerler.Count || degerler[i] == null) return;
                var d = degerler[i];
                degistir(t => { if (t.Gecis == "ca_kayit") { t.Giris = ""; t.Ad = d[0]; } else { t.Giris = d[0]; t.Ad = d[0] == "" ? "" : d[1]; } });
            };
            txtYazi.TextChanged += (o, e) => degistir(t => t.Yazi = txtYazi.Text);
            cmbGiris.DropDown += (o, e) => { var t = secili(); if (t != null && t.GirisIster) girisYaz(cmbGiris, t.Giris, t.Ad, false); };
            cmbGiris.SelectedIndexChanged += (o, e) => { var s = cmbGiris.SelectedItem as TusSecim; if (s != null) degistir(t => { t.Giris = s.Key; t.Ad = s.Ad; }); };
            cmbNo.SelectedIndexChanged += (o, e) => degistir(t =>
            {
                if (t.Tur == "panel" && t.Gecis == "isimlik") t.Giris = cmbNo.SelectedIndex > 0 ? cmbNo.SelectedIndex.ToString() : "";
                else if (t.Tur == "panel" && t.Gecis == "hazir") t.Giris = cmbNo.SelectedIndex >= 0 ? (string)cmbNo.SelectedItem : "";
                else if (t.Tur == "komut" && t.Gecis == "stream") t.Giris = cmbNo.SelectedIndex > 0 ? cmbNo.SelectedIndex.ToString() : "";
                else t.No = cmbNo.SelectedIndex + 1;
            });
            cmbGecis.SelectedIndexChanged += (o, e) => degistir(t =>
            {
                int i = cmbGecis.SelectedIndex; if (i < 0 || i >= secenekler.Count) return;
                string yeni = secenekler[i][0], islev = secenekler[i][1];
                if (t.Tur != yeni) turYaz(t, yeni);
                if (yeni == "key") return;
                t.Gecis = islev;
                if (yeni == "komut" || yeni == "panel" || yeni == "altyazi" || yeni == "cihaz" || yeni == "sayfa" || yeni == "sistem" || yeni == "efekt" && t.Giris != "" && !File.Exists(t.Giris)) { t.Giris = ""; t.Ad = ""; }
            });
            nudSure2.ValueChanged += (o, e) => degistir(t => t.Sure = (int)nudSure2.Value);
            cmbResim.SelectedIndexChanged += (o, e) => degistir(t => t.Resim = sureler[cmbResim.SelectedIndex]);
            btnEfekt.Click += (o, e) =>
            {
                using (var d = new OpenFileDialog { Filter = Dil.T("Ses", "Sound", "Ton") + "|*.mp3;*.wav;*.wma;*.m4a;*.aac" })
                    if (d.ShowDialog(this) == DialogResult.OK) degistir(t => t.Giris = d.FileName);
            };
            cmbCikis.SelectionChangeCommitted += (o, e) => { A.Tus.EfektCikis = cmbCikis.SelectedIndex > 0 ? (string)cmbCikis.SelectedItem : ""; TusDegisti(); };
            nudEfektSes.ValueChanged += (o, e) => { if (!yaziyor) { A.Tus.EfektSes = (int)nudEfektSes.Value; TusDegisti(); } };
            cmbDugme.SelectedIndexChanged += (o, e) => degistir(t => { if (cmbDugme.SelectedIndex >= 0) { t.No = dugmeNolari[cmbDugme.SelectedIndex]; t.Yazi = ""; } });
            btnVmDosya.Click += (o, e) =>
            {
                using (var d = new OpenFileDialog { Filter = "Macro Buttons (*.xml)|*.xml" })
                    if (d.ShowDialog(this) == DialogResult.OK) { A.Tus.VmDosya = d.FileName; TusDegisti(); secimYaz(); }
            };
            cmbDavranis.SelectedIndexChanged += (o, e) => degistir(t => t.Sure = cmbDavranis.SelectedIndex);
            cmbLogo.SelectionChangeCommitted += (o, e) =>
            {
                int i = cmbLogo.SelectedIndex;
                if (i < cmbLogo.Items.Count - 1) { degistir(t => t.Ad = i == 0 ? "" : TusLogo.Hazir[i - 1][0]); return; }
                using (var d = new OpenFileDialog { Filter = Dil.T("Resim", "Image", "Bild") + "|*.png;*.jpg;*.jpeg;*.gif;*.bmp" })
                {
                    if (d.ShowDialog(this) == DialogResult.OK)
                        try { string yol = TusLogo.Kopyala(d.FileName); degistir(t => t.Ad = yol); return; }
                        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Logo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                }
                secimYaz();   // vazgeçildi: liste eski haline döner
            };
            // PTZ alanları yazarken yeniden doldurulmaz (imleç kaymasın)
            Action ptzKaydet = () =>
            {
                var t = secili(); if (yaziyor || t == null || t.Tur != "ptz") return;
                t.Giris = Ptz.Yaz(cmbIp.Text, (int)nudPort.Value, Math.Max(0, cmbBag.SelectedIndex)); t.No = (int)nudPoz.Value;
                izgara.Invalidate(); TusDegisti();
            };
            cmbIp.TextChanged += (o, e) => ptzKaydet();
            nudPoz.ValueChanged += (o, e) => ptzKaydet();
            nudPort.ValueChanged += (o, e) => ptzKaydet();
            cmbBag.SelectedIndexChanged += (o, e) => { if (yaziyor) return; yaziyor = true; nudPort.Value = Ptz.Portlar[cmbBag.SelectedIndex]; yaziyor = false; ptzKaydet(); };
            nudSesAdim.ValueChanged += (o, e) => { if (!yaziyor) { A.Tus.SesAdim = (int)nudSesAdim.Value; TusDegisti(); } };
            nudGainAdim.ValueChanged += (o, e) => { if (!yaziyor) { A.Tus.GainAdim = (int)nudGainAdim.Value; TusDegisti(); } };

            string girisler = null;
            tusSayfaYaz = hepsi =>
            {
                var s = VmixMotor.Son;
                if (hepsi)
                {
                    yaziyor = true;
                    nudSesAdim.Value = A.Tus.SesAdim; nudGainAdim.Value = A.Tus.GainAdim;
                    for (int i = 0; i < chkSes.Length; i++) chkSes[i].Checked = A.Tus.Ses.Contains(TusAyar.Kanallar[i]);
                    yaziyor = false;
                    izgara.Secili = "0,0"; girisler = null; sayfaListesiYaz();
                    KisayolKur();
                }
                var sy = izgara.Secili.Split(','); if (int.Parse(sy[0]) >= A.Tus.Satir || int.Parse(sy[1]) >= A.Tus.Sutun) { izgara.Secili = "0,0"; secimYaz(); }
                // Girişler değiştiyse listeleri tazele; açık listeye dokunma
                string imza = s.D == null ? "" : string.Join("\n", s.D.Where(g => g.Key.StartsWith("giris:")).Select(g => g.Key + g.Value.No + g.Value.Ad));
                if (imza != girisler && !cmbGiris.DroppedDown) { girisler = imza; secimYaz(); }
                girisSesYaz();
                lblVmix.Text = s.Uyari == "" ? "● " + Dil.T("vMix'e bağlı", "Connected to vMix", "Mit vMix verbunden") : VmixMotor.UyariMetni(s.Uyari);
                lblVmix.ForeColor = s.Uyari == "" ? Tema.Yesil : s.Uyari == "bekle" ? Tema.Ikincil : Turuncu;
                izgara.Invalidate();
            };
            ayarKutulariniYaz += () => tusSayfaYaz(true);

            int surum = -1;
            tusSaat = new System.Windows.Forms.Timer { Interval = 100 };
            tusSaat.Tick += (o, e) =>
            {
                bool sayfa = p.Visible && WindowState != FormWindowState.Minimized, pencere = tusPencere != null && tusPencere.Visible;
                if (pencere) tusPencere.FareBak();
                VmixMotor.AtikTemizle();
                VmixMotor.Kok = VmixApi.Kok(A.VmixAdres);
                VmixMotor.Calistir(sayfa || pencere);
                if (!sayfa && !pencere) return;
                int yeni = VmixMotor.Surum;
                bool hataVar = (DateTime.UtcNow - sonHata).TotalSeconds < 2;   // "Gönderilemedi" yazısı süresi dolunca silinsin
                if (yeni == surum && !hataVar) return;
                if (yeni != surum) sonHata = DateTime.UtcNow;
                surum = yeni;
                TusEslestir();
                if (sayfa) tusSayfaYaz(false);
                if (pencere) tusPencere.Yenile();
            };
            if (!Demo) tusSaat.Start();
            FormClosed += (o, e) =>
            {
                tusSaat.Stop(); VmixMotor.Calistir(false);
                Program.TusAcik = Program.Yeniden && tusPencere != null && tusPencere.Visible; KisayolBirak();
                if (tusPencere != null) tusPencere.Close();
            };
            Shown += (o, e) => { if (Program.TusAcik) { Program.TusAcik = false; TusPencereAc(); } };   // dil / tema değişince pencere açık kalsın
        }
        DateTime sonHata;

        void TusDegisti() { VmixMotor.Surum++; Kaydet(); GuncelleBoya(); }

        // Tuşların tamamı değişti (hazır ayar yüklendi ya da yedekten alındı): sekmeyi ve pencereyi yeniden yaz
        void TuslarYenilendi()
        {
            VmixMotor.Surum++;
            if (tusSayfaYaz != null) tusSayfaYaz(true);
            if (tusPencere != null) tusPencere.Yenile();
        }

        // Sesi gösterilecek girişleri işaretleyerek seçtirir; vMix'te şu an olmayan seçili giriş de listede kalır
        bool GirisSesSec()
        {
            var s = VmixMotor.Son;
            var liste = new List<TusAyar.GirisSesi>(); var yazilar = new List<string>(); var secili = new HashSet<int>();
            var kalan = A.Tus.Girisler.ToList();
            if (s.D != null)
                foreach (var kv in s.D.Where(g => g.Key.StartsWith("giris:") && g.Value.Yuzde >= 0))
                {
                    var eski = kalan.FirstOrDefault(g => "giris:" + g.Key == kv.Key);
                    if (eski != null) { kalan.Remove(eski); secili.Add(liste.Count); }
                    liste.Add(new TusAyar.GirisSesi { Key = kv.Key.Substring(6), Ad = kv.Value.Ad });
                    yazilar.Add(kv.Value.No + "  ·  " + VmixMotor.Sade(kv.Value.Ad, kv.Value.CagriNo));
                }
            foreach (var g in kalan)
            {
                secili.Add(liste.Count); liste.Add(g);
                yazilar.Add(VmixMotor.Sade(g.Ad, null) + (s.D == null ? "" : Dil.T("  (vMix'te yok)", "  (not in vMix)", "  (nicht in vMix)")));
            }
            if (liste.Count == 0) { MessageBox.Show(this, Dil.T("Giriş listesi için vMix açık ve bağlı olmalı.", "vMix must be open and connected to list the inputs.", "Für die Eingangsliste muss vMix laufen und verbunden sein."), Baslik); return false; }
            using (var f = new Form { Text = Dil.T("Giriş sesleri", "Input audio", "Eingangston"), ClientSize = new Size(360, 340), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, AutoScaleMode = AutoScaleMode.Dpi })
            {
                var lb = new CheckedListBox { Location = new Point(12, 12), Size = new Size(336, 272), CheckOnClick = true, IntegralHeight = false };
                for (int i = 0; i < liste.Count; i++) lb.Items.Add(yazilar[i], secili.Contains(i));
                var tamam = new Button { Text = Dil.T("Tamam", "OK", "OK"), DialogResult = DialogResult.OK, Location = new Point(162, 296), Size = new Size(90, 30) };
                var vazgec = new Button { Text = Dil.T("Vazgeç", "Cancel", "Abbrechen"), DialogResult = DialogResult.Cancel, Location = new Point(258, 296), Size = new Size(90, 30) };
                f.Controls.AddRange(new Control[] { lb, tamam, vazgec });
                f.AcceptButton = tamam; f.CancelButton = vazgec;
                if (f.ShowDialog(this) != DialogResult.OK) return false;
                A.Tus.Girisler = lb.CheckedIndices.Cast<int>().Select(i => liste[i]).ToList();
                return true;
            }
        }

        // Virtual Stream Deck / Stream Deck yedeğindeki vMix tuşlarını tuş penceresine alır
        void TusYedekAl()
        {
            using (var d = new OpenFileDialog
            {
                Title = Dil.T("Stream Deck yedeğini seçin", "Choose the Stream Deck backup", "Stream-Deck-Sicherung wählen"),
                Filter = "Stream Deck|*.streamDeckProfilesBackup;*.streamDeckProfile|" + Dil.T("Tüm dosyalar", "All files", "Alle Dateien") + "|*.*"
            })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                List<StreamDeckYedek.Sayfa> sayfalar;
                try { using (var f = File.OpenRead(d.FileName)) sayfalar = StreamDeckYedek.Oku(f); }
                catch (Exception ex) { MessageBox.Show(this, Dil.T("Dosya okunamadı: ", "Could not read the file: ", "Datei konnte nicht gelesen werden: ") + ex.Message, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (sayfalar.Count == 0)
                {
                    MessageBox.Show(this, Dil.T("Bu yedekte aktarılabilecek tuş yok.\n\nKamil vMix Panel eklentisinin tuşları, Stream Deck ses efekti (Play Audio) tuşları ve kulaklık tuşları aktarılır. Resmî vMix eklentisinin tuş ayarları yedeğin içinde bulunmaz.",
                        "This backup has no buttons that can be imported.\n\nButtons of the Kamil vMix Panel plugin, Stream Deck Play Audio buttons and headphone buttons can be imported. The settings of the official vMix plugin's buttons are not in the backup.",
                        "Diese Sicherung enthält keine importierbaren Tasten.\n\nÜbernommen werden die Tasten des Plugins „Kamil vMix Panel“, Stream-Deck-Audiotasten (Play Audio) und Kopfhörertasten. Die Einstellungen des offiziellen vMix-Plugins stehen nicht in der Sicherung."), Baslik);
                    return;
                }
                var s = sayfalar[0];
                if (sayfalar.Count > 1) { s = TusSayfaSec(sayfalar); if (s == null) return; }
                try { foreach (var parca in s.Butun ?? new List<StreamDeckYedek.Sayfa> { s }) using (var f = File.OpenRead(d.FileName)) StreamDeckYedek.Resimler(f, parca); } catch { }
                if (s.Butun != null && A.Tus.Sayfalar.Any(x => x.Values.Any(t => t.Tur != "")) && MessageBox.Show(this,
                    Dil.T("Kontrol panelindeki bütün sayfalar silinip yerine yedekteki " + s.Butun.Count + " sayfa gelecek. Devam edilsin mi?",
                        "All pages of the control panel will be replaced by the " + s.Butun.Count + " pages of the backup. Continue?",
                        "Alle Seiten des Steuerpanels werden durch die " + s.Butun.Count + " Seiten der Sicherung ersetzt. Fortfahren?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                if (s.EfektSes >= 0)
                {
                    A.Tus.EfektSes = s.EfektSes;
                    var cikis = StreamDeckYedek.CikisAdi(s.EfektCikisKimlik);
                    if (cikis != "" && Efekt.CikisAdlari().Contains(cikis)) A.Tus.EfektCikis = cikis;
                }
                if (s.Butun != null)
                {
                    A.Tus.SayfalariDegistir(s.Butun.Select(x => new Dictionary<string, VmixTus>(x.Tuslar)).ToList(), false);
                    A.Tus.Sutun = s.Sutun; A.Tus.Satir = s.Satir;
                    TuslarYenilendi(); TusDegisti();
                    lblAltDurum.Text = s.Butun.Count + Dil.T(" sayfa, ", " pages, ", " Seiten, ") + s.Tuslar.Count + Dil.T(" tuş alındı", " buttons imported", " Tasten übernommen") + (s.Atlanan > 0 ? Dil.T(" · aktarılamayan tuş: ", " · buttons not imported: ", " · nicht übernommen: ") + s.Atlanan : "");
                    return;
                }
                // Açık sayfada tuş varsa yedek yeni bir sayfaya gelir; hiçbir tuş silinmez
                if (A.Tus.T.Values.Any(t => t.Tur != ""))
                {
                    if (A.Tus.Sayfalar.Count >= TusAyar.EnCokSayfa) { MessageBox.Show(this, Dil.T("En fazla 20 sayfa olabilir; önce bir sayfa silin.", "20 pages at most; delete one first.", "Höchstens 20 Seiten; bitte zuerst eine löschen."), Baslik); return; }
                    A.Tus.SayfaSayisi(A.Tus.Sayfalar.Count + 1); A.Tus.Sayfa = A.Tus.Sayfalar.Count - 1;
                }
                A.Tus.T.Clear();
                bool tekSayfa = A.Tus.Sayfalar.Count == 1;
                A.Tus.Sutun = tekSayfa ? s.Sutun : Math.Max(A.Tus.Sutun, s.Sutun); A.Tus.Satir = tekSayfa ? s.Satir : Math.Max(A.Tus.Satir, s.Satir);
                foreach (var kv in s.Tuslar) A.Tus.T[kv.Key] = kv.Value;
                TuslarYenilendi();
                TusDegisti();
                lblAltDurum.Text = s.Tuslar.Count + Dil.T(" tuş alındı", " buttons imported", " Tasten übernommen") + (s.Atlanan > 0 ? Dil.T(" · aktarılamayan tuş: ", " · buttons not imported: ", " · nicht übernommen: ") + s.Atlanan : "");
            }
        }

        static string PaketSuzgec { get { return Dil.T("Kontrol paneli yedeği", "Control panel backup", "Steuerpanel-Sicherung") + " (*.tpanel)|*.tpanel"; } }

        void PaketAl()
        {
            using (var d = new SaveFileDialog { Filter = PaketSuzgec, FileName = "Kontrol paneli " + DateTime.Now.ToString("yyyy-MM-dd") + ".tpanel" })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var eksik = TusPaket.Yaz(A.Tus, d.FileName);
                    lblAltDurum.Text = Dil.T("Yedek alındı: ", "Backed up: ", "Gesichert: ") + Path.GetFileName(d.FileName);
                    if (eksik.Count > 0) MessageBox.Show(this, Dil.T("Yedek alındı. Şunlar dosyaya girmedi (program, klasör ya da bulunamayan dosya); diğer bilgisayarda da aynı yerde olmaları gerekir:\n\n",
                        "Backed up. These are not inside the file (program, folder or missing file); they must be at the same place on the other computer:\n\n",
                        "Gesichert. Diese sind nicht in der Datei (Programm, Ordner oder fehlende Datei); sie müssen auf dem anderen Rechner am selben Ort sein:\n\n") + string.Join("\n", eksik.Take(15).ToArray()) + (eksik.Count > 15 ? "\n…" : ""), Baslik);
                }
                catch (Exception ex) { MessageBox.Show(this, Dil.T("Yedek alınamadı: ", "Backup failed: ", "Sicherung fehlgeschlagen: ") + ex.Message, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        void PaketYukle()
        {
            using (var d = new OpenFileDialog { Filter = PaketSuzgec })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                if (A.Tus.Sayfalar.Any(x => x.Values.Any(t => t.Tur != "")) && MessageBox.Show(this, Dil.T("Kontrol panelindeki bütün sayfalar yedektekilerle değiştirilecek. Devam edilsin mi?", "All pages of the control panel will be replaced by the backup. Continue?", "Alle Seiten des Steuerpanels werden durch die Sicherung ersetzt. Fortfahren?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                try
                {
                    var klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Technoscope", "paket", Path.GetFileNameWithoutExtension(d.FileName));
                    var yeni = TusPaket.Oku(d.FileName, klasor);
                    yeni.Konum = A.Tus.Konum;   // pencerenin yeri bu bilgisayardaki gibi kalır
                    if (tusAyarPencere != null) tusAyarPencere.Close();
                    A.Tus = yeni;
                    TuslarYenilendi(); TusDegisti();
                    lblAltDurum.Text = Dil.T("Yedek yüklendi: ", "Restored: ", "Geladen: ") + Path.GetFileName(d.FileName);
                }
                catch (Exception ex) { MessageBox.Show(this, Dil.T("Yedek yüklenemedi: ", "Restore failed: ", "Laden fehlgeschlagen: ") + ex.Message, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        // Yedekte vMix tuşu olan birden çok sayfa varsa hangisinin alınacağını sorar
        StreamDeckYedek.Sayfa TusSayfaSec(List<StreamDeckYedek.Sayfa> l)
        {
            using (var f = new Form { Text = Dil.T("Hangi sayfa?", "Which page?", "Welche Seite?"), ClientSize = new Size(420, 250), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, AutoScaleMode = AutoScaleMode.Dpi })
            {
                var lb = new ListBox { Location = new Point(12, 12), Size = new Size(396, 186), IntegralHeight = false };
                foreach (var s in l) lb.Items.Add(s.Butun != null ? s.Aygit + " · " + Dil.T("BÜTÜN SAYFALAR", "ALL PAGES", "ALLE SEITEN") + " (" + s.Butun.Count + ") · " + s.Tuslar.Count + Dil.T(" tuş · mevcutların yerine", " buttons · replaces yours", " Tasten · ersetzt Ihre") : s.Aygit + " · " + s.Sutun + "×" + s.Satir + " · " + s.Tuslar.Count + Dil.T(" tuş", " buttons", " Tasten") + " · " + s.Ornek);
                lb.SelectedIndex = 0;
                var tamam = new Button { Text = Dil.T("Al", "Import", "Übernehmen"), DialogResult = DialogResult.OK, Location = new Point(222, 208), Size = new Size(90, 30) };
                var vazgec = new Button { Text = Dil.T("Vazgeç", "Cancel", "Abbrechen"), DialogResult = DialogResult.Cancel, Location = new Point(318, 208), Size = new Size(90, 30) };
                lb.DoubleClick += (o, e) => f.DialogResult = DialogResult.OK;
                f.Controls.AddRange(new Control[] { lb, tamam, vazgec });
                f.AcceptButton = tamam; f.CancelButton = vazgec;
                return f.ShowDialog(this) == DialogResult.OK && lb.SelectedIndex >= 0 ? l[lb.SelectedIndex] : null;
            }
        }

        // Girişin key'i ya da adı değiştiyse tuşa yazar; hangi girişlerin küçük görüntüsü gerektiğini belirler
        void TusEslestir()
        {
            var s = VmixMotor.Son; if (s.D == null) return;
            bool birden, yazildi = false; var ist = new Dictionary<string, int>(); string oniz = TusIzgara.OnizlemeKanali(s);
            Func<string, string, string> yeniAd = (k, eski) => { string ad = s.D[k].Ad; return ad == "" || ad.StartsWith("Offline") ? eski : ad; };
            for (int r = 0; r < A.Tus.Satir; r++)
                for (int c = 0; c < A.Tus.Sutun; c++)
                {
                    var t = A.Tus.Al(TusAyar.Yer(r, c)); if (t == null || t.Tur == "") continue;
                    string k = t.GirisIster ? VmixMotor.Bul(s, t.Giris, t.Ad, false, out birden) : oniz; if (k == null) continue;
                    if (t.GirisIster)
                    {
                        string ad = yeniAd(k, t.Ad);
                        if (k.Substring(6) != t.Giris || ad != t.Ad) { t.Giris = k.Substring(6); t.Ad = ad; yazildi = true; }
                    }
                    int v; if (t.Resim > 0 && s.D[k].Goruntu) ist[k] = ist.TryGetValue(k, out v) ? Math.Min(v, t.Resim) : t.Resim;
                }
            foreach (var g in A.Tus.Girisler)
            {
                string k = VmixMotor.Bul(s, g.Key, g.Ad, true, out birden);
                if (k != null) { string ad = yeniAd(k, g.Ad); if (k.Substring(6) != g.Key || ad != g.Ad) { g.Key = k.Substring(6); g.Ad = ad; yazildi = true; } }
            }
            VmixMotor.Istenen = ist;
            if (yazildi) Kaydet();
        }

        void TusPencereAc(bool imlecte = false)
        {
            if (tusPencere == null)
            {
                tusPencere = new TusPencere(() => A.Tus, Kaydet, TusAyarAc, () => { if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal; Activate(); SekmeSec(8); });
                tusPencere.Icon = Icon;
                tusPencere.SureDegisti = () => tusSayfaYaz(false);
                tusPencere.SayfaDegisti = TuslarYenilendi;
                tusPencere.BoyutDegisti = () => { if (tusAyarPencere != null) tusAyarPencere.BoyutYaz(); };
                tusPencere.FormClosed += (o, e) => tusPencere = null;
            }
            tusPencere.Ac(imlecte);
        }

        TusPencereAyar tusAyarPencere;
        void TusAyarAc()
        {
            if (tusAyarPencere != null) { TusAyarYerlestir(); tusAyarPencere.Activate(); return; }
            string kis = A.Tus.Kisayol;
            tusAyarPencere = new TusPencereAyar(A.Tus, () => { if (A.Tus.Kisayol != kis) { kis = A.Tus.Kisayol; KisayolKur(); } TusDegisti(); if (tusPencere != null) tusPencere.Yenile(); }, () => kisayolHata);
            tusAyarPencere.FormClosed += (o, e) => tusAyarPencere = null;
            tusAyarPencere.TopMost = true;   // hep üstteki tuş penceresinin altında kalmasın
            tusAyarPencere.StartPosition = FormStartPosition.Manual;
            TusAyarYerlestir();
            tusAyarPencere.Show(this);
            TusAyarYerlestir();   // ekran ölçeğine göre boyu gösterilince değişebilir
        }

        // v6.10: ayar penceresi tuş penceresinin hemen yanında açılır (sağda yer yoksa solda); pencere kapalıysa panelin ortasında
        void TusAyarYerlestir()
        {
            var f = tusAyarPencere;
            bool yaninda = tusPencere != null && tusPencere.Visible && tusPencere.WindowState == FormWindowState.Normal;
            var capa = yaninda ? tusPencere.Bounds : Bounds;
            var ekran = Screen.FromRectangle(capa).WorkingArea;
            int x, y;
            if (!yaninda) { x = capa.X + (capa.Width - f.Width) / 2; y = capa.Y + (capa.Height - f.Height) / 2; }
            else
            {
                x = capa.Right + 8; y = capa.Y;
                if (x + f.Width > ekran.Right) x = capa.Left - 8 - f.Width;
                if (x < ekran.Left) x = capa.Right - f.Width - 24;   // iki yanda da yer yok (büyük ya da tam ekran): içinde, sağda
            }
            f.Location = new Point(Math.Max(ekran.Left, Math.Min(ekran.Right - f.Width, x)), Math.Max(ekran.Top, Math.Min(ekran.Bottom - f.Height, y)));
        }

        // ---- Kısayol: her programdayken tuş penceresini açar / gizler ----
        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, int mod, int tus);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
        const int KisayolNo = 0x7601; string kisayolHata = "";
        void KisayolBirak() { try { if (IsHandleCreated) UnregisterHotKey(Handle, KisayolNo); } catch { } }
        void KisayolKur()
        {
            if (!Demo) return;   // v6.44: tuş penceresi kaldırıldı, genel kısayol kaydedilmez (Deck'inkiyle çakışmasın)
            int mod, tus; kisayolHata = ""; if (Demo) return;
            KisayolBirak(); if (!TusPencereAyar.KisayolCoz(A.Tus.Kisayol, out mod, out tus)) return;
            try { if (!RegisterHotKey(Handle, KisayolNo, mod | 0x4000, tus)) kisayolHata = Dil.T("Bu kısayolu başka bir program kullanıyor", "Another program uses this hotkey", "Ein anderes Programm nutzt dieses Kürzel"); } catch { }
        }
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312 && m.WParam.ToInt32() == KisayolNo) { if (tusPencere != null && tusPencere.Visible && tusPencere.WindowState != FormWindowState.Minimized) tusPencere.Hide(); else TusPencereAc(A.Tus.Imlecte); return; }
            base.WndProc(ref m);
        }

        // Ekran görüntüsü için örnek tuşlar
        public Form TusOrnek(bool pencere)
        {
            string[] adlar = { Dil.T("Kamera 1", "Camera 1", "Kamera 1"), Dil.T("Kamera 2", "Camera 2", "Kamera 2"), Dil.T("Konuklar", "Guests", "Gäste"), "Video", "Logo", Dil.T("Alt yazı", "Lower third", "Bauchbinde") };
            var res = new Dictionary<string, Bitmap>(); var xml = new StringBuilder("<vmix><inputs>");
            for (int i = 0; i < adlar.Length; i++)
            {
                xml.Append("<input key=\"o" + i + "\" number=\"" + (i + 1) + "\" type=\"Capture\" title=\"" + adlar[i] + "\" volume=\"31.6\" gainDb=\"0\" muted=\"False\"/>");
                var b = new Bitmap(640, 360);
                using (var g = Graphics.FromImage(b)) using (var f = new Font("Segoe UI", 150, FontStyle.Bold, GraphicsUnit.Pixel)) using (var o = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.Clear(Color.Black);
                    var c = new[] { Color.FromArgb(40, 90, 150), Color.FromArgb(120, 70, 140), Color.FromArgb(30, 120, 120), Color.FromArgb(150, 95, 40), Color.Black, Color.Black }[i];
                    using (var z = new System.Drawing.Drawing2D.LinearGradientBrush(new Point(0, 0), new Point(640, 360), c, Color.Black)) if (i < 4) g.FillRectangle(z, 0, 0, 640, 360);
                    if (i < 4) g.DrawString((i + 1).ToString(), f, Brushes.White, new RectangleF(0, 0, 640, 360), o);
                    else using (var k = new Font("Segoe UI", 44, FontStyle.Bold, GraphicsUnit.Pixel)) { var r = new Rectangle(40, 230, i == 4 ? 180 : 420, 90); using (var z = new SolidBrush(Mavi)) g.FillRectangle(z, r); g.DrawString(adlar[i], k, Brushes.White, r, o); }
                }
                res["giris:o" + i] = b;
            }
            xml.Append("</inputs><overlays><overlay number=\"1\">5</overlay><overlay number=\"2\"/></overlays><preview>2</preview><active>1</active><transitions/><audio><master volume=\"52.2\" gainDb=\"0\" muted=\"False\"/><busA volume=\"24\" gainDb=\"6\" muted=\"False\"/><busB volume=\"13\" gainDb=\"0\" muted=\"True\"/></audio></vmix>");
            A.Tus = new TusAyar { Konum = "0,0" };
            for (int i = 0; i < 4; i++) A.Tus.T["0," + i] = new VmixTus { Tur = i == 3 ? "yayin" : "onizle", Giris = "o" + i, Ad = adlar[i] };
            for (int i = 0; i < 2; i++) A.Tus.T["1," + i] = new VmixTus { Tur = "key", No = i + 1, Giris = "o" + (i + 4), Ad = adlar[i + 4], Yazi = i == 0 ? "Logo" : "Canlı" };
            A.Tus.T["2,0"] = new VmixTus { Tur = "islev", Gecis = "cut", Resim = 0 }; A.Tus.T["2,1"] = new VmixTus { Tur = "islev", Gecis = "fade", Sure = 500, Resim = 0 }; A.Tus.T["2,2"] = new VmixTus { Tur = "islev", Gecis = "merge", Sure = 1000, Resim = 0 };
            VmixMotor.Ornek(res, xml.ToString());
            tusSayfaYaz(true);
            if (!pencere) return this;
            TusPencereAc(); tusPencere.Yenile();
            return tusPencere;
        }

        // ---- Renk şablonları (Görünüm sekmesi) ----
        ComboBox cmbSablon;
        readonly List<Hazir> sablonListesi = new List<Hazir>();   // önce hazır şablonlar, sonra kullanıcınınkiler
        int hazirSablonSayisi;

        void SablonlariYenile(string secili)
        {
            if (cmbSablon == null) return;
            sablonListesi.Clear();
            var hs = Depo.HazirSablonlar();
            hazirSablonSayisi = hs.Count;
            sablonListesi.AddRange(hs);
            sablonListesi.AddRange(A.RenkSablonlari);
            cmbSablon.BeginUpdate();
            cmbSablon.Items.Clear();
            for (int i = 0; i < sablonListesi.Count; i++) cmbSablon.Items.Add((i < hazirSablonSayisi ? "★ " : "") + sablonListesi[i].Ad);
            cmbSablon.EndUpdate();
            int k = secili == null ? -1 : sablonListesi.FindIndex(h => h.Ad == secili);
            cmbSablon.SelectedIndex = k >= 0 ? k : 0;
        }

        Hazir SeciliSablon() { int i = cmbSablon.SelectedIndex; return i >= 0 && i < sablonListesi.Count ? sablonListesi[i] : null; }

        void SablonCagir()
        {
            var h = SeciliSablon();
            if (h == null) return;
            Topla();
            Depo.SablonUygula(A, h);
            Doldur();
            SablonlariYenile(h.Ad);
            Kaydet();
            Degisti();
            lblAltDurum.Text = Dil.T("Renk şablonu çağrıldı: ", "Colour template recalled: ", "Farbvorlage abgerufen: ") + h.Ad + (chkOto.Checked ? "" : Dil.T(" · yayına göndermek için F5", " · press F5 to send to air", " · F5 zum Senden"));
        }

        void SablonKaydet()
        {
            Topla();
            string ad = Sor(Dil.T("Renk şablonunu kaydet", "Save colour template", "Farbvorlage speichern"), Dil.T("Ad (örn. Pazar programı)", "Name (e.g. Sunday show)", "Name (z. B. Sonntagssendung)"), Dil.T("Renk şablonu ", "Colour template ", "Farbvorlage ") + (A.RenkSablonlari.Count + 1));
            if (ad == null) return;
            ad = ad.Replace("|", "/").Trim();
            if (ad == "") return;
            if (Depo.HazirSablonlar().Any(x => string.Equals(x.Ad, ad, StringComparison.CurrentCultureIgnoreCase)))
            {
                MessageBox.Show(this, Dil.T("Bu ad hazır bir şablonun. Başka bir ad yazın.", "That name belongs to a built-in template. Choose another name.", "Dieser Name gehört zu einer mitgelieferten Vorlage. Bitte anderen Namen wählen."), Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int i = A.RenkSablonlari.FindIndex(x => string.Equals(x.Ad, ad, StringComparison.CurrentCultureIgnoreCase));
            if (i >= 0 && MessageBox.Show(this, "\"" + A.RenkSablonlari[i].Ad + "\"" + Dil.T(" zaten var. Üzerine yazılsın mı?", " already exists. Overwrite?", " existiert bereits. Überschreiben?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var h = Depo.SablonOlustur(A, ad);
            if (i >= 0) A.RenkSablonlari[i] = h; else A.RenkSablonlari.Add(h);
            Kaydet();
            SablonlariYenile(h.Ad);
            lblAltDurum.Text = Dil.T("Renk şablonu kaydedildi: ", "Colour template saved: ", "Farbvorlage gespeichert: ") + h.Ad;
        }

        void SablonSil()
        {
            var h = SeciliSablon();
            if (h == null) return;
            if (cmbSablon.SelectedIndex < hazirSablonSayisi) { lblAltDurum.Text = Dil.T("Hazır şablonlar silinemez.", "Built-in templates can't be deleted.", "Mitgelieferte Vorlagen können nicht gelöscht werden."); return; }
            if (MessageBox.Show(this, "\"" + h.Ad + "\"" + Dil.T(" silinsin mi?", " — delete?", " löschen?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            A.RenkSablonlari.Remove(h);
            Kaydet();
            SablonlariYenile(null);
            lblAltDurum.Text = Dil.T("Renk şablonu silindi: ", "Colour template deleted: ", "Farbvorlage gelöscht: ") + h.Ad;
        }

        void HazirSil()
        {
            var h = SeciliHazir();
            if (h == null) return;
            if (MessageBox.Show(this, "\"" + h.Ad + "\"" + Dil.T(" silinsin mi?", " — delete?", " löschen?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            A.Hazirlar.Remove(h);
            Kaydet();
            HazirlariYenile(null);
            lblAltDurum.Text = Dil.T("Hazır ayar silindi: ", "Preset deleted: ", "Vorlage gelöscht: ") + h.Ad;
        }

        // Tek satırlık metin sorusu; İptal'de null
        string Sor(string baslik, string etiket, string deger)
        {
            using (var f = new Form { Text = baslik, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(460, 120), Font = Font, ShowInTaskbar = false })
            {
                f.Controls.Add(new Label { Text = etiket, Location = new Point(14, 14), AutoSize = true });
                var t = new TextBox { Text = deger ?? "", Location = new Point(14, 38), Size = new Size(432, 26) };
                var tamam = new Button { Text = Dil.T("Kaydet", "Save", "Speichern"), Location = new Point(260, 78), Size = new Size(90, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.OK };
                var iptal = new Button { Text = Dil.T("İptal", "Cancel", "Abbrechen"), Location = new Point(356, 78), Size = new Size(90, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.Cancel };
                f.Controls.AddRange(new Control[] { t, tamam, iptal });
                f.AcceptButton = tamam; f.CancelButton = iptal;
                Tema.Uygula(f);
                return f.ShowDialog(this) == DialogResult.OK ? t.Text : null;
            }
        }

        // ---- v5.4: saat ülkeleri ----
        int SaatSira(string kod) { return kod == "elle" ? SaatUlke.Liste.Length + 1 : SaatUlke.Sira(kod) + 1; }
        void SaatElleYaz(int k) { cmbSaat[k].Items[cmbSaat[k].Items.Count - 1] = saatElleAd[k] != "" ? Dil.T("Elle: ", "Custom: ", "Eigene: ") + saatElleAd[k] + " " + SaatUlke.Fark(saatElleFark[k]) : Dil.T("Elle…", "Custom…", "Eigene…"); }
        void SaatDoldur()
        {
            saatElleAd[0] = A.Saat1Ad; saatElleAd[1] = A.Saat2Ad; saatElleFark[0] = A.Saat1Fark; saatElleFark[1] = A.Saat2Fark;
            for (int k = 0; k < 2; k++) { SaatElleYaz(k); cmbSaat[k].SelectedIndex = saatOnceki[k] = SaatSira(k == 0 ? A.Saat1 : A.Saat2); }
        }
        void SaatTopla()
        {
            Func<int, string> kod = k => { int i = cmbSaat[k].SelectedIndex; return i <= 0 ? "" : i > SaatUlke.Liste.Length ? "elle" : SaatUlke.Liste[i - 1][0]; };
            A.Saat1 = kod(0); A.Saat2 = kod(1); A.Saat1Ad = saatElleAd[0]; A.Saat2Ad = saatElleAd[1]; A.Saat1Fark = saatElleFark[0]; A.Saat2Fark = saatElleFark[1];
        }
        // "Elle…": ekranda görünecek ad + GMT farkı (yaz / kış saati kendiliğinden değişmez)
        bool SaatElleSor(int k)
        {
            using (var f = new Form { Text = Dil.T("Saat (elle)", "Clock (custom)", "Uhr (eigene)"), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(420, 176), Font = Font, ShowInTaskbar = false })
            {
                f.Controls.Add(new Label { Text = Dil.T("Ekranda görünecek ad (örn. NY, Roma)", "Name on screen (e.g. NY, Rome)", "Name im Bild (z. B. NY, Rom)"), Location = new Point(14, 14), AutoSize = true });
                var t = new TextBox { Text = saatElleAd[k], Location = new Point(14, 38), Size = new Size(160, 26), MaxLength = 8 };
                f.Controls.Add(new Label { Text = Dil.T("GMT farkı (saat)", "GMT offset (hours)", "GMT-Abstand (Stunden)"), Location = new Point(200, 14), AutoSize = true });
                var n = new NumericUpDown { Minimum = -12, Maximum = 14, DecimalPlaces = 1, Increment = 0.5m, Value = saatElleFark[k] / 60m, Location = new Point(200, 38), Size = new Size(90, 26) };
                f.Controls.Add(new Label { Text = Dil.T("Yaz / kış saatinde kendiliğinden değişmez.", "Does not change for daylight saving time.", "Ändert sich bei Sommer-/Winterzeit nicht."), Location = new Point(14, 82), AutoSize = true, ForeColor = Color.Gray });
                var tamam = new Button { Text = Dil.T("Tamam", "OK", "OK"), Location = new Point(220, 130), Size = new Size(90, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.OK };
                var iptal = new Button { Text = Dil.T("İptal", "Cancel", "Abbrechen"), Location = new Point(316, 130), Size = new Size(90, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.Cancel };
                f.Controls.AddRange(new Control[] { t, n, tamam, iptal });
                f.AcceptButton = tamam; f.CancelButton = iptal;
                Tema.Uygula(f);
                if (f.ShowDialog(this) != DialogResult.OK || t.Text.Trim() == "") return false;
                saatElleAd[k] = t.Text.Trim(); saatElleFark[k] = (int)Math.Round(n.Value * 60);
                SaatElleYaz(k); Degisti();
                return true;
            }
        }

        // ---- Ayarları dışa / içe aktar ----
        void DisaAktar()
        {
            Topla();
            bool anahtar = false;
            if (A.YtAnahtar != "")
                using (var f = new Form { Text = Dil.T("Ayarları dışa aktar", "Export settings", "Einstellungen exportieren"), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(520, 150), Font = Font, ShowInTaskbar = false })
                {
                    f.Controls.Add(new Label { Location = new Point(14, 14), Size = new Size(492, 56), Text = Dil.T("Dosyaya ayarlar, konuk listesi, hazır ayarlar ve logonuz yazılır. YouTube API anahtarı kişiseldir; dosyayı başkasına verecekseniz eklemeyin.", "The file holds settings, guest list, presets and your logo. The YouTube API key is personal; don't include it if you give the file to someone else.", "Die Datei enthält Einstellungen, Gästeliste, Vorlagen und Ihr Logo. Der YouTube-API-Schlüssel ist persönlich; nicht einschließen, wenn Sie die Datei weitergeben.") });
                    var chk = new CheckBox { Text = Dil.T("YouTube API anahtarını da ekle", "Include the YouTube API key", "YouTube-API-Schlüssel einschließen"), Location = new Point(14, 76), AutoSize = true };
                    var tamam = new Button { Text = Dil.T("Devam…", "Continue…", "Weiter…"), Location = new Point(320, 108), Size = new Size(96, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.OK };
                    var iptal = new Button { Text = Dil.T("İptal", "Cancel", "Abbrechen"), Location = new Point(422, 108), Size = new Size(84, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.Cancel };
                    f.Controls.AddRange(new Control[] { chk, tamam, iptal });
                    f.AcceptButton = tamam; f.CancelButton = iptal;
                    Tema.Uygula(f);
                    if (f.ShowDialog(this) != DialogResult.OK) return;
                    anahtar = chk.Checked;
                }
            using (var d = new SaveFileDialog
            {
                Title = Dil.T("Ayarları dışa aktar", "Export settings", "Einstellungen exportieren"),
                Filter = "vMix Panel (*.vmp)|*.vmp|" + Dil.T("Tüm dosyalar", "All files", "Alle Dateien") + " (*.*)|*.*",
                FileName = "vMix Panel " + DateTime.Now.ToString("yyyy-MM-dd") + ".vmp"
            })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    File.WriteAllLines(d.FileName, Depo.DisaAktar(A, anahtar).ToArray(), new UTF8Encoding(false));
                    lblAltDurum.Text = Dil.T("Dışa aktarıldı: ", "Exported: ", "Exportiert: ") + d.FileName + (anahtar ? Dil.T("  (API anahtarı dahil)", "  (API key included)", "  (mit API-Schlüssel)") : "");
                }
                catch (Exception ex) { lblAltDurum.Text = ex.Message; }
            }
        }

        void IceAktar()
        {
            using (var d = new OpenFileDialog
            {
                Title = Dil.T("Ayarları içe aktar", "Import settings", "Einstellungen importieren"),
                Filter = "vMix Panel (*.vmp; *.vgp)|*.vmp;*.vgp|" + Dil.T("Tüm dosyalar", "All files", "Alle Dateien") + " (*.*)|*.*"
            })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                Ayar b;
                try { b = Depo.IceAktar(File.ReadAllLines(d.FileName, Encoding.UTF8), Path.Combine(Path.GetDirectoryName(AyarDosyasi), "Logolar")); }
                catch (Exception ex) { lblAltDurum.Text = ex.Message; return; }
                if (b == null) { MessageBox.Show(this, Dil.T("Bu dosya vMix Panel'den dışa aktarılmış bir ayar dosyası değil.", "This file is not a settings file exported from vMix Panel.", "Diese Datei ist keine aus vMix Panel exportierte Einstellungsdatei."), Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (MessageBox.Show(this, Dil.T("Şu anki ayarlar, konuk listesi ve hazır ayarlar dosyadakilerle değiştirilecek. Dil ve tema kalır. Devam edilsin mi?", "Current settings, guest list and presets will be replaced by the file. Language, theme and approved YouTube comments stay. Continue?", "Aktuelle Einstellungen, Gästeliste und Vorlagen werden durch die Datei ersetzt. Sprache, Thema und freigegebene YouTube-Kommentare bleiben. Fortfahren?"),
                        Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                Topla();
                // Bu bilgisayara ait olanlar: dosyada yoksa ya da burada geçersizse eskisi kalır
                if (b.YtAnahtar == "") b.YtAnahtar = A.YtAnahtar;
                if (b.Klasor == "" || !Directory.Exists(b.Klasor)) b.Klasor = A.Klasor;
                bool once = A.Icerde;
                A = b;
                Doldur();
                sonIcerde = once;
                Kaydet();
                KontrolBaslat();
                Degisti();
                lblAltDurum.Text = Dil.T("İçe aktarıldı: ", "Imported: ", "Importiert: ") + Path.GetFileName(d.FileName) + Dil.T(" · yayına göndermek için F5", " · press F5 to send to air", " · F5 zum Senden");
                IsimlikKontrol();
            }
        }

        // Fabrika ayarları: isimler, konuk listesi, yazılar, renkler, logo, klasör, YouTube bilgileri silinir; dil ve tema kalır
        void AyarlariSifirla()
        {
            var c = MessageBox.Show(this,
                Dil.T("Bütün ayarlar ilk kurulum haline dönecek:\n\n• konuk isimleri ve konuk listesi\n• yayın bilgileri, renkler, yazı tipleri, logo\n• hazır ayarlar\n• şablon klasörü\n• YouTube bağlantısı, API anahtarı ve yorumlar\n\nDil ve tema korunur. Bu işlem geri alınamaz. Devam edilsin mi?",
                      "All settings will return to first-run state:\n\n• guest names and guest list\n• broadcast details, colours, fonts, logo\n• presets\n• template folder\n• YouTube link, API key and comments\n\nLanguage and theme are kept. This cannot be undone. Continue?",
                      "Alle Einstellungen werden auf den Erststart zurückgesetzt:\n\n• Gästenamen und Gästeliste\n• Sendungsangaben, Farben, Schriften, Logo\n• Vorlagen\n• Vorlagenordner\n• YouTube-Link, API-Schlüssel und Kommentare\n\nSprache und Thema bleiben erhalten. Dies kann nicht rückgängig gemacht werden. Fortfahren?"),
                Dil.T("Ayarları sıfırla", "Reset settings", "Einstellungen zurücksetzen"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (c != DialogResult.Yes) return;
            YorumIzleyici.Durdur();
            YorumIzleyici.Temizle();
            sonYtAdres = null;
            A = new Ayar();
            Doldur();
            degisti = false;
            YenidenAc();
        }

        void YorumlariYenile()
        {
            yorumSurum = YorumIzleyici.Surum;
            btnYtBaslat.Text = YorumIzleyici.Calisiyor ? Dil.T("■  Durdur", "■  Stop", "■  Stoppen") : Dil.T("▶  Yorumları al", "▶  Get comments", "▶  Kommentare holen");
            btnYtBaslat.BackColor = YorumIzleyici.Calisiyor ? Color.FromArgb(200, 60, 60) : Mavi;
            lblYtDurum.Text = YorumIzleyici.Durum == "" ? Dil.T("Yayın bağlantısını yapıştırıp \"Yorumları al\"a basın. Yorumlar 10 saniyede bir gelir.", "Paste the stream link and press \"Get comments\". Comments arrive every 10 seconds.", "Stream-Link einfügen und \"Kommentare holen\" drücken. Kommentare kommen alle 10 Sekunden.") : YorumIzleyici.Durum;
            lblYtDurum.ForeColor = YorumIzleyici.Hatali ? Tema.Kirmizi : YorumIzleyici.Calisiyor ? Tema.Yesil : Tema.Ikincil;

            var secili = new HashSet<string>(lvGelen.SelectedItems.Cast<ListViewItem>().Select(x => ((Yorum)x.Tag).Id));
            var l = YorumIzleyici.Liste();
            l.Reverse();
            yorumYenileniyor = true;
            lvGelen.BeginUpdate();
            lvGelen.Items.Clear();
            foreach (var y in l)
            {
                if (YorumIzleyici.Gizli.Contains(y.Id)) continue;
                var it = new ListViewItem(new[] { y.Zaman.ToString("HH:mm"), y.Ad, (y.Tutar != "" ? "★ " + y.Tutar + "  " : "") + y.Metin }) { Tag = y };
                if (secili.Contains(y.Id)) it.Selected = true;
                lvGelen.Items.Add(it);
            }
            lvGelen.EndUpdate();
            yorumYenileniyor = false;
        }

        void YorumGizle()
        {
            foreach (ListViewItem it in lvGelen.SelectedItems) YorumIzleyici.Gizli.Add(((Yorum)it.Tag).Id);
            YorumlariYenile();
        }

        // v3.1: logo ve arka plan Görünüm sekmesinin "Logo ve arka plan" bölümünde
        void LogoArkaSayfasi(Panel p)
        {
            p.Controls.Add(new Label { Text = "Logo", Location = new Point(12, 12), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            cmbLogo = new ComboBox { Location = new Point(12, 40), Size = new Size(300, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbLogo.Items.AddRange(new object[] { Dil.T("technoscope · yuvarlak", "technoscope · round", "technoscope · rund"), Dil.T("technoscope · yatay banner", "technoscope · wide banner", "technoscope · breites Banner"), Dil.T("Kendi logom", "My own logo", "Eigenes Logo") });
            btnLogoSec = new Button { Text = Dil.T("Dosya seç…", "Choose file…", "Datei wählen…"), Location = new Point(12, 74), Size = new Size(140, 30), FlatStyle = FlatStyle.System };
            cmbSekil = new ComboBox { Location = new Point(162, 76), Size = new Size(150, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSekil.Items.AddRange(new object[] { Dil.T("Yuvarlak", "Round", "Rund"), Dil.T("Yatay", "Wide", "Breit") });
            lblLogo = new Label { Location = new Point(12, 112), Size = new Size(400, 20), ForeColor = Tema.Ikincil, AutoEllipsis = true, Tag = "sabit" };
            p.Controls.AddRange(new Control[] { cmbLogo, btnLogoSec, cmbSekil, lblLogo });
            var btnEkLogo = new Button { Text = Dil.T("Ek logo…", "Extra logo…", "Zusatzlogo…"), Location = new Point(322, 38), Size = new Size(140, 30), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnEkLogo, Dil.T("Kendi logonuzu ekleyin ve istediğiniz yere koyun (alt banttaki logo da kalır)", "Add your own logo anywhere on the picture (the bar logo stays)", "Eigenes Logo frei platzieren (Leistenlogo bleibt)"));
            btnEkLogo.Click += (o, e) => EkLogoPenceresi();
            p.Controls.Add(btnEkLogo);

            // ---- Arka plan: şeffaf / düz renk / iki renkli geçiş / resim ----
            int ax = 480;
            p.Controls.Add(new Label { Text = Dil.T("Arka plan", "Background", "Hintergrund"), Location = new Point(ax, 12), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            cmbArka = new ComboBox { Location = new Point(ax, 40), Size = new Size(260, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArka.Items.AddRange(new object[] { Dil.T("Şeffaf (vMix'te altındakiler görünür)", "Transparent (vMix shows what's below)", "Transparent (vMix zeigt Darunterliegendes)"), Dil.T("Düz renk", "Solid colour", "Einfarbig"), Dil.T("İki renkli geçiş", "Two-colour gradient", "Zweifarbiger Verlauf"), Dil.T("Resim", "Image", "Bild") });
            btnArka1 = new Button { Location = new Point(ax, 74), Size = new Size(30, 26), FlatStyle = FlatStyle.Flat, Tag = "sabit" };
            txtArka1 = new TextBox { Location = new Point(ax + 34, 74), Size = new Size(84, 26), Font = new Font("Consolas", 9.5f) };
            btnArka2 = new Button { Location = new Point(ax + 130, 74), Size = new Size(30, 26), FlatStyle = FlatStyle.Flat, Tag = "sabit" };
            txtArka2 = new TextBox { Location = new Point(ax + 164, 74), Size = new Size(84, 26), Font = new Font("Consolas", 9.5f) };
            btnArkaResim = new Button { Text = Dil.T("Resim seç…", "Choose image…", "Bild wählen…"), Location = new Point(ax + 262, 72), Size = new Size(130, 30), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnArka1, Dil.T("1. renk (tıkla: seç)", "Colour 1 (click to pick)", "Farbe 1 (Klick: wählen)"));
            ipucu.SetToolTip(btnArka2, Dil.T("2. renk, geçiş için (tıkla: seç)", "Colour 2, for the gradient (click to pick)", "Farbe 2, für den Verlauf (Klick: wählen)"));
            btnArka1.Click += (o, e) => ArkaRenkSec(txtArka1);
            btnArka2.Click += (o, e) => ArkaRenkSec(txtArka2);
            btnArkaResim.Click += (o, e) => ArkaResimSec();
            p.Controls.AddRange(new Control[] { cmbArka, btnArka1, txtArka1, btnArka2, txtArka2, btnArkaResim });
            // Hazır renkler: tık = 1. renk, Shift + tık = 2. renk
            var hazirRenk = new[] { "#000000", "#0B1424", "#0D2A5C", "#1565C0", "#00838F", "#1B5E20", "#B71C1C", "#F9A825", "#4A148C", "#263238", "#FFFFFF" };
            for (int i = 0; i < hazirRenk.Length; i++)
            {
                string hr = hazirRenk[i];
                var b = new Button { Location = new Point(ax + i * 28, 108), Size = new Size(24, 22), FlatStyle = FlatStyle.Flat, BackColor = ColorTranslator.FromHtml(hr), Tag = "sabit", TabStop = false, Cursor = Cursors.Hand };
                b.FlatAppearance.BorderColor = Color.FromArgb(120, 130, 145);
                ipucu.SetToolTip(b, hr + Dil.T("  ·  Shift + tık: 2. renk", "  ·  Shift + click: colour 2", "  ·  Umschalt + Klick: Farbe 2"));
                b.Click += (o, e) =>
                {
                    bool ikinci = (ModifierKeys & Keys.Shift) != 0;
                    (ikinci ? txtArka2 : txtArka1).Text = hr;
                    if (cmbArka.SelectedIndex == 0 || cmbArka.SelectedIndex == 3) cmbArka.SelectedIndex = ikinci ? 2 : 1;
                };
                p.Controls.Add(b);
            }
            lblArka = new Label { Location = new Point(ax, 136), Size = new Size(470, 20), ForeColor = Tema.Ikincil, AutoEllipsis = true, Tag = "sabit" };
            p.Controls.Add(lblArka);
            btnLogoSec.Click += (o, e) => LogoSec();
        }

        // ---- Sayfa 4: vMix (çözünürlük, şablon klasörü, adres, ayar dosyası) ----
        void LogoSayfasi(Panel p)
        {
            p.Controls.Add(new Label { Text = "vMix", Location = new Point(12, 158), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            p.Controls.Add(new Label { Text = Dil.T("Çözünürlük", "Resolution", "Auflösung"), Location = new Point(12, 191), AutoSize = true });
            cmbCoz = new ComboBox { Location = new Point(130, 188), Size = new Size(260, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCoz.Items.AddRange(new object[] { "2160p · 3840 × 2160 (4K)", "1080p · 1920 × 1080 (HD)" });
            p.Controls.Add(new Label { Text = Dil.T("Şablon klasörü", "Template folder", "Vorlagenordner"), Location = new Point(12, 227), AutoSize = true });
            txtKlasor = new TextBox { Location = new Point(130, 224), Size = new Size(560, 26), ReadOnly = true };
            var btnKlasor = new Button { Text = Dil.T("Seç…", "Choose…", "Wählen…"), Location = new Point(698, 223), Size = new Size(90, 28), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnKlasor, Dil.T("Şablonun duracağı klasörü seç", "Choose the folder for the template", "Ordner für die Vorlage wählen"));
            var btnKur = new Button { Text = Dil.T("Şablonu kur / yenile", "Install / refresh template", "Vorlage installieren"), Location = new Point(130, 260), Size = new Size(200, 32), FlatStyle = FlatStyle.System };
            var btnUrl = new Button { Text = Dil.T("vMix adresini kopyala", "Copy vMix address", "vMix-Adresse kopieren"), Location = new Point(338, 260), Size = new Size(200, 32), FlatStyle = FlatStyle.System };
            p.Controls.Add(new Label { Text = "URL", Location = new Point(12, 307), AutoSize = true });
            txtUrl = new TextBox { Location = new Point(130, 304), Size = new Size(658, 26), ReadOnly = true, Font = new Font("Consolas", 9f) };
            p.Controls.Add(Gri(Dil.T("vMix → Add Input → Web Browser → URL kutusuna yapıştırın. Width / Height çözünürlükle aynı olmalı (4096 değil 3840).",
                                     "Paste into vMix → Add Input → Web Browser → URL. Width / Height must match the resolution (3840, not 4096).",
                                     "In vMix → Add Input → Web Browser → URL einfügen. Width / Height wie die Auflösung (3840, nicht 4096)."), 130, 336));
            var btnTarayici = new Button { Text = Dil.T("Tarayıcıda aç", "Open in browser", "Im Browser öffnen"), Location = new Point(546, 260), Size = new Size(160, 32), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnTarayici, Dil.T("Grafiği varsayılan tarayıcıda (Chrome, Edge…) aç. Boyut uyarısı burada çıkmaz; o yalnızca vMix adresinde.", "Open the graphic in the default browser (Chrome, Edge…). The size warning does not appear here; only with the vMix address.", "Grafik im Standardbrowser öffnen (Chrome, Edge…). Der Größenhinweis erscheint hier nicht, nur mit der vMix-Adresse."));
            btnTarayici.Click += (o, e) => TarayicidaAc();
            var btnAgAdres = new Button { Text = Dil.T("Ağ adresi…", "Network address…", "Netzwerkadresse…"), Location = new Point(714, 260), Size = new Size(230, 32), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnAgAdres, Dil.T("Ağdaki başka bir bilgisayar, tablet ya da vMix için grafiğin adresini (http://192.168…) panoya kopyala", "Copy the graphic's address (http://192.168…) for another computer, tablet or vMix on the network", "Adresse der Grafik (http://192.168…) für einen anderen Rechner, Tablet oder vMix im Netzwerk kopieren"));
            btnAgAdres.Click += (o, e) => AgAdresiGoster();
            p.Controls.Add(btnAgAdres);
            p.Controls.AddRange(new Control[] { cmbCoz, txtKlasor, btnKlasor, btnKur, btnUrl, btnTarayici, txtUrl });

            p.Controls.Add(new Label { Text = Dil.T("Ayarlar", "Settings", "Einstellungen"), Location = new Point(12, 366), AutoSize = true, Font = new Font("Segoe UI Semibold", 10.5f) });
            var btnDisa = new Button { Text = Dil.T("Dışa aktar…", "Export…", "Exportieren…"), Location = new Point(130, 360), Size = new Size(150, 32), FlatStyle = FlatStyle.System };
            btnDisa.Click += (o, e) => DisaAktar();
            ipucu.SetToolTip(btnDisa, Dil.T("Ayarları, konuk listesini, hazır ayarları ve logoyu tek dosyaya yaz (yedek ya da başka bilgisayar için)", "Write settings, guest list, presets and logo into one file (backup or another computer)", "Einstellungen, Gästeliste, Vorlagen und Logo in eine Datei schreiben (Sicherung oder anderer Rechner)"));
            var btnIce = new Button { Text = Dil.T("İçe aktar…", "Import…", "Importieren…"), Location = new Point(286, 360), Size = new Size(150, 32), FlatStyle = FlatStyle.System };
            btnIce.Click += (o, e) => IceAktar();
            ipucu.SetToolTip(btnIce, Dil.T("Dışa aktarılmış dosyadan ayarları yükle", "Load settings from an exported file", "Einstellungen aus exportierter Datei laden"));
            var btnSifirla = new Button { Text = Dil.T("Ayarları sıfırla…", "Reset settings…", "Einstellungen zurücksetzen…"), Location = new Point(442, 360), Size = new Size(200, 32), FlatStyle = FlatStyle.System };
            btnSifirla.Click += (o, e) => AyarlariSifirla();
            var btnKisayol = new Button { Text = Dil.T("Masaüstüne kısayol oluştur", "Create desktop shortcut", "Desktop-Verknüpfung"), Location = new Point(648, 360), Size = new Size(200, 32), FlatStyle = FlatStyle.System };
            ipucu.SetToolTip(btnKisayol, Dil.T("Masaüstüne \"vMix Panel\" adlı kısayol koy. Güncellemeden sonra kısayol kendiliğinden yeni sürümü açar.",
                                               "Put a \"vMix Panel\" shortcut on the desktop. After an update it opens the new version by itself.",
                                               "Verknüpfung \"vMix Panel\" auf den Desktop legen. Nach einem Update öffnet sie von selbst die neue Version."));
            btnKisayol.Click += (o, e) =>
            {
                try { Guncelleme.MasaustuKisayolu(); lblAltDurum.Text = Dil.T("Masaüstüne \"vMix Panel\" kısayolu kondu.", "\"vMix Panel\" shortcut placed on the desktop.", "Verknüpfung \"vMix Panel\" auf dem Desktop angelegt."); }
                catch (Exception ex) { lblAltDurum.Text = Dil.T("Kısayol oluşturulamadı: ", "Could not create the shortcut: ", "Verknüpfung konnte nicht angelegt werden: ") + ex.Message; }
            };
            p.Controls.AddRange(new Control[] { btnDisa, btnIce, btnSifirla, btnKisayol });
            ipucu.SetToolTip(btnSifirla, Dil.T("İsimleri, listeyi, API anahtarını ve diğer bütün ayarları siler. Dil ve tema kalır.", "Clears names, list, API key and all other settings. Language and theme stay.", "Löscht Namen, Liste, API-Schlüssel und alle anderen Einstellungen. Sprache und Thema bleiben."));
            btnKlasor.Click += (o, e) => KlasorSec();
            btnKur.Click += (o, e) => SablonuKur(true);
            btnUrl.Click += (o, e) =>
            {
                if (txtUrl.Text == "") { KlasorSec(); return; }
                try { Clipboard.SetText(txtUrl.Text); } catch { }
                lblAltDurum.Text = Dil.T("Kopyalandı. vMix → Add Input → Web Browser → URL kutusuna yapıştırın; Width ve Height: ", "Copied. Paste into vMix → Add Input → Web Browser → URL; Width and Height: ", "Kopiert. In vMix → Add Input → Web Browser → URL einfügen; Width und Height: ") + CozYazi();
            };
            foreach (Control c in p.Controls) c.Top -= 146;
        }

        // Şablonu "?vmix" olmadan varsayılan tarayıcıda açar (bakmak için; boyut uyarısı çıkmaz)
        void TarayicidaAc()
        {
            if (string.IsNullOrEmpty(A.Klasor)) { KlasorSec(); if (string.IsNullOrEmpty(A.Klasor)) return; }
            string dosya = Path.Combine(A.Klasor, Cikti.SablonAdi);
            if (!File.Exists(dosya)) { Gonder(); if (!File.Exists(dosya)) return; }
            try
            {
                Process.Start(new ProcessStartInfo(dosya) { UseShellExecute = true });
                lblAltDurum.Text = Dil.T("Grafik tarayıcıda açıldı. Değişiklikleri görmek için önce \"Yayına gönder\"; tarayıcı kendiliğinden yenilenir.", "Graphic opened in the browser. Press \"Send to air\" to see changes; the browser updates by itself.", "Grafik im Browser geöffnet. Für Änderungen \"Auf Sendung\"; der Browser aktualisiert sich selbst.");
            }
            catch (Exception ex) { lblAltDurum.Text = ex.Message; }
        }

        // Ağ adresi penceresi: gerekirse ağdan erişimi açar; vMix ve tarayıcı adresleri kopyalanabilir kutularda
        void AgAdresiGoster()
        {
            if (!A.KontrolAcik || !A.KontrolAg || !KontrolSunucu.Calisiyor)
            {
                if (MessageBox.Show(this, Dil.T("Grafiğin ağdan açılabilmesi için \"Ağdan erişim\" açılacak. Ağdaki herkes grafiği görebilir ve Stream Deck komutlarını kullanabilir. Windows güvenlik duvarı izin isterse \"Özel ağ\" için izin verin.\n\nAçılsın mı?",
                        "\"Network access\" will be turned on so the graphic can be opened from the network. Anyone on the network can see the graphic and use the Stream Deck commands. If Windows Firewall asks, allow \"Private networks\".\n\nTurn it on?",
                        "\"Netzwerkzugriff\" wird eingeschaltet, damit die Grafik im Netzwerk geöffnet werden kann. Alle im Netzwerk können die Grafik sehen und die Stream-Deck-Befehle nutzen. Fragt die Windows-Firewall, \"Private Netzwerke\" zulassen.\n\nEinschalten?"),
                        Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                A.KontrolAcik = true; A.KontrolAg = true;
                Kaydet();
                KontrolBaslat();
                if (!KontrolSunucu.Calisiyor) { MessageBox.Show(this, Dil.T("Ağ adresi açılamadı: ", "Network address could not open: ", "Netzwerkadresse nicht verfügbar: ") + KontrolSunucu.Durum, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }
            if (string.IsNullOrEmpty(A.Klasor)) { KlasorSec(); if (string.IsNullOrEmpty(A.Klasor)) return; }
            if (!Cikti.Kurulu(A.Klasor)) Gonder();
            string ip = KontrolSunucu.YerelIp();
            if (ip == "") { MessageBox.Show(this, Dil.T("Bu bilgisayarın ağ adresi bulunamadı. Bilgisayar ağa (Wi-Fi / kablo) bağlı mı?", "Could not find this computer's network address. Is it connected (Wi-Fi / cable)?", "Netzwerkadresse dieses Rechners nicht gefunden. Ist er verbunden (WLAN / Kabel)?"), Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string temel = "http://" + ip + ":" + A.KontrolPort + "/grafik/";
            using (var f = new Form { Text = Dil.T("Grafiğin ağ adresi", "Network address of the graphic", "Netzwerkadresse der Grafik"), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(640, 250), Font = Font, ShowInTaskbar = false })
            {
                int y = 16;
                Action<string, string, string> satir = (baslik, adres, not) =>
                {
                    f.Controls.Add(new Label { Text = baslik, Location = new Point(16, y), AutoSize = true, Font = new Font(Font, FontStyle.Bold) });
                    var t = new TextBox { Text = adres, Location = new Point(16, y + 24), Size = new Size(500, 26), ReadOnly = true, Font = new Font("Consolas", 10f) };
                    var k = new Button { Text = Dil.T("Kopyala", "Copy", "Kopieren"), Location = new Point(524, y + 22), Size = new Size(100, 30), FlatStyle = FlatStyle.System };
                    k.Click += (o, e) =>
                    {
                        try { Clipboard.SetText(adres); } catch { return; }
                        t.Focus(); t.SelectAll();
                        k.Text = "✓ " + Dil.T("Kopyalandı", "Copied", "Kopiert");
                        lblAltDurum.Text = Dil.T("Kopyalandı: ", "Copied: ", "Kopiert: ") + adres;
                    };
                    f.Controls.Add(new Label { Text = not, Location = new Point(16, y + 54), AutoSize = true, ForeColor = Color.FromArgb(60, 70, 85) });
                    f.Controls.AddRange(new Control[] { t, k });
                    y += 84;
                };
                satir(Dil.T("vMix için (Web Browser girişi → URL)", "For vMix (Web Browser input → URL)", "Für vMix (Web-Browser-Eingang → URL)"), temel + "?vmix",
                      "Width / Height: " + CozYazi());
                satir(Dil.T("Tarayıcıda bakmak için (Chrome, tablet, telefon)", "For viewing in a browser (Chrome, tablet, phone)", "Zum Ansehen im Browser (Chrome, Tablet, Handy)"), temel,
                      Dil.T("Paylaşacağınız kişiye bunu gönderin.", "Send this one to the person you share with.", "Diese Adresse weitergeben."));
                satir(Dil.T("Uzaktan kontrol (telefon / tablet: isimlikleri aç / kapat)", "Remote control (phone / tablet: straps on / off)", "Fernsteuerung (Handy / Tablet: Bauchbinden an / aus)"), "http://" + ip + ":" + A.KontrolPort + "/",
                      Dil.T("Bunu sadece yayını yöneten kişiye verin.", "Give this only to the person running the show.", "Nur an die Person geben, die die Sendung steuert."));
                f.Controls.Add(new Label { Text = Dil.T("Yalnızca aynı ağdaki (aynı modem / Wi-Fi) cihazlarda ve bu programı açıkken çalışır.", "Works only on the same network (same router / Wi-Fi) while this program is running.", "Funktioniert nur im selben Netzwerk (gleicher Router / WLAN), solange dieses Programm läuft."), Location = new Point(16, y + 2), AutoSize = true });
                var kapat = new Button { Text = Dil.T("Kapat", "Close", "Schließen"), Location = new Point(524, y - 4), Size = new Size(100, 30), FlatStyle = FlatStyle.System, DialogResult = DialogResult.Cancel };
                f.Controls.Add(kapat);
                f.CancelButton = kapat;
                f.ClientSize = new Size(640, y + 40);
                Tema.Uygula(f);
                f.ShowDialog(this);
            }
        }

        string CozYazi() { return cmbCoz.SelectedIndex == 1 ? "1920 × 1080" : "3840 × 2160"; }

        // ---- Ayar ↔ ekran ----
        void Doldur()
        {
            yukleniyor = true;
            nudSayi.Value = A.Sayi;
            cmbOran.SelectedIndex = 1;
            if (cmbBos != null) { cmbBos.SelectedIndex = Math.Max(0, Math.Min(4, A.BosYer)); dsfOnizleme.Invalidate(); }
            bosYerTazele();
            DuzenleriDoldur();
            SatirlariGoster();
            for (int i = 0; i < Ayar.EnFazla; i++) { txtAd[i].Text = A.K[i].Ad; txtUnvan[i].Text = A.K[i].Unvan; chkGoster[i].Checked = A.K[i].Goster; }
            txtEtiket.Text = A.GundemEtiketi; txtBaslik.Text = A.Baslik; chkBaslikOrta.Checked = A.BaslikOrtada; txtKayan.Text = A.Kayan; nudSure.Value = Math.Max(5, Math.Min(300, A.KayanSure));
            txtUst.Text = A.UstEtiket; chkUst.Checked = A.UstGoster; txtCanli.Text = A.CanliEtiketi; chkCanli.Checked = A.CanliGoster;
            chkSaat.Checked = A.SaatGoster; SaatDoldur(); txtYer.Text = A.Yer; chkYer.Checked = A.YerGoster;
            Func<int, int> ki = v => v >= 4 ? 2 : Math.Min(1, v);
            cmbUstYer.SelectedIndex = ki(A.UstKonum); cmbCanliYer.SelectedIndex = ki(A.CanliKonum); cmbSaatYer.SelectedIndex = ki(A.SaatKonum); cmbYerYer.SelectedIndex = ki(A.YerKonum);
            chkRss.Checked = A.KaynakRss; txtRss.Text = A.RssAdres; chkDoviz.Checked = A.KaynakDoviz;
            if (!Demo) KaynakAyarla();
            for (int i = 0; i < txtRenk.Length; i++) { txtRenk[i].Text = A.Renk[i]; btnRenk[i].BackColor = ColorTranslator.FromHtml(A.Renk[i]); }
            cmbIsimFont.Text = A.IsimFont; cmbUnvanFont.Text = A.UnvanFont; cmbBilgiFont.Text = A.BilgiFont; chkAbone.Checked = A.AboneGoster; nudAbone.Value = Math.Max(1, Math.Min(120, A.AboneAralik)); nudBoyut.Value = Math.Max(50, Math.Min(200, A.IsimBoyutu)); nudUnvanBoyut.Value = Math.Max(50, Math.Min(200, A.UnvanBoyutu)); cmbUnvanYeri.SelectedIndex = Math.Max(0, Math.Min(1, A.UnvanYeri));
            cmbArka.SelectedIndex = Math.Max(0, Math.Min(3, A.ArkaPlan)); txtArka1.Text = A.ArkaRenk1; txtArka2.Text = A.ArkaRenk2; ArkaDurumu();
            nudKalinlik.Value = A.CerceveKalinlik; nudRadius.Value = A.CerceveRadius; chkKose.Checked = A.KoseVurgu; chkParlama.Checked = A.Parlama;
            cmbLogo.SelectedIndex = A.Logo; cmbSekil.SelectedIndex = A.OzelSekil; cmbCoz.SelectedIndex = A.Cozunurluk;
            chkOto.Checked = A.Otomatik;
            nudKayanBoyut.Value = Math.Max(60, Math.Min(150, A.KayanBoyutu)); chkKayan.Checked = A.KayanGoster; nudKartSure.Value = Math.Max(0, Math.Min(600, A.KartSure)); nudSoruBoyut.Value = Math.Max(60, Math.Min(200, A.SoruBoyutu));
            nudGundemBoyut.Value = Math.Max(60, Math.Min(250, A.GundemBoyutu)); nudEtiketBoyut.Value = Math.Max(60, Math.Min(250, A.EtiketBoyutu)); cmbIsimlik.SelectedIndex = Math.Max(0, Math.Min(2, A.IsimlikYeri));
            sonIcerde = A.Icerde;
            HazirlariYenile(null);
            SablonlariYenile(null);
            KontrolDurumu();
            ayarKutulariniYaz();
            txtYtAdres.Text = A.YtAdres; txtYtAnahtar.Text = A.YtAnahtar;
            ListeleriYenile();
            KlasorGoster();
            LogoDurumu();
            onizleme.Invalidate();
            yukleniyor = false;
            degisti = false;
            if (string.IsNullOrEmpty(A.Klasor)) Durum(Dil.T("Önce şablon klasörünü seçin (vMix sekmesi)", "First choose the template folder (vMix tab)", "Zuerst den Vorlagenordner wählen (Reiter vMix)"), Turuncu);
            else if (!Cikti.Kurulu(A.Klasor)) Durum(Dil.T("Şablon bu klasörde yok; \"Yayına gönder\" kurar", "Template not in this folder; \"Send to air\" installs it", "Vorlage fehlt im Ordner; \"Auf Sendung\" installiert sie"), Turuncu);
            else if (Cikti.Eski(A.Klasor)) Durum(Dil.T("Klasördeki şablon eski: \"Şablonu kur / yenile\"", "Template in the folder is outdated: \"Install / refresh template\"", "Vorlage im Ordner ist veraltet: \"Vorlage installieren\""), Turuncu);
            else Durum(Dil.T("Hazır", "Ready", "Bereit"), Metin);
        }

        void Topla()
        {
            A.Sayi = (int)nudSayi.Value; DuzenAl(); A.Oran = 1;
            for (int i = 0; i < Ayar.EnFazla; i++) { A.K[i].Ad = txtAd[i].Text.Trim(); A.K[i].Unvan = txtUnvan[i].Text.Trim(); A.K[i].Goster = chkGoster[i].Checked; }
            A.GundemEtiketi = txtEtiket.Text.Trim(); A.Baslik = txtBaslik.Text.Trim().Length == 0 ? "" : txtBaslik.Text.TrimEnd('\r', '\n'); /* v4.5: yazılan boşluklar korunur */ A.BaslikOrtada = chkBaslikOrta.Checked; A.Kayan = txtKayan.Text.Trim(); A.KayanSure = (int)nudSure.Value;
            A.UstEtiket = txtUst.Text.Trim(); A.UstGoster = chkUst.Checked; A.CanliEtiketi = txtCanli.Text.Trim(); A.CanliGoster = chkCanli.Checked;
            A.SaatGoster = chkSaat.Checked; SaatTopla(); A.Yer = txtYer.Text.Trim(); A.YerGoster = chkYer.Checked;
            Func<ComboBox, int> kd = c => c.SelectedIndex == 2 ? 4 : Math.Max(0, c.SelectedIndex);
            A.UstKonum = kd(cmbUstYer); A.CanliKonum = kd(cmbCanliYer); A.SaatKonum = 4; A.YerKonum = kd(cmbYerYer);
            A.KaynakRss = chkRss.Checked; A.RssAdres = txtRss.Text.Trim(); A.KaynakDoviz = chkDoviz.Checked;
            for (int i = 0; i < txtRenk.Length; i++) A.Renk[i] = Cikti.Hex(txtRenk[i].Text, A.Renk[i]);
            A.IsimFont = cmbIsimFont.Text.Trim(); A.UnvanFont = cmbUnvanFont.Text.Trim(); A.BilgiFont = cmbBilgiFont.Text.Trim(); A.AboneGoster = chkAbone.Checked; A.AboneAralik = (int)nudAbone.Value; A.IsimBoyutu = (int)nudBoyut.Value; A.UnvanBoyutu = (int)nudUnvanBoyut.Value; A.UnvanYeri = Math.Max(0, cmbUnvanYeri.SelectedIndex);
            A.ArkaPlan = Math.Max(0, cmbArka.SelectedIndex); A.ArkaRenk1 = Cikti.Hex(txtArka1.Text, A.ArkaRenk1); A.ArkaRenk2 = Cikti.Hex(txtArka2.Text, A.ArkaRenk2);
            A.CerceveKalinlik = (int)nudKalinlik.Value; A.CerceveRadius = (int)nudRadius.Value; A.KoseVurgu = chkKose.Checked; A.Parlama = chkParlama.Checked;
            A.Logo = Math.Max(0, cmbLogo.SelectedIndex); A.OzelSekil = Math.Max(0, cmbSekil.SelectedIndex); A.Cozunurluk = Math.Max(0, cmbCoz.SelectedIndex);
            A.Otomatik = chkOto.Checked;
            A.KayanBoyutu = (int)nudKayanBoyut.Value; A.KayanGoster = chkKayan.Checked; A.KartSure = (int)nudKartSure.Value;
            A.GundemBoyutu = (int)nudGundemBoyut.Value; A.EtiketBoyutu = (int)nudEtiketBoyut.Value; A.IsimlikYeri = Math.Max(0, cmbIsimlik.SelectedIndex);
            A.YtAdres = txtYtAdres.Text.Trim(); A.YtAnahtar = txtYtAnahtar.Text.Trim();
        }

        void Kaydet()
        {
            if (Demo) return;
            if (yukluHazir != null) A.SonHazir = yukluHazir;
            try { Depo.Kaydet(AyarDosyasi, A); } catch { }
        }

        void Degisti()
        {
            if (yukleniyor) return;
            degisti = true;
            if (chkOto.Checked) { gecikme.Stop(); gecikme.Start(); }
            else Durum(Dil.T("● Gönderilmemiş değişiklik var (F5)", "● Unsent changes (F5)", "● Nicht gesendete Änderungen (F5)"), Turuncu);
        }

        void Durum(string t, Color c) { lblDurum.Text = t; lblDurum.ForeColor = c; }

        // ---- Gönder ----
        void Gonder()
        {
            gecikme.Stop();
            Topla();
            if (string.IsNullOrEmpty(A.Klasor))
            {
                KlasorSec();
                if (string.IsNullOrEmpty(A.Klasor)) return;
            }
            try
            {
                bool yeniKurulum = !Cikti.Kurulu(A.Klasor);
                Cikti.Yaz(A);
                Kaydet();
                degisti = false;
                Durum("✓ " + Dil.T("Gönderildi ", "Sent ", "Gesendet ") + DateTime.Now.ToString("HH:mm:ss"), Tema.Yesil);
                if (konumUyarisi && !yeniKurulum && !Cikti.Eski(A.Klasor)) lblAltDurum.Text = uyariMetni;   // gönderince uyarı silinmez
                else lblAltDurum.Text = yeniKurulum
                    ? Dil.T("Şablon kuruldu. vMix'e eklemek için \"vMix → vMix adresini kopyala\"ya basın.", "Template installed. Use \"vMix → Copy vMix address\" to add it to vMix.", "Vorlage installiert. Mit \"vMix → vMix-Adresse kopieren\" in vMix einfügen.")
                    : Cikti.Eski(A.Klasor)
                    ? Dil.T("Gönderildi, ama klasördeki şablon eski: yeni özellikler için \"Şablonu kur / yenile\" ve vMix'te bir kez Reload.", "Sent, but the template in the folder is outdated: \"Install / refresh template\" and Reload once in vMix.", "Gesendet, aber die Vorlage ist veraltet: \"Vorlage installieren\" und in vMix einmal Reload.")
                    : Dil.T("vMix'teki grafik yaklaşık 1 saniye içinde güncellenir.", "The graphic in vMix updates within about 1 second.", "Die Grafik in vMix aktualisiert sich in etwa 1 Sekunde.");
                KlasorGoster();
            }
            catch (Exception ex)
            {
                Durum("✗ " + Dil.T("Gönderilemedi", "Not sent", "Nicht gesendet"), Tema.Kirmizi);
                lblAltDurum.Text = ex.Message;
            }
        }

        // ---- Konuk listesi ----
        void ListeleriYenile()
        {
            for (int i = 0; i < Ayar.EnFazla; i++)
            {
                var c = cmbListe[i];
                c.BeginUpdate();
                c.Items.Clear();
                foreach (var k in A.Liste.OrderBy(x => x.Ad, StringComparer.Create(Dil.Kultur, true)))
                    c.Items.Add(new ListeOgesi { K = k });
                c.EndUpdate();
                for (int j = 0; j < c.Items.Count; j++)
                    if (string.Equals(((ListeOgesi)c.Items[j]).K.Ad, txtAd[i].Text.Trim(), StringComparison.CurrentCultureIgnoreCase)) { c.SelectedIndex = j; break; }
            }
        }

        class ListeOgesi
        {
            public Konuk K;
            public override string ToString() { return string.IsNullOrEmpty(K.Unvan) ? K.Ad : K.Ad + "  ·  " + K.Unvan; }
        }

        void ListedenSec(int i)
        {
            var o = cmbListe[i].SelectedItem as ListeOgesi;
            if (o == null) return;
            txtAd[i].Text = o.K.Ad;
            txtUnvan[i].Text = o.K.Unvan;
            chkGoster[i].Checked = true;
        }

        void ListeyeEkle(int i)
        {
            string ad = txtAd[i].Text.Trim(), unvan = txtUnvan[i].Text.Trim();
            if (ad == "") { lblAltDurum.Text = Dil.T("Önce bir isim yazın.", "Enter a name first.", "Zuerst einen Namen eingeben."); return; }
            var var_ = A.Liste.FirstOrDefault(x => string.Equals(x.Ad, ad, StringComparison.CurrentCultureIgnoreCase));
            if (var_ != null) var_.Unvan = unvan; else A.Liste.Add(new Konuk { Ad = ad, Unvan = unvan });
            Kaydet();
            yukleniyor = true; ListeleriYenile(); yukleniyor = false;
            lblAltDurum.Text = (var_ != null ? Dil.T("Listede güncellendi: ", "Updated in the list: ", "In der Liste aktualisiert: ") : Dil.T("Listeye eklendi: ", "Added to the list: ", "Zur Liste hinzugefügt: ")) + ad;
        }

        void ListedenSil(int i)
        {
            var o = cmbListe[i].SelectedItem as ListeOgesi;
            if (o == null) { lblAltDurum.Text = Dil.T("Silmek için önce listeden bir kişi seçin.", "Pick a person from the list first.", "Zuerst eine Person aus der Liste wählen."); return; }
            if (MessageBox.Show(this, o.K.Ad + Dil.T(" listeden silinsin mi?", " — remove from the list?", " aus der Liste löschen?"), Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            A.Liste.Remove(o.K);
            Kaydet();
            yukleniyor = true; ListeleriYenile(); yukleniyor = false;
            lblAltDurum.Text = Dil.T("Listeden silindi: ", "Removed from the list: ", "Aus der Liste gelöscht: ") + o.K.Ad;
        }

        // ---- Logo ----
        void LogoDurumu()
        {
            bool ozel = cmbLogo.SelectedIndex == 2;
            btnLogoSec.Enabled = ozel; cmbSekil.Enabled = ozel;
            if (!ozel) { lblLogo.Text = Dil.T("Şablonun içindeki technoscope logosu kullanılır.", "The technoscope logo inside the template is used.", "Das technoscope-Logo aus der Vorlage wird verwendet."); lblLogo.ForeColor = Tema.Ikincil; return; }
            if (string.IsNullOrEmpty(A.OzelLogo)) { lblLogo.Text = Dil.T("Logo dosyası seçilmedi", "No logo file chosen", "Keine Logodatei gewählt"); lblLogo.ForeColor = Turuncu; }
            else if (!File.Exists(A.OzelLogo)) { lblLogo.Text = Dil.T("Dosya bulunamadı: ", "File not found: ", "Datei nicht gefunden: ") + Path.GetFileName(A.OzelLogo); lblLogo.ForeColor = Turuncu; }
            else { lblLogo.Text = Path.GetFileName(A.OzelLogo); lblLogo.ForeColor = Metin; }
        }

        void LogoSec()
        {
            using (var d = new OpenFileDialog
            {
                Title = Dil.T("Logo seç", "Choose logo", "Logo wählen"),
                Filter = Dil.T("Resimler", "Images", "Bilder") + " (*.png;*.jpg;*.jpeg;*.webp;*.svg;*.gif)|*.png;*.jpg;*.jpeg;*.webp;*.svg;*.gif"
            })
            {
                if (!string.IsNullOrEmpty(A.OzelLogo)) try { d.InitialDirectory = Path.GetDirectoryName(A.OzelLogo); } catch { }
                if (d.ShowDialog(this) != DialogResult.OK) return;
                A.OzelLogo = d.FileName;
                try { using (var img = Image.FromFile(d.FileName)) cmbSekil.SelectedIndex = img.Width > img.Height * 1.6 ? 1 : 0; } catch { }
                LogoDurumu();
                Kaydet();
                Degisti();
            }
        }

        // ---- Klasör ve şablon ----
        void KlasorGoster()
        {
            txtKlasor.Text = A.Klasor;
            txtUrl.Text = Cikti.Url(A.Klasor);
        }

        void KlasorSec()
        {
            using (var d = new FolderBrowserDialog
            {
                Description = Dil.T("vMix şablonunun duracağı klasörü seçin. Program şablonu ve ayarlar.js dosyasını buraya yazar.",
                                    "Choose the folder for the vMix template. The program writes the template and ayarlar.js here.",
                                    "Ordner für die vMix-Vorlage wählen. Das Programm schreibt die Vorlage und ayarlar.js hierher."),
                ShowNewFolderButton = true
            })
            {
                if (!string.IsNullOrEmpty(A.Klasor) && Directory.Exists(A.Klasor)) d.SelectedPath = A.Klasor;
                if (d.ShowDialog(this) != DialogResult.OK) return;
                A.Klasor = d.SelectedPath;
                Kaydet();
                KlasorGoster();
                SablonuKur(false);
            }
        }

        void SablonuKur(bool soru)
        {
            if (string.IsNullOrEmpty(A.Klasor)) { KlasorSec(); return; }
            try
            {
                if (soru && Cikti.Kurulu(A.Klasor) && MessageBox.Show(this, Dil.T("Klasördeki şablon programdaki sürümle değiştirilsin mi? İsimler ve ayarlar korunur.", "Replace the template in the folder with the version in this program? Names and settings are kept.", "Vorlage im Ordner durch die Version aus dem Programm ersetzen? Namen und Einstellungen bleiben erhalten."),
                        Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                Cikti.SablonKur(A.Klasor);
                Topla();
                Cikti.Yaz(A);
                degisti = false;
                Durum("✓ " + Dil.T("Şablon kuruldu", "Template installed", "Vorlage installiert"), Tema.Yesil);
                lblAltDurum.Text = Dil.T("vMix'te girişe bir kez sağ tıklayıp Reload deyin. Yeni kurulumda: \"vMix adresini kopyala\", Width / Height: ", "Right-click the input in vMix and Reload once. New setup: \"Copy vMix address\", Width / Height: ", "In vMix einmal Rechtsklick → Reload. Neu: \"vMix-Adresse kopieren\", Width / Height: ") + CozYazi();
            }
            catch (Exception ex)
            {
                Durum("✗ " + Dil.T("Kurulamadı", "Not installed", "Nicht installiert"), Tema.Kirmizi);
                lblAltDurum.Text = ex.Message;
            }
        }

        // ---- Ekran görüntüsü için örnek veri ----
        void DemoDoldur()
        {
            A = new Ayar();
            string[] ad = { "Ayşe Demir", "Mehmet Kaya", "Kamil Özgen", "Elif Şahin", "Can Yıldız" };
            string[] un = { Dil.T("Ses Mühendisi", "Sound Engineer", "Toningenieurin"), Dil.T("Görüntü Yönetmeni", "Director of Photography", "Kameramann"), "Senior Broadcast Engineer", Dil.T("Yapımcı", "Producer", "Produzentin"), Dil.T("Işık Tasarımcısı", "Lighting Designer", "Lichtdesigner") };
            for (int i = 0; i < ad.Length; i++) { A.K[i].Ad = ad[i]; A.K[i].Unvan = un[i]; A.Liste.Add(new Konuk { Ad = ad[i], Unvan = un[i] }); }
            A.Sayi = 5; A.Duzen = "3,2";
            A.Baslik = Dil.T("IP tabanlı yayın sistemleri", "IP-based broadcast systems", "IP-basierte Sendesysteme");
            A.Kayan = Dil.T("CANLI YAYIN • YOUTUBE.COM/@TECHNOSCOPE_TV • SORULARINIZI YORUMLARA YAZIN", "LIVE • YOUTUBE.COM/@TECHNOSCOPE_TV • ASK YOUR QUESTIONS IN THE COMMENTS", "LIVE • YOUTUBE.COM/@TECHNOSCOPE_TV • FRAGEN IN DIE KOMMENTARE");
            A.GundemEtiketi = Dil.T("GÜNDEM", "TOPIC", "THEMA"); A.CanliEtiketi = Dil.T("CANLI", "LIVE", "LIVE");
            A.UstEtiket = Dil.T("TECHNOSCOPE • CANLI YAYIN STÜDYOSU", "TECHNOSCOPE • LIVE STUDIO", "TECHNOSCOPE • LIVE-STUDIO");
            A.Yer = "Bad Kreuznach"; A.YerGoster = true;
            A.Klasor = @"D:\vMix\Technoscope";
            A.YtAdres = "https://www.youtube.com/live/dQw4w9WgXcQ"; A.YtAnahtar = "AIzaSyDemo-Anahtar-0000000000000000";
            var ornek = new[]
            {
                new[] { "Ahmet Yılmaz", Dil.T("Harika yayın, Dante ile ilgili soruma da değinir misiniz?", "Great stream, could you also cover my Dante question?", "Toller Stream, könnt ihr auch meine Dante-Frage beantworten?") },
                new[] { "Zeynep K.", Dil.T("PTP grandmaster olarak ne öneriyorsunuz?", "What do you recommend as a PTP grandmaster?", "Was empfehlt ihr als PTP-Grandmaster?") },
                new[] { "BroadcastFan", Dil.T("Almanya'dan selamlar! 😍 :face-blue-smiling:", "Greetings from Germany! 😍 :face-blue-smiling:", "Grüße aus Deutschland! 😍 :face-blue-smiling:") },
                new[] { "Murat Ç.", Dil.T("ST 2110 ile NDI farkını anlatır mısınız?", "Can you explain ST 2110 vs NDI?", "Könnt ihr ST 2110 vs. NDI erklären?") },
                new[] { "Elif", Dil.T("Ses çok net, tebrikler 👏", "The audio is very clear, congrats 👏", "Der Ton ist sehr klar, Glückwunsch 👏") },
                new[] { "Kerem Aydın", Dil.T("vMix'te kaç kamera kullanıyorsunuz?", "How many cameras do you use in vMix?", "Wie viele Kameras nutzt ihr in vMix?") }
            };
            var gelen = new List<Yorum>();
            for (int i = 0; i < ornek.Length; i++) gelen.Add(new Yorum { Id = "demo" + i, Ad = ornek[i][0], Metin = ornek[i][1], Zaman = new DateTime(2026, 12, 4, 20, 22 + i, 0) });
            gelen[2].Tutar = "€5,00";
            YorumIzleyici.Ekle(gelen);
            YorumIzleyici.Calisiyor = true;
            YorumIzleyici.Durum = Dil.T("● Bağlı: Technoscope Canlı · IP yayın sistemleri · son kontrol 20:31:02", "● Connected: Technoscope Live · IP broadcast systems · last check 20:31:02", "● Verbunden: Technoscope Live · IP-Sendesysteme · letzte Prüfung 20:31:02");
            A.KartAd = gelen[1].Ad; A.KartMetin = gelen[1].Metin; A.KartYoutube = true; A.KartGoster = true; A.KartBitis = 0;
            A.IsimlikYeri = 2;
            A.Hazirlar.Add(Depo.HazirOlustur(A, Dil.T("Pazar sohbeti", "Sunday talk", "Sonntagsrunde")));
            A.Hazirlar.Add(Depo.HazirOlustur(A, Dil.T("Teknik söyleşi", "Tech interview", "Technik-Interview")));
            Doldur();
            txtKartAd.Text = A.KartAd; txtKartMetin.Text = A.KartMetin; chkKartYt.Checked = true;
            KartDurumu();
            SekmeSec(Program.SonSekme);
            if (Program.SonAlt >= 0) { if (Program.SonSekme == 1 && cikisAltSec != null) cikisAltSec(Program.SonAlt); else if (Program.SonSekme == 3 && gorunumBolumSec != null) gorunumBolumSec(Program.SonAlt); }
            Durum("✓ " + Dil.T("Gönderildi ", "Sent ", "Gesendet ") + "20:31:05", Tema.Yesil);
            lblAltDurum.Text = Dil.T("vMix'teki grafik yaklaşık 1 saniye içinde güncellenir.", "The graphic in vMix updates within about 1 second.", "Die Grafik in vMix aktualisiert sich in etwa 1 Sekunde.");
        }

        public void CizimeHazirla() { ActiveControl = btnGonder; Refresh(); Application.DoEvents(); }



        // ================= Sosyal medya ve iletişim =================
        internal static void Ac(string adres)
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", "\"" + adres + "\"") { UseShellExecute = true }); }
            catch
            {
                try { Process.Start(new ProcessStartInfo(adres) { UseShellExecute = true }); } catch { }
            }
        }

        static Bitmap Simge(int tur)
        {
            int s = 26;
            var b = new Bitmap(s, s);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                if (tur == 0)
                {
                    using (var yol = Yuvarlak(new Rectangle(1, 5, s - 2, s - 10), 6)) g.FillPath(new SolidBrush(Color.FromArgb(255, 0, 0)), yol);
                    g.FillPolygon(Brushes.White, new[] { new PointF(10.5f, 9), new PointF(10.5f, 17), new PointF(17.5f, 13) });
                }
                else if (tur == 1)
                {
                    using (var yol = Yuvarlak(new Rectangle(1, 1, s - 2, s - 2), 7))
                    using (var fr = new System.Drawing.Drawing2D.LinearGradientBrush(new Point(0, s), new Point(s, 0), Color.FromArgb(254, 218, 117), Color.FromArgb(150, 47, 191)))
                    {
                        fr.InterpolationColors = new System.Drawing.Drawing2D.ColorBlend
                        {
                            Colors = new[] { Color.FromArgb(254, 218, 117), Color.FromArgb(250, 126, 30), Color.FromArgb(214, 41, 118), Color.FromArgb(150, 47, 191) },
                            Positions = new[] { 0f, 0.3f, 0.6f, 1f }
                        };
                        g.FillPath(fr, yol);
                    }
                    using (var pen = new Pen(Color.White, 2f))
                    {
                        using (var yol = Yuvarlak(new Rectangle(6, 6, 14, 14), 4)) g.DrawPath(pen, yol);
                        g.DrawEllipse(pen, 9.5f, 9.5f, 7, 7);
                    }
                    g.FillEllipse(Brushes.White, 16.5f, 7.5f, 2.2f, 2.2f);
                }
                else
                {
                    g.FillEllipse(new SolidBrush(Color.FromArgb(24, 119, 242)), 1, 1, s - 2, s - 2);
                    using (var f = new Font("Arial", 15f, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("f", f, Brushes.White, new RectangleF(1, 3, s, s), sf);
                    }
                }
            }
            return b;
        }

        static System.Drawing.Drawing2D.GraphicsPath Yuvarlak(Rectangle r, int y)
        {
            var p = new System.Drawing.Drawing2D.GraphicsPath();
            int d = y * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }


        void SosyalEkle(Panel header, int x0)
        {
            var ipucu = new ToolTip();
            var liste = new[]
            {
                new { Tur = 0, Adres = YouTubeAdres, Yazi = Dil.T("YouTube'da abone ol", "Subscribe on YouTube", "Auf YouTube abonnieren") },
                new { Tur = 1, Adres = InstagramAdres, Yazi = Dil.T("Instagram'da takip et", "Follow on Instagram", "Auf Instagram folgen") },
                new { Tur = 2, Adres = FacebookAdres, Yazi = Dil.T("Facebook'ta takip et", "Follow on Facebook", "Auf Facebook folgen") },
            };
            int x = x0;
            foreach (var s in liste)
            {
                var pb = new PictureBox { Image = Simge(s.Tur), Location = new Point(x, 44), Size = new Size(26, 26), Cursor = Cursors.Hand, BackColor = Koyu };
                string adres = s.Adres;
                pb.Click += (o, e) => Ac(adres);
                ipucu.SetToolTip(pb, s.Yazi);
                header.Controls.Add(pb);
                x += 34;
            }
            var lnkMail = new LinkLabel { Text = Dil.T("İletişim", "Contact", "Kontakt"), AutoSize = true, Location = new Point(x0, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkMail.LinkClicked += (o, e) => MailAc();
            ipucu.SetToolTip(lnkMail, MailAdres);
            header.Controls.Add(lnkMail);
            var lnkGit = new LinkLabel { Text = "GitHub", AutoSize = true, Location = new Point(x0 + 54, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkGit.LinkClicked += (o, e) => Ac(GitHubAdres);
            ipucu.SetToolTip(lnkGit, Dil.T("Yeni sürümler", "New versions", "Neue Versionen"));
            header.Controls.Add(lnkGit);
            lnkGit.Left = lnkMail.Right + 4;
            var lnkGuncelle = new LinkLabel { Text = Dil.T("Güncellemeleri denetle", "Check for updates", "Nach Updates suchen"), AutoSize = true, Location = new Point(x0, 88), BackColor = Koyu, LinkColor = AcikMavi, ActiveLinkColor = Color.White, LinkBehavior = LinkBehavior.HoverUnderline, Font = new Font("Segoe UI", 9f) };
            lnkGuncelle.LinkClicked += (o, e) => Guncelleme.Denetle(this, lnkGuncelle, Baslik);
            header.Controls.Add(lnkGuncelle);
            lnkGuncelle.Left = x0 - lnkGuncelle.PreferredWidth - 14;
        }

        void MailAc()
        {
            string surum = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            string konu = Dil.T("Technoscope vMix Panel – Soru / Öneri", "Technoscope vMix Panel – Question / Feedback", "Technoscope vMix Panel – Frage / Feedback");
            string govde = Dil.T("Merhaba,\n\n\n\n", "Hello,\n\n\n\n", "Hallo,\n\n\n\n") +
                           "---\n" + Dil.T("Program sürümü: ", "Program version: ", "Programmversion: ") + surum +
                           "\nWindows: " + Environment.OSVersion.Version;
            try { Clipboard.SetText(MailAdres); } catch { }
            Ac("mailto:" + MailAdres + "?subject=" + Uri.EscapeDataString(konu) + "&body=" + Uri.EscapeDataString(govde.Replace("\n", "\r\n")));
            lblAltDurum.Text = Dil.T("Mail adresi kopyalandı: ", "Email address copied: ", "E-Mail-Adresse kopiert: ") + MailAdres;
        }
    }
}
