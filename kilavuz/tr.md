# Technoscope vMix Panel · Kullanım kılavuzu {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Ana ekran](../ekran/panel-tr-acik.png)

## Ne işe yarar? {#ne}

1 ile 6 arası konuklu canlı yayınlar için hazır bir vMix grafiği ve onu yöneten küçük bir program. Grafikte konuk sayısı kadar kamera çerçevesi, her konuğun isim ve unvan bandı, alt bantta logo, gündem başlığı, kayan yazı, saat, tarih ve yer bilgisi, üstte CANLI rozeti ve bir etiket var.

Grafik vMix'e **Web Browser** girişi olarak eklenir. Bütün yazıları programdan girersiniz; **Yayına gönder** deyince vMix'teki grafik yaklaşık 1 saniyede değişir. vMix'te Reload'a basmanız gerekmez, grafik titremez.

## Hızlı başlangıç {#hizli}

1. Zip'i indirin, açın, exe'ye çift tıklayın. Kurulum gerekmez.
2. **vMix** sekmesinde **…** düğmesine basıp şablon için bir klasör seçin (örn. `D:\vMix\Technoscope`). Program şablonu oraya kurar.
3. **vMix adresini kopyala**'ya basın.
4. vMix'te **Add Input → Web Browser** açın. Adresi **URL** kutusuna yapıştırın, **Width 3840**, **Height 2160** yazın (1080p projede 1920 × 1080), **OK**'e basın.
5. **Konuklar** sekmesinde konuk sayısını ve yerleşimi seçin, isimleri yazın, **Yayına gönder**'e (F5) basın.

> Windows "bilinmeyen yayıncı" uyarısı verirse: **Ek bilgi → Yine de çalıştır**.

## vMix ayarları {#vmix}

