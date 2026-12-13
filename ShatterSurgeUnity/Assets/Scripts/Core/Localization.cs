namespace ShatterSurge
{
    public static class Localization
    {
        public static GameLanguage CurrentLanguage
        {
            get { return SaveSystem.Language; }
        }

        public static string Get(string key)
        {
            bool tr = CurrentLanguage == GameLanguage.TR;

            switch (key)
            {
                case "game_title": return "SHATTER SURGE";
                case "game_subtitle":
                    return tr ? "KRİSTALLERİ PARÇALA • ARENADA YARIŞ" : "SHATTER CRYSTALS • DOMINATE THE ARENA";
                case "play": return tr ? "OYNA" : "PLAY";
                case "daily_challenge": return tr ? "GÜNLÜK" : "DAILY";
                case "daily_best": return tr ? "Günün" : "Today";
                case "arena_1v1": return tr ? "⚔ 1v1 ARENA" : "⚔ 1v1 ARENA";
                case "upgrades": return tr ? "GELİŞTİR" : "LAB";
                case "skins": return tr ? "KOSTÜM" : "SKINS";
                case "rewards_hub": return tr ? "ÖDÜLLER" : "REWARDS";
                case "free_shards_btn": return tr ? "+25 ◆ REKLAM" : "+25 ◆ AD";
                case "best_score": return tr ? "REKOR" : "BEST";
                case "shards": return tr ? "KRİSTAL" : "SHARDS";
                case "missions": return tr ? "AKTİF GÖREVLER" : "ACTIVE MISSIONS";
                case "achievements": return tr ? "BAŞARIMLAR" : "ACHIEVEMENTS";
                case "daily_login": return tr ? "7 GÜNLÜK GİRİŞ ÖDÜLÜ" : "7-DAY DAILY REWARD";
                case "claim": return tr ? "AL" : "CLAIM";
                case "claimed": return tr ? "ALINDI" : "CLAIMED";
                case "locked": return tr ? "KİLİTLİ" : "LOCKED";
                case "score": return tr ? "SKOR" : "SCORE";
                case "balls": return tr ? "TOP" : "BALLS";
                case "zone": return tr ? "BÖLGE" : "ZONE";
                case "start_zone": return tr ? "BAŞLANGIÇ BÖLGESİ" : "START ZONE";
                case "zone_locked_hint": return tr ? "Kilidi açmak için önceki Boss'u yen" : "Defeat previous Boss to unlock";
                case "paused": return tr ? "DURAKLATILDI" : "PAUSED";
                case "resume": return tr ? "DEVAM ET" : "RESUME";
                case "restart": return tr ? "TEKRAR BAŞLAT" : "RESTART";
                case "main_menu": return tr ? "ANA MENÜ" : "MAIN MENU";
                case "revive_title": return tr ? "DEVAM ET?" : "CONTINUE?";
                case "revive_sub":
                    return tr ? "Topların tükendi! Kaldığın yerden sürdür." : "Out of balls! Keep your run alive.";
                case "watch_ad_revive":
                    return tr ? "▶ REKLAM İZLE (+15 TOP & KALKAN)" : "▶ WATCH AD (+15 BALLS & SHIELD)";
                case "revive_perk":
                    return tr ? "3sn Dokunulmazlık Kalkanı + Yavaş Çekim" : "3s Invincible Shield + Slow-Mo Recovery";
                case "no_thanks": return tr ? "Hayır, Teşekkürler" : "No, Thanks";
                case "ad_title": return tr ? "ÖDÜLLÜ REKLAM" : "REWARDED AD";
                case "ad_body":
                    return tr ? "Reklam oynatılıyor... Ödül hazırlanıyor" : "Playing sponsored ad... Preparing reward";
                case "game_over": return tr ? "OYUN BİTTİ" : "GAME OVER";
                case "new_record": return tr ? "★ YENİ REKOR! ★" : "★ NEW RECORD! ★";
                case "level_up": return tr ? "SEVİYE ATLADIN! +25 ◆" : "LEVEL UP! +25 ◆";
                case "distance_label": return tr ? "MESAFE" : "DISTANCE";
                case "shatters_label": return tr ? "PARÇALANAN" : "SHATTERED";
                case "bosses_label": return tr ? "BOSS" : "BOSSES";
                case "earned_shards": return tr ? "KRİSTAL" : "SHARDS";
                case "double_shards_ad":
                    return tr ? "▶ 2× KRİSTAL (REKLAM İZLE)" : "▶ 2× SHARDS (WATCH AD)";
                case "play_again": return tr ? "TEKRAR OYNA" : "PLAY AGAIN";
                case "rematch": return tr ? "RÖVANŞ" : "REMATCH";
                case "close": return tr ? "KAPAT" : "CLOSE";
                case "equipped": return tr ? "SEÇİLİ" : "EQUIPPED";
                case "equip": return tr ? "SEÇ" : "EQUIP";
                case "unlock": return tr ? "AÇ" : "UNLOCK";
                case "max_level": return "MAX";
                case "shield_active": return tr ? "KALKAN" : "SHIELD";
                case "piercing_active": return tr ? "DELİCİ TOP" : "PIERCING";
                case "slowmo_active": return tr ? "YAVAŞ ÇEKİM" : "SLOW-MO";
                case "megaball_active": return tr ? "MEGA TOP 3×" : "MEGA BALL 3×";
                case "split_active": return tr ? "3'LÜ BÖLÜNME" : "SPLIT SHOT";
                case "fever_active": return tr ? "★ SURGE FEVER! ÜCRETSİZ TOP ★" : "★ SURGE FEVER! FREE AMMO ★";
                case "boss_title": return tr ? "BÖLGE KORUYUCUSU" : "ZONE GUARDIAN";
                case "boss_defeated": return tr ? "BOSS YENİLDİ! +12 TOP +15 ◆" : "BOSS DEFEATED! +12 BALLS +15 ◆";
                case "crit_hit": return tr ? "KRİTİK! 2×" : "CRIT! 2×";
                case "chain_boom": return tr ? "ZİNCİR PATLAMA!" : "CHAIN BLAST!";
                case "reason_ammo": return tr ? "Topların tükendi" : "Ran out of balls";
                case "reason_crash": return tr ? "Engele çarpıp toplarını kaybettin" : "Crashed into an obstacle";
                case "mission_done": return tr ? "GÖREV TAMAM!" : "MISSION CLEAR!";
                case "ach_unlocked": return tr ? "BAŞARIM AÇILDI!" : "ACHIEVEMENT!";
                case "tap_hint":
                    return tr ? "DOKUN VE NİŞAN AL • KRİSTALLERİ VUR" : "TAP TO SHOOT • HIT PRISMS FOR BALLS";
                case "day_short": return tr ? "GÜN" : "DAY";
                case "lv_short": return tr ? "Sv." : "Lv.";

                // Settings & Profile
                case "settings": return tr ? "AYARLAR & PROFİL" : "SETTINGS & PROFILE";
                case "player_name": return tr ? "OYUNCU ADI" : "PLAYER NAME";
                case "change_name": return tr ? "İSİM DEĞİŞTİR" : "CYCLE NAME";
                case "avatar_color": return tr ? "AVATAR RENGİ" : "AVATAR COLOR";
                case "sfx_vol": return tr ? "EFEKT SESİ" : "SFX VOLUME";
                case "music_vol": return tr ? "MÜZİK SESİ" : "MUSIC VOLUME";
                case "gfx_quality": return tr ? "GRAFİK KALİTESİ" : "GRAPHICS";
                case "gfx_low": return tr ? "DÜŞÜK" : "LOW";
                case "gfx_med": return tr ? "ORTA" : "MEDIUM";
                case "gfx_high": return tr ? "YÜKSEK" : "HIGH";
                case "target_fps": return tr ? "HEDEF FPS" : "TARGET FPS";
                case "screen_shake": return tr ? "TİTREME EFEKTİ" : "CAMERA SHAKE";
                case "aim_assist": return tr ? "NİŞAN YARDIMI" : "AIM ASSIST";
                case "haptics": return tr ? "DOKUNMA TİTREŞİMİ" : "HAPTICS";
                case "language": return tr ? "DİL" : "LANGUAGE";
                case "on": return tr ? "AÇIK" : "ON";
                case "off": return tr ? "KAPALI" : "OFF";
                case "reset_data": return tr ? "VERİLERİ SIFIRLA" : "RESET SAVE DATA";
                case "reset_confirm": return tr ? "EMİN MİSİN? (TEKRAR BAS)" : "CONFIRM RESET? (TAP AGAIN)";
                case "career_stats": return tr ? "KARİYER" : "CAREER";

                // Leaderboard
                case "leaderboard": return tr ? "OYUNCU TABLOSU" : "LEADERBOARDS";
                case "tab_global": return tr ? "KLASİK" : "CLASSIC";
                case "tab_daily": return tr ? "GÜNLÜK" : "DAILY";
                case "tab_arena": return tr ? "ARENA ELO" : "ARENA ELO";
                case "your_rank": return tr ? "SENİN SIRAN" : "YOUR RANK";
                case "league_bronze": return tr ? "Bronz" : "Bronze";
                case "league_silver": return tr ? "Gümüş" : "Silver";
                case "league_gold": return tr ? "Altın" : "Gold";
                case "league_diamond": return tr ? "Elmas" : "Diamond";
                case "league_apex": return tr ? "Şampiyon" : "Apex";

                // Multiplayer Arena
                case "mp_title": return tr ? "1v1 ARENA (MULTIPLAYER)" : "1v1 ARENA (MULTIPLAYER)";
                case "mp_sub":
                    return tr ? "90sn canlı düello! Kombolarla rakibe engel yolla." : "90s live duel! Send sabotage blocks with combos.";
                case "mp_quick_match":
                    return tr ? "⚔ HIZLI 1v1 EŞLEŞME (+40 ◆)" : "⚔ QUICK 1v1 MATCH (+40 ◆)";
                case "mp_searching": return tr ? "RAKİP ARANIYOR..." : "FINDING RIVAL...";
                case "mp_lan_title": return tr ? "LAN / AYNI WI-FI DÜELLOSU" : "LAN / LOCAL WI-FI DUEL";
                case "mp_lan_host": return tr ? "LAN ODA KUR (HOST)" : "CREATE LAN ROOM (HOST)";
                case "mp_lan_join": return tr ? "LAN ODAYA KATIL (CLIENT)" : "JOIN LAN ROOM (CLIENT)";
                case "mp_you": return tr ? "SEN" : "YOU";
                case "mp_rival": return tr ? "RAKİP" : "RIVAL";
                case "mp_victory": return tr ? "★ DÜELLO GALİBİYETİ! ★" : "★ DUEL VICTORY! ★";
                case "mp_defeat": return tr ? "DÜELLO MAĞLUBİYETİ" : "DUEL DEFEAT";
                case "mp_sabotage_sent": return tr ? "⚔ SALDIRI GÖNDERİLDİ!" : "⚔ SABOTAGE SENT!";
                case "mp_sabotage_in": return tr ? "⚠ RAKİP SALDIRISI!" : "⚠ INCOMING SABOTAGE!";
                case "mp_rival_down": return tr ? "RAKİP ELENDİ!" : "RIVAL ELIMINATED!";

                default: return key;
            }
        }

        public static string GetZoneName(int zoneIndex)
        {
            ZonePalette p = GameConfig.GetPaletteForZone(zoneIndex);
            return CurrentLanguage == GameLanguage.TR ? p.NameTR : p.NameEN;
        }

        public static string GetLeagueName(LeagueTier tier)
        {
            switch (tier)
            {
                case LeagueTier.Silver: return Get("league_silver");
                case LeagueTier.Gold: return Get("league_gold");
                case LeagueTier.Diamond: return Get("league_diamond");
                case LeagueTier.Apex: return Get("league_apex");
                default: return Get("league_bronze");
            }
        }
    }
}
