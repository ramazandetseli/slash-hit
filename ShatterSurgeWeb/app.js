(function () {
  "use strict";

  const ZONES = [
    { name: "Glacier", accent: "#38e8ff", rgb: "56, 232, 255", bg: "#060b14", fog: [6, 15, 28] },
    { name: "Amber",   accent: "#ffb838", rgb: "255, 184, 56", bg: "#120b05", fog: [26, 15, 7] },
    { name: "Jade",    accent: "#30f091", rgb: "48, 240, 145", bg: "#05120e", fog: [6, 24, 19] },
    { name: "Neon",    accent: "#c95cff", rgb: "201, 92, 255", bg: "#0d0618", fog: [18, 8, 34] },
    { name: "Crimson", accent: "#ff3858", rgb: "255, 56, 88",  bg: "#160509", fog: [28, 6, 12] }
  ];

  const I18N = {
    tr: {
      nav_features: "Özellikler",
      nav_zones: "5 Bölge",
      nav_demo: "Canlı Demo",
      nav_arena: "Boss & 1v1",
      nav_meta: "Gelişim",
      sound_on: "SES",
      nav_cta: "İndir",
      hero_badge: "v3.0 FULL STUDIO EDITION • 60 FPS MOBİL",
      hero_t1: "KIR.",
      hero_t2: "SEK.",
      hero_t3: "HÜKMET.",
      hero_desc: "Smash Hit'in hipnotik cam parçalama akışı, Ballz'un stratejik numaralı blokları, 250m'de bir çıkan Bölge Boss'ları ve canlı 1v1 Arena düellosu tek bir ultra hafif mobil oyunda buluşuyor.",
      hero_cta_play: "TARAYICIDA HEMEN DENE",
      hero_cta_dl: "UNITY PAKETİ & MAĞAZA",
      stat_fps: "Akıcı Performans",
      stat_zones_unit: "BÖLGE",
      stat_zones: "Dinamik Atmosfer",
      stat_arena: "Canlı Sabotaj",
      stat_light: "Sıfır Yük",
      hero_bg_hint: "💡 İpucu: Arka plandaki uçan kristallere tıklayarak parçalayabilirsin!",
      scroll_down: "KEŞFETMEK İÇİN KAYDIR",
      feat_eyebrow: "SMASH HIT × BALLZ HİBRİT MEKANİĞİ",
      feat_title: "Her Atış Strateji, Her Kırılış Senfoni",
      feat_sub: "Telefonu yormayan prosedürel fizik motoru ve sıfır harici varlık mimarisiyle saatlerce süren saf arcade akışı.",
      f1_title: "Çoklu Top Kombo (x1 → x5)",
      f1_desc: "Kristal prizmaları kaçırmadan vur, pentatonik armonilerle seri yap ve tek dokunuşta 5 paralel top fırlat.",
      f2_title: "Numaralı Bloklar & Sekme",
      f2_desc: "2 ila 28+ canlı cam blokları kır. Duvarlardan seken toplarla (Ricochet) yan kristalleri de zincirleme indir.",
      f3_title: "Patlayıcı Küpler & Dönen Bariyer",
      f3_desc: "Turuncu patlayıcı küpü vur, 5.2m yarıçaplı şok dalgasıyla yüksek canlı duvarları tek seferde havaya uçur.",
      f4_title: "Surge Fever Aşırı Yük",
      f4_desc: "Fever barını %100 doldur; sınırsız ücretsiz delici toplar, 2× atış hızı ve 2× skor yağmuru başlasın.",
      f5_title: "Bölge Koruyucusu Boss'lar",
      f5_desc: "Her 250 metrede dönen kalkanlı Boss arenası açılır. Zafer kazandığında +15 ◆ Kristal ve yeni Checkpoint açılır.",
      f6_title: "Ödüllü Reklamla Devam Et",
      f6_desc: "Topların bittiğinde 5sn'lik \"Devam Et?\" şansı: reklam izleyip +15 Top, 3sn Kalkan ve Yavaş Çekim ile dön.",
      zone_eyebrow: "KAYDIRDIKÇA DEĞİŞEN DÜNYA",
      zone_title: "5 Bölge. Zorunlu Tükenme Eğrisi.",
      zone_sub: "Bölgeler arasında kaydırırken sitenin ve arka plan tünelinin rengi gerçek zamanlı değişir; hız ve blok dayanıklılığı seni hataya zorlar.",
      z1_name: "Buzul Tüneli", z1_desc: "11 m/s • Blok HP 1-2 • +3 Top/Kristal",
      z2_name: "Kehribar Tapınak", z2_desc: "15 m/s • Hareketli Kapılar • Dönen Bariyerler",
      z3_name: "Zümrüt Mahzen", z3_desc: "19 m/s • Obsidyen Sütunlar • Blok HP 3-6",
      z4_name: "Neon Boşluk", z4_desc: "23 m/s • Blok HP 5-10 • Yüksek Tempo",
      z5_name: "Kızıl Aşırı Yük", z5_desc: "28-36 m/s • +2 Top Kıtlığı • Zorunlu Hata",
      curve_title: "Mühendislik Dengesi: Hız & Top Kıtlığı Eğrisi",
      demo_eyebrow: "İNTERAKTİF ÖNİZLEME",
      demo_title: "Tarayıcıda Hemen Oyna",
      demo_desc: "Sağdaki ekrana tıkla veya dokun: yaklaşan camgöbeği kristalleri kırıp +3 Top topla, numaralı blokları parçala, turuncu ✦ Patlayıcı Küpleri patlat ve toplar sıfırlandığında Reklam İzleyerek Devam Et (+15 Top) akışını bizzat dene!",
      leg_prism: "Kristal Prizma: +3 Top & Kombo",
      leg_block: "Numaralı Blok: Vur & Parçala",
      leg_boom: "Patlayıcı Küp (✦): Alan Hasarı",
      leg_revive: "0 Topta: 3sn Ödüllü Reklamla +15 Top",
      demo_reset: "↻ Demoyu Sıfırla",
      hud_score: "SKOR",
      hud_mult: "SERİ",
      hud_balls: "TOP",
      demo_tap: "NİŞAN AL & TIKLA",
      rev_title: "DEVAM ET?",
      rev_sub: "Topların tükendi! Reklamla kaldığın yerden dön.",
      rev_btn: "▶ REKLAM İZLE (+15 TOP)",
      rev_skip: "Tekrar Oyna",
      ad_title: "ÖDÜLLÜ REKLAM",
      ad_wait: "Ödül hazırlanıyor...",
      boss_eyebrow: "250M BÖLGE FİNALİ",
      boss_heading: "Dönen Kalkanlı Bölge Koruyucusu",
      boss_desc: "Önce yörüngedeki kalkan bloklarını kır, ardından çekirdeğe odaklan. Saldırı uyarısı dolduğunda fırlatılan duvarı parçala ve +15 ◆ Kristal ödülünü kap!",
      pvp_eyebrow: "CANLI MULTIPLAYER",
      pvp_heading: "90sn 1v1 Arena & Sabotaj",
      pvp_you: "SEN",
      pvp_sab: "⚔ x4 Kombo veya Surge Fever → Rakip koridoruna Sabotaj Bloğu yollar!",
      pvp_desc: "Tek dokunuşla ELO eşleşmesine gir veya aynı Wi-Fi ağında gerçek UDP soketleri (47777 ↔ 47778) üzerinden arkadaşınla yarış.",
      meta_eyebrow: "SAATLERCE OYNANABİLİRLİK",
      meta_title: "Derin İlerleme & Rekabet Ekosistemi",
      lab_title: "Geliştirme Laboratuvarı (Sv.1 → Sv.5)",
      up1: "Başlangıç Topları (+15'e kadar)",
      up2: "Kritik Vuruş 2× (%30'a kadar)",
      up3: "Altın Prizma Şansı (+6 Top)",
      up4: "Güç & Surge Fever Süresi",
      up5: "Çarpışma Zırhı (-5 Ceza)",
      skins_title: "8 Top Kostümü (Apex Rainbow Dahil)",
      skins_note: "Kostüme tıkla ve arka plan parlaklığını test et! 7 Günlük Giriş Takvimi, 3 Eşzamanlı Görev ve 8 Başarım seni bekliyor.",
      dl_eyebrow: "ANDROID • iOS • UNITY PAKETİ",
      dl_title: "Shatter Surge'a Katıl",
      dl_sub: "Yeni sezon turnuvalarından ve erken erişim ödüllerinden haberdar olmak için kaydol veya Unity projesini hemen aç.",
      prereg_btn: "ÖN KAYIT OL (+50 ◆)",
      prereg_ok: "✓ Kaydın alındı! Lansmanda +50 Kristal hesabına tanımlanacak.",
      footer_copy: "Unity 2022.3 / Unity 6 • Sıfır Harici Dosya • 60 FPS Mobil Mimari",
      email_ph: "ornek@mail.com"
    },
    en: {
      nav_features: "Features",
      nav_zones: "5 Zones",
      nav_demo: "Live Demo",
      nav_arena: "Boss & 1v1",
      nav_meta: "Meta",
      sound_on: "SFX",
      nav_cta: "Get Game",
      hero_badge: "v3.0 FULL STUDIO EDITION • 60 FPS MOBILE",
      hero_t1: "SHATTER.",
      hero_t2: "RICOCHET.",
      hero_t3: "DOMINATE.",
      hero_desc: "Smash Hit's hypnotic glass-shattering flow meets Ballz-style numbered blocks, 250m Zone Guardian Bosses, and live 1v1 Arena duels in one ultra-lightweight mobile game.",
      hero_cta_play: "PLAY BROWSER DEMO",
      hero_cta_dl: "UNITY PACKAGE & STORE",
      stat_fps: "Silky Smooth",
      stat_zones_unit: "ZONES",
      stat_zones: "Dynamic Worlds",
      stat_arena: "Live Sabotage",
      stat_light: "Zero Bloat",
      hero_bg_hint: "💡 Tip: Click any floating crystal in the background tunnel to shatter it!",
      scroll_down: "SCROLL TO EXPLORE",
      feat_eyebrow: "SMASH HIT × BALLZ HYBRID",
      feat_title: "Every Shot Is Strategy. Every Hit Is Music.",
      feat_sub: "Procedural 3D meshes, pooled physics shards, and synthesized pentatonic chimes deliver hours of zero-lag arcade flow.",
      f1_title: "Multi-Ball Combo (x1 → x5)",
      f1_desc: "Hit crystal prisms in sequence, build pentatonic streaks, and unleash 5 parallel steel spheres per tap.",
      f2_title: "Numbered Blocks & Ricochet",
      f2_desc: "Break 2 to 28+ HP glass barriers. Bounce balls off tunnel walls to chain-shatter flanking crystals.",
      f3_title: "Explosive Cubes & Spinners",
      f3_desc: "Strike orange explosive cubes to unleash a 5.2m shockwave blasting neighboring armored blocks.",
      f4_title: "Surge Fever Overdrive",
      f4_desc: "Fill the Fever bar to 100% for free piercing ammo, 2× fire rate, and 2× score overdrive.",
      f5_title: "Zone Guardian Bosses",
      f5_desc: "Every 250m spawns an orbiting-shield Boss. Defeat it for +15 ◆ Shards and the next Zone Checkpoint.",
      f6_title: "Watch Ad to Continue",
      f6_desc: "Out of balls? Get a 5s Continue offer: watch a rewarded ad for +15 Balls, 3s Shield & Slow-Mo.",
      zone_eyebrow: "SCROLL-MORPHING ATMOSPHERE",
      zone_title: "5 Zones. Engineered Attrition Curve.",
      zone_sub: "Scrolling shifts the site and tunnel palette in real time as speed, block HP, and ammo scarcity escalate.",
      z1_name: "Glacier Tunnel", z1_desc: "11 m/s • Block HP 1-2 • +3 Balls/Prism",
      z2_name: "Amber Temple", z2_desc: "15 m/s • Moving Gates • Rotating Blades",
      z3_name: "Jade Vault", z3_desc: "19 m/s • Obsidian Pillars • Block HP 3-6",
      z4_name: "Neon Abyss", z4_desc: "23 m/s • Block HP 5-10 • High Speed",
      z5_name: "Crimson Overdrive", z5_desc: "28-36 m/s • +2 Ball Scarcity • Forced Error",
      curve_title: "Engineered Balance: Speed & Ammo Scarcity Curve",
      demo_eyebrow: "INTERACTIVE PREVIEW",
      demo_title: "Play Right In Your Browser",
      demo_desc: "Click or tap inside the phone screen: shatter cyan prisms for +3 Balls, break numbered blocks, detonate orange ✦ Explosive Cubes, and test the Rewarded Ad Revive (+15 Balls) when ammo runs out!",
      leg_prism: "Crystal Prism: +3 Balls & Streak",
      leg_block: "Numbered Block: Hit & Break",
      leg_boom: "Explosive Cube (✦): AoE Blast",
      leg_revive: "At 0 Balls: 3s Rewarded Ad (+15 Balls)",
      demo_reset: "↻ Reset Demo",
      hud_score: "SCORE",
      hud_mult: "STREAK",
      hud_balls: "BALLS",
      demo_tap: "AIM & CLICK",
      rev_title: "CONTINUE?",
      rev_sub: "Out of balls! Watch a short ad to revive.",
      rev_btn: "▶ WATCH AD (+15 BALLS)",
      rev_skip: "Restart Run",
      ad_title: "REWARDED AD",
      ad_wait: "Preparing reward...",
      boss_eyebrow: "250M ZONE FINALE",
      boss_heading: "Orbiting-Shield Zone Guardian",
      boss_desc: "Shatter the orbiting shield nodes, focus the diamond core, break incoming attack walls, and earn +15 ◆ Shards.",
      pvp_eyebrow: "LIVE MULTIPLAYER",
      pvp_heading: "90s 1v1 Arena & Sabotage",
      pvp_you: "YOU",
      pvp_sab: "⚔ x4 Streak or Surge Fever → Sends a Sabotage Block to rival's lane!",
      pvp_desc: "Jump into ELO matchmaking or duel friends on local Wi-Fi over real UDP sockets (47777 ↔ 47778).",
      meta_eyebrow: "LONG-TERM PROGRESSION",
      meta_title: "Deep Upgrades, Skins & Leaderboards",
      lab_title: "Upgrade Lab (Lv.1 → Lv.5)",
      up1: "Starting Ammo (up to +15)",
      up2: "Critical Strike 2× (up to 30%)",
      up3: "Golden Prism Luck (+6 Balls)",
      up4: "Power-Up & Fever Duration",
      up5: "Impact Armor (-5 Crash Penalty)",
      skins_title: "8 Ball Skins (Incl. Apex Rainbow)",
      skins_note: "Click a skin to preview its glow! Plus 7-Day Daily Login Calendar, 3 Active Mission Slots & 8 Achievements.",
      dl_eyebrow: "ANDROID • iOS • UNITY PACKAGE",
      dl_title: "Join Shatter Surge",
      dl_sub: "Pre-register for launch rewards or open the ready-to-build Unity project today.",
      prereg_btn: "PRE-REGISTER (+50 ◆)",
      prereg_ok: "✓ Registered! +50 Shards will be waiting for you at launch.",
      footer_copy: "Unity 2022.3 / Unity 6 • Zero External Assets • 60 FPS Mobile Architecture",
      email_ph: "you@example.com"
    }
  };

  let currentLang = "tr";
  let soundEnabled = true;

  // --- Lightweight Web Audio Synthesizer ---
  const AudioSynth = {
    ctx: null,
    ensure() {
      if (!soundEnabled) return null;
      if (!this.ctx) {
        const AC = window.AudioContext || window.webkitAudioContext;
        if (AC) this.ctx = new AC();
      }
      if (this.ctx && this.ctx.state === "suspended") {
        this.ctx.resume().catch(() => {});
      }
      return this.ctx;
    },
    chime(idx) {
      const ctx = this.ensure();
      if (!ctx) return;
      const notes = [523.25, 587.33, 659.25, 783.99, 880.0, 1046.5, 1174.66];
      const f = notes[Math.min(notes.length - 1, Math.max(0, idx))];
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = "triangle";
      osc.frequency.setValueAtTime(f, ctx.currentTime);
      gain.gain.setValueAtTime(0.14, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.35);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.36);
    },
    hit() {
      const ctx = this.ensure();
      if (!ctx) return;
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = "sine";
      osc.frequency.setValueAtTime(420, ctx.currentTime);
      osc.frequency.exponentialRampToValueAtTime(160, ctx.currentTime + 0.08);
      gain.gain.setValueAtTime(0.11, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.09);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.09);
    },
    boom() {
      const ctx = this.ensure();
      if (!ctx) return;
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = "sawtooth";
      osc.frequency.setValueAtTime(135, ctx.currentTime);
      osc.frequency.exponentialRampToValueAtTime(34, ctx.currentTime + 0.35);
      gain.gain.setValueAtTime(0.18, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.36);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start();
      osc.stop(ctx.currentTime + 0.37);
    }
  };

  // --- Background Perspective Tunnel Canvas ---
  const bgCanvas = document.getElementById("tunnel-bg");
  const bgCtx = bgCanvas.getContext("2d");
  let bgW = 1280, bgH = 720;
  let activeZoneIdx = 0;
  let scrollBoost = 0;
  let lastScrollY = window.scrollY;
  const bgCrystals = [];
  const bgShards = [];

  function resizeBg() {
    bgW = bgCanvas.width = window.innerWidth;
    bgH = bgCanvas.height = window.innerHeight;
  }
  window.addEventListener("resize", resizeBg);
  resizeBg();

  for (let i = 0; i < 16; i++) {
    bgCrystals.push({
      x: (Math.random() - 0.5) * 2.2,
      y: (Math.random() - 0.5) * 1.6,
      z: 0.2 + Math.random() * 1.4,
      rot: Math.random() * Math.PI * 2
    });
  }

  bgCanvas.addEventListener("click", (e) => {
    const mx = e.clientX;
    const my = e.clientY;
    for (let i = 0; i < bgCrystals.length; i++) {
      const c = bgCrystals[i];
      const scale = 1 / Math.max(0.15, c.z);
      const sx = bgW * 0.5 + c.x * bgW * 0.28 * scale;
      const sy = bgH * 0.5 + c.y * bgH * 0.28 * scale;
      const r = 18 * scale;
      if (Math.hypot(mx - sx, my - sy) < Math.max(28, r + 14)) {
        AudioSynth.chime(i % 7);
        const col = ZONES[activeZoneIdx].accent;
        for (let s = 0; s < 10; s++) {
          const ang = (Math.PI * 2 * s) / 10;
          bgShards.push({
            x: sx, y: sy,
            vx: Math.cos(ang) * (2 + Math.random() * 4),
            vy: Math.sin(ang) * (2 + Math.random() * 4),
            life: 1, color: col
          });
        }
        c.z = 1.6;
        c.x = (Math.random() - 0.5) * 2.2;
        c.y = (Math.random() - 0.5) * 1.6;
        break;
      }
    }
  });

  let ringPhase = 0;
  function renderBgTunnel() {
    const zInfo = ZONES[activeZoneIdx];
    bgCtx.fillStyle = `rgb(${zInfo.fog[0]}, ${zInfo.fog[1]}, ${zInfo.fog[2]})`;
    bgCtx.fillRect(0, 0, bgW, bgH);

    const speed = 0.0045 + scrollBoost * 0.015;
    scrollBoost *= 0.92;
    ringPhase = (ringPhase + speed) % 1;

    const cx = bgW * 0.5;
    const cy = bgH * 0.5;

    // Octagonal perspective tunnel rings
    bgCtx.lineWidth = 1.5;
    for (let i = 0; i < 14; i++) {
      const depth = ((i / 14) + (1 - ringPhase)) % 1;
      const z = 0.12 + depth * 1.3;
      const scale = 1 / z;
      const rx = bgW * 0.26 * scale;
      const ry = bgH * 0.26 * scale;
      const alpha = Math.max(0, Math.min(0.42, (1 - depth) * 0.45));

      bgCtx.strokeStyle = `rgba(${zInfo.rgb}, ${alpha.toFixed(3)})`;
      bgCtx.beginPath();
      for (let k = 0; k <= 8; k++) {
        const a = (k * Math.PI) / 4 + Math.PI / 8;
        const px = cx + Math.cos(a) * rx;
        const py = cy + Math.sin(a) * ry;
        if (k === 0) bgCtx.moveTo(px, py);
        else bgCtx.lineTo(px, py);
      }
      bgCtx.stroke();
    }

    // Floating clickable crystals
    for (let i = 0; i < bgCrystals.length; i++) {
      const c = bgCrystals[i];
      c.z -= speed * 1.15;
      c.rot += 0.02;
      if (c.z < 0.14) {
        c.z = 1.55;
        c.x = (Math.random() - 0.5) * 2.2;
        c.y = (Math.random() - 0.5) * 1.6;
      }
      const scale = 1 / c.z;
      const sx = cx + c.x * bgW * 0.28 * scale;
      const sy = cy + c.y * bgH * 0.28 * scale;
      const sz = 11 * scale;
      const alpha = Math.min(0.85, (1.55 - c.z) * 0.8);

      bgCtx.save();
      bgCtx.translate(sx, sy);
      bgCtx.rotate(c.rot);
      bgCtx.fillStyle = `rgba(${zInfo.rgb}, ${(alpha * 0.45).toFixed(3)})`;
      bgCtx.strokeStyle = `rgba(255, 255, 255, ${(alpha * 0.7).toFixed(3)})`;
      bgCtx.beginPath();
      bgCtx.moveTo(0, -sz * 1.4);
      bgCtx.lineTo(sz * 0.85, 0);
      bgCtx.lineTo(0, sz * 1.4);
      bgCtx.lineTo(-sz * 0.85, 0);
      bgCtx.closePath();
      bgCtx.fill();
      bgCtx.stroke();
      bgCtx.restore();
    }

    for (let i = bgShards.length - 1; i >= 0; i--) {
      const s = bgShards[i];
      s.x += s.vx;
      s.y += s.vy;
      s.vy += 0.14;
      s.life -= 0.03;
      if (s.life <= 0) {
        bgShards.splice(i, 1);
        continue;
      }
      bgCtx.globalAlpha = s.life;
      bgCtx.fillStyle = s.color;
      bgCtx.fillRect(s.x - 3, s.y - 3, 6, 6);
      bgCtx.globalAlpha = 1;
    }

    requestAnimationFrame(renderBgTunnel);
  }
  requestAnimationFrame(renderBgTunnel);

  // --- Hero Preview Phone Canvas ---
  const heroCanvas = document.getElementById("hero-preview-canvas");
  const heroCtx = heroCanvas.getContext("2d");
  let heroT = 0;
  function renderHeroPhone() {
    heroT += 0.03;
    const w = heroCanvas.width, h = heroCanvas.height;
    const zInfo = ZONES[activeZoneIdx];
    heroCtx.fillStyle = "#060d1c";
    heroCtx.fillRect(0, 0, w, h);

    // Perspective floor grid
    heroCtx.strokeStyle = `rgba(${zInfo.rgb}, 0.25)`;
    for (let i = 0; i < 10; i++) {
      const y = h * 0.35 + ((i * 35 + heroT * 80) % (h * 0.65));
      heroCtx.beginPath();
      heroCtx.moveTo(0, y);
      heroCtx.lineTo(w, y);
      heroCtx.stroke();
    }

    // Center crystal + numbered block
    const pulse = 1 + Math.sin(heroT * 2.5) * 0.08;
    heroCtx.save();
    heroCtx.translate(w * 0.5, h * 0.44);
    heroCtx.scale(pulse, pulse);
    heroCtx.fillStyle = `rgba(${zInfo.rgb}, 0.35)`;
    heroCtx.strokeStyle = zInfo.accent;
    heroCtx.lineWidth = 3;
    heroCtx.fillRect(-44, -44, 88, 88);
    heroCtx.strokeRect(-44, -44, 88, 88);
    heroCtx.fillStyle = "#fff";
    heroCtx.font = "bold 32px Outfit, sans-serif";
    heroCtx.textAlign = "center";
    heroCtx.textBaseline = "middle";
    heroCtx.fillText("8", 0, 0);
    heroCtx.restore();

    // Flying multi-balls
    for (let b = -2; b <= 2; b++) {
      const prog = (heroT * 0.9 + Math.abs(b) * 0.05) % 1;
      const bx = w * 0.5 + b * (18 * (1 - prog));
      const by = h * 0.92 - prog * (h * 0.46);
      heroCtx.fillStyle = "#fff";
      heroCtx.beginPath();
      heroCtx.arc(bx, by, 7 * (1 - prog * 0.3), 0, Math.PI * 2);
      heroCtx.fill();
    }
    requestAnimationFrame(renderHeroPhone);
  }
  requestAnimationFrame(renderHeroPhone);

  // --- Interactive Playable Mini-Demo ---
  const mgCanvas = document.getElementById("mini-game-canvas");
  const mgCtx = mgCanvas.getContext("2d");
  const elScore = document.getElementById("demo-score");
  const elBalls = document.getElementById("demo-balls");
  const elMult = document.getElementById("demo-mult");
  const elFeverFill = document.getElementById("demo-fever-fill");
  const elFeverText = document.getElementById("demo-fever-text");
  const elStatus = document.getElementById("demo-status-pill");
  const elReviveModal = document.getElementById("demo-revive-modal");
  const elAdModal = document.getElementById("demo-ad-modal");
  const elAdTimer = document.getElementById("demo-ad-countdown");
  const elAdBar = document.getElementById("demo-ad-bar");

  const mg = {
    balls: 25,
    score: 0,
    streak: 0,
    fever: 0,
    feverTimer: 0,
    paused: false,
    targets: [],
    projectiles: [],
    shards: [],
    rings: [],
    spawnTimer: 0
  };

  function resetMiniGame() {
    mg.balls = 25;
    mg.score = 0;
    mg.streak = 0;
    mg.fever = 0;
    mg.feverTimer = 0;
    mg.paused = false;
    mg.targets = [];
    mg.projectiles = [];
    mg.shards = [];
    mg.rings = [];
    mg.spawnTimer = 0.2;
    elReviveModal.classList.add("hidden");
    elAdModal.classList.add("hidden");
    syncMiniHud();
  }

  function syncMiniHud() {
    elScore.textContent = mg.score;
    elBalls.textContent = mg.feverTimer > 0 ? "∞" : mg.balls;
    const mult = mg.streak >= 16 ? 5 : (mg.streak >= 10 ? 4 : (mg.streak >= 6 ? 3 : (mg.streak >= 3 ? 2 : 1)));
    elMult.textContent = "x" + mult;
    elFeverFill.style.width = Math.min(100, mg.fever) + "%";
    elFeverText.textContent = mg.feverTimer > 0 ? "★ SURGE FEVER!" : `FEVER ${Math.floor(mg.fever)}%`;
  }

  function spawnMiniWave() {
    const w = mgCanvas.width;
    const roll = Math.random();
    if (roll < 0.48) {
      mg.targets.push({ kind: "prism", x: 55 + Math.random() * (w - 110), y: 120, z: 1.0, hp: 1, maxHp: 1 });
    } else if (roll < 0.80) {
      const hp = 2 + Math.floor(Math.random() * 4);
      mg.targets.push({ kind: "block", x: 75 + Math.random() * (w - 150), y: 155, z: 1.0, hp, maxHp: hp });
    } else {
      mg.targets.push({ kind: "boom", x: 75 + Math.random() * (w - 150), y: 150, z: 1.0, hp: 1, maxHp: 1 });
      mg.targets.push({ kind: "block", x: w * 0.5, y: 165, z: 1.0, hp: 4, maxHp: 4 });
    }
  }

  function fireMiniBall(cx, cy) {
    if (mg.paused) return;
    if (mg.balls <= 0 && mg.feverTimer <= 0) return;

    if (mg.feverTimer <= 0) mg.balls = Math.max(0, mg.balls - 1);
    AudioSynth.hit();

    const mult = mg.streak >= 16 ? 5 : (mg.streak >= 10 ? 4 : (mg.streak >= 6 ? 3 : (mg.streak >= 3 ? 2 : 1)));
    const sx = mgCanvas.width * 0.5;
    const sy = mgCanvas.height - 20;
    const dx = cx - sx;
    const dy = cy - sy;
    const len = Math.max(1, Math.hypot(dx, dy));

    for (let i = 0; i < mult; i++) {
      const spread = (i - (mult - 1) * 0.5) * 0.08;
      const vx = (dx / len + spread) * 14;
      const vy = (dy / len) * 14;
      mg.projectiles.push({ x: sx, y: sy, vx, vy, life: 1 });
    }
    syncMiniHud();
  }

  mgCanvas.addEventListener("pointerdown", (e) => {
    const rect = mgCanvas.getBoundingClientRect();
    const x = ((e.clientX - rect.left) / rect.width) * mgCanvas.width;
    const y = ((e.clientY - rect.top) / rect.height) * mgCanvas.height;
    fireMiniBall(x, y);
  });

  document.getElementById("demo-restart-external").addEventListener("click", resetMiniGame);
  document.getElementById("demo-skip-revive-btn").addEventListener("click", resetMiniGame);
  document.getElementById("demo-watch-ad-btn").addEventListener("click", () => {
    elReviveModal.classList.add("hidden");
    elAdModal.classList.remove("hidden");
    let rem = 3.0;
    const iv = setInterval(() => {
      rem -= 0.1;
      elAdTimer.textContent = Math.max(1, Math.ceil(rem)) + "s";
      elAdBar.style.width = Math.min(100, ((3.0 - rem) / 3.0) * 100) + "%";
      if (rem <= 0) {
        clearInterval(iv);
        elAdModal.classList.add("hidden");
        mg.balls += 15;
        mg.paused = false;
        mg.targets = [];
        AudioSynth.chime(5);
        elStatus.textContent = "+15 TOP & KALKAN!";
        syncMiniHud();
      }
    }, 100);
  });

  function stepMiniGame() {
    const w = mgCanvas.width, h = mgCanvas.height;
    mgCtx.fillStyle = "#071020";
    mgCtx.fillRect(0, 0, w, h);

    // Subtle corridor lines
    mgCtx.strokeStyle = "rgba(56, 232, 255, 0.14)";
    mgCtx.lineWidth = 1;
    mgCtx.beginPath();
    mgCtx.moveTo(w * 0.5, 40); mgCtx.lineTo(0, h);
    mgCtx.moveTo(w * 0.5, 40); mgCtx.lineTo(w, h);
    mgCtx.stroke();

    if (!mg.paused) {
      if (mg.feverTimer > 0) {
        mg.feverTimer -= 0.016;
        mg.fever = Math.max(0, (mg.feverTimer / 5.0) * 100);
        if (mg.feverTimer <= 0) syncMiniHud();
      }

      mg.spawnTimer -= 0.016;
      if (mg.spawnTimer <= 0) {
        mg.spawnTimer = 1.05;
        spawnMiniWave();
      }

      // Targets approach camera
      for (let i = mg.targets.length - 1; i >= 0; i--) {
        const t = mg.targets[i];
        t.z -= 0.0055;
        const scale = 1.35 - t.z * 0.85;
        const sx = w * 0.5 + (t.x - w * 0.5) * scale;
        const sy = 70 + (h - 140) * (1 - t.z);
        t.sx = sx;
        t.sy = sy;
        t.sr = (t.kind === "prism" ? 18 : 26) * scale;

        if (t.z <= 0.06) {
          mg.targets.splice(i, 1);
          if (t.kind === "block" || t.kind === "boom") {
            mg.balls = Math.max(0, mg.balls - 6);
            mg.streak = 0;
            AudioSynth.boom();
            elStatus.textContent = "ÇARPIŞMA -6 TOP";
            syncMiniHud();
          }
        }
      }

      // Projectiles & hits
      for (let p = mg.projectiles.length - 1; p >= 0; p--) {
        const b = mg.projectiles[p];
        b.x += b.vx;
        b.y += b.vy;
        if (b.x < 10 || b.x > w - 10) b.vx *= -1;
        if (b.y < 10 || b.y > h) {
          mg.projectiles.splice(p, 1);
          continue;
        }

        let hitAny = false;
        for (let tIdx = mg.targets.length - 1; tIdx >= 0; tIdx--) {
          const t = mg.targets[tIdx];
          if (Math.hypot(b.x - t.sx, b.y - t.sy) <= t.sr + 8) {
            hitAny = true;
            t.hp -= mg.feverTimer > 0 ? 2 : 1;
            if (t.hp <= 0) {
              const col = t.kind === "prism" ? "#38e8ff" : (t.kind === "boom" ? "#ff6b2b" : "#ffd140");
              for (let s = 0; s < 8; s++) {
                const a = Math.random() * Math.PI * 2;
                mg.shards.push({ x: t.sx, y: t.sy, vx: Math.cos(a) * 3.5, vy: Math.sin(a) * 3.5, life: 1, col });
              }
              mg.rings.push({ x: t.sx, y: t.sy, r: 8, life: 1, col });
              mg.targets.splice(tIdx, 1);

              if (t.kind === "prism") {
                mg.balls += 3;
                mg.streak++;
                mg.score += 35;
                mg.fever = Math.min(100, mg.fever + 14);
                AudioSynth.chime(mg.streak % 7);
                elStatus.textContent = "+3 TOP!";
              } else if (t.kind === "boom") {
                mg.score += 90;
                mg.fever = Math.min(100, mg.fever + 18);
                AudioSynth.boom();
                elStatus.textContent = "ZİNCİR PATLAMA!";
                // Clear nearby targets
                for (let k = mg.targets.length - 1; k >= 0; k--) {
                  if (Math.hypot(mg.targets[k].sx - t.sx, mg.targets[k].sy - t.sy) < 120) {
                    mg.score += 50;
                    mg.targets.splice(k, 1);
                  }
                }
              } else {
                mg.score += 45;
                mg.fever = Math.min(100, mg.fever + 12);
                AudioSynth.chime(2);
              }

              if (mg.fever >= 100 && mg.feverTimer <= 0) {
                mg.feverTimer = 5.0;
                elStatus.textContent = "★ SURGE FEVER ★";
              }
              syncMiniHud();
            } else {
              AudioSynth.hit();
              b.vy *= -0.7;
            }
            break;
          }
        }
        if (hitAny && mg.feverTimer <= 0) {
          mg.projectiles.splice(p, 1);
        }
      }

      if (mg.balls <= 0 && mg.projectiles.length === 0 && mg.feverTimer <= 0) {
        mg.paused = true;
        elReviveModal.classList.remove("hidden");
      }
    }

    // Draw Targets
    for (let i = 0; i < mg.targets.length; i++) {
      const t = mg.targets[i];
      if (t.kind === "prism") {
        mgCtx.fillStyle = "rgba(56, 232, 255, 0.38)";
        mgCtx.strokeStyle = "#38e8ff";
        mgCtx.lineWidth = 2;
        mgCtx.beginPath();
        mgCtx.moveTo(t.sx, t.sy - t.sr);
        mgCtx.lineTo(t.sx + t.sr * 0.75, t.sy);
        mgCtx.lineTo(t.sx, t.sy + t.sr);
        mgCtx.lineTo(t.sx - t.sr * 0.75, t.sy);
        mgCtx.closePath();
        mgCtx.fill();
        mgCtx.stroke();
      } else {
        mgCtx.fillStyle = t.kind === "boom" ? "rgba(255, 92, 36, 0.8)" : "rgba(255, 200, 64, 0.45)";
        mgCtx.strokeStyle = t.kind === "boom" ? "#ff9259" : "#ffd140";
        mgCtx.lineWidth = 2;
        mgCtx.fillRect(t.sx - t.sr, t.sy - t.sr, t.sr * 2, t.sr * 2);
        mgCtx.strokeRect(t.sx - t.sr, t.sy - t.sr, t.sr * 2, t.sr * 2);
        mgCtx.fillStyle = "#fff";
        mgCtx.font = "bold 16px Outfit, sans-serif";
        mgCtx.textAlign = "center";
        mgCtx.textBaseline = "middle";
        mgCtx.fillText(t.kind === "boom" ? "✦" : t.hp, t.sx, t.sy);
      }
    }

    // Draw Projectiles, Shards & Rings
    for (let i = 0; i < mg.projectiles.length; i++) {
      const b = mg.projectiles[i];
      mgCtx.fillStyle = mg.feverTimer > 0 ? "#ffd140" : "#ffffff";
      mgCtx.beginPath();
      mgCtx.arc(b.x, b.y, 6, 0, Math.PI * 2);
      mgCtx.fill();
    }
    for (let i = mg.shards.length - 1; i >= 0; i--) {
      const s = mg.shards[i];
      s.x += s.vx; s.y += s.vy; s.vy += 0.12; s.life -= 0.035;
      if (s.life <= 0) { mg.shards.splice(i, 1); continue; }
      mgCtx.globalAlpha = s.life;
      mgCtx.fillStyle = s.col;
      mgCtx.fillRect(s.x - 3, s.y - 3, 6, 6);
      mgCtx.globalAlpha = 1;
    }
    for (let i = mg.rings.length - 1; i >= 0; i--) {
      const r = mg.rings[i];
      r.r += 3.2; r.life -= 0.045;
      if (r.life <= 0) { mg.rings.splice(i, 1); continue; }
      mgCtx.globalAlpha = r.life;
      mgCtx.strokeStyle = r.col;
      mgCtx.lineWidth = 2;
      mgCtx.beginPath();
      mgCtx.arc(r.x, r.y, r.r, 0, Math.PI * 2);
      mgCtx.stroke();
      mgCtx.globalAlpha = 1;
    }

    requestAnimationFrame(stepMiniGame);
  }
  resetMiniGame();
  requestAnimationFrame(stepMiniGame);

  // --- Boss Preview Canvas ---
  const bossCanvas = document.getElementById("boss-preview-canvas");
  const bossCtx = bossCanvas.getContext("2d");
  let bossAng = 0;
  function renderBossPreview() {
    bossAng += 0.024;
    const w = bossCanvas.width, h = bossCanvas.height;
    const cx = w * 0.5, cy = h * 0.5;
    bossCtx.fillStyle = "#060b16";
    bossCtx.fillRect(0, 0, w, h);

    // Pulse warning ring
    const warnR = 44 + ((bossAng * 22) % 68);
    bossCtx.strokeStyle = `rgba(255, 56, 88, ${Math.max(0, 1 - (warnR - 44) / 68).toFixed(2)})`;
    bossCtx.lineWidth = 2;
    bossCtx.beginPath();
    bossCtx.arc(cx, cy, warnR, 0, Math.PI * 2);
    bossCtx.stroke();

    // Boss Diamond Core
    bossCtx.save();
    bossCtx.translate(cx, cy);
    bossCtx.fillStyle = "rgba(255, 56, 108, 0.35)";
    bossCtx.strokeStyle = "#ff4778";
    bossCtx.lineWidth = 3;
    bossCtx.beginPath();
    bossCtx.moveTo(0, -34); bossCtx.lineTo(28, 0); bossCtx.lineTo(0, 34); bossCtx.lineTo(-28, 0);
    bossCtx.closePath();
    bossCtx.fill();
    bossCtx.stroke();
    bossCtx.fillStyle = "#fff";
    bossCtx.font = "bold 18px JetBrains Mono, monospace";
    bossCtx.textAlign = "center";
    bossCtx.textBaseline = "middle";
    bossCtx.fillText("20", 0, 0);
    bossCtx.restore();

    // 4 Orbiting Shields
    for (let i = 0; i < 4; i++) {
      const a = bossAng + (i * Math.PI) / 2;
      const sx = cx + Math.cos(a) * 86;
      const sy = cy + Math.sin(a) * 58;
      bossCtx.fillStyle = "rgba(255, 160, 48, 0.4)";
      bossCtx.strokeStyle = "#ffa030";
      bossCtx.fillRect(sx - 15, sy - 15, 30, 30);
      bossCtx.strokeRect(sx - 15, sy - 15, 30, 30);
      bossCtx.fillStyle = "#fff";
      bossCtx.font = "bold 12px JetBrains Mono, monospace";
      bossCtx.textAlign = "center";
      bossCtx.textBaseline = "middle";
      bossCtx.fillText("5", sx, sy);
    }

    requestAnimationFrame(renderBossPreview);
  }
  requestAnimationFrame(renderBossPreview);

  // --- Animated 1v1 Tug-of-War Bar ---
  setInterval(() => {
    const you = 4600 + Math.floor(Math.sin(Date.now() * 0.0015) * 450);
    const rival = 4200 + Math.floor(Math.cos(Date.now() * 0.0012) * 400);
    document.getElementById("pvp-demo-you").textContent = you.toLocaleString();
    document.getElementById("pvp-demo-rival").textContent = rival.toLocaleString();
    const pct = Math.min(82, Math.max(24, (you / (you + rival)) * 100));
    document.getElementById("pvp-tug-fill").style.width = pct.toFixed(1) + "%";
  }, 600);

  // --- Zone Palette Morphing + Scroll Reveal ---
  function applyZonePalette(idx) {
    activeZoneIdx = idx;
    const z = ZONES[idx];
    document.documentElement.style.setProperty("--accent", z.accent);
    document.documentElement.style.setProperty("--accent-rgb", z.rgb);
    document.documentElement.style.setProperty("--bg-deep", z.bg);
    document.querySelectorAll(".zone-card").forEach((card, i) => {
      card.classList.toggle("active", i === idx);
    });
  }

  document.querySelectorAll(".zone-card").forEach((btn) => {
    btn.addEventListener("click", () => {
      AudioSynth.chime(Number(btn.dataset.zone));
      applyZonePalette(Number(btn.dataset.zone));
    });
  });

  document.querySelectorAll(".skin-chip").forEach((chip) => {
    chip.addEventListener("click", () => {
      document.querySelectorAll(".skin-chip").forEach((c) => c.classList.remove("selected"));
      chip.classList.add("selected");
      AudioSynth.chime(4);
      const col = chip.dataset.skinColor;
      if (col && col !== "rainbow") {
        document.documentElement.style.setProperty("--accent", col);
      }
    });
  });

  // Scroll Progress & Zone Scrubbing
  const progressBar = document.getElementById("scroll-progress");
  window.addEventListener("scroll", () => {
    const sy = window.scrollY;
    scrollBoost = Math.min(1.8, scrollBoost + Math.abs(sy - lastScrollY) * 0.006);
    lastScrollY = sy;

    const maxScroll = Math.max(1, document.documentElement.scrollHeight - window.innerHeight);
    const pct = Math.min(1, Math.max(0, sy / maxScroll));
    progressBar.style.width = (pct * 100).toFixed(2) + "%";

    const zoneIdx = Math.min(4, Math.floor(pct * 5));
    if (zoneIdx !== activeZoneIdx) {
      applyZonePalette(zoneIdx);
    }
  }, { passive: true });

  // IntersectionObserver for Scroll Reveals
  const revealObserver = new IntersectionObserver((entries) => {
    entries.forEach((entry) => {
      if (entry.isIntersecting) {
        const delay = Number(entry.target.dataset.delay || 0);
        setTimeout(() => entry.target.classList.add("is-visible"), delay);
        revealObserver.unobserve(entry.target);
      }
    });
  }, { threshold: 0.14 });

  document.querySelectorAll("[data-reveal]").forEach((el) => revealObserver.observe(el));

  // Pre-Register Form Toast
  document.getElementById("prereg-form").addEventListener("submit", (e) => {
    e.preventDefault();
    AudioSynth.chime(6);
    document.getElementById("prereg-toast").classList.remove("hidden");
    document.getElementById("prereg-email").value = "";
  });

  // Sound & Language Toggles
  document.getElementById("btn-sound").addEventListener("click", (e) => {
    soundEnabled = !soundEnabled;
    e.currentTarget.style.opacity = soundEnabled ? "1" : "0.55";
    if (soundEnabled) AudioSynth.chime(3);
  });

  function applyLanguage(lang) {
    currentLang = lang;
    const dict = I18N[lang];
    document.documentElement.lang = lang;
    document.querySelectorAll("[data-i18n]").forEach((el) => {
      const k = el.dataset.i18n;
      if (dict[k]) el.textContent = dict[k];
    });
    document.querySelectorAll("[data-i18n-placeholder]").forEach((el) => {
      const k = el.dataset.i18nPlaceholder;
      if (dict[k]) el.placeholder = dict[k];
    });
  }

  document.getElementById("btn-lang").addEventListener("click", () => {
    AudioSynth.hit();
    applyLanguage(currentLang === "tr" ? "en" : "tr");
  });
})();