- **Giriş türü:** Web Browser. Browser Version olduğu gibi kalabilir, CSS kutusu boş kalır.
- **Width / Height:** programdaki **Çözünürlük** ile aynı olmalı: 2160p için 3840 × 2160, 1080p için 1920 × 1080. vMix'in önerdiği 4096 değerini 3840 yapın; yoksa grafik sağa kayar.
- **Kameralar:** grafiği en üst katmana (Overlay ya da Multi View'da en üste) koyun. Kamera çerçevelerinin içi şeffaftır; kameraları alttan çerçevelere oturtun.
- **Klasör:** vMix'teki URL ile programdaki klasör aynı olmalı. Şablonu başka bir yere kopyalarsanız program o kopyayı güncellemez.
- Grafik yazı tipleri (Chakra Petch, Inter) internetten yüklenir. Bilgisayar internete bağlı değilse Windows'un yazı tipiyle görünür.

## Konuklar {#konuklar}

- **Konuk sayısı** 1 ile 6 arasıdır. Sayıyı değiştirince pencereler kendiliğinden yerleşir.
- **Hazır ayar:** sık yaptığınız yayınları (konuklar, başlık, kayan yazı, renkler, logo, düzen) bir adla saklayıp listeden tek tuşla geri yükleyin. Ayrıntı: [Hazır yayın ayarları](#hazir).
- **Yerleşim, isimlik yeri, isim / unvan boyutu ve unvan yeri** her çıkışın kendi sekmesindedir: [Çıkışlar](#video). Konuklar sekmesinde yalnızca konuk sayısı, hazır ayar ve isimler var.
- Satırlar soldan sağa, yukarıdan aşağıya pencerelere karşılık gelir.
- **İsim** ve **unvan** ekranda yazdığınız gibi görünür (büyük ya da küçük harf). **Unvan** isteğe bağlıdır.
- İsim ve unvan boşsa o konuğun isim bandı kendiliğinden gizlenir. İsimlikleri tek tek açıp kapatmak için [kontrol panelini](#companion) kullanın.
- **Konuk listesi:** sık gelen konukları kaydedin.
  - **+** satırdaki isim ve unvanı listeye ekler (aynı isim varsa unvanını günceller).
  - Listeden bir kişi seçince isim ve unvan o satıra yazılır.
  - **−** seçili kişiyi listeden siler.

## Yayın bilgileri {#yayin}

| Alan | Nerede görünür |
|---|---|
| Gündem etiketi | Alt bantta mavi kutu (örn. GÜNDEM). Boşsa gizlenir. |
| Gündem başlığı | Alt bantta büyük yazı. Baştaki ve aradaki boşluklar korunur; başlığı boşlukla istediğiniz yere kaydırabilirsiniz. **Ortaya al** işaretliyse başlık ortada durur; gündem etiketi solda kalır. |
| Kayan yazı | Alt bantta kayan satır. **Göster** kapalıysa ya da boşsa gizlenir. |
| Kayan yazı hızı | Bir turun kaç saniye sürdüğü. Küçük sayı = hızlı. Değiştirince yazı baştan başlamaz, kaldığı yerden yeni hızla sürer. |
| Üst etiket | Sağ üstteki etiket |
| CANLI rozeti | Sol üstteki kırmızı noktalı rozet; yazısı değiştirilebilir |
| Saat ve tarih | Sağ alttaki saat ve tarih. Yanındaki iki listeden: **1. saat** (bu bilgisayar ya da 30 ülkeden biri) ve **2. saat** (yok ya da bir ülke). İki saat varken kısaltmalar yan yana görünür (örn. TR 21:00  DE 19:00); tarih 1. saate göredir. Yaz / kış saati kendiliğinden. Listede olmayan yer için **Elle…**: adı yazıp GMT farkını seçin (bu seçenekte yaz / kış saati kendiliğinden değişmez). |
| Yer bilgisi | Saatin altında, örn. İSTANBUL ya da STÜDYO 2 |
| Kayan yazıya ekle | **RSS** (adresini yazın; başlıklar 10 dakikada bir okunur) ve **Döviz kurları** (TCMB: USD, EUR, GBP / TL ve EUR/USD paritesi). Okunanlar kayan yazının sonuna eklenir; yeni veri turun sonunda gelir. |
| Yazı tipi | Gündem, kayan yazı, üst etiket, CANLI, saat ve yer bilgisinin yazı tipi: Google Fonts ya da bilgisayarda kurulu olanlar (vMix bilgisayarında da kurulu olmalı). |
| Abone videosu | Saatin yerinde oynayan video (mp4 / webm; yeşil perde saydam olur). Kutu işaretliyse yanındaki dakikada bir oynar. **▶ Yayına ver** hemen bir kez oynatır. **Ayarla…**: video seçimi, büyüklük, sağa / sola, yukarı / aşağı, **Döngü** (sürekli döner) ve **Sesli**. vMix'te girişin ses ayarında **Automatically mix audio** açık olursa ses yalnızca o giriş yayındayken duyulur. |

**Ekrandaki yeri:** üst etiket, CANLI rozeti ve yer bilgisinin her biri için sağdaki listeden köşe seçin (sol üst ya da sağ üst). Yer bilgisi için **Saatin altında** kendi yeridir. Saat ve tarih her zaman alt bantta, sağdadır. Aynı köşedeki rozetler yan yana dizilir.

- **Yayına gönder (F5 ya da Ctrl+Enter):** değişiklikleri vMix'e gönderir.
- **Her değişiklikte otomatik gönder:** yazmayı bıraktıktan yarım saniye sonra kendiliğinden gönderir. Canlı yayında yazarken ekranda harf harf değişmesini istemiyorsanız kapalı tutun.
- Gönderilmemiş değişiklik varsa sağ altta turuncu uyarı görünür.
- Tarih, programın diliyle yazılır (Türkçe, English, Deutsch).

## Görünüm {#gorunum}

**Renkler:** dokuz rengin her biri ayrı değiştirilir: vurgu (köşeler, saat), çerçeveler ve çizgiler, bant arka planı, isim bandı arka planı, isim bandı şeridi, isim yazısı, unvan yazısı, kayan yazı ve CANLI noktası.

- Renk kodunu yazın (örn. `#00A8FF`) ya da renkli kutuya tıklayıp seçin. Hatalı kod kırmızı görünür.
- Bant ve isim bandı arka planlarının koyu tonu program tarafından kendiliğinden hesaplanır.
- **Renk şablonu:** renkleri, yazı tiplerini ve pencere çerçevesini **Kaydet…** ile bir adla saklayın, listeden seçip **Çağır**'a basın. ★ işaretli 6 şablon programla gelir (Mavi = technoscope renkleri, Kırmızı, Yeşil, Mor, Turuncu, Siyah-altın); bunlar silinemez.

**Pencere çerçevesi:** rengi (renk listesinde "Pencere çerçevesi"), kalınlığı (0 = çerçeve yok) ve köşe yuvarlaklığı (0 = köşeli) ayarlanır; köşe vurguları ve parlama açılıp kapatılır. Çerçeve kameranın etrafına çizilir; vMix'te kamera katmanı üstte olsa da görünür, kameraların yeri değişmez.

**Yazı tipleri:** isim ve unvan için ayrı yazı tipi seçilir. **Kayan yazı boyutu** alt banttaki kayan yazıyı büyütür ya da küçültür (60–150 %). **Gündem yazısı** gündem başlığını, **Gündem etiketi** GÜNDEM etiketini ayrı ayrı büyütür ya da küçültür (60–250 %). Gündem ve kayan yazı birlikte alt banda sığmazsa ikisi de orantılı küçülür. İsim ve unvan boyutu ile isimlik ve unvan yeri her çıkışa ayrıdır (Çıkışlar sekmesi); isimliğe sığmayan uzun yazı "…" ile kısalır.

- Listedeki yazı tipleri internetten (Google Fonts) yüklenir ve Türkçe karakterleri destekler.
- Bilgisayarda kurulu bir yazı tipinin adını da yazabilirsiniz (örn. Segoe UI, Bahnschrift). O zaman internet gerekmez; yazı tipi vMix'in çalıştığı bilgisayarda kurulu olmalı.

## Logo {#logo}

Logo ve arka plan ayarları **Görünüm** sekmesinde, sağ üstteki **Logo ve arka plan** düğmesiyle açılan bölümdedir.

- **technoscope · yuvarlak** ve **technoscope · yatay banner** şablonun içinde hazırdır.
- **Kendi logom:** **Dosya seç…** ile PNG, JPG, WEBP, SVG ya da GIF seçin. Şeffaf arka planlı PNG en iyisidir. **Yuvarlak** ya da **Yatay** görünümü seçin (program resmin oranına bakıp tahmin eder).
- Program logoyu şablon klasörüne `ozel_logo` adıyla kopyalar. Aynı dosyayı değiştirip tekrar gönderirseniz yeni hali görünür.
- **Ek logo…:** alt banttaki logo yerinde kalır; buna ek olarak kendi logonuzu ekranın istediğiniz yerine koyarsınız. Dosyayı seçin, köşeyi seçin, köşeden uzaklığı ve genişliği piksel olarak yazın (1080p ölçeğinde; 4K'da iki katı). Değişiklik hemen forma işler. Dosya şablon klasörüne `ek_logo` adıyla kopyalanır.

**Ayarları sıfırla…** (vMix sekmesi) programı ilk kurulum haline döndürür: konuk isimleri ve listesi, yayın bilgileri, renkler, logo, şablon klasörü, YouTube bağlantısı, API anahtarı, yorumlar ve hazır ayarlar silinir. Önce yedek almak isterseniz [Dışa aktar…](#yedek) kullanın. Dil ve tema korunur. Programı başkasına vermeden ya da ekran kaydından önce kullanın.

**Güncellemeleri denetle** (başlıkta, İletişim’in yanında) program açıkken yeni sürüm olup olmadığına bakar; varsa sorup indirir.

**Masaüstüne kısayol oluştur** (vMix sekmesi) masaüstüne "Technoscope vMix Panel" adlı bir kısayol koyar; varsa onu bu sürüme çevirir. Program kendini güncelleyince masaüstündeki kısayollar kendiliğinden yeni sürümü açar.

**Arka plan** (Görünüm sekmesi → **Logo ve arka plan**): grafiğin arkası **şeffaf** (varsayılan; vMix'te altındaki girişler görünür), **düz renk**, **iki renkli geçiş** ya da **resim** olabilir. Renk kutusuna tıklayıp seçin ya da renk kodu yazın; alttaki hazır renklere tıklayınca 1. renk olur (**Shift + tık**: geçişin 2. rengi). Resim şablon klasörüne `arka_plan` adıyla kopyalanır ve ekranı kaplayacak şekilde yerleşir. Kameralar vMix'te grafiğin üstünde durduğu için arka plan onları etkilemez; vMix'te ayrı bir arka plan girişine gerek kalmaz. Arka plan hazır ayarlara girer; dışa aktarırken resim de dosyaya gömülür.

## YouTube yorumları {#yorumlar}

![YouTube yorumları](../ekran/yorumlar-tr.png)

Canlı yayındaki YouTube yorumlarını programda görür, beğendiğinizi aynı sekmedeki **Soru kartı** bölümünde düzeltip ekrana verirsiniz. Sizin vermediğiniz hiçbir yorum ekrana çıkmaz.

1. **YouTube yorumları** sekmesinde **Canlı yayın bağlantısı** kutusuna yayının bağlantısını yapıştırın (örn. `https://www.youtube.com/live/…` ya da `https://www.youtube.com/watch?v=…`; YouTube Studio'daki bağlantı da olur).
2. **YouTube API anahtarı**'nı bir kez girin (aşağıda nasıl alınacağı yazıyor).
3. **Yorumları al**'a basın. Yorumlar 10 saniyede bir gelir, en yenisi üstte durur.
4. Bir yoruma tıklayın: isim ve yorum sağdaki **Soru kartı** bölümüne gelir, kartın ön izlemesi görünür. İsterseniz düzeltin, sonra **Ver**'e basın. **Kaldır** kartı ekrandan kaldırır.

- **Boş kart** kutuları boşaltır; kendi sorunuzu yazıp **Ver**'e basın.
- **Listeden çıkar** (ya da Delete) istemediğiniz yorumu gelen listesinden gizler.
- Emojiler listede ve ön izlemede renkli görünür; düzeltme kutusunda siyah beyazdır. YouTube'un renkli yüzleri programın kendi çizimleriyle aynı renkte görünür; düzeltme kutusunda kodu (`:face-blue-smiling:`) durur, koda dokunmayın. Diğer YouTube emojileri benzer emojiye çevrilir, karşılığı olmayanlar çıkarılır.
- Uzaktan kontrolden gönderirken yorumun aslı hazır gelir; yazım önerisini kullanmak için **Düzeltmeyi uygula**'ya basın.
- Kayan yazı uzadıkça hızı aynı kalsın diye tur süresi kendiliğinden uzar.
- Yayın bitince program bunu yazar ve durur. Dil ya da tema değişince yorum alma devam eder.

**API anahtarı nasıl alınır?** (bir kez, ücretsiz)

1. [console.cloud.google.com](https://console.cloud.google.com) adresine Google hesabınızla girin; üstten **Yeni proje** oluşturun (örn. *Technoscope vMix*).
2. **API'ler ve Hizmetler → Kitaplık**'ta **YouTube Data API v3**'ü bulup **Etkinleştir**'e basın.
3. **API'ler ve Hizmetler → Kimlik bilgileri → Kimlik bilgisi oluştur → API anahtarı**. Çıkan anahtarı (`AIza…` ile başlar) kopyalayıp programa yapıştırın.
4. İsterseniz anahtarı **Anahtarı kısıtla → API kısıtlamaları → YouTube Data API v3** ile sınırlayın.

> Kota: YouTube günde 10.000 birim verir; program 10 saniyede bir sorduğu için bu yaklaşık 5,5 saatlik yayına yeter. Kota Almanya saatiyle 09:00'da sıfırlanır. Yayın "Herkese açık" ya da "Liste dışı" olmalı; gizli ve yalnızca üyelere açık yayınların sohbeti okunamaz.

## Soru kartı {#kart}

Bir izleyici sorusunu ya da kendi yazdığınız bir soruyu alt bantta gösterir: kart açıkken gündem başlığı ile kayan yazının yerini kaplar, logo ve saat yerinde kalır. Kart kamera alanına çıkmadığı için vMix'te kameraların altında kalmaz. Soru en fazla iki satır görünür; uzun sorularda yazı kendiliğinden küçülür. **Yazı boyutu** (60–200 %) kartın yazı boyutunu belirler; alt bantta ve videolu çıkışın boş yerinde geçerlidir. Sığmayan yazı sığacak kadar küçülür. Kartta isim vurgu renginde, soru isim yazısı renginde yazılır. YouTube yorumlarında YouTube simgesi, elle yazılanlarda **SORU** etiketi görünür.

- Soru kartı **YouTube yorumları** sekmesinin sağındadır (ayrı sekmesi yok). Bir yoruma tıklayın, düzeltin, **Ver**'e basın. Kendi sorunuz için **Boş kart**.
- **Ekranda kalma süresi** dolunca kart kendiliğinden kapanır (0 = siz **Kartı kaldır**'a basana kadar kalır). Kalan süre sekmede görünür.
- Kart ekrandayken diğer değişiklikleri gönderseniz de süre sıfırlanmaz.

## Çıkışlar (Konuklar + Video) {#video}

Video oynarken konukların küçük pencerelerde konuşması için ikinci bir grafik çıkışı (eski adı DSF, doğal ses fonda). Düzen konuk sayısına göre kendiliğinden belirlenir: **1–3 konukta** video solda, konuklar sağda tek sütun; **4 konukta** video ortada, solda 2 sağda 2 konuk; **5 konukta** solda 3, sağda 2 konuk; **6 konukta** iki yanda 3'er konuk. Konuk sütunları videonun üst ve alt kenarıyla hizalıdır; isimlikler pencerelerin altında. Video 16:9; konuk pencereleri 16:9 değildir, kameralar yanlardan kırpılır. 1–3 konukta video tam boydur. 4, 5 ve 6 konukta **Pencereler** listesinden biçim seçilir: **4:3**, **kare** ya da **tam boy video** (video en büyük, pencereler dar). Varsayılan 4 konukta kare, 5 ve 6 konukta 4:3. Seçim konuk sayısına göre saklanır ve hazır çıkışlarla ortaktır.

**Boş yer (5 konuk):** sağ sütunda kalan yerde ne görüneceğini **Boş yerde** listesinden seçin: **Soru kartı** (soru kartını açınca soru alt bant yerine bu kutuda görünür), **Döviz kurları**, **RSS başlıkları** (8 saniyede bir sıradaki başlık; RSS adresi Yayın bilgileri sekmesinde), **Logo** ya da **Boş**.

- vMix'te her videolu çıkış için ayrı bir **Web Browser** girişi açın; adresi **Çıkışlar** sekmesindeki ilgili alt sekmeden (örn. **5 konuk + video**) kopyalayın. Width / Height normal girişle aynı.
- Kameraları ve videoyu bu girişe katman olarak yerleştirin. Değerler **Pencere konumları…** penceresinin **Konuklar + Video** sekmesinde; listenin sonunda video alanı da var. Normal düzenin değerleri aynı pencerenin **Normal** sekmesinde.
- Normal düzen ve onun crop'ları değişmez.
- **Hazır çıkışlar:** sekmenin üstündeki küçük sekmeler: 1, 2, 3, 4, 5, 6 konuk için birer konuklu (`&k=1` …) ve birer videolu (`&video&k=3` …) çıkış. Her birinde önizleme, yerleşim seçimi (videolu 5 konukta boş yer seçimi), vMix adresi ve ağ adresi (Kopyala) ve **Elle kurulum ve kamera çözünürlükleri…** bağlantısı vardır. Her çıkışı vMix'e ayrı Web Browser girişi olarak ekleyin: **vMix'e ekle** düğmesi bunu kendisi yapar ve girişe adını verir (örn. "5 konuk + video"); vMix adresi **vMix** sekmesinde. **vMix'e ekle** kamera konumlarını da gönderir: vMix'teki 1. giriş Layer 1'e (1. konuk), 2. giriş Layer 2'ye … gider; videolu çıkışta son konuktan sonraki giriş videodur. Yer, boyut ve kırpma kamera çözünürlüğüne göre yazılır (vMix 27 ve sonrası). Sonradan **Pencereler** biçimini ya da yerleşimi değiştirirseniz program vMix'te aynı adlı girişi (örn. "4 konuk + video") bulur ve kamera katmanlarının yerini, boyutunu ve kırpmasını sormadan günceller. Girişin Width / Height'ını ana girişle aynı yapın; konuk sayısı her çıkışta sabittir (3'lüde listedeki ilk 3 konuk). Yayında konuk sayısı değişince ya da video girip çıkınca sadece vMix'te giriş değiştirirsiniz.
- **1 konuk + video** çıkışında **İsimlik yeri** (pencerenin altında ya da çerçevenin içinde) ve **Pencere çerçevesi** (aç / kapat) seçilebilir.
- **1 ve 2 konuk:** `&k=1`, `&k=2` (videolu: `&video&k=1`, `&video&k=2`). 1 konukta pencere çerçevesi yoktur: kamerayı tam ekran verin; isimlik, alt bant ve saat üstünde görünür.
- **Her çıkışın kendi ayarları:** **İsim boyutu** ve **Unvan boyutu** (%, örneğin 3 konukta 100, 4 konukta 85), **Unvan yeri** (ismin altında ya da sağında, aynı satırda) ve videosuz çıkışlarda **İsimlik yeri** (pencerenin altında ya da çerçevenin içinde; içeride çerçeve kamerayı ve isimliği birlikte sarar). İsimlik yeri değişince kamera pencerelerinin boyutu değişir; program vMix'te aynı adlı girişin kamera katmanlarını kendisi günceller. Videolu çıkışlarda isimlik hep pencerenin altındadır. Unvan ismin altındayken **İsim ↕** sadece ismi, **Unvan ↕** sadece unvanı taşır (piksel; artı yukarı, eksi aşağı), **Aralık** ikisinin arasını açar ya da daraltır, **Soldan** ikisini sol kenardan uzaklaştırır. Büyük harf noktaları (İ, Ö) üst kenara değiyorsa İsim ↕ kutusuna birkaç piksel eksi verin.
- İsimler, gündem, kayan yazı, saat, CANLI ve logo iki çıkışta ortaktır.

## Kontrol paneli {#tuslar}

vMix'i Stream Deck olmadan ekrandaki tuşlarla kullanın. Tuşlar **Kontrol paneli** sekmesinde ayarlanır, **Tuş penceresini aç** ile açılan ayrı pencerede çalışır. Program kapanırken bu pencere açıksa, sonraki açılışta o da açılır.

- **Pencere:** Elgato'nun Virtual Stream Deck'i gibi görünür. Tuşların arasındaki boşluktan tutup istediğiniz monitöre taşıyın; yeri hatırlanır. Sağ üstteki düğmelerle simge durumuna küçültün (görev çubuğundan geri açılır) tam ekran yapın ya da **×** ile kapatın. Boşluğa sağ tıklayınca menü açılır. Panel kapanınca bu pencere de kapanır.
- **Pencere ayarları…:** sütun ve satır sayısı (50'ye kadar), tuş boyutu, çerçeve rengi, kenar rengi (renk kodunu kopyalayıp yapıştırabilirsiniz) ve kalınlığı, opaklık, hep üstte, aç / gizle kısayolu, boş tuşları gizleme, fare çıkınca ya da tuşa basınca gizleme. Kısayolu başka bir program kullanıyorsa farklı bir tuş seçin.
- **Tuş ayarlamak:** sekmede tuşa tıklayın, sağda türünü seçin. **Preview** girişi Preview'e alır, **Program** girişi doğrudan yayına keser, **Fonksiyon** ya **Key**'dir (girişi overlay 1–8'de açar / kapatır) ya da Preview'dekini seçilen geçişle yayına alır (Cut, Fade, Stinger 1–4, Merge, Wipe…). Key tuşunda **Tuşta yazan isim** kutusuna yazdığınız ad (Logo, Reklam, Canlı…) KEY 1 yerine görünür. Süre milisaniyedir; 0 yazarsanız vMix'teki aynı geçiş düğmesinin süresi kullanılır.
- **Fonksiyon** listesinde ayrıca: **Kayıt** ve **Stream** başlat / durdur, **Tam ekran** aç / kapat, **Video** oynat / duraklat, başa al, döngü (girişi seçin; oynat tuşunda kalan süre yazar). Açıkken tuşun şeridi renklenir. Stream açık, kayıt kapalıysa kayıt tuşu **KAYIT YOK** diye yanıp söner. Stream tuşunda **Hepsi** ya da **Stream 1–5** seçilir. Bu tuşlara **Tuşta yazan isim** ve **Logo seç…** ile ad ve logo koyabilirsiniz. **Logo** listesinde YouTube, Facebook, Instagram, Twitch, TikTok, X, Kick ve Vimeo hazırdır; **Kendi resmim…** ile başka bir resim seçilir. Ad üst şeritte yazar, altta AÇIK / KAPALI kalır. Ayar sekmesinde bir tuşu **sürükleyerek** başka yere taşıyabilirsiniz; dolu tuşun üstüne bırakırsanız ikisi yer değiştirir. Bir key’i yayına vermeden görmek için boş tuşa **Fonksiyon > Key ön izleme** atayın, key numarasını ve girişi seçin; Preview’de açıkken tuş yeşil yanar. O key yayındaysa tuş **YAYINDA** yazar ve basınca bir şey yapmaz (yayından almasın diye). **Fonksiyon > Ses efekti çal**: ses dosyasını, **Ses çıkışı**nı (vMix’e ya da Voicemeeter’a giden cihaz) ve ses düzeyini seçin. Basınca çalar ve tuş kırmızı olur, tekrar basınca durur. **Tuş türü > Panel** tuşları panelin kendi düğmeleridir: soru kartı, kayan yazı, CANLI, üst yazı, yer, saat. Açıkken **kırmızı**, kapalıyken **yeşil** yanar. Geçiş tuşlarında (Fade, Wipe…) **Logo** listesinden kendi resminizi seçebilirsiniz. Tuşta geçiş süresi yazar; açık tuş penceresinde tuşun üstünde **fare tekerleği** süreyi 100 ms değiştirir (ayar sekmesindeki süreyi 0 yaparsanız vMix’teki süreye döner). Preview tuşu girişi Preview’deyken **yeşil**, Program tuşu girişi yayındayken **kırmızı** yanar; değilse gri kalır. Kayıt ve Stream tuşu açıkken **kırmızı**, kapalıyken **yeşil** olur. **Başlatmak ve durdurmak için tuşu 1 saniye basılı tutun** (kırmızı şerit dolunca komut gider). Pencereyi **kenarından ya da köşesinden tutup sürükleyerek** büyütüp küçültebilirsiniz; tuş boyutu (px) sürüklerken ortada yazar. **Tuş türü > Voicemeeter**: Voicemeeter Macro Buttons’taki düğmenin sırasını yazın (1 = ilk). Tuşa basınca o düğmeye basılır; seçili olan kırmızı, diğerleri yeşildir. İsterseniz davranışı “Aç / kapat” yapın. Voicemeeter aynı bilgisayarda çalışmalıdır. “Stream Deck'ten al” ayrıca panel kısayollarını, Stream Deck ses efekti tuşlarını (dosya, ses düzeyi, resim) ve kulaklık tuşlarını yerleriyle aktarır. Panel tuşlarında ayrıca abone videosu (oynat, ses, döngü), konuk isimliği, hazır ayar (basılı tutunca yüklenir), kayan yazı hızı ve boş yer tuşları da vardır. Birden çok **sayfa** kullanılabilir: Kontrol paneli sekmesinde “+ Sayfa ekle” / “Bu sayfayı sil”; pencerede sol üstteki numaralarla geçilir. “Stream Deck'ten al” mevcut tuşları silmez, yeni sayfaya ekler. Düğmenin adı ve resmi Voicemeeter’ın Macro Buttons dosyasından kendiliğinden gelir (bulamazsa “Voicemeeter düğme dosyası…” ile gösterin). **Tuş türü > Sayfa**: büyük numaralı tuşa basınca o sayfaya geçilir; sonraki / önceki sayfa ve açık sayfanın numarasını gösteren tuş da vardır. **Tuş türü > Canlı Altyazı**: Technoscope Canlı Altyazı programını yönetir (başlat / durdur, konuşulan ve altyazı dili, kayıtlı ayar, şerit, yazı boyutu, konum vb.). Program kapalıyken Başlat tuşu programı açar. **Tuş türü > Ses cihazı**: Windows’un mikrofonunu ya da kulaklık / hoparlörünü seçer; seçili olan kırmızı, diğerleri yeşildir, bağlı olmayan Bluetooth cihazı basınca bağlanmayı dener. **Fonksiyon > Mikrofon: ses aç / kapat**: seçtiğiniz bir ya da birkaç vMix girişinin sesini açar / kapatır (açıkken yeşil, kapalıyken kırmızı). **Tuş türü > Sistem**: program aç, dosya ya da klasör aç, web sitesi aç, klavye kısayolu gönder, hazır metin yazdır ve medya tuşları (oynat / duraklat, sonraki, önceki, ses aç / kıs, sessiz). Kısayol ve metin o an çalıştığınız programa gider; yönetici olarak açılmış programlara gitmez. **Stream Deck'ten al** Stream Deck yedeğindeki program, klasör, site, kısayol, metin ve sayfa tuşlarını da getirir; listede **BÜTÜN SAYFALAR** seçilirse bütün sayfalar ve klasörler mevcut tuşların yerine gelir. **Yedek al… / Yedek yükle…**: kontrol panelinin bütün sayfaları, resimleri, ses efektleri ve açılan belgeleri tek dosyada (.tpanel) taşınır. Programlar ve klasörler dosyaya girmez. **Tuş türü > Pencere yerleşimi**: öndeki pencereyi ekranın yarısına ya da üçte birine yerleştirir, tam ekran yapar ya da sizin verdiğiniz konuma taşır; ekran seçilebilir. Özel konumda **Al (3 sn sonra)** düğmesine basıp yerini almak istediğiniz pencereye tıklayın. Stream Deck’teki Window Mover tuşları içe aktarmada bunlara çevrilir.
- **PTZ kamera:** Fonksiyon listesinden **PTZ kamera: pozisyona git**. Kameranın IP adresini, kamerada kayıtlı pozisyon numarasını ve tuşta yazacak adı girin. Komut VISCA over IP ile doğrudan kameraya gider (kumanda ve vMix gerekmez). Tuşta **Cevap yok** çıkarsa **Bağlantı** ve **Port** ayarını değiştirin; numara bir kayıksa bir eksiğini / fazlasını yazın.
- **Renkler:** Key tuşunun üst şeridi yayındayken kırmızı, değilken gridir.
- **Ses çubukları:** Master, Bus A–G ve seçtiğiniz girişlerin sesi (**Giriş seç…** ile birden çok giriş işaretlenebilir). Üstünde tekerleği çevirin ya da çubuğu sürükleyin; **Ctrl + tekerlek** gain (0–24 dB); ada tıklayınca sessiz / açık. Tekerlek adımları sekmeden ayarlanır. Seçim sayfaya özeldir.
- **Küçük görüntü** yalnızca vMix bu bilgisayardaysa gelir ve vMix'e biraz yük bindirir; gerekmiyorsa kapatın ya da 5 saniye seçin.
- Bir girişi silip aynı adla yeniden eklerseniz tuş onu kendiliğinden bulur. Aynı adda iki giriş varsa sekmeden seçin.
- vMix'te **Settings → Web Controller** açık olmalı; adres **vMix** sekmesindekidir. Tuşlar dışa aktarma dosyasına da girer.
- **Hazır ayarlar:** **Güncelle** ya da **Farklı kaydet…** o anki tuşları da hazır ayara yazar; **Yükle** deyince konuklarla birlikte tuşlar da değişir. Pencerenin yeri, boyutu, renkleri ve ses çubukları aynı kalır. Tuş saklamayan hazır ayar tuşlara dokunmaz.
- **Yedekten al…:** Virtual Stream Deck (ya da Stream Deck) yedeğindeki **Kamil vMix Panel** eklentisinin Preview, Program ve Fonksiyon tuşlarını yerleriyle birlikte pencereye alır; penceredeki tuşların yerine geçer. Panel, ses ve diğer tuşlar aktarılmaz. Resmî vMix eklentisinin tuş ayarları yedekte bulunmaz.

## Uzaktan kontrol: telefon, tablet, Stream Deck {#companion}

**Uzaktan kontrol** sekmesinde en üstte **Uzaktan kontrolü aç** düğmesi, altında port, komut adresleri ve Companion ayarları vardır. Değişiklikler kendiliğinden kaydedilir. Ağdaki diğer cihazlardan erişim her zaman açıktır.

**Uzaktan kontrol** (ek cihaz gerekmez): tarayıcıda `http://localhost:8090/` adresini açın (**Uzaktan kontrol** sekmesi → **Uzaktan kontrolü aç**). Tuşlarda **kırmızı = ekranda**, **yeşil = kapalı**; dokununca değişir. CANLI rozeti, üst etiket, yer bilgisi, saat, kayan yazı, soru kartı ve hazır ayarlar için tuşlar vardır (isimlikler programdan yönetilir). Durum her saniye güncellenir; programdan yapılan değişiklikler de panelde görünür.

**Yayın** bölümünde CANLI rozeti, üst etiket, yer bilgisi, saat ve tarih, kayan yazı ve soru kartı için aç / kapat tuşları vardır. **Yazılar** bölümünde gündem etiketi ve başlığı, kayan yazı ve süresi, yer bilgisi, üst etiket ve CANLI yazısı değiştirilir. Değiştirdiğiniz alanın kenarı sarı olur; **Yazıları yayına gönder** yalnızca değişen alanları gönderir. **Soru kartı** bölümünde soru, soran, YouTube simgesi ve ekranda kalma süresi seçilir; **Kartı ekranda göster** / **Kartı kaldır**. Konuk isimleri, renk, yazı tipi, logo, konuk sayısı gibi kurulum ayarları sadece programdadır.

**YouTube yorumları** bölümü gelen yorumları gösterir (en yenisi üstte): **Kartta göster** ya da **Gizle**. Bölümün üstünde yayın bağlantısını yapıştırıp **▶ Yorumları al** / **■ Durdur** ile yorum almayı panelden de başlatıp durdurabilirsiniz. Panelin en altında vMix'in kendi web kontrolü görünür (adres programda **Uzaktan kontrol** sekmesindeki **vMix adresi** kutusundan); **Shortcuts** düğmesiyle vMix'teki kısayollara basabilirsiniz. API anahtarı panelde yoktur, bir kez programda girilir. Telefonda ya da tablette kullanmak için **Ağ adresi…** penceresindeki **Uzaktan kontrol** adresini açın (aynı ağda, program açıkken). Bu adresi sadece yayını yöneten kişiye verin.

**Stream Deck+ için hazır ayar dosyası:** program zip'inde `Technoscope_vMix_Panel.companionconfig` dosyası gelir (depoda `companion/` klasöründe). Bitfocus Companion 4.x / 5.x için hazırlandı.

1. Bitfocus Companion'ı kurun ve açın (ücretsiz). Stream Deck uygulaması kapalı olmalı, Stream Deck'i aynı anda tek program kullanabilir.
2. Companion'da **Import / Export → Import** ile dosyayı seçin ve **Full import** deyin. Bu, Companion'daki tuşların, bağlantıların ve değişkenlerin yerine geçer; Companion'ı yeni kurduysanız sorun yok. Generic HTTP modülü Companion'da yoksa **Modules** bölümünden yükleyin.
3. Programda **Uzaktan kontrol** sekmesinde **Durumu Companion'a bildir** kutusunu işaretleyin.

Tuşlar: üst sıra **CANLI**, **ÜST YAZI**, **YER**, **SAAT**; alt sıra **KAYAN YAZI**, **SORU KARTI**. Açık olan tuş kırmızı, kapalı olan yeşil yanar; basınca açılır / kapanır. Program kapalıysa ya da Companion'a 20 saniyedir durum gelmiyorsa tuşlar gri olur.

Döner düğmeler (soldan sağa; dokunmatik şeritte o anki seçim yazar):

1. **Hazır ayar:** çevirince **Konuklar** sekmesindeki hazır ayar listesinde seçim ileri / geri gider, şeritte adı yazar; basınca o hazır ayar yüklenir ve yayına gider. Seçilen hazır ayar henüz yüklenmediyse şerit ve programdaki **Yükle** düğmesi turuncu yanar.
2. **Kayan hız:** sağa çevirince kayan yazı hızlanır, sola çevirince yavaşlar (her tık 2 saniye). Şeritte bir turun süresi yazar.
3. (boş: v5.4'te soru düğmesi kaldırıldı)
4. **Boş yer:** 5 konuklu video düzenindeki boş yerde ne gösterileceğini seçer: soru kartı, döviz kurları, RSS başlıkları, logo ya da boş.

Program başka bir bilgisayardaysa Companion'da **Connections → vMixPanel** bağlantısında `localhost` yerine o bilgisayarın IP adresini yazın. Companion başka bir ağ adresinde açılıyorsa (örn. `http://192.168.1.10:8000`), programdaki **Companion adresi** kutusuna bu adresi yazın; sonuna `/buttons/1` gibi bir şey eklemeyin.

Elgato'nun kendi Stream Deck programıyla (Companion olmadan): tuşa **System → Website** eylemini koyun, adres `http://localhost:8090/abone/ver`, **GET request in background** kutusunu işaretleyin. Diğer komutlar da aynı biçimde çalışır.

**Stream Deck / Bitfocus Companion** (varsa):

1. Companion'da **Generic HTTP** bağlantısı ekleyin, temel adres olarak `http://localhost:8090/` yazın.
2. Her tuşa bir **GET** eylemi koyup komutu yazın. Komutlar yayına hemen gider.

| Komut | Ne yapar |
|---|---|
| `isimlik/1/gizle`, `isimlik/1/goster`, `isimlik/1/degistir` | 1. konuğun isimliği (1–6) |
| `isimlik/hepsi/gizle`, `isimlik/hepsi/goster` | Bütün isimlikler |
| `kart/goster`, `kart/kaldir` | Soru kartı sekmesindeki metni göster / kartı kaldır. `kart/goster?ad=Ayşe&metin=Merhaba` ile metin de gönderilebilir |
| `canli/degistir` (goster, gizle) | CANLI rozeti |
| `kayan/degistir` (goster, gizle) | Kayan yazı |
| `hazir/1`, `hazir/Pazar sohbeti` | Hazır ayarı (sıra numarası ya da adıyla) yükle ve yayına gönder |
| `hazir/sonraki`, `hazir/onceki`, `hazir/uygula` | Hazır ayar listesinde seçimi değiştir / seçiliyi yayına gönder |
| `kayan/hizli`, `kayan/yavas` | Kayan yazıyı 2 saniye hızlandır / yavaşlat |
| `bosyer/sonraki`, `bosyer/onceki` | 5 konuklu video düzenindeki boş yerde gösterileni değiştir |
| `gonder` | Yayına gönder (F5) |
| `abone/ses/degistir` (goster, gizle) | Abone videosunun sesi (aç / kapat) |
| `abone/ver` | Abone videosunu şimdi oynat |
| `abone/dongu/degistir` (goster, gizle) | Abone videosu döngüsü |

- Varsayılan olarak adrese sadece bu bilgisayar erişir. Companion başka bir bilgisayardaysa **Ağdaki diğer bilgisayarlar da erişebilsin** kutusunu işaretleyin ve Companion'da `localhost` yerine bu bilgisayarın IP adresini yazın; Windows güvenlik duvarı bir kez izin isteyebilir.
- Port doluysa (başka bir program kullanıyorsa) sekmede kırmızı uyarı çıkar; farklı bir port seçin. Varsayılan port **8090**. 8088 ve 8099 vMix'in kendi portları (Web ve TCP API) olduğu için seçilemez; eski ayarlarda 8099 varsa program açılışta 8090'a taşır ve bir kez haber verir.
- `http://localhost:8090/` adresini tarayıcıda açınca bütün komutlar tıklanabilir liste olarak görünür.

**Stream Deck tuş renkleri** (isimlik ekrandaysa kırmızı, değilse yeşil gibi): program her değişiklikte durumu Companion'ın değişkenlerine bildirir. 1 = açık / ekranda, 0 = kapalı.

| Değişken | Ne gösterir |
|---|---|
| `isimlik1` … `isimlik6` | O konuğun isimliği ekranda mı |
| `canli` | CANLI rozeti |
| `kayan` | Kayan yazı |
| `kart` | Soru kartı ekranda mı |
| `ust` | Üst etiket |
| `yer` | Yer bilgisi |
| `saat` | Saat |
| `hazirAd`, `kayanSure`, `bosYer` | Döner düğmelerin şeritte gösterdiği seçim |
| `nabiz` | Program açık mı (tuşları griye çevirmek için) |
| `hazirBekliyor` | Seçili hazır ayar henüz yüklenmedi: 1, yüklendi: 0 (şerit turuncu) |

1. Companion'da **Variables → Custom Variables** bölümünde bu adlarla değişkenleri bir kez oluşturun (başlangıç değeri 0).
2. Tuşun arka planını kapalı rengine (örn. yeşil) ayarlayın.
3. Tuşa **Feedbacks** altından Internal'daki değişken değerini kontrol eden geri bildirimi ekleyin (**Variable: Check value**): `$(custom:isimlik1)` = `1` ise arka plan kırmızı.
4. Programda **Uzaktan kontrol** sekmesinde **Durumu Companion'a bildir** işaretleyin (varsayılan kapalı). Companion adresi varsayılan `http://127.0.0.1:8000`; Companion başka bilgisayardaysa onun adresini yazın.

Pencerenin altında bağlantı durumu yazar; Companion'da olmayan değişkenler de orada listelenir. Companion kapalıysa program sessizce devam eder.

**Grafiği ağdaki başka bilgisayarda açmak** (örn. vMix başka bilgisayardaysa ya da tablette izlemek için): en kolayı vMix sekmesinde **Ağ adresi…** düğmesi. Program gerekirse ağdan erişimi açar (önce sorar) ve iki adresi gösterir: **vMix için** ve **Tarayıcıda bakmak için**, her birinin yanında **Kopyala** düğmesiyle; e-postaya ya da mesaja yapıştırıp paylaşabilirsiniz. Elle: **Uzaktan kontrol** sekmesinde listenin en üstünde `http://<bu bilgisayarın IP'si>:8090/grafik/?vmix` adresi durur; aynı adres Logo ve vMix sekmesinin altında da yazar. Bu adresi diğer bilgisayardaki vMix'te **Web Browser** girişinin URL'sine yapıştırın (Width / Height çözünürlükle aynı). Grafik dosya paylaşımı gerekmeden, bu programdan güncellenir. Tarayıcıda sadece bakmak için adresin sonundaki `?vmix`'i silin. Windows güvenlik duvarı ilk seferde izin isteyebilir; **Özel ağ** için izin verin. Program kapalıyken bu adres çalışmaz.

## Hazır yayın ayarları {#hazir}

Her hafta tekrarlanan yayınlar için bütün yayın ayarlarını bir adla saklayıp tek tuşla geri yükleyin. Liste **Konuklar** sekmesinin üstündedir.

- **Güncelle** listede seçili hazır ayarın üzerine şu anki ayarları yazar (önce sorar); adı ve listedeki yeri değişmez. Yüklü hazır ayardan sonra bir ayar değişirse **Güncelle** turuncu yanar; seçilen hazır ayar henüz yüklenmediyse **Yükle** turuncu yanar.
- **Farklı kaydet…** şu anki ayarları yeni bir adla saklar (örn. *Pazar sohbeti*). Aynı ad varsa üzerine yazmadan önce sorar.
- Listeden seçip **Yükle**'ye basınca ayarlar forma yüklenir; yayına **Yayına gönder** (F5) ile gider. "Her değişiklikte otomatik gönder" açıksa hemen gider.
- **Sil** seçili hazır ayarı siler.
- Program açılırken en son yüklediğiniz hazır ayar seçili gelir.
- Hazır ayara girenler: konuklar (sayı, yerleşim, çerçeve oranı, isim ve unvanlar), gündem etiketi ve başlığı, kayan yazı, üst etiket, CANLI rozeti, saat ve yer bilgisi, renkler, logo, yazı tipleri ve boyutlar, pencere çerçevesi, isimlik yeri.
- v4.1'den beri bunlar da girer: şablon klasörü, çözünürlük, kamera çözünürlükleri, vMix ve Companion adresi, YouTube bağlantısı, API anahtarı ve yorum ayarları, uzaktan kontrol ayarları. Yani hazır ayar programdaki her ayarı saklar. Bunları içermeyen eski hazır ayarlar yüklenince bu ayarlar değişmez. Dışa aktarırken API anahtarı istenmezse hazır ayarlardan da çıkarılır.
- Stream Deck / Companion: `hazir/1` (listedeki sıra) ya da `hazir/Pazar sohbeti` (ad) hazır ayarı yükler ve hemen yayına gönderir.

## Ayarları dışa / içe aktar {#yedek}

**vMix** sekmesinde, **Ayarları sıfırla…** yanında. Yedek almak ya da ayarları başka bir bilgisayara taşımak için.

- **Dışa aktar…** bütün ayarları, konuk listesini, hazır ayarları ve kendi logolarınızı tek bir `.vmp` dosyasına yazar (eski `.vgp` dosyaları da açılır). Logolar dosyanın içine gömülür; başka bilgisayarda ayrıca kopyalamanız gerekmez.
- YouTube API anahtarı kişiseldir ve varsayılan olarak dosyaya yazılmaz. İsterseniz açılan pencerede **YouTube API anahtarını da ekle** kutusunu işaretleyin. Dosyayı başkasına verecekseniz eklemeyin.
- **İçe aktar…** onay sorup şu anki ayarların, konuk listesinin ve hazır ayarların yerine dosyadakileri koyar. Dil ve tema değişmez. Dosyada API anahtarı yoksa ya da şablon klasörü bu bilgisayarda yoksa mevcutları kalır.
- Gömülü logolar `%APPDATA%\Technoscope\Logolar` klasörüne çıkarılır.
- İçe aktardıktan sonra **Yayına gönder** (F5); isimlik yeri değiştiyse vMix'teki kamera değerlerini yeniden yapıştırın.

## Sorunlar {#sorunlar}

**Grafik vMix'te hiç değişmiyor.** Programdaki klasör ile vMix'teki URL aynı klasörü mü gösteriyor? **vMix adresini kopyala** ile adresi yeniden alıp karşılaştırın. Sağ altta "Gönderildi" yazıyor mu?

**Yeni özellikler (konuk sayısı, renkler) vMix'te görünmüyor.** v1.25'ten itibaren program açılışta eski şablonu kendiliğinden yeniler, vMix'teki grafik de yeni sürümü görünce kendini bir kez yeniden yükler. Daha eski bir şablon kullanıyorsanız (v1.24 ve öncesi) bir kereliğine **Şablonu kur / yenile**'ye basın ve vMix'te girişe sağ tıklayıp **Reload** deyin; sonraki güncellemelerde gerekmez.

**Grafik kaymış ya da kesik.** vMix'te girişin Width / Height değerleri programdaki çözünürlükle aynı olmalı (3840 × 2160 ya da 1920 × 1080). Boyut yanlışsa grafiğin ortasında kırmızı bir uyarı çıkar ve girişin gerçek boyutunu yazar; düzeltince kendiliğinden kaybolur. Uyarı yalnızca programın verdiği adresle (sonu `?vmix`) açılınca çıkar; şablona Chrome'da bakmak için **Tarayıcıda aç** düğmesini kullanın; orada uyarı çıkmaz. v1.14 ya da öncesinden kalan bir vMix girişinde uyarıyı geri almak için **vMix adresini kopyala** ile adresi bir kez yenileyin.

**Şablonu güncellemek istiyorum.** v1.25'ten itibaren kendiliğinden olur: program açılışta şablonu yeniler, vMix'teki sayfa kendini yeniden yükler. Elle yapmak için: Yeni program sürümü yeni şablonla gelir. **Şablonu kur / yenile**'ye basın; isimler ve ayarlar korunur. Sonra vMix'te girişe bir kez sağ tıklayıp **Reload** deyin.

**Logo görünmüyor.** Dosya taşınmış ya da silinmiş olabilir; programda "Dosya bulunamadı" yazar. Logoyu yeniden seçin.

**"Gönderilemedi" hatası.** Klasöre yazma izni yok ya da dosya başka bir programda açık. Başka bir klasör seçin.

Soru ve öneriler için: başlıktaki **İletişim** bağlantısı ya da info@technoscopetv.com
