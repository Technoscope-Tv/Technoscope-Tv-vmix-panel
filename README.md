# Technoscope vMix Panel

**1–6 konuklu vMix yayın grafiği ve kontrol programı** · *vMix broadcast graphics for 1–6 guests with a control panel* · *vMix-Sendegrafik für 1–6 Gäste mit Steuerprogramm*

by **Kamil Özgen · Technoscope**

🇹🇷 [Türkçe](#türkçe) · 🇬🇧 [English](#english) · 🇩🇪 [Deutsch](#deutsch)

<img src="ekran/panel-tr-acik.png" alt="Technoscope vMix Panel" width="640">

<img src="ekran/sablon-ornek.jpg" alt="vMix grafiği" width="420"> <img src="ekran/sablon-8konuk.jpg" alt="8 konuk, özel renkler" width="420">

---

## Türkçe

1 ile 9 arası konuklu canlı yayınlar için hazır bir vMix grafiği ve onu yöneten küçük bir Windows programı. Grafik vMix'e **Web Browser** girişi olarak eklenir; bütün yazılar programdan girilir ve **Yayına gönder** deyince grafik yaklaşık 1 saniyede değişir. vMix'te Reload gerekmez.

### Özellikler
- **1–6 konuk:** konuk sayısını seçin, şeffaf kamera çerçeveleri kendiliğinden yerleşir; farklı yerleşimler (örn. 3 + 2); tek sırada (1–5 konuk) çerçeveler ekranı doldurur, 2 sırada 16:9.
- Her konuk için isim / unvan bandı; kontrol panelinden tek tek açılıp kapatılır.
- **Pencere konumları:** kameraları vMix'te yerleştirmek için her pencerenin piksel konumu.
- **Renkler ve yazı tipleri:** 9 ayrı renk (renk kodu ya da seçici), isim ve unvan için ayrı yazı tipi, isim boyutu.
- **Konuk listesi:** sık gelen konukları kaydedin, listeden seçin.
- **Hazır yayın ayarları:** yayınları adla saklayıp tek tuşla yükleyin (Stream Deck: `hazir/1`). **Dışa / içe aktar:** ayarlar ve logo tek dosyada.
- **İsimlik yeri:** pencerenin altında ya da çerçevenin içinde (otomatik: 5+ konukta içeride).
- **Ağdan grafik:** **Ağ adresi…** ile grafiği ağdaki başka bir bilgisayarda, tablette ya da vMix'te açın (`http://192.168…:8090/grafik/`); dosya paylaşımı gerekmez. **Tarayıcıda aç** ile Chrome'da bakın.
- **Konuklar + Video:** video oynarken konuklar küçük 16:9 pencerelerde; üç düzen, vMix için ayrı ikinci çıkış ve tek düğmeyle vMix'te geçiş.
- **Uzaktan kontrol paneli:** telefon, tablet ya da tarayıcıda büyük tuşlar; isimlik ekrandaysa kırmızı, kapalıysa yeşil, dokununca değişir. Gündem, kayan yazı, üst etiket, CANLI, yer, saat, soru kartı ve YouTube yorumları da panelden yönetilir. Stream Deck / Companion da desteklenir.
- **Alt bant:** logo, gündem etiketi ve başlığı, kayan yazı (hızı ayarlanır), saat, tarih ve **yer bilgisi**.
- **Üstte:** CANLI rozeti ve etiket; yazıları değiştirilebilir, ikisi de gizlenebilir.
- **Logo:** technoscope yuvarlak, yatay banner ya da **kendi logonuz** (PNG, JPG, WEBP, SVG).
- **Arka plan:** şeffaf, düz renk, iki renkli geçiş ya da resim.
- **2160p (3840 × 2160) ve 1080p** · grafik her çözünürlükte keskin çizilir.
- **Otomatik gönder** seçeneği, F5 / Ctrl+Enter kısayolu.
- **Kullanım kılavuzu** (**?** ya da **F1**, internetsiz) · [Türkçe](kilavuz/tr.md) · [English](kilavuz/en.md) · [Deutsch](kilavuz/de.md)
- **Türkçe, English, Deutsch** · koyu / açık tema

### İndirme ve kullanım
1. [**Releases**](https://github.com/Technoscope-Tv/Technoscope-Tv-vmix-panel/releases/latest) sayfasından son sürümün zip dosyasını indirin, açın, exe'ye çift tıklayın.
2. **Logo ve vMix → …** ile şablon için bir klasör seçin; program şablonu oraya kurar.
3. **vMix adresini kopyala**'ya basın. vMix'te **Add Input → Web Browser** açın, adresi **URL**'ye yapıştırın, **Width 3840 / Height 2160** yazın.
4. İsimleri girin, **Yayına gönder**'e basın.

Kurulum gerekmez. Windows 10 ve 11'de çalışır. Program imzasız olduğu için Windows "bilinmeyen yayıncı" uyarısı verebilir: **Ek bilgi → Yine de çalıştır**.

---

## English

A ready-made vMix graphic for live shows with 1 to 9 guests and a small Windows program that controls it. The graphic is added to vMix as a **Web Browser** input; everything is typed in the program, and after **Send to air** the graphic changes in about 1 second. No Reload in vMix.

### Features
- **1–6 guests:** pick the number, the transparent camera frames arrange themselves; several layouts (e.g. 3 + 2); frames fill the screen in one row (1–5 guests), 16:9 in two rows
- Name / title strap per guest, each can be shown or hidden
- **Window positions** in pixels for placing the cameras in vMix
- **Colours and fonts:** 9 separate colours (colour code or picker), separate fonts for name and title, name size
- **Guest list** for regular guests
- **Presets:** save shows by name and load them with one click (Stream Deck: `hazir/1`); **export / import** settings and logo in one file
- **Name strap position:** below the window or inside the frame (automatic: inside with 5+ guests)
- **Graphic over the network:** **Network address…** opens the graphic on another computer, tablet or vMix (`http://192.168…:8090/grafik/`), no file sharing; **Open in browser** to view it in Chrome
- **Guests + Video:** video with guests in small 16:9 windows; three layouts, a separate second output for vMix and a one-button switch in vMix.
- **Remote control panel:** big buttons on a phone, tablet or browser; red while a strap is on air, green when off, tap to toggle; topic, ticker, top label, LIVE, location, clock, question card and YouTube comments are controlled there too. Stream Deck / Companion supported too
- **Bottom bar:** logo, topic label and topic, ticker (adjustable speed), clock, date and **location**
- **Top:** LIVE badge and label, text editable, both can be hidden
- **Logo:** technoscope round, wide banner or **your own logo** (PNG, JPG, WEBP, SVG)
- **Background:** transparent, solid colour, gradient or image
- **2160p (3840 × 2160) and 1080p**, drawn sharp at either resolution
- **Auto send** option, F5 / Ctrl+Enter shortcut
- **User manual** (**?** or **F1**, offline) · [English](kilavuz/en.md)
- **Türkçe, English, Deutsch** · dark / light theme

Download the zip from [**Releases**](https://github.com/Technoscope-Tv/Technoscope-Tv-vmix-panel/releases/latest), unzip, run the exe, choose a template folder, press **Copy vMix address** and add a **Web Browser** input in vMix (Width 3840, Height 2160). No installation needed. Windows 10/11.

---

## Deutsch

Eine fertige vMix-Grafik für Live-Sendungen mit 1 bis 9 Gästen und ein kleines Windows-Programm zur Steuerung. Die Grafik wird in vMix als **Web Browser**-Eingang hinzugefügt; alle Texte werden im Programm eingegeben, nach **Auf Sendung** ändert sich die Grafik in etwa 1 Sekunde. Kein Reload in vMix.

### Funktionen
- **1–6 Gäste:** Anzahl wählen, die transparenten Kamerarahmen ordnen sich selbst an; mehrere Anordnungen (z. B. 3 + 2); Rahmen füllen in einer Reihe (1–5 Gäste) den Bildschirm, in zwei Reihen 16:9
- Namens- / Funktionsbauchbinde pro Gast, einzeln ein- und ausblendbar
- **Gäste + Video:** Video mit Gästen in kleinen 16:9-Fenstern; drei Anordnungen, eigener zweiter Ausgang für vMix und Umschalten in vMix per Knopf.
- **Fensterpositionen** in Pixeln zum Platzieren der Kameras in vMix
- **Farben und Schriften:** 9 einzelne Farben (Farbcode oder Auswahl), eigene Schriften für Name und Funktion, Namensgröße
- **Gästeliste** für regelmäßige Gäste
- **Vorlagen:** Sendungen unter einem Namen speichern und mit einem Klick laden (Stream Deck: `hazir/1`); **Export / Import** von Einstellungen und Logo in einer Datei
- **Bauchbinde:** unter dem Fenster oder im Rahmen (automatisch: ab 5 Gästen im Rahmen)
- **Grafik im Netzwerk:** mit **Netzwerkadresse…** die Grafik auf einem anderen Rechner, Tablet oder in vMix öffnen (`http://192.168…:8090/grafik/`), ohne Dateifreigabe; **Im Browser öffnen** zum Ansehen in Chrome
- **Fernsteuerung:** große Tasten auf Handy, Tablet oder im Browser; rot = Bauchbinde auf Sendung, grün = aus, Antippen schaltet um; Thema, Laufschrift, oberes Label, LIVE, Ort, Uhr, Fragekarte und YouTube-Kommentare ebenfalls dort. Stream Deck / Companion ebenfalls
- **Untere Leiste:** Logo, Themen-Label und Thema, Laufschrift (Tempo einstellbar), Uhr, Datum und **Ort**
- **Oben:** LIVE-Badge und Label, Texte änderbar, beide ausblendbar
- **Logo:** technoscope rund, breites Banner oder **eigenes Logo** (PNG, JPG, WEBP, SVG)
- **Hintergrund:** transparent, einfarbig, Verlauf oder Bild
- **2160p (3840 × 2160) und 1080p**, in beiden Auflösungen scharf
- **Automatisch senden**, Tastenkürzel F5 / Strg+Enter
- **Handbuch** (**?** oder **F1**, offline) · [Deutsch](kilavuz/de.md)
- **Türkçe, English, Deutsch** · dunkles / helles Design

Zip unter [**Releases**](https://github.com/Technoscope-Tv/Technoscope-Tv-vmix-panel/releases/latest) herunterladen, entpacken, exe starten, Vorlagenordner wählen, **vMix-Adresse kopieren** drücken und in vMix einen **Web Browser**-Eingang hinzufügen (Width 3840, Height 2160). Keine Installation nötig. Windows 10/11.

---

MIT License · © 2026 Kamil Özgen · Technoscope
