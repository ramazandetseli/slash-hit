# Shatter Surge v3.0 — Full Studio Edition (Unity Mobile Game)

**Smash Hit** ve **Ballz** tarzı mekanikleri birleştiren; **1v1 Multiplayer Arena (Quick Match + Gerçek LAN UDP)**, **Küresel/Günlük/Arena Oyuncu Tablosu**, **Bölge Boss Savaşları**, **Ayarlar & Profil**, **Surge Fever**, **Kalıcı Geliştirme Laboratuvarı** ve **Ödüllü Reklam** sistemiyle eksiksiz bir 60 FPS Unity mobil oyunu.

## Teslim Edilen Dosyalar

1. **`ShatterSurgeUnity/`** — Doğrudan Unity Hub üzerinden açabileceğin tam Unity projesi (`2022.3 LTS` ve `Unity 6` uyumlu).
2. **`ShatterSurge.unitypackage`** — Mevcut herhangi bir Unity projesine sürükle-bırak ile aktarabileceğin `.unitypackage` paketi.
3. **`ShatterSurgeWeb/`** — Oyunu tanıtmak ve reklam kampanyalarında kullanmak için hazırlanan, kaydırdıkça bölge rengi değiştiren animasyonlu tanıtım web sitesi + tarayıcıda oynanabilir mini demo (`index.html`, `styles.css`, `app.js`).

### Tanıtım Web Sitesini Açma (`ShatterSurgeWeb`)
`ShatterSurgeWeb/index.html` dosyasını doğrudan tarayıcıda açabilir veya yerel bir sunucuyla başlatabilirsin:
```bash
python3 -m http.server 8765 --directory "ShatterSurgeWeb"
```

---

## Kurulum ve Çalıştırma

### Yöntem A — Hazır Projeyi Açma (En Hızlı)
1. **Unity Hub**'ı aç ve **Add > Add project from disk** ile `ShatterSurgeUnity` klasörünü seç.
2. `Assets/Scenes/MainScene.unity` sahnesini aç ve **Play (▶)** butonuna bas.
3. İstersen `Tools > Shatter Surge > Configure Mobile Settings (Portrait 60FPS)` ile dikey mobil ayarlarını uygula.

### Yöntem B — `.unitypackage` İle İçe Aktarma
1. Unity içinde yeni veya mevcut bir **3D (Built-in veya URP)** proje aç.
2. `ShatterSurge.unitypackage` dosyasını Unity **Project** penceresine sürükle ve **Import** de.
3. `Assets/Scenes/MainScene.unity` sahnesini aç (veya `Tools > Shatter Surge > Create Playable Scene` tıkla) ve **Play** tuşuna bas.

---

## v3.0 Özellikleri

- **1v1 Multiplayer Arena (`⚔ 1v1 ARENA`):**
  - **Hızlı 1v1 Eşleşme (+40 ◆):** 90 saniyelik canlı düelloda ELO dengeli rakip hayaletiyle yarış. x4/x5 kombo, Surge Fever veya patlama yaptığında rakibinin koridoruna **Sabotaj Engeli** yolla!
  - **Gerçek LAN / Wi-Fi Düellosu (`LanUdpTransport.cs`):** .NET `UdpClient` üzerinden aynı ağda veya yerel portlarda (`47777` ↔ `47778`) iki istemci arasında gerçek zamanlı skor, mesafe ve sabotaj paketi paylaşımı.
  - **Arena ELO & Lig Sistemi:** Bronz, Gümüş, Altın, Elmas, Şampiyon ligleri ve galibiyet serisi takibi.
- **Oyuncu Tablosu (`🏆`):**
  - **Klasik**, **Günlük** ve **Arena ELO** sekmeleri; avatar renkleri, lig rozetleri ve alt kısımda sabit **"SENİN SIRAN"** göstergesi (`UGS_LEADERBOARDS_ENABLED` ile Unity Gaming Services'e bağlanmaya hazır).
- **Ayarlar & Oyuncu Profili (`⚙`):**
  - Oyuncu adı değiştirme, 6 avatar rengi, kariyer özeti, ayrı **Efekt / Müzik Ses** seviyeleri, **Grafik Kalitesi** (Düşük/Orta/Yüksek — parçacık ve şok dalgası bütçesini yönetir), **Hedef FPS (30/60/120)**, **Kamera Titreşimi**, **Nişan Yardımı**, **Dokunma Titreşimi**, **TR/EN Dil** ve 2 adımlı **Verileri Sıfırlama**.
- **Bölge Boss Savaşları, Surge Fever, Patlayıcı Küpler & Uzun Vadeli İlerleme:**
  - Her 250m'de **Bölge Koruyucusu Boss**, %100'de sınırsız/ücretsiz delici toplu **Surge Fever**, zincirleme **Patlayıcı Küpler**, **Dönen Cam Bariyerler**, **Altın Prizmalar**, 5 kalıcı yetenek (`GELİŞTİR`), 8 top kostümü (`ApexRainbow` dahil), 7 Günlük Giriş Ödülü, 3 eşzamanlı görev, 8 başarım ve Hesap XP rütbe sistemi.
- **Ödüllü Reklam Akışları (`AdManager.cs`):**
  - Yandığında **+15 Top & 3sn Kalkan**, Oyun Bitti'de **2× Kristal**, Ana Menü'de **+25 ◆ Ücretsiz Kristal** (`SimulatedRewardedAdProvider` ile hemen test edilebilir; `UNITY_ADS_ENABLED` / `ADMOB_ENABLED` adaptörleri hazırdır).
