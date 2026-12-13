using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace ShatterSurge
{
    public class UIManager : MonoBehaviour
    {
        private GameManager _game;
        private ProceduralAudio _audio;
        private LeaderboardService _leaderboard;
        private MultiplayerManager _multiplayer;
        private Font _font;

        private Canvas _canvas;
        private RectTransform _safeRoot;

        // Panels
        private GameObject _menuPanel;
        private GameObject _skinsPanel;
        private GameObject _upgradesPanel;
        private GameObject _rewardsPanel;
        private GameObject _settingsPanel;
        private GameObject _leaderboardPanel;
        private GameObject _multiplayerPanel;
        private GameObject _hudPanel;
        private GameObject _pausePanel;
        private GameObject _revivePanel;
        private GameObject _adPanel;
        private GameObject _gameOverPanel;

        // Menu UI Refs
        private Text _menuTitleText;
        private Text _menuSubText;
        private Text _menuRankText;
        private Image _menuXpFill;
        private Text _menuBestText;
        private Text _menuShardsText;
        private Text _menuZoneLabel;
        private Text _menuZoneHint;
        private Text _menuPlayLabel;
        private Text _menuDailyLabel;
        private Text _menuArenaLabel;
        private Text _menuUpgradesDockLabel;
        private Text _menuSkinsDockLabel;
        private Text _menuRewardsDockLabel;
        private Text _menuFreeAdDockLabel;
        private GameObject _rewardsNotifyBadge;

        // Skins Drawer Refs
        private Text _skinsHeaderText;
        private Text _skinsShardsText;
        private Text _skinsCloseLabel;
        private readonly List<Button> _skinActionButtons = new List<Button>();
        private readonly List<Text> _skinActionLabels = new List<Text>();
        private readonly List<Text> _skinNameLabels = new List<Text>();
        private Image _rainbowSwatchImage;

        // Upgrades Lab Refs
        private Text _upHeaderText;
        private Text _upShardsText;
        private Text _upCloseLabel;
        private readonly List<Text> _upNameLabels = new List<Text>();
        private readonly List<Text> _upDescLabels = new List<Text>();
        private readonly List<Text> _upLevelLabels = new List<Text>();
        private readonly List<Button> _upBuyButtons = new List<Button>();
        private readonly List<Text> _upBuyLabels = new List<Text>();

        // Rewards Hub Refs
        private Text _rewHeaderText;
        private Text _rewShardsText;
        private Text _rewCloseLabel;
        private Text _rewDailyHeaderText;
        private Button _rewDailyClaimBtn;
        private Text _rewDailyClaimLabel;
        private readonly List<Image> _dailyTileBgs = new List<Image>();
        private readonly List<Text> _dailyTileTexts = new List<Text>();
        private Text _rewMissionsHeaderText;
        private readonly List<Text> _slotMissionLabels = new List<Text>();
        private readonly List<Image> _slotMissionFills = new List<Image>();
        private Text _rewAchHeaderText;
        private readonly List<Button> _achClaimButtons = new List<Button>();
        private readonly List<Text> _achClaimLabels = new List<Text>();
        private readonly List<Text> _achTitleLabels = new List<Text>();

        // Settings & Profile Refs
        private Text _setHeaderText;
        private Text _setCloseLabel;
        private Text _setProfileNameText;
        private Text _setChangeNameLabel;
        private Text _setCareerText;
        private readonly List<Image> _setAvatarOutlineImgs = new List<Image>();
        private Text _setSfxLabel;
        private Text _setSfxValLabel;
        private Text _setMusicLabel;
        private Text _setMusicValLabel;
        private Text _setGfxLabel;
        private Text _setGfxValLabel;
        private Text _setFpsLabel;
        private Text _setFpsValLabel;
        private Text _setShakeLabel;
        private Text _setShakeValLabel;
        private Text _setAimLabel;
        private Text _setAimValLabel;
        private Text _setHapticsLabel;
        private Text _setHapticsValLabel;
        private Text _setLangLabel;
        private Text _setLangValLabel;
        private Text _setResetLabel;
        private bool _resetArmed;

        // Leaderboard Refs
        private Text _lbHeaderText;
        private Text _lbCloseLabel;
        private LeaderboardTab _activeLbTab = LeaderboardTab.Global;
        private readonly List<Button> _lbTabButtons = new List<Button>();
        private readonly List<Text> _lbTabLabels = new List<Text>();
        private readonly List<Image> _lbRowBgs = new List<Image>();
        private readonly List<Image> _lbRowAvatars = new List<Image>();
        private readonly List<Text> _lbRowRankTexts = new List<Text>();
        private readonly List<Text> _lbRowNameTexts = new List<Text>();
        private readonly List<Text> _lbRowScoreTexts = new List<Text>();
        private Text _lbYourRankText;

        // Multiplayer Lobby Refs
        private Text _mpHeaderText;
        private Text _mpSubText;
        private Text _mpStatsText;
        private Button _mpQuickBtn;
        private Text _mpQuickLabel;
        private Text _mpLanHeaderText;
        private Text _mpLanHostLabel;
        private Text _mpLanJoinLabel;
        private Text _mpCloseLabel;
        private float _matchmakingTimer;

        // HUD Refs
        private Text _hudScoreValue;
        private Text _hudZoneLabel;
        private Text _hudBallsCount;
        private Text _hudBallsLabel;
        private Text _hudMultLabel;
        private Image _hudStreakFill;
        private Image _hudFeverFill;
        private Text _hudFeverLabel;
        private GameObject _hudBuffBadge;
        private Text _hudBuffText;
        private GameObject _hudBossBar;
        private Text _hudBossTitle;
        private Image _hudBossHpFill;
        private Image _hudBossWarnFill;
        private GameObject _hudDuelBar;
        private Text _hudDuelYouText;
        private Text _hudDuelTimerText;
        private Text _hudDuelRivalText;
        private Image _hudDuelTugFill;
        private Image _tapReticle;
        private float _tapReticleTimer;
        private Image _damageFlash;
        private float _damageFlashAlpha;

        // Floating Popups
        private readonly List<Text> _floatingPool = new List<Text>();
        private readonly List<float> _floatingTimers = new List<float>();

        // Pause Refs
        private Text _pauseTitle;
        private Text _pauseResumeLabel;
        private Text _pauseRestartLabel;
        private Text _pauseMenuLabel;

        // Revive Refs
        private Text _reviveTitle;
        private Text _reviveSub;
        private Text _reviveCountdownText;
        private Image _reviveBarFill;
        private Text _reviveWatchLabel;
        private Text _revivePerkLabel;
        private Text _reviveSkipLabel;

        // Ad Overlay Refs
        private Text _adTitleText;
        private Text _adBodyText;
        private Text _adTimerText;
        private Image _adProgressFill;

        // Game Over Refs
        private Text _goTitle;
        private GameObject _goNewRecordBadge;
        private Text _goNewRecordText;
        private GameObject _goLevelUpBadge;
        private Text _goLevelUpText;
        private Text _goReasonText;
        private Text _goScoreText;
        private Text _goBestText;
        private Text _goXpLabel;
        private Image _goXpFill;
        private Text _goDistanceText;
        private Text _goShattersText;
        private Text _goBossesText;
        private Text _goShardsText;
        private Button _goDoubleAdButton;
        private Text _goDoubleAdLabel;
        private Text _goPlayAgainLabel;
        private Text _goMenuLabel;

        private bool _built;
        private int _browsedZoneIndex;

        public void Initialize(GameManager game, ProceduralAudio audio, LeaderboardService leaderboard, MultiplayerManager multiplayer)
        {
            _game = game;
            _audio = audio;
            _leaderboard = leaderboard;
            _multiplayer = multiplayer;
            if (!_built)
            {
                _built = true;
                _font = MaterialFactory.GetDefaultFont();
                _browsedZoneIndex = SaveSystem.SelectedStartZone;
                EnsureEventSystem();
                BuildCanvas();
                BuildAllPanels();
                RefreshLocalization();
            }
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            esObj.AddComponent<InputSystemUIInputModule>();
#else
            esObj.AddComponent<StandaloneInputModule>();
#endif
        }

        private void BuildCanvas()
        {
            GameObject canvasObj = new GameObject("UICanvas");
            canvasObj.transform.SetParent(transform, false);

            _canvas = canvasObj.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject safeObj = new GameObject("SafeRoot");
            safeObj.transform.SetParent(canvasObj.transform, false);
            _safeRoot = safeObj.AddComponent<RectTransform>();
            StretchFull(_safeRoot);
            ApplySafeArea();

            _damageFlash = CreateImage("DamageFlash", _canvas.transform, new Color(0.95f, 0.12f, 0.16f, 0f));
            StretchFull(_damageFlash.rectTransform);
            _damageFlash.raycastTarget = false;
        }

        private void ApplySafeArea()
        {
            if (_safeRoot == null || Screen.width <= 0 || Screen.height <= 0) return;
            Rect safe = Screen.safeArea;
            Vector2 minAnchor = new Vector2(safe.x / Screen.width, safe.y / Screen.height);
            Vector2 maxAnchor = new Vector2((safe.x + safe.width) / Screen.width, (safe.y + safe.height) / Screen.height);
            _safeRoot.anchorMin = minAnchor;
            _safeRoot.anchorMax = maxAnchor;
        }

        private void BuildAllPanels()
        {
            BuildMenuPanel();
            BuildSkinsPanel();
            BuildUpgradesPanel();
            BuildRewardsPanel();
            BuildSettingsPanel();
            BuildLeaderboardPanel();
            BuildMultiplayerPanel();
            BuildHudPanel();
            BuildPausePanel();
            BuildRevivePanel();
            BuildAdOverlayPanel();
            BuildGameOverPanel();
        }

        private void BuildMenuPanel()
        {
            _menuPanel = CreatePanel("MenuPanel", _safeRoot);

            // Top Row 1: Best | Shards | Leaderboard | Settings
            GameObject topBar = CreateContainer("TopBar", _menuPanel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(36f, -132f), new Vector2(-36f, -26f));

            GameObject bestPill = CreateCard("BestPill", topBar.transform, new Color(0.08f, 0.12f, 0.20f, 0.85f), new Color(0.24f, 0.72f, 1f, 0.5f));
            SetRect(bestPill.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0.36f, 1f), Vector2.zero, Vector2.zero);
            _menuBestText = CreateText("BestVal", bestPill.transform, "0", 28, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            StretchFull(_menuBestText.rectTransform);

            GameObject shardPill = CreateCard("ShardPill", topBar.transform, new Color(0.08f, 0.12f, 0.20f, 0.85f), new Color(0.95f, 0.75f, 0.22f, 0.6f));
            SetRect(shardPill.GetComponent<RectTransform>(), new Vector2(0.38f, 0f), new Vector2(0.70f, 1f), Vector2.zero, Vector2.zero);
            _menuShardsText = CreateText("ShardVal", shardPill.transform, "◆ 0", 30, TextAnchor.MiddleCenter, new Color(1f, 0.84f, 0.30f, 1f), FontStyle.Bold);
            StretchFull(_menuShardsText.rectTransform);

            Button lbBtn = CreateButton("LeaderboardBtn", topBar.transform, new Color(0.16f, 0.22f, 0.36f, 0.94f), out Text lbLbl, 30, () =>
            {
                _audio.PlayUiClick();
                OpenLeaderboardPanel(true);
            });
            lbLbl.text = "🏆";
            SetRect(lbBtn.GetComponent<RectTransform>(), new Vector2(0.72f, 0f), new Vector2(0.85f, 1f), Vector2.zero, Vector2.zero);
            AddOutline(lbBtn.gameObject, new Color(1f, 0.84f, 0.30f, 0.6f), 2f);

            Button setBtn = CreateButton("SettingsBtn", topBar.transform, new Color(0.16f, 0.22f, 0.36f, 0.94f), out Text setLbl, 32, () =>
            {
                _audio.PlayUiClick();
                OpenSettingsPanel(true);
            });
            setLbl.text = "⚙";
            SetRect(setBtn.GetComponent<RectTransform>(), new Vector2(0.87f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            AddOutline(setBtn.gameObject, new Color(0.45f, 0.82f, 1f, 0.6f), 2f);

            // Top Row 2: Account Rank + XP bar
            GameObject rankCard = CreateCard("RankCard", _menuPanel.transform, new Color(0.06f, 0.10f, 0.18f, 0.84f), new Color(0.32f, 0.82f, 1f, 0.4f));
            SetRect(rankCard.GetComponent<RectTransform>(), new Vector2(0.06f, 0.835f), new Vector2(0.94f, 0.905f), Vector2.zero, Vector2.zero);
            _menuRankText = CreateText("RankTxt", rankCard.transform, "Sv.1 • Çaylak", 26, TextAnchor.MiddleCenter, new Color(0.86f, 0.96f, 1f, 1f), FontStyle.Bold);
            SetRect(_menuRankText.rectTransform, new Vector2(0.04f, 0.30f), new Vector2(0.96f, 0.94f), Vector2.zero, Vector2.zero);

            Image xpBg = CreateImage("XpBg", rankCard.transform, new Color(0.14f, 0.20f, 0.32f, 1f));
            SetRect(xpBg.rectTransform, new Vector2(0.06f, 0.12f), new Vector2(0.94f, 0.26f), Vector2.zero, Vector2.zero);
            _menuXpFill = CreateImage("XpFill", xpBg.transform, new Color(0.30f, 0.88f, 1f, 1f));
            _menuXpFill.type = Image.Type.Filled;
            _menuXpFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_menuXpFill.rectTransform);

            // Title block
            _menuTitleText = CreateText("Title", _menuPanel.transform, "SHATTER SURGE", 88, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_menuTitleText.rectTransform, new Vector2(0.05f, 0.67f), new Vector2(0.95f, 0.80f), Vector2.zero, Vector2.zero);
            AddShadow(_menuTitleText.gameObject, new Color(0.10f, 0.78f, 1f, 0.7f));

            _menuSubText = CreateText("Subtitle", _menuPanel.transform, "", 28, TextAnchor.MiddleCenter, new Color(0.72f, 0.90f, 1f, 0.9f), FontStyle.Normal);
            SetRect(_menuSubText.rectTransform, new Vector2(0.08f, 0.61f), new Vector2(0.92f, 0.67f), Vector2.zero, Vector2.zero);

            // Zone Checkpoint Selector Card
            GameObject zoneCard = CreateCard("ZoneSelectCard", _menuPanel.transform, new Color(0.06f, 0.10f, 0.18f, 0.86f), new Color(0.30f, 0.82f, 1f, 0.45f));
            SetRect(zoneCard.GetComponent<RectTransform>(), new Vector2(0.10f, 0.47f), new Vector2(0.90f, 0.585f), Vector2.zero, Vector2.zero);

            Button prevZ = CreateButton("PrevZoneBtn", zoneCard.transform, new Color(0.14f, 0.22f, 0.35f, 1f), out Text prevLbl, 34, () =>
            {
                _audio.PlayUiClick();
                _browsedZoneIndex = (_browsedZoneIndex + 4) % 5;
                if (_browsedZoneIndex <= SaveSystem.HighestZoneUnlocked) SaveSystem.SelectedStartZone = _browsedZoneIndex;
                RefreshMenuStats();
            });
            prevLbl.text = "◀";
            SetRect(prevZ.GetComponent<RectTransform>(), new Vector2(0.03f, 0.18f), new Vector2(0.15f, 0.82f), Vector2.zero, Vector2.zero);

            Button nextZ = CreateButton("NextZoneBtn", zoneCard.transform, new Color(0.14f, 0.22f, 0.35f, 1f), out Text nextLbl, 34, () =>
            {
                _audio.PlayUiClick();
                _browsedZoneIndex = (_browsedZoneIndex + 1) % 5;
                if (_browsedZoneIndex <= SaveSystem.HighestZoneUnlocked) SaveSystem.SelectedStartZone = _browsedZoneIndex;
                RefreshMenuStats();
            });
            nextLbl.text = "▶";
            SetRect(nextZ.GetComponent<RectTransform>(), new Vector2(0.85f, 0.18f), new Vector2(0.97f, 0.82f), Vector2.zero, Vector2.zero);

            _menuZoneLabel = CreateText("ZoneLbl", zoneCard.transform, "", 30, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_menuZoneLabel.rectTransform, new Vector2(0.17f, 0.40f), new Vector2(0.83f, 0.88f), Vector2.zero, Vector2.zero);

            _menuZoneHint = CreateText("ZoneHint", zoneCard.transform, "", 22, TextAnchor.MiddleCenter, new Color(0.75f, 0.88f, 1f, 0.88f), FontStyle.Normal);
            SetRect(_menuZoneHint.rectTransform, new Vector2(0.17f, 0.08f), new Vector2(0.83f, 0.42f), Vector2.zero, Vector2.zero);

            // Play CTA Button
            Button playBtn = CreateButton("PlayBtn", _menuPanel.transform, new Color(0.12f, 0.76f, 0.96f, 1f), out _menuPlayLabel, 54, () =>
            {
                int startZ = _browsedZoneIndex <= SaveSystem.HighestZoneUnlocked ? _browsedZoneIndex : SaveSystem.SelectedStartZone;
                _game.StartNewRun(GameMode.Classic, startZ);
            });
            SetRect(playBtn.GetComponent<RectTransform>(), new Vector2(0.14f, 0.31f), new Vector2(0.86f, 0.435f), Vector2.zero, Vector2.zero);
            AddOutline(playBtn.gameObject, Color.white, 3f);

            // Secondary Row: Daily Challenge | 1v1 Arena Multiplayer
            Button dailyBtn = CreateButton("DailyBtn", _menuPanel.transform, new Color(0.45f, 0.22f, 0.76f, 0.96f), out _menuDailyLabel, 25, () =>
            {
                _game.StartNewRun(GameMode.DailyChallenge, 0);
            });
            SetRect(dailyBtn.GetComponent<RectTransform>(), new Vector2(0.10f, 0.205f), new Vector2(0.49f, 0.29f), Vector2.zero, Vector2.zero);
            AddOutline(dailyBtn.gameObject, new Color(0.86f, 0.62f, 1f, 0.85f), 2f);

            Button arenaBtn = CreateButton("ArenaBtn", _menuPanel.transform, new Color(0.85f, 0.22f, 0.42f, 0.96f), out _menuArenaLabel, 25, () =>
            {
                _audio.PlayUiClick();
                OpenMultiplayerPanel(true);
            });
            SetRect(arenaBtn.GetComponent<RectTransform>(), new Vector2(0.51f, 0.205f), new Vector2(0.90f, 0.29f), Vector2.zero, Vector2.zero);
            AddOutline(arenaBtn.gameObject, new Color(1f, 0.60f, 0.72f, 0.85f), 2f);

            // Bottom 4-Button Dock: Lab | Skins | Rewards | +25 Ad
            GameObject dock = CreateContainer("BottomDock", _menuPanel.transform, new Vector2(0.04f, 0.035f), new Vector2(0.96f, 0.165f), Vector2.zero, Vector2.zero);

            Button upBtn = CreateButton("UpgradesBtn", dock.transform, new Color(0.12f, 0.18f, 0.30f, 0.95f), out _menuUpgradesDockLabel, 25, () =>
            {
                _audio.PlayUiClick();
                OpenUpgradesPanel(true);
            });
            SetRect(upBtn.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0.235f, 1f), Vector2.zero, Vector2.zero);
            AddOutline(upBtn.gameObject, new Color(0.32f, 0.85f, 1f, 0.65f), 2f);

            Button skinsBtn = CreateButton("SkinsBtn", dock.transform, new Color(0.12f, 0.18f, 0.30f, 0.95f), out _menuSkinsDockLabel, 25, () =>
            {
                _audio.PlayUiClick();
                OpenSkinsPanel(true);
            });
            SetRect(skinsBtn.GetComponent<RectTransform>(), new Vector2(0.255f, 0f), new Vector2(0.49f, 1f), Vector2.zero, Vector2.zero);
            AddOutline(skinsBtn.gameObject, new Color(0.65f, 0.55f, 1f, 0.65f), 2f);

            Button rewBtn = CreateButton("RewardsBtn", dock.transform, new Color(0.12f, 0.18f, 0.30f, 0.95f), out _menuRewardsDockLabel, 25, () =>
            {
                _audio.PlayUiClick();
                OpenRewardsPanel(true);
            });
            SetRect(rewBtn.GetComponent<RectTransform>(), new Vector2(0.51f, 0f), new Vector2(0.745f, 1f), Vector2.zero, Vector2.zero);
            AddOutline(rewBtn.gameObject, new Color(0.30f, 0.96f, 0.65f, 0.65f), 2f);

            _rewardsNotifyBadge = CreateCard("NotifyDot", rewBtn.transform, new Color(1f, 0.24f, 0.28f, 1f), Color.white);
            SetRect(_rewardsNotifyBadge.GetComponent<RectTransform>(), new Vector2(0.78f, 0.72f), new Vector2(0.96f, 0.94f), Vector2.zero, Vector2.zero);
            Text dotTxt = CreateText("Excl", _rewardsNotifyBadge.transform, "!", 22, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            StretchFull(dotTxt.rectTransform);
            _rewardsNotifyBadge.SetActive(false);

            Button freeAdBtn = CreateButton("FreeAdBtn", dock.transform, new Color(0.82f, 0.55f, 0.10f, 0.96f), out _menuFreeAdDockLabel, 24, () =>
            {
                _game.RequestFreeShardsAd();
            });
            SetRect(freeAdBtn.GetComponent<RectTransform>(), new Vector2(0.765f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            AddOutline(freeAdBtn.gameObject, new Color(1f, 0.90f, 0.45f, 0.85f), 2f);
        }

        private void BuildSkinsPanel()
        {
            _skinsPanel = CreatePanel("SkinsPanel", _safeRoot);
            Image bg = _skinsPanel.AddComponent<Image>();
            bg.color = new Color(0.03f, 0.05f, 0.10f, 0.94f);

            GameObject card = CreateCard("SkinsModal", _skinsPanel.transform, new Color(0.08f, 0.12f, 0.20f, 0.98f), new Color(0.30f, 0.82f, 1f, 0.6f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.92f), Vector2.zero, Vector2.zero);

            _skinsHeaderText = CreateText("Header", card.transform, "", 46, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            SetRect(_skinsHeaderText.rectTransform, new Vector2(0.05f, 0.89f), new Vector2(0.62f, 0.97f), Vector2.zero, Vector2.zero);

            _skinsShardsText = CreateText("Shards", card.transform, "◆ 0", 36, TextAnchor.MiddleRight, new Color(1f, 0.84f, 0.30f, 1f), FontStyle.Bold);
            SetRect(_skinsShardsText.rectTransform, new Vector2(0.60f, 0.89f), new Vector2(0.95f, 0.97f), Vector2.zero, Vector2.zero);

            for (int i = 0; i < GameConfig.Skins.Length; i++)
            {
                SkinDefinition skin = GameConfig.Skins[i];
                int col = i % 2;
                int row = i / 2;

                float xMin = col == 0 ? 0.04f : 0.51f;
                float xMax = col == 0 ? 0.49f : 0.96f;
                float yMax = 0.86f - row * 0.185f;
                float yMin = yMax - 0.165f;

                GameObject cell = CreateCard("SkinCell_" + i, card.transform, new Color(0.12f, 0.17f, 0.28f, 0.95f), skin.EmissiveColor);
                SetRect(cell.GetComponent<RectTransform>(), new Vector2(xMin, yMin), new Vector2(xMax, yMax), Vector2.zero, Vector2.zero);

                Image swatch = CreateImage("Swatch", cell.transform, skin.PrimaryColor);
                SetRect(swatch.rectTransform, new Vector2(0.06f, 0.54f), new Vector2(0.24f, 0.88f), Vector2.zero, Vector2.zero);
                AddOutline(swatch.gameObject, skin.EmissiveColor, 2f);
                if (skin.IsAnimatedRainbow) _rainbowSwatchImage = swatch;

                Text nameTxt = CreateText("Name", cell.transform, skin.NameTR, 25, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
                SetRect(nameTxt.rectTransform, new Vector2(0.28f, 0.50f), new Vector2(0.95f, 0.92f), Vector2.zero, Vector2.zero);
                _skinNameLabels.Add(nameTxt);

                int capturedIdx = i;
                Button btn = CreateButton("ActionBtn", cell.transform, new Color(0.18f, 0.70f, 0.95f, 1f), out Text btnLbl, 25, () =>
                {
                    _audio.PlayUiClick();
                    SkinDefinition s = GameConfig.Skins[capturedIdx];
                    if (SaveSystem.TryUnlockSkin(s))
                    {
                        _audio.PlayPowerUp();
                        RefreshSkinsPanel();
                        RefreshMenuStats();
                    }
                });
                SetRect(btn.GetComponent<RectTransform>(), new Vector2(0.08f, 0.10f), new Vector2(0.92f, 0.43f), Vector2.zero, Vector2.zero);
                _skinActionButtons.Add(btn);
                _skinActionLabels.Add(btnLbl);
            }

            Button closeBtn = CreateButton("CloseSkinsBtn", card.transform, new Color(0.25f, 0.28f, 0.38f, 1f), out _skinsCloseLabel, 36, () =>
            {
                _audio.PlayUiClick();
                CloseAllModals();
            });
            SetRect(closeBtn.GetComponent<RectTransform>(), new Vector2(0.24f, 0.025f), new Vector2(0.76f, 0.10f), Vector2.zero, Vector2.zero);
            _skinsPanel.SetActive(false);
        }

        private void BuildUpgradesPanel()
        {
            _upgradesPanel = CreatePanel("UpgradesPanel", _safeRoot);
            Image bg = _upgradesPanel.AddComponent<Image>();
            bg.color = new Color(0.03f, 0.05f, 0.10f, 0.94f);

            GameObject card = CreateCard("UpgradesModal", _upgradesPanel.transform, new Color(0.08f, 0.12f, 0.20f, 0.98f), new Color(0.28f, 0.88f, 1f, 0.65f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.05f, 0.09f), new Vector2(0.95f, 0.91f), Vector2.zero, Vector2.zero);

            _upHeaderText = CreateText("Header", card.transform, "", 44, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            SetRect(_upHeaderText.rectTransform, new Vector2(0.05f, 0.89f), new Vector2(0.62f, 0.97f), Vector2.zero, Vector2.zero);

            _upShardsText = CreateText("Shards", card.transform, "◆ 0", 36, TextAnchor.MiddleRight, new Color(1f, 0.84f, 0.30f, 1f), FontStyle.Bold);
            SetRect(_upShardsText.rectTransform, new Vector2(0.60f, 0.89f), new Vector2(0.95f, 0.97f), Vector2.zero, Vector2.zero);

            for (int i = 0; i < GameConfig.Upgrades.Length; i++)
            {
                float yMax = 0.86f - i * 0.148f;
                float yMin = yMax - 0.132f;

                GameObject row = CreateCard("UpRow_" + i, card.transform, new Color(0.12f, 0.17f, 0.28f, 0.95f), new Color(0.25f, 0.72f, 0.96f, 0.45f));
                SetRect(row.GetComponent<RectTransform>(), new Vector2(0.04f, yMin), new Vector2(0.96f, yMax), Vector2.zero, Vector2.zero);

                Text nameTxt = CreateText("UpName", row.transform, "", 28, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
                SetRect(nameTxt.rectTransform, new Vector2(0.04f, 0.56f), new Vector2(0.62f, 0.94f), Vector2.zero, Vector2.zero);
                _upNameLabels.Add(nameTxt);

                Text descTxt = CreateText("UpDesc", row.transform, "", 21, TextAnchor.MiddleLeft, new Color(0.75f, 0.88f, 1f, 0.9f), FontStyle.Normal);
                SetRect(descTxt.rectTransform, new Vector2(0.04f, 0.24f), new Vector2(0.62f, 0.58f), Vector2.zero, Vector2.zero);
                _upDescLabels.Add(descTxt);

                Text lvTxt = CreateText("UpLv", row.transform, "●●○○○", 22, TextAnchor.MiddleLeft, new Color(0.32f, 0.96f, 0.78f, 1f), FontStyle.Bold);
                SetRect(lvTxt.rectTransform, new Vector2(0.04f, 0.04f), new Vector2(0.62f, 0.26f), Vector2.zero, Vector2.zero);
                _upLevelLabels.Add(lvTxt);

                int capturedIdx = i;
                Button btn = CreateButton("BuyUpBtn", row.transform, new Color(0.18f, 0.75f, 0.95f, 1f), out Text btnLbl, 27, () =>
                {
                    _audio.PlayUiClick();
                    if (SaveSystem.TryPurchaseUpgrade(GameConfig.Upgrades[capturedIdx].Id))
                    {
                        _audio.PlayPowerUp();
                        RefreshUpgradesPanel();
                        RefreshMenuStats();
                    }
                });
                SetRect(btn.GetComponent<RectTransform>(), new Vector2(0.64f, 0.16f), new Vector2(0.96f, 0.84f), Vector2.zero, Vector2.zero);
                _upBuyButtons.Add(btn);
                _upBuyLabels.Add(btnLbl);
            }

            Button closeBtn = CreateButton("CloseUpBtn", card.transform, new Color(0.25f, 0.28f, 0.38f, 1f), out _upCloseLabel, 36, () =>
            {
                _audio.PlayUiClick();
                CloseAllModals();
            });
            SetRect(closeBtn.GetComponent<RectTransform>(), new Vector2(0.24f, 0.025f), new Vector2(0.76f, 0.10f), Vector2.zero, Vector2.zero);
            _upgradesPanel.SetActive(false);
        }

        private void BuildRewardsPanel()
        {
            _rewardsPanel = CreatePanel("RewardsPanel", _safeRoot);
            Image bg = _rewardsPanel.AddComponent<Image>();
            bg.color = new Color(0.03f, 0.05f, 0.10f, 0.95f);

            GameObject card = CreateCard("RewardsModal", _rewardsPanel.transform, new Color(0.08f, 0.12f, 0.20f, 0.98f), new Color(0.28f, 0.95f, 0.65f, 0.65f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.04f, 0.06f), new Vector2(0.96f, 0.94f), Vector2.zero, Vector2.zero);

            _rewHeaderText = CreateText("Header", card.transform, "", 42, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            SetRect(_rewHeaderText.rectTransform, new Vector2(0.04f, 0.91f), new Vector2(0.60f, 0.98f), Vector2.zero, Vector2.zero);

            _rewShardsText = CreateText("Shards", card.transform, "◆ 0", 34, TextAnchor.MiddleRight, new Color(1f, 0.84f, 0.30f, 1f), FontStyle.Bold);
            SetRect(_rewShardsText.rectTransform, new Vector2(0.60f, 0.91f), new Vector2(0.96f, 0.98f), Vector2.zero, Vector2.zero);

            _rewDailyHeaderText = CreateText("DailyHdr", card.transform, "", 24, TextAnchor.MiddleLeft, new Color(0.45f, 0.95f, 1f, 1f), FontStyle.Bold);
            SetRect(_rewDailyHeaderText.rectTransform, new Vector2(0.04f, 0.86f), new Vector2(0.65f, 0.905f), Vector2.zero, Vector2.zero);

            _rewDailyClaimBtn = CreateButton("DailyClaimBtn", card.transform, new Color(0.15f, 0.82f, 0.50f, 1f), out _rewDailyClaimLabel, 24, () =>
            {
                _audio.PlayUiClick();
                if (SaveSystem.ClaimDailyReward(out _, out _))
                {
                    _audio.PlayPowerUp();
                    RefreshRewardsPanel();
                    RefreshMenuStats();
                }
            });
            SetRect(_rewDailyClaimBtn.GetComponent<RectTransform>(), new Vector2(0.68f, 0.858f), new Vector2(0.96f, 0.908f), Vector2.zero, Vector2.zero);

            for (int d = 0; d < 7; d++)
            {
                float w = 0.92f / 7f;
                float x0 = 0.04f + d * w + 0.004f;
                float x1 = x0 + w - 0.008f;

                GameObject tile = CreateCard("Day_" + d, card.transform, new Color(0.12f, 0.18f, 0.30f, 0.95f), new Color(0.30f, 0.72f, 0.95f, 0.4f));
                SetRect(tile.GetComponent<RectTransform>(), new Vector2(x0, 0.76f), new Vector2(x1, 0.85f), Vector2.zero, Vector2.zero);
                _dailyTileBgs.Add(tile.GetComponent<Image>());

                Text dt = CreateText("DayTxt", tile.transform, "", 20, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
                StretchFull(dt.rectTransform);
                _dailyTileTexts.Add(dt);
            }

            _rewMissionsHeaderText = CreateText("MissHdr", card.transform, "", 24, TextAnchor.MiddleLeft, new Color(0.45f, 0.95f, 1f, 1f), FontStyle.Bold);
            SetRect(_rewMissionsHeaderText.rectTransform, new Vector2(0.04f, 0.715f), new Vector2(0.96f, 0.755f), Vector2.zero, Vector2.zero);

            for (int m = 0; m < GameConfig.MissionSlotCount; m++)
            {
                float yMax = 0.71f - m * 0.068f;
                float yMin = yMax - 0.060f;
                GameObject mRow = CreateCard("MissionSlot_" + m, card.transform, new Color(0.11f, 0.16f, 0.27f, 0.95f), new Color(0.28f, 0.78f, 0.96f, 0.35f));
                SetRect(mRow.GetComponent<RectTransform>(), new Vector2(0.04f, yMin), new Vector2(0.96f, yMax), Vector2.zero, Vector2.zero);

                Text mLbl = CreateText("MLbl", mRow.transform, "", 22, TextAnchor.MiddleLeft, Color.white, FontStyle.Normal);
                SetRect(mLbl.rectTransform, new Vector2(0.03f, 0.28f), new Vector2(0.97f, 0.95f), Vector2.zero, Vector2.zero);
                _slotMissionLabels.Add(mLbl);

                Image mBarBg = CreateImage("MBarBg", mRow.transform, new Color(0.18f, 0.24f, 0.36f, 1f));
                SetRect(mBarBg.rectTransform, new Vector2(0.03f, 0.08f), new Vector2(0.97f, 0.24f), Vector2.zero, Vector2.zero);
                Image mFill = CreateImage("MFill", mBarBg.transform, new Color(0.25f, 0.92f, 0.72f, 1f));
                mFill.type = Image.Type.Filled;
                mFill.fillMethod = Image.FillMethod.Horizontal;
                StretchFull(mFill.rectTransform);
                _slotMissionFills.Add(mFill);
            }

            _rewAchHeaderText = CreateText("AchHdr", card.transform, "", 24, TextAnchor.MiddleLeft, new Color(1f, 0.84f, 0.32f, 1f), FontStyle.Bold);
            SetRect(_rewAchHeaderText.rectTransform, new Vector2(0.04f, 0.465f), new Vector2(0.96f, 0.505f), Vector2.zero, Vector2.zero);

            for (int a = 0; a < GameConfig.Achievements.Length; a++)
            {
                int col = a % 2;
                int row = a / 2;
                float xMin = col == 0 ? 0.04f : 0.505f;
                float xMax = col == 0 ? 0.495f : 0.96f;
                float yMax = 0.46f - row * 0.092f;
                float yMin = yMax - 0.082f;

                GameObject aCard = CreateCard("Ach_" + a, card.transform, new Color(0.11f, 0.16f, 0.27f, 0.95f), new Color(0.95f, 0.76f, 0.24f, 0.38f));
                SetRect(aCard.GetComponent<RectTransform>(), new Vector2(xMin, yMin), new Vector2(xMax, yMax), Vector2.zero, Vector2.zero);

                Text aTitle = CreateText("ATitle", aCard.transform, "", 19, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
                SetRect(aTitle.rectTransform, new Vector2(0.04f, 0.08f), new Vector2(0.64f, 0.92f), Vector2.zero, Vector2.zero);
                _achTitleLabels.Add(aTitle);

                int capturedIdx = a;
                Button cBtn = CreateButton("AClaim", aCard.transform, new Color(0.28f, 0.32f, 0.42f, 1f), out Text cLbl, 19, () =>
                {
                    _audio.PlayUiClick();
                    int rew = SaveSystem.ClaimAchievement(GameConfig.Achievements[capturedIdx].Id);
                    if (rew > 0)
                    {
                        _audio.PlayPowerUp();
                        RefreshRewardsPanel();
                        RefreshMenuStats();
                    }
                });
                SetRect(cBtn.GetComponent<RectTransform>(), new Vector2(0.66f, 0.16f), new Vector2(0.96f, 0.84f), Vector2.zero, Vector2.zero);
                _achClaimButtons.Add(cBtn);
                _achClaimLabels.Add(cLbl);
            }

            Button closeBtn = CreateButton("CloseRewBtn", card.transform, new Color(0.25f, 0.28f, 0.38f, 1f), out _rewCloseLabel, 34, () =>
            {
                _audio.PlayUiClick();
                CloseAllModals();
            });
            SetRect(closeBtn.GetComponent<RectTransform>(), new Vector2(0.24f, 0.015f), new Vector2(0.76f, 0.082f), Vector2.zero, Vector2.zero);
            _rewardsPanel.SetActive(false);
        }

        private void BuildSettingsPanel()
        {
            _settingsPanel = CreatePanel("SettingsPanel", _safeRoot);
            Image bg = _settingsPanel.AddComponent<Image>();
            bg.color = new Color(0.03f, 0.05f, 0.10f, 0.95f);

            GameObject card = CreateCard("SettingsModal", _settingsPanel.transform, new Color(0.08f, 0.12f, 0.20f, 0.98f), new Color(0.32f, 0.85f, 1f, 0.65f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.94f), Vector2.zero, Vector2.zero);

            _setHeaderText = CreateText("SetHdr", card.transform, "", 40, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            SetRect(_setHeaderText.rectTransform, new Vector2(0.05f, 0.90f), new Vector2(0.95f, 0.97f), Vector2.zero, Vector2.zero);

            // Profile card: Name + Avatar Color swatches + Career Stats
            GameObject profCard = CreateCard("ProfileCard", card.transform, new Color(0.11f, 0.16f, 0.27f, 0.95f), new Color(0.35f, 0.85f, 1f, 0.45f));
            SetRect(profCard.GetComponent<RectTransform>(), new Vector2(0.05f, 0.72f), new Vector2(0.95f, 0.89f), Vector2.zero, Vector2.zero);

            _setProfileNameText = CreateText("ProfName", profCard.transform, "Oyuncu", 30, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            SetRect(_setProfileNameText.rectTransform, new Vector2(0.04f, 0.62f), new Vector2(0.60f, 0.94f), Vector2.zero, Vector2.zero);

            Button chNameBtn = CreateButton("ChangeNameBtn", profCard.transform, new Color(0.18f, 0.62f, 0.90f, 1f), out _setChangeNameLabel, 22, () =>
            {
                _audio.PlayUiClick();
                string next = SaveSystem.PresetCallsigns[Random.Range(0, SaveSystem.PresetCallsigns.Length)] + "#" + Random.Range(10, 99);
                SaveSystem.PlayerName = next;
                SaveSystem.Save();
                RefreshSettingsPanel();
            });
            SetRect(chNameBtn.GetComponent<RectTransform>(), new Vector2(0.62f, 0.65f), new Vector2(0.96f, 0.92f), Vector2.zero, Vector2.zero);

            for (int c = 0; c < SaveSystem.AvatarColors.Length; c++)
            {
                int capC = c;
                float x0 = 0.04f + c * 0.115f;
                Button avBtn = CreateButton("Av_" + c, profCard.transform, SaveSystem.AvatarColors[c], out Text avLbl, 20, () =>
                {
                    _audio.PlayUiClick();
                    SaveSystem.PlayerAvatarIndex = capC;
                    SaveSystem.Save();
                    RefreshSettingsPanel();
                });
                avLbl.text = "";
                SetRect(avBtn.GetComponent<RectTransform>(), new Vector2(x0, 0.32f), new Vector2(x0 + 0.095f, 0.56f), Vector2.zero, Vector2.zero);
                AddOutline(avBtn.gameObject, Color.white, 2f);
                _setAvatarOutlineImgs.Add(avBtn.GetComponent<Image>());
            }

            _setCareerText = CreateText("Career", profCard.transform, "", 20, TextAnchor.MiddleLeft, new Color(0.75f, 0.90f, 1f, 0.95f), FontStyle.Normal);
            SetRect(_setCareerText.rectTransform, new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.30f), Vector2.zero, Vector2.zero);

            // Setting Rows (8 clean rows)
            CreateSettingRow(card.transform, 0, out _setSfxLabel, out _setSfxValLabel, () =>
            {
                float[] steps = new float[] { 0f, 0.25f, 0.5f, 0.75f, 1f };
                SaveSystem.SfxVolume = NextStep(SaveSystem.SfxVolume, steps);
                SaveSystem.SoundEnabled = SaveSystem.SfxVolume > 0.01f;
                SaveSystem.Save();
                _audio.PlayUiClick();
                RefreshSettingsPanel();
            });
            CreateSettingRow(card.transform, 1, out _setMusicLabel, out _setMusicValLabel, () =>
            {
                float[] steps = new float[] { 0f, 0.25f, 0.5f, 0.75f, 1f };
                SaveSystem.MusicVolume = NextStep(SaveSystem.MusicVolume, steps);
                SaveSystem.MusicEnabled = SaveSystem.MusicVolume > 0.01f;
                SaveSystem.Save();
                _audio.PlayUiClick();
                _game.ApplyDeviceSettings();
                RefreshSettingsPanel();
            });
            CreateSettingRow(card.transform, 2, out _setGfxLabel, out _setGfxValLabel, () =>
            {
                _audio.PlayUiClick();
                SaveSystem.GraphicsQualityLevel = (GraphicsQuality)(((int)SaveSystem.GraphicsQualityLevel + 1) % 3);
                SaveSystem.Save();
                RefreshSettingsPanel();
            });
            CreateSettingRow(card.transform, 3, out _setFpsLabel, out _setFpsValLabel, () =>
            {
                _audio.PlayUiClick();
                int cur = SaveSystem.TargetFps;
                SaveSystem.TargetFps = cur == 30 ? 60 : (cur == 60 ? 120 : 30);
                SaveSystem.Save();
                _game.ApplyDeviceSettings();
                RefreshSettingsPanel();
            });
            CreateSettingRow(card.transform, 4, out _setShakeLabel, out _setShakeValLabel, () =>
            {
                _audio.PlayUiClick();
                float[] steps = new float[] { 0f, 0.5f, 1f };
                SaveSystem.ShakeScale = NextStep(SaveSystem.ShakeScale, steps);
                SaveSystem.Save();
                RefreshSettingsPanel();
            });
            CreateSettingRow(card.transform, 5, out _setAimLabel, out _setAimValLabel, () =>
            {
                _audio.PlayUiClick();
                SaveSystem.AimAssistEnabled = !SaveSystem.AimAssistEnabled;
                SaveSystem.Save();
                RefreshSettingsPanel();
            });
            CreateSettingRow(card.transform, 6, out _setHapticsLabel, out _setHapticsValLabel, () =>
            {
                _audio.PlayUiClick();
                SaveSystem.HapticsEnabled = !SaveSystem.HapticsEnabled;
                SaveSystem.Save();
                RefreshSettingsPanel();
            });
            CreateSettingRow(card.transform, 7, out _setLangLabel, out _setLangValLabel, () =>
            {
                _audio.PlayUiClick();
                SaveSystem.Language = SaveSystem.Language == GameLanguage.TR ? GameLanguage.EN : GameLanguage.TR;
                SaveSystem.Save();
                RefreshLocalization();
                RefreshSettingsPanel();
                RefreshMenuStats();
            });

            Button resetBtn = CreateButton("ResetBtn", card.transform, new Color(0.65f, 0.16f, 0.22f, 0.95f), out _setResetLabel, 24, () =>
            {
                _audio.PlayUiClick();
                if (!_resetArmed)
                {
                    _resetArmed = true;
                    RefreshSettingsPanel();
                }
                else
                {
                    _resetArmed = false;
                    SaveSystem.ResetAllProgress();
                    _browsedZoneIndex = 0;
                    _game.ApplyDeviceSettings();
                    RefreshSettingsPanel();
                    RefreshMenuStats();
                }
            });
            SetRect(resetBtn.GetComponent<RectTransform>(), new Vector2(0.06f, 0.025f), new Vector2(0.49f, 0.092f), Vector2.zero, Vector2.zero);

            Button closeBtn = CreateButton("CloseSetBtn", card.transform, new Color(0.25f, 0.28f, 0.38f, 1f), out _setCloseLabel, 30, () =>
            {
                _audio.PlayUiClick();
                _resetArmed = false;
                CloseAllModals();
            });
            SetRect(closeBtn.GetComponent<RectTransform>(), new Vector2(0.52f, 0.025f), new Vector2(0.94f, 0.092f), Vector2.zero, Vector2.zero);

            _settingsPanel.SetActive(false);
        }

        private void CreateSettingRow(Transform parent, int idx, out Text titleTxt, out Text valTxt, UnityEngine.Events.UnityAction onToggle)
        {
            float yMax = 0.705f - idx * 0.074f;
            float yMin = yMax - 0.064f;

            GameObject row = CreateCard("SetRow_" + idx, parent, new Color(0.11f, 0.16f, 0.27f, 0.95f), new Color(0.25f, 0.65f, 0.90f, 0.3f));
            SetRect(row.GetComponent<RectTransform>(), new Vector2(0.05f, yMin), new Vector2(0.95f, yMax), Vector2.zero, Vector2.zero);

            titleTxt = CreateText("Title", row.transform, "", 25, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            SetRect(titleTxt.rectTransform, new Vector2(0.04f, 0.08f), new Vector2(0.60f, 0.92f), Vector2.zero, Vector2.zero);

            Button btn = CreateButton("ToggleBtn", row.transform, new Color(0.16f, 0.56f, 0.85f, 1f), out valTxt, 24, onToggle);
            SetRect(btn.GetComponent<RectTransform>(), new Vector2(0.62f, 0.14f), new Vector2(0.96f, 0.86f), Vector2.zero, Vector2.zero);
        }

        private void BuildLeaderboardPanel()
        {
            _leaderboardPanel = CreatePanel("LeaderboardPanel", _safeRoot);
            Image bg = _leaderboardPanel.AddComponent<Image>();
            bg.color = new Color(0.03f, 0.05f, 0.10f, 0.95f);

            GameObject card = CreateCard("LbModal", _leaderboardPanel.transform, new Color(0.08f, 0.12f, 0.20f, 0.98f), new Color(1f, 0.84f, 0.28f, 0.65f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.05f, 0.07f), new Vector2(0.95f, 0.93f), Vector2.zero, Vector2.zero);

            _lbHeaderText = CreateText("LbHdr", card.transform, "", 42, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_lbHeaderText.rectTransform, new Vector2(0.05f, 0.90f), new Vector2(0.95f, 0.97f), Vector2.zero, Vector2.zero);

            for (int t = 0; t < 3; t++)
            {
                int capT = t;
                float x0 = 0.05f + t * 0.305f;
                Button tabBtn = CreateButton("LbTab_" + t, card.transform, new Color(0.16f, 0.22f, 0.34f, 1f), out Text tabLbl, 24, () =>
                {
                    _audio.PlayUiClick();
                    _activeLbTab = (LeaderboardTab)capT;
                    RefreshLeaderboardPanel();
                });
                SetRect(tabBtn.GetComponent<RectTransform>(), new Vector2(x0, 0.825f), new Vector2(x0 + 0.29f, 0.888f), Vector2.zero, Vector2.zero);
                _lbTabButtons.Add(tabBtn);
                _lbTabLabels.Add(tabLbl);
            }

            // 10 leaderboard rows
            for (int r = 0; r < 10; r++)
            {
                float yMax = 0.81f - r * 0.063f;
                float yMin = yMax - 0.056f;
                GameObject row = CreateCard("LbRow_" + r, card.transform, new Color(0.11f, 0.16f, 0.27f, 0.94f), new Color(0.30f, 0.68f, 0.95f, 0.3f));
                SetRect(row.GetComponent<RectTransform>(), new Vector2(0.05f, yMin), new Vector2(0.95f, yMax), Vector2.zero, Vector2.zero);
                _lbRowBgs.Add(row.GetComponent<Image>());

                Text rk = CreateText("Rk", row.transform, "#" + (r + 1), 23, TextAnchor.MiddleCenter, new Color(1f, 0.86f, 0.35f, 1f), FontStyle.Bold);
                SetRect(rk.rectTransform, new Vector2(0.02f, 0.05f), new Vector2(0.13f, 0.95f), Vector2.zero, Vector2.zero);
                _lbRowRankTexts.Add(rk);

                Image av = CreateImage("Av", row.transform, Color.cyan);
                SetRect(av.rectTransform, new Vector2(0.14f, 0.22f), new Vector2(0.19f, 0.78f), Vector2.zero, Vector2.zero);
                _lbRowAvatars.Add(av);

                Text nm = CreateText("Nm", row.transform, "Player", 23, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
                SetRect(nm.rectTransform, new Vector2(0.21f, 0.05f), new Vector2(0.70f, 0.95f), Vector2.zero, Vector2.zero);
                _lbRowNameTexts.Add(nm);

                Text sc = CreateText("Sc", row.transform, "0", 24, TextAnchor.MiddleRight, new Color(0.45f, 0.95f, 1f, 1f), FontStyle.Bold);
                SetRect(sc.rectTransform, new Vector2(0.70f, 0.05f), new Vector2(0.97f, 0.95f), Vector2.zero, Vector2.zero);
                _lbRowScoreTexts.Add(sc);
            }

            GameObject yourBar = CreateCard("YourRankBar", card.transform, new Color(0.14f, 0.30f, 0.45f, 0.95f), new Color(0.35f, 0.95f, 1f, 0.8f));
            SetRect(yourBar.GetComponent<RectTransform>(), new Vector2(0.05f, 0.11f), new Vector2(0.95f, 0.172f), Vector2.zero, Vector2.zero);
            _lbYourRankText = CreateText("YourRankTxt", yourBar.transform, "", 24, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            StretchFull(_lbYourRankText.rectTransform);

            Button closeBtn = CreateButton("CloseLbBtn", card.transform, new Color(0.25f, 0.28f, 0.38f, 1f), out _lbCloseLabel, 34, () =>
            {
                _audio.PlayUiClick();
                CloseAllModals();
            });
            SetRect(closeBtn.GetComponent<RectTransform>(), new Vector2(0.24f, 0.022f), new Vector2(0.76f, 0.095f), Vector2.zero, Vector2.zero);

            _leaderboardPanel.SetActive(false);
        }

        private void BuildMultiplayerPanel()
        {
            _multiplayerPanel = CreatePanel("MultiplayerPanel", _safeRoot);
            Image bg = _multiplayerPanel.AddComponent<Image>();
            bg.color = new Color(0.03f, 0.05f, 0.10f, 0.95f);

            GameObject card = CreateCard("MpModal", _multiplayerPanel.transform, new Color(0.08f, 0.12f, 0.20f, 0.98f), new Color(1f, 0.32f, 0.52f, 0.7f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.06f, 0.14f), new Vector2(0.94f, 0.86f), Vector2.zero, Vector2.zero);

            _mpHeaderText = CreateText("MpHdr", card.transform, "", 42, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_mpHeaderText.rectTransform, new Vector2(0.06f, 0.86f), new Vector2(0.94f, 0.96f), Vector2.zero, Vector2.zero);

            _mpSubText = CreateText("MpSub", card.transform, "", 25, TextAnchor.MiddleCenter, new Color(0.80f, 0.92f, 1f, 0.95f), FontStyle.Normal);
            SetRect(_mpSubText.rectTransform, new Vector2(0.08f, 0.77f), new Vector2(0.92f, 0.86f), Vector2.zero, Vector2.zero);

            GameObject statCard = CreateCard("MpStatsCard", card.transform, new Color(0.12f, 0.17f, 0.29f, 0.95f), new Color(1f, 0.75f, 0.25f, 0.5f));
            SetRect(statCard.GetComponent<RectTransform>(), new Vector2(0.08f, 0.62f), new Vector2(0.92f, 0.75f), Vector2.zero, Vector2.zero);
            _mpStatsText = CreateText("MpStatsTxt", statCard.transform, "", 27, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            StretchFull(_mpStatsText.rectTransform);

            _mpQuickBtn = CreateButton("MpQuickBtn", card.transform, new Color(0.88f, 0.22f, 0.44f, 1f), out _mpQuickLabel, 34, () =>
            {
                if (_matchmakingTimer > 0f) return;
                _audio.PlayUiClick();
                _matchmakingTimer = 0.9f;
                _mpQuickLabel.text = Localization.Get("mp_searching");
            });
            SetRect(_mpQuickBtn.GetComponent<RectTransform>(), new Vector2(0.08f, 0.43f), new Vector2(0.92f, 0.58f), Vector2.zero, Vector2.zero);
            AddOutline(_mpQuickBtn.gameObject, Color.white, 3f);

            _mpLanHeaderText = CreateText("MpLanHdr", card.transform, "", 24, TextAnchor.MiddleCenter, new Color(0.45f, 0.92f, 1f, 1f), FontStyle.Bold);
            SetRect(_mpLanHeaderText.rectTransform, new Vector2(0.08f, 0.34f), new Vector2(0.92f, 0.40f), Vector2.zero, Vector2.zero);

            Button hostBtn = CreateButton("LanHostBtn", card.transform, new Color(0.16f, 0.52f, 0.82f, 1f), out _mpLanHostLabel, 24, () =>
            {
                CloseAllModals();
                _game.StartLanDuel(true, "127.0.0.1", LanUdpTransport.DefaultHostPort, LanUdpTransport.DefaultClientPort);
            });
            SetRect(hostBtn.GetComponent<RectTransform>(), new Vector2(0.08f, 0.20f), new Vector2(0.48f, 0.32f), Vector2.zero, Vector2.zero);

            Button joinBtn = CreateButton("LanJoinBtn", card.transform, new Color(0.22f, 0.65f, 0.52f, 1f), out _mpLanJoinLabel, 24, () =>
            {
                CloseAllModals();
                _game.StartLanDuel(false, "127.0.0.1", LanUdpTransport.DefaultClientPort, LanUdpTransport.DefaultHostPort);
            });
            SetRect(joinBtn.GetComponent<RectTransform>(), new Vector2(0.52f, 0.20f), new Vector2(0.92f, 0.32f), Vector2.zero, Vector2.zero);

            Button closeBtn = CreateButton("CloseMpBtn", card.transform, new Color(0.25f, 0.28f, 0.38f, 1f), out _mpCloseLabel, 34, () =>
            {
                _audio.PlayUiClick();
                _matchmakingTimer = 0f;
                CloseAllModals();
            });
            SetRect(closeBtn.GetComponent<RectTransform>(), new Vector2(0.24f, 0.04f), new Vector2(0.76f, 0.14f), Vector2.zero, Vector2.zero);

            _multiplayerPanel.SetActive(false);
        }

        private void BuildHudPanel()
        {
            _hudPanel = CreatePanel("HudPanel", _safeRoot);

            _hudScoreValue = CreateText("HudScore", _hudPanel.transform, "0", 62, TextAnchor.UpperLeft, Color.white, FontStyle.Bold);
            SetRect(_hudScoreValue.rectTransform, new Vector2(0.05f, 0.90f), new Vector2(0.42f, 0.98f), Vector2.zero, Vector2.zero);
            AddShadow(_hudScoreValue.gameObject, new Color(0f, 0f, 0f, 0.6f));

            GameObject zonePill = CreateCard("ZonePill", _hudPanel.transform, new Color(0.06f, 0.10f, 0.18f, 0.72f), new Color(0.30f, 0.85f, 1f, 0.5f));
            SetRect(zonePill.GetComponent<RectTransform>(), new Vector2(0.33f, 0.92f), new Vector2(0.79f, 0.975f), Vector2.zero, Vector2.zero);
            _hudZoneLabel = CreateText("ZoneTxt", zonePill.transform, "", 24, TextAnchor.MiddleCenter, new Color(0.80f, 0.95f, 1f, 1f), FontStyle.Bold);
            StretchFull(_hudZoneLabel.rectTransform);

            Button pauseBtn = CreateButton("PauseBtn", _hudPanel.transform, new Color(0.10f, 0.15f, 0.24f, 0.82f), out Text pauseLbl, 36, () => _game.TogglePause());
            pauseLbl.text = "❚❚";
            SetRect(pauseBtn.GetComponent<RectTransform>(), new Vector2(0.84f, 0.915f), new Vector2(0.95f, 0.975f), Vector2.zero, Vector2.zero);

            // 1v1 Duel Live Bar
            _hudDuelBar = CreateCard("DuelHudBar", _hudPanel.transform, new Color(0.10f, 0.08f, 0.18f, 0.86f), new Color(1f, 0.35f, 0.55f, 0.75f));
            SetRect(_hudDuelBar.GetComponent<RectTransform>(), new Vector2(0.06f, 0.835f), new Vector2(0.94f, 0.905f), Vector2.zero, Vector2.zero);
            _hudDuelYouText = CreateText("DuelYou", _hudDuelBar.transform, "SEN: 0", 24, TextAnchor.MiddleLeft, new Color(0.35f, 0.95f, 1f, 1f), FontStyle.Bold);
            SetRect(_hudDuelYouText.rectTransform, new Vector2(0.03f, 0.32f), new Vector2(0.40f, 0.95f), Vector2.zero, Vector2.zero);
            _hudDuelTimerText = CreateText("DuelTimer", _hudDuelBar.transform, "90s", 28, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_hudDuelTimerText.rectTransform, new Vector2(0.40f, 0.32f), new Vector2(0.60f, 0.95f), Vector2.zero, Vector2.zero);
            _hudDuelRivalText = CreateText("DuelRival", _hudDuelBar.transform, "RAKİP: 0", 24, TextAnchor.MiddleRight, new Color(1f, 0.45f, 0.62f, 1f), FontStyle.Bold);
            SetRect(_hudDuelRivalText.rectTransform, new Vector2(0.60f, 0.32f), new Vector2(0.97f, 0.95f), Vector2.zero, Vector2.zero);

            Image tugBg = CreateImage("TugBg", _hudDuelBar.transform, new Color(1f, 0.28f, 0.48f, 0.75f));
            SetRect(tugBg.rectTransform, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.24f), Vector2.zero, Vector2.zero);
            _hudDuelTugFill = CreateImage("TugFill", tugBg.transform, new Color(0.25f, 0.92f, 1f, 1f));
            _hudDuelTugFill.type = Image.Type.Filled;
            _hudDuelTugFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_hudDuelTugFill.rectTransform);
            _hudDuelBar.SetActive(false);

            // Boss HP & Telegraph Bar
            _hudBossBar = CreateCard("BossHudBar", _hudPanel.transform, new Color(0.14f, 0.05f, 0.10f, 0.88f), new Color(1f, 0.25f, 0.45f, 0.85f));
            SetRect(_hudBossBar.GetComponent<RectTransform>(), new Vector2(0.14f, 0.76f), new Vector2(0.86f, 0.83f), Vector2.zero, Vector2.zero);
            _hudBossTitle = CreateText("BossName", _hudBossBar.transform, "BÖLGE KORUYUCUSU", 24, TextAnchor.UpperCenter, new Color(1f, 0.80f, 0.88f, 1f), FontStyle.Bold);
            SetRect(_hudBossTitle.rectTransform, new Vector2(0.04f, 0.52f), new Vector2(0.96f, 0.96f), Vector2.zero, Vector2.zero);

            Image bossHpBg = CreateImage("BossHpBg", _hudBossBar.transform, new Color(0.24f, 0.10f, 0.16f, 1f));
            SetRect(bossHpBg.rectTransform, new Vector2(0.05f, 0.25f), new Vector2(0.95f, 0.50f), Vector2.zero, Vector2.zero);
            _hudBossHpFill = CreateImage("BossHpFill", bossHpBg.transform, new Color(1f, 0.22f, 0.42f, 1f));
            _hudBossHpFill.type = Image.Type.Filled;
            _hudBossHpFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_hudBossHpFill.rectTransform);

            Image bossWarnBg = CreateImage("BossWarnBg", _hudBossBar.transform, new Color(0.20f, 0.12f, 0.06f, 1f));
            SetRect(bossWarnBg.rectTransform, new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.19f), Vector2.zero, Vector2.zero);
            _hudBossWarnFill = CreateImage("BossWarnFill", bossWarnBg.transform, new Color(1f, 0.65f, 0.14f, 1f));
            _hudBossWarnFill.type = Image.Type.Filled;
            _hudBossWarnFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_hudBossWarnFill.rectTransform);
            _hudBossBar.SetActive(false);

            // Active Buff Badge
            _hudBuffBadge = CreateCard("BuffBadge", _hudPanel.transform, new Color(0.10f, 0.28f, 0.42f, 0.88f), new Color(0.35f, 0.96f, 1f, 0.9f));
            SetRect(_hudBuffBadge.GetComponent<RectTransform>(), new Vector2(0.28f, 0.70f), new Vector2(0.72f, 0.752f), Vector2.zero, Vector2.zero);
            _hudBuffText = CreateText("BuffTxt", _hudBuffBadge.transform, "", 25, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            StretchFull(_hudBuffText.rectTransform);
            _hudBuffBadge.SetActive(false);

            // Surge Fever Bar above Ammo Card
            GameObject feverCard = CreateCard("FeverBarCard", _hudPanel.transform, new Color(0.06f, 0.10f, 0.18f, 0.80f), new Color(0.25f, 0.96f, 0.92f, 0.55f));
            SetRect(feverCard.GetComponent<RectTransform>(), new Vector2(0.22f, 0.148f), new Vector2(0.78f, 0.185f), Vector2.zero, Vector2.zero);
            _hudFeverFill = CreateImage("FeverFill", feverCard.transform, new Color(0.22f, 0.92f, 1f, 0.92f));
            _hudFeverFill.type = Image.Type.Filled;
            _hudFeverFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_hudFeverFill.rectTransform);
            _hudFeverLabel = CreateText("FeverLbl", feverCard.transform, "FEVER 0%", 21, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            StretchFull(_hudFeverLabel.rectTransform);

            // Bottom center ball counter + multi-ball streak bar
            GameObject ammoCard = CreateCard("AmmoCard", _hudPanel.transform, new Color(0.06f, 0.10f, 0.18f, 0.82f), new Color(0.25f, 0.86f, 1f, 0.6f));
            SetRect(ammoCard.GetComponent<RectTransform>(), new Vector2(0.28f, 0.028f), new Vector2(0.72f, 0.138f), Vector2.zero, Vector2.zero);

            _hudBallsCount = CreateText("BallsVal", ammoCard.transform, "25", 68, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_hudBallsCount.rectTransform, new Vector2(0.05f, 0.25f), new Vector2(0.65f, 0.95f), Vector2.zero, Vector2.zero);

            _hudBallsLabel = CreateText("BallsLbl", ammoCard.transform, "TOP", 24, TextAnchor.LowerCenter, new Color(0.72f, 0.90f, 1f, 0.9f), FontStyle.Bold);
            SetRect(_hudBallsLabel.rectTransform, new Vector2(0.05f, 0.08f), new Vector2(0.65f, 0.35f), Vector2.zero, Vector2.zero);

            _hudMultLabel = CreateText("MultLbl", ammoCard.transform, "x1", 46, TextAnchor.MiddleCenter, new Color(0.30f, 0.98f, 0.85f, 1f), FontStyle.Bold);
            SetRect(_hudMultLabel.rectTransform, new Vector2(0.65f, 0.22f), new Vector2(0.95f, 0.92f), Vector2.zero, Vector2.zero);

            Image streakBg = CreateImage("StreakBg", ammoCard.transform, new Color(0.14f, 0.20f, 0.30f, 1f));
            SetRect(streakBg.rectTransform, new Vector2(0.06f, 0.03f), new Vector2(0.94f, 0.09f), Vector2.zero, Vector2.zero);
            _hudStreakFill = CreateImage("StreakFill", streakBg.transform, new Color(0.28f, 0.96f, 0.82f, 1f));
            _hudStreakFill.type = Image.Type.Filled;
            _hudStreakFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_hudStreakFill.rectTransform);

            _tapReticle = CreateImage("TapReticle", _hudPanel.transform, new Color(0.45f, 0.96f, 1f, 0f));
            _tapReticle.raycastTarget = false;
            AddOutline(_tapReticle.gameObject, Color.white, 2f);
            _tapReticle.gameObject.SetActive(false);

            for (int i = 0; i < 6; i++)
            {
                Text ft = CreateText("FloatMsg_" + i, _hudPanel.transform, "", 40, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
                SetRect(ft.rectTransform, new Vector2(0.08f, 0.52f), new Vector2(0.92f, 0.62f), Vector2.zero, Vector2.zero);
                AddShadow(ft.gameObject, new Color(0f, 0f, 0f, 0.85f));
                ft.raycastTarget = false;
                ft.gameObject.SetActive(false);
                _floatingPool.Add(ft);
                _floatingTimers.Add(0f);
            }
        }

        private void BuildPausePanel()
        {
            _pausePanel = CreatePanel("PausePanel", _safeRoot);
            Image dim = _pausePanel.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.04f, 0.09f, 0.78f);

            GameObject card = CreateCard("PauseCard", _pausePanel.transform, new Color(0.08f, 0.12f, 0.20f, 0.96f), new Color(0.30f, 0.82f, 1f, 0.6f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.14f, 0.28f), new Vector2(0.86f, 0.72f), Vector2.zero, Vector2.zero);

            _pauseTitle = CreateText("PauseTitle", card.transform, "", 54, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_pauseTitle.rectTransform, new Vector2(0.08f, 0.76f), new Vector2(0.92f, 0.94f), Vector2.zero, Vector2.zero);

            Button resumeBtn = CreateButton("ResumeBtn", card.transform, new Color(0.14f, 0.78f, 0.95f, 1f), out _pauseResumeLabel, 38, () => _game.TogglePause());
            SetRect(resumeBtn.GetComponent<RectTransform>(), new Vector2(0.12f, 0.52f), new Vector2(0.88f, 0.69f), Vector2.zero, Vector2.zero);

            Button restartBtn = CreateButton("RestartBtn", card.transform, new Color(0.18f, 0.26f, 0.40f, 1f), out _pauseRestartLabel, 34, () => _game.StartNewRun(_game.CurrentMode));
            SetRect(restartBtn.GetComponent<RectTransform>(), new Vector2(0.12f, 0.30f), new Vector2(0.88f, 0.46f), Vector2.zero, Vector2.zero);

            Button menuBtn = CreateButton("MenuBtn", card.transform, new Color(0.22f, 0.18f, 0.26f, 1f), out _pauseMenuLabel, 34, () =>
            {
                _audio.PlayUiClick();
                _game.EnterMainMenu();
            });
            SetRect(menuBtn.GetComponent<RectTransform>(), new Vector2(0.12f, 0.09f), new Vector2(0.88f, 0.25f), Vector2.zero, Vector2.zero);
        }

        private void BuildRevivePanel()
        {
            _revivePanel = CreatePanel("RevivePanel", _safeRoot);
            Image dim = _revivePanel.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.04f, 0.10f, 0.86f);

            GameObject card = CreateCard("ReviveCard", _revivePanel.transform, new Color(0.08f, 0.12f, 0.22f, 0.98f), new Color(0.20f, 0.96f, 0.65f, 0.85f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.78f), Vector2.zero, Vector2.zero);

            _reviveTitle = CreateText("ReviveTitle", card.transform, "", 58, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_reviveTitle.rectTransform, new Vector2(0.08f, 0.80f), new Vector2(0.92f, 0.95f), Vector2.zero, Vector2.zero);

            _reviveSub = CreateText("ReviveSub", card.transform, "", 30, TextAnchor.MiddleCenter, new Color(0.75f, 0.88f, 1f, 0.95f), FontStyle.Normal);
            SetRect(_reviveSub.rectTransform, new Vector2(0.08f, 0.68f), new Vector2(0.92f, 0.80f), Vector2.zero, Vector2.zero);

            _reviveCountdownText = CreateText("Countdown", card.transform, "5", 98, TextAnchor.MiddleCenter, new Color(0.25f, 0.98f, 0.72f, 1f), FontStyle.Bold);
            SetRect(_reviveCountdownText.rectTransform, new Vector2(0.20f, 0.45f), new Vector2(0.80f, 0.67f), Vector2.zero, Vector2.zero);

            Image barBg = CreateImage("ReviveBarBg", card.transform, new Color(0.14f, 0.20f, 0.30f, 1f));
            SetRect(barBg.rectTransform, new Vector2(0.12f, 0.40f), new Vector2(0.88f, 0.435f), Vector2.zero, Vector2.zero);
            _reviveBarFill = CreateImage("ReviveBarFill", barBg.transform, new Color(0.20f, 0.96f, 0.65f, 1f));
            _reviveBarFill.type = Image.Type.Filled;
            _reviveBarFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_reviveBarFill.rectTransform);

            Button watchBtn = CreateButton("WatchAdBtn", card.transform, new Color(0.12f, 0.80f, 0.48f, 1f), out _reviveWatchLabel, 34, () => _game.RequestReviveByAd());
            SetRect(watchBtn.GetComponent<RectTransform>(), new Vector2(0.08f, 0.20f), new Vector2(0.92f, 0.36f), Vector2.zero, Vector2.zero);
            AddOutline(watchBtn.gameObject, Color.white, 3f);

            _revivePerkLabel = CreateText("Perk", card.transform, "", 24, TextAnchor.MiddleCenter, new Color(0.65f, 0.96f, 0.82f, 1f), FontStyle.Normal);
            SetRect(_revivePerkLabel.rectTransform, new Vector2(0.08f, 0.13f), new Vector2(0.92f, 0.19f), Vector2.zero, Vector2.zero);

            Button skipBtn = CreateButton("SkipReviveBtn", card.transform, new Color(0.18f, 0.22f, 0.30f, 0.9f), out _reviveSkipLabel, 28, () => _game.DeclineRevive());
            SetRect(skipBtn.GetComponent<RectTransform>(), new Vector2(0.26f, 0.04f), new Vector2(0.74f, 0.12f), Vector2.zero, Vector2.zero);
        }

        private void BuildAdOverlayPanel()
        {
            _adPanel = CreatePanel("AdOverlayPanel", _safeRoot);
            Image bg = _adPanel.AddComponent<Image>();
            bg.color = new Color(0.02f, 0.02f, 0.04f, 0.98f);

            GameObject card = CreateCard("AdCard", _adPanel.transform, new Color(0.09f, 0.11f, 0.16f, 1f), new Color(0.95f, 0.78f, 0.24f, 0.8f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.10f, 0.30f), new Vector2(0.90f, 0.70f), Vector2.zero, Vector2.zero);

            _adTitleText = CreateText("AdTitle", card.transform, "", 48, TextAnchor.MiddleCenter, new Color(1f, 0.84f, 0.28f, 1f), FontStyle.Bold);
            SetRect(_adTitleText.rectTransform, new Vector2(0.08f, 0.72f), new Vector2(0.92f, 0.90f), Vector2.zero, Vector2.zero);

            _adBodyText = CreateText("AdBody", card.transform, "", 32, TextAnchor.MiddleCenter, Color.white, FontStyle.Normal);
            SetRect(_adBodyText.rectTransform, new Vector2(0.08f, 0.45f), new Vector2(0.92f, 0.68f), Vector2.zero, Vector2.zero);

            _adTimerText = CreateText("AdTimer", card.transform, "3s", 64, TextAnchor.MiddleCenter, new Color(0.35f, 0.95f, 1f, 1f), FontStyle.Bold);
            SetRect(_adTimerText.rectTransform, new Vector2(0.20f, 0.22f), new Vector2(0.80f, 0.44f), Vector2.zero, Vector2.zero);

            Image barBg = CreateImage("AdBarBg", card.transform, new Color(0.18f, 0.20f, 0.26f, 1f));
            SetRect(barBg.rectTransform, new Vector2(0.10f, 0.10f), new Vector2(0.90f, 0.16f), Vector2.zero, Vector2.zero);
            _adProgressFill = CreateImage("AdBarFill", barBg.transform, new Color(0.98f, 0.80f, 0.25f, 1f));
            _adProgressFill.type = Image.Type.Filled;
            _adProgressFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_adProgressFill.rectTransform);
        }

        private void BuildGameOverPanel()
        {
            _gameOverPanel = CreatePanel("GameOverPanel", _safeRoot);
            Image dim = _gameOverPanel.AddComponent<Image>();
            dim.color = new Color(0.02f, 0.04f, 0.09f, 0.88f);

            GameObject card = CreateCard("GameOverCard", _gameOverPanel.transform, new Color(0.08f, 0.12f, 0.20f, 0.98f), new Color(0.28f, 0.82f, 1f, 0.65f));
            SetRect(card.GetComponent<RectTransform>(), new Vector2(0.07f, 0.11f), new Vector2(0.93f, 0.89f), Vector2.zero, Vector2.zero);

            _goTitle = CreateText("GoTitle", card.transform, "", 50, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_goTitle.rectTransform, new Vector2(0.08f, 0.86f), new Vector2(0.92f, 0.96f), Vector2.zero, Vector2.zero);

            _goNewRecordBadge = CreateCard("RecordBadge", card.transform, new Color(0.92f, 0.65f, 0.12f, 1f), Color.white);
            SetRect(_goNewRecordBadge.GetComponent<RectTransform>(), new Vector2(0.20f, 0.80f), new Vector2(0.80f, 0.855f), Vector2.zero, Vector2.zero);
            _goNewRecordText = CreateText("RecordTxt", _goNewRecordBadge.transform, "", 25, TextAnchor.MiddleCenter, Color.black, FontStyle.Bold);
            StretchFull(_goNewRecordText.rectTransform);

            _goReasonText = CreateText("Reason", card.transform, "", 24, TextAnchor.MiddleCenter, new Color(1f, 0.65f, 0.65f, 1f), FontStyle.Normal);
            SetRect(_goReasonText.rectTransform, new Vector2(0.08f, 0.74f), new Vector2(0.92f, 0.795f), Vector2.zero, Vector2.zero);

            _goScoreText = CreateText("GoScore", card.transform, "0", 82, TextAnchor.MiddleCenter, new Color(0.32f, 0.92f, 1f, 1f), FontStyle.Bold);
            SetRect(_goScoreText.rectTransform, new Vector2(0.08f, 0.60f), new Vector2(0.92f, 0.735f), Vector2.zero, Vector2.zero);

            _goBestText = CreateText("GoBest", card.transform, "", 26, TextAnchor.MiddleCenter, new Color(0.78f, 0.88f, 1f, 1f), FontStyle.Bold);
            SetRect(_goBestText.rectTransform, new Vector2(0.08f, 0.54f), new Vector2(0.92f, 0.60f), Vector2.zero, Vector2.zero);

            _goXpLabel = CreateText("GoXpLbl", card.transform, "+0 XP", 23, TextAnchor.MiddleCenter, new Color(0.75f, 0.94f, 1f, 1f), FontStyle.Bold);
            SetRect(_goXpLabel.rectTransform, new Vector2(0.10f, 0.485f), new Vector2(0.90f, 0.535f), Vector2.zero, Vector2.zero);

            Image goXpBg = CreateImage("GoXpBg", card.transform, new Color(0.15f, 0.22f, 0.34f, 1f));
            SetRect(goXpBg.rectTransform, new Vector2(0.14f, 0.455f), new Vector2(0.86f, 0.482f), Vector2.zero, Vector2.zero);
            _goXpFill = CreateImage("GoXpFill", goXpBg.transform, new Color(0.28f, 0.92f, 1f, 1f));
            _goXpFill.type = Image.Type.Filled;
            _goXpFill.fillMethod = Image.FillMethod.Horizontal;
            StretchFull(_goXpFill.rectTransform);

            _goLevelUpBadge = CreateCard("LvUpBadge", card.transform, new Color(0.15f, 0.80f, 0.48f, 1f), Color.white);
            SetRect(_goLevelUpBadge.GetComponent<RectTransform>(), new Vector2(0.20f, 0.395f), new Vector2(0.80f, 0.445f), Vector2.zero, Vector2.zero);
            _goLevelUpText = CreateText("LvUpTxt", _goLevelUpBadge.transform, "", 24, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            StretchFull(_goLevelUpText.rectTransform);

            _goDistanceText = CreateText("GoDist", card.transform, "0m", 24, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_goDistanceText.rectTransform, new Vector2(0.04f, 0.295f), new Vector2(0.27f, 0.39f), Vector2.zero, Vector2.zero);

            _goShattersText = CreateText("GoShatters", card.transform, "0", 24, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            SetRect(_goShattersText.rectTransform, new Vector2(0.27f, 0.295f), new Vector2(0.51f, 0.39f), Vector2.zero, Vector2.zero);

            _goBossesText = CreateText("GoBosses", card.transform, "0", 24, TextAnchor.MiddleCenter, new Color(1f, 0.65f, 0.78f, 1f), FontStyle.Bold);
            SetRect(_goBossesText.rectTransform, new Vector2(0.51f, 0.295f), new Vector2(0.73f, 0.39f), Vector2.zero, Vector2.zero);

            _goShardsText = CreateText("GoShards", card.transform, "+0", 24, TextAnchor.MiddleCenter, new Color(1f, 0.84f, 0.28f, 1f), FontStyle.Bold);
            SetRect(_goShardsText.rectTransform, new Vector2(0.73f, 0.295f), new Vector2(0.96f, 0.39f), Vector2.zero, Vector2.zero);

            _goDoubleAdButton = CreateButton("DoubleAdBtn", card.transform, new Color(0.88f, 0.62f, 0.12f, 1f), out _goDoubleAdLabel, 28, () => _game.RequestDoubleShardsAd());
            SetRect(_goDoubleAdButton.GetComponent<RectTransform>(), new Vector2(0.10f, 0.20f), new Vector2(0.90f, 0.285f), Vector2.zero, Vector2.zero);

            Button playAgainBtn = CreateButton("PlayAgainBtn", card.transform, new Color(0.12f, 0.78f, 0.96f, 1f), out _goPlayAgainLabel, 38, () => _game.StartNewRun(_game.CurrentMode));
            SetRect(playAgainBtn.GetComponent<RectTransform>(), new Vector2(0.10f, 0.098f), new Vector2(0.90f, 0.188f), Vector2.zero, Vector2.zero);

            Button menuBtn = CreateButton("GoMenuBtn", card.transform, new Color(0.20f, 0.24f, 0.34f, 1f), out _goMenuLabel, 28, () =>
            {
                _audio.PlayUiClick();
                _game.EnterMainMenu();
            });
            SetRect(menuBtn.GetComponent<RectTransform>(), new Vector2(0.25f, 0.022f), new Vector2(0.75f, 0.088f), Vector2.zero, Vector2.zero);
        }

        private void CloseAllModals()
        {
            _skinsPanel.SetActive(false);
            _upgradesPanel.SetActive(false);
            _rewardsPanel.SetActive(false);
            _settingsPanel.SetActive(false);
            _leaderboardPanel.SetActive(false);
            _multiplayerPanel.SetActive(false);
        }

        public void SetPhase(GamePhase phase)
        {
            _menuPanel.SetActive(phase == GamePhase.MainMenu);
            _hudPanel.SetActive(phase == GamePhase.Playing);
            _pausePanel.SetActive(phase == GamePhase.Paused);
            _revivePanel.SetActive(phase == GamePhase.ReviveOffer);
            _adPanel.SetActive(phase == GamePhase.WatchingAd);
            _gameOverPanel.SetActive(phase == GamePhase.GameOver);

            if (phase != GamePhase.MainMenu) CloseAllModals();
        }

        public void OpenSkinsPanel(bool open)
        {
            CloseAllModals();
            _skinsPanel.SetActive(open);
            if (open) RefreshSkinsPanel();
        }

        public void OpenUpgradesPanel(bool open)
        {
            CloseAllModals();
            _upgradesPanel.SetActive(open);
            if (open) RefreshUpgradesPanel();
        }

        public void OpenRewardsPanel(bool open)
        {
            CloseAllModals();
            _rewardsPanel.SetActive(open);
            if (open) RefreshRewardsPanel();
        }

        public void OpenSettingsPanel(bool open)
        {
            CloseAllModals();
            _settingsPanel.SetActive(open);
            if (open) RefreshSettingsPanel();
        }

        public void OpenLeaderboardPanel(bool open)
        {
            CloseAllModals();
            _leaderboardPanel.SetActive(open);
            if (open) RefreshLeaderboardPanel();
        }

        public void OpenMultiplayerPanel(bool open)
        {
            CloseAllModals();
            _multiplayerPanel.SetActive(open);
            if (open) RefreshMultiplayerPanel();
        }

        public void RefreshLocalization()
        {
            _menuTitleText.text = Localization.Get("game_title");
            _menuSubText.text = Localization.Get("game_subtitle");
            _menuPlayLabel.text = Localization.Get("play");
            _menuArenaLabel.text = Localization.Get("arena_1v1");
            _menuUpgradesDockLabel.text = Localization.Get("upgrades");
            _menuSkinsDockLabel.text = Localization.Get("skins");
            _menuRewardsDockLabel.text = Localization.Get("rewards_hub");
            _menuFreeAdDockLabel.text = Localization.Get("free_shards_btn");

            _skinsHeaderText.text = Localization.Get("skins");
            _skinsCloseLabel.text = Localization.Get("close");

            _upHeaderText.text = Localization.Get("upgrades");
            _upCloseLabel.text = Localization.Get("close");

            _rewHeaderText.text = Localization.Get("rewards_hub");
            _rewDailyHeaderText.text = Localization.Get("daily_login");
            _rewMissionsHeaderText.text = Localization.Get("missions");
            _rewAchHeaderText.text = Localization.Get("achievements");
            _rewCloseLabel.text = Localization.Get("close");

            _setHeaderText.text = Localization.Get("settings");
            _setChangeNameLabel.text = Localization.Get("change_name");
            _setCloseLabel.text = Localization.Get("close");

            _lbHeaderText.text = Localization.Get("leaderboard");
            _lbTabLabels[0].text = Localization.Get("tab_global");
            _lbTabLabels[1].text = Localization.Get("tab_daily");
            _lbTabLabels[2].text = Localization.Get("tab_arena");
            _lbCloseLabel.text = Localization.Get("close");

            _mpHeaderText.text = Localization.Get("mp_title");
            _mpSubText.text = Localization.Get("mp_sub");
            _mpQuickLabel.text = Localization.Get("mp_quick_match");
            _mpLanHeaderText.text = Localization.Get("mp_lan_title");
            _mpLanHostLabel.text = Localization.Get("mp_lan_host");
            _mpLanJoinLabel.text = Localization.Get("mp_lan_join");
            _mpCloseLabel.text = Localization.Get("close");

            _hudBallsLabel.text = Localization.Get("balls");
            _hudBossTitle.text = Localization.Get("boss_title");

            _pauseTitle.text = Localization.Get("paused");
            _pauseResumeLabel.text = Localization.Get("resume");
            _pauseRestartLabel.text = Localization.Get("restart");
            _pauseMenuLabel.text = Localization.Get("main_menu");

            _reviveTitle.text = Localization.Get("revive_title");
            _reviveSub.text = Localization.Get("revive_sub");
            _reviveWatchLabel.text = Localization.Get("watch_ad_revive");
            _revivePerkLabel.text = Localization.Get("revive_perk");
            _reviveSkipLabel.text = Localization.Get("no_thanks");

            _adTitleText.text = Localization.Get("ad_title");
            _adBodyText.text = Localization.Get("ad_body");

            _goNewRecordText.text = Localization.Get("new_record");
            _goLevelUpText.text = Localization.Get("level_up");
            _goDoubleAdLabel.text = Localization.Get("double_shards_ad");
            _goMenuLabel.text = Localization.Get("main_menu");
        }

        public void RefreshMenuStats()
        {
            _menuBestText.text = Localization.Get("best_score") + ": " + SaveSystem.BestScore;
            _menuShardsText.text = "◆ " + SaveSystem.PrismShards;

            int lv = SaveSystem.AccountLevel;
            int xpReq = GameConfig.GetXpRequiredForLevel(lv);
            _menuRankText.text = SaveSystem.PlayerName + " • " + Localization.Get("lv_short") + lv + " " + GameConfig.GetRankTitle(lv, SaveSystem.Language);
            _menuXpFill.fillAmount = xpReq > 0 ? Mathf.Clamp01((float)SaveSystem.AccountXp / xpReq) : 0f;

            bool unlocked = _browsedZoneIndex <= SaveSystem.HighestZoneUnlocked;
            string zName = Localization.GetZoneName(_browsedZoneIndex);
            _menuZoneLabel.text = Localization.Get("zone") + " " + (_browsedZoneIndex + 1) + ": " + zName;
            _menuZoneLabel.color = unlocked ? Color.white : new Color(0.65f, 0.70f, 0.80f, 1f);
            _menuZoneHint.text = unlocked
                ? (Localization.Get("start_zone") + " (" + (_browsedZoneIndex * 250) + "m)")
                : (Localization.Get("locked") + " • " + Localization.Get("zone_locked_hint"));

            _menuDailyLabel.text = Localization.Get("daily_challenge") + "\n(" + Localization.Get("daily_best") + ": " + SaveSystem.GetTodayDailyBest() + ")";

            bool hasNotice = SaveSystem.CanClaimDailyReward() || SaveSystem.GetUnclaimedAchievementCount() > 0;
            _rewardsNotifyBadge.SetActive(hasNotice);
        }

        private void RefreshSettingsPanel()
        {
            _setProfileNameText.text = SaveSystem.PlayerName;
            _setCareerText.text = Localization.Get("career_stats") + ": " + SaveSystem.TotalRuns + " Runs • "
                + SaveSystem.TotalBossesDefeated + " Boss • " + SaveSystem.PvpWins + "W/" + SaveSystem.PvpLosses + "L (" + SaveSystem.PvpElo + " ELO)";

            int avIdx = SaveSystem.PlayerAvatarIndex;
            for (int i = 0; i < _setAvatarOutlineImgs.Count; i++)
            {
                Color c = SaveSystem.AvatarColors[i];
                _setAvatarOutlineImgs[i].color = i == avIdx ? c : new Color(c.r * 0.45f, c.g * 0.45f, c.b * 0.45f, 0.85f);
            }

            _setSfxLabel.text = Localization.Get("sfx_vol");
            _setSfxValLabel.text = Mathf.RoundToInt(SaveSystem.SfxVolume * 100f) + "%";

            _setMusicLabel.text = Localization.Get("music_vol");
            _setMusicValLabel.text = Mathf.RoundToInt(SaveSystem.MusicVolume * 100f) + "%";

            _setGfxLabel.text = Localization.Get("gfx_quality");
            GraphicsQuality g = SaveSystem.GraphicsQualityLevel;
            _setGfxValLabel.text = g == GraphicsQuality.Low ? Localization.Get("gfx_low")
                                 : (g == GraphicsQuality.Medium ? Localization.Get("gfx_med") : Localization.Get("gfx_high"));

            _setFpsLabel.text = Localization.Get("target_fps");
            _setFpsValLabel.text = SaveSystem.TargetFps + " FPS";

            _setShakeLabel.text = Localization.Get("screen_shake");
            _setShakeValLabel.text = Mathf.RoundToInt(SaveSystem.ShakeScale * 100f) + "%";

            _setAimLabel.text = Localization.Get("aim_assist");
            _setAimValLabel.text = SaveSystem.AimAssistEnabled ? Localization.Get("on") : Localization.Get("off");

            _setHapticsLabel.text = Localization.Get("haptics");
            _setHapticsValLabel.text = SaveSystem.HapticsEnabled ? Localization.Get("on") : Localization.Get("off");

            _setLangLabel.text = Localization.Get("language");
            _setLangValLabel.text = SaveSystem.Language == GameLanguage.TR ? "TÜRKÇE" : "ENGLISH";

            _setResetLabel.text = _resetArmed ? Localization.Get("reset_confirm") : Localization.Get("reset_data");
        }

        private void RefreshLeaderboardPanel()
        {
            for (int t = 0; t < _lbTabButtons.Count; t++)
            {
                bool active = (int)_activeLbTab == t;
                _lbTabButtons[t].GetComponent<Image>().color = active ? new Color(0.16f, 0.72f, 0.96f, 1f) : new Color(0.14f, 0.20f, 0.32f, 1f);
            }

            List<LeaderboardEntry> entries = _leaderboard.GetLeaderboard(_activeLbTab, 10, out LeaderboardEntry localEntry);
            for (int i = 0; i < 10; i++)
            {
                if (i >= entries.Count)
                {
                    _lbRowBgs[i].gameObject.SetActive(false);
                    continue;
                }
                _lbRowBgs[i].gameObject.SetActive(true);
                LeaderboardEntry e = entries[i];
                _lbRowRankTexts[i].text = "#" + e.Rank;
                _lbRowAvatars[i].color = SaveSystem.AvatarColors[Mathf.Clamp(e.AvatarIndex, 0, SaveSystem.AvatarColors.Length - 1)];
                _lbRowNameTexts[i].text = e.PlayerName + " [" + Localization.GetLeagueName(e.League) + "]";
                _lbRowScoreTexts[i].text = _activeLbTab == LeaderboardTab.Arena ? (e.Score + " ELO") : e.Score.ToString();
                _lbRowBgs[i].color = e.IsLocalPlayer ? new Color(0.14f, 0.34f, 0.52f, 0.98f) : new Color(0.11f, 0.16f, 0.27f, 0.94f);
            }

            string suffix = _activeLbTab == LeaderboardTab.Arena ? " ELO" : "";
            _lbYourRankText.text = Localization.Get("your_rank") + ": #" + localEntry.Rank + " • "
                + Localization.GetLeagueName(localEntry.League) + " • " + localEntry.Score + suffix;
        }

        private void RefreshMultiplayerPanel()
        {
            _matchmakingTimer = 0f;
            _mpQuickLabel.text = Localization.Get("mp_quick_match");
            LeagueTier league = LeaderboardService.GetPlayerArenaLeague();
            _mpStatsText.text = Localization.GetLeagueName(league) + " • " + SaveSystem.PvpElo + " ELO\n"
                + SaveSystem.PvpWins + "W / " + SaveSystem.PvpLosses + "L  (Streak: " + SaveSystem.PvpWinStreak + ")";
        }

        private void RefreshSkinsPanel()
        {
            _skinsShardsText.text = "◆ " + SaveSystem.PrismShards;
            BallSkinId selected = SaveSystem.SelectedSkin;

            for (int i = 0; i < GameConfig.Skins.Length; i++)
            {
                SkinDefinition s = GameConfig.Skins[i];
                _skinNameLabels[i].text = SaveSystem.Language == GameLanguage.TR ? s.NameTR : s.NameEN;

                bool unlocked = SaveSystem.IsSkinUnlocked(s.Id);
                bool isSelected = s.Id == selected;

                Image btnImg = _skinActionButtons[i].GetComponent<Image>();
                if (isSelected)
                {
                    _skinActionLabels[i].text = Localization.Get("equipped");
                    btnImg.color = new Color(0.18f, 0.78f, 0.45f, 1f);
                }
                else if (unlocked)
                {
                    _skinActionLabels[i].text = Localization.Get("equip");
                    btnImg.color = new Color(0.16f, 0.65f, 0.94f, 1f);
                }
                else
                {
                    _skinActionLabels[i].text = "◆ " + s.ShardCost + " " + Localization.Get("unlock");
                    bool canAfford = SaveSystem.PrismShards >= s.ShardCost;
                    btnImg.color = canAfford ? new Color(0.92f, 0.66f, 0.15f, 1f) : new Color(0.28f, 0.30f, 0.36f, 1f);
                }
            }
        }

        private void RefreshUpgradesPanel()
        {
            _upShardsText.text = "◆ " + SaveSystem.PrismShards;
            bool tr = SaveSystem.Language == GameLanguage.TR;

            for (int i = 0; i < GameConfig.Upgrades.Length; i++)
            {
                UpgradeDefinition def = GameConfig.Upgrades[i];
                int curLv = SaveSystem.GetUpgradeLevel(def.Id);
                _upNameLabels[i].text = (tr ? def.NameTR : def.NameEN) + " (" + Localization.Get("lv_short") + curLv + "/" + def.MaxLevel + ")";
                _upDescLabels[i].text = tr ? def.DescTR : def.DescEN;

                string pips = "";
                for (int p = 0; p < def.MaxLevel; p++)
                {
                    pips += (p < curLv) ? "● " : "○ ";
                }
                _upLevelLabels[i].text = pips;

                Image btnImg = _upBuyButtons[i].GetComponent<Image>();
                if (curLv >= def.MaxLevel)
                {
                    _upBuyLabels[i].text = Localization.Get("max_level");
                    btnImg.color = new Color(0.18f, 0.74f, 0.46f, 1f);
                }
                else
                {
                    int cost = GameConfig.GetUpgradeCost(def.Id, curLv);
                    _upBuyLabels[i].text = "◆ " + cost;
                    bool canAfford = SaveSystem.PrismShards >= cost;
                    btnImg.color = canAfford ? new Color(0.92f, 0.66f, 0.15f, 1f) : new Color(0.28f, 0.30f, 0.36f, 1f);
                }
            }
        }

        private void RefreshRewardsPanel()
        {
            _rewShardsText.text = "◆ " + SaveSystem.PrismShards;
            bool tr = SaveSystem.Language == GameLanguage.TR;

            bool canClaimDaily = SaveSystem.CanClaimDailyReward();
            int streakDay = SaveSystem.DailyStreakDay;
            _rewDailyClaimBtn.interactable = canClaimDaily;
            _rewDailyClaimBtn.GetComponent<Image>().color = canClaimDaily ? new Color(0.15f, 0.84f, 0.50f, 1f) : new Color(0.25f, 0.28f, 0.36f, 1f);
            _rewDailyClaimLabel.text = canClaimDaily ? Localization.Get("claim") : Localization.Get("claimed");

            for (int d = 0; d < 7; d++)
            {
                bool past = d < streakDay;
                bool current = d == streakDay && canClaimDaily;
                _dailyTileTexts[d].text = Localization.Get("day_short") + " " + (d + 1) + "\n+" + GameConfig.DailyLoginRewards[d];
                _dailyTileBgs[d].color = current
                    ? new Color(0.16f, 0.62f, 0.42f, 1f)
                    : (past ? new Color(0.14f, 0.26f, 0.20f, 0.8f) : new Color(0.12f, 0.18f, 0.30f, 0.95f));
            }

            for (int s = 0; s < GameConfig.MissionSlotCount; s++)
            {
                ActiveMissionSlot slot = SaveSystem.GetMissionSlot(s);
                MissionDefinition def = GameConfig.Missions[slot.MissionIndex];
                int prog = Mathf.Min(slot.Progress, def.TargetCount);
                _slotMissionLabels[s].text = (tr ? def.DescTR : def.DescEN) + " (" + prog + "/" + def.TargetCount + ")  +" + def.RewardShards + "◆";
                _slotMissionFills[s].fillAmount = def.TargetCount > 0 ? (float)prog / def.TargetCount : 0f;
            }

            for (int a = 0; a < GameConfig.Achievements.Length; a++)
            {
                AchievementDefinition ach = GameConfig.Achievements[a];
                bool unlocked = SaveSystem.IsAchievementUnlocked(ach.Id);
                bool claimed = SaveSystem.IsAchievementClaimed(ach.Id);

                _achTitleLabels[a].text = (tr ? ach.TitleTR : ach.TitleEN) + "\n+" + ach.RewardShards + "◆";
                _achTitleLabels[a].color = unlocked ? Color.white : new Color(0.65f, 0.72f, 0.82f, 0.8f);

                Image btnImg = _achClaimButtons[a].GetComponent<Image>();
                if (claimed)
                {
                    _achClaimLabels[a].text = "✓";
                    btnImg.color = new Color(0.18f, 0.62f, 0.40f, 1f);
                }
                else if (unlocked)
                {
                    _achClaimLabels[a].text = Localization.Get("claim");
                    btnImg.color = new Color(0.95f, 0.70f, 0.16f, 1f);
                }
                else
                {
                    _achClaimLabels[a].text = "🔒";
                    btnImg.color = new Color(0.24f, 0.27f, 0.35f, 1f);
                }
            }
        }

        public void UpdateHud(
            int score,
            int balls,
            int streak,
            int zoneIndex,
            PowerUpKind buff,
            float buffTimer,
            float shieldTimer,
            float feverCharge,
            bool feverActive,
            bool bossActive,
            float bossHpRatio,
            float bossWarnRatio,
            bool isDuel,
            float duelTimeRemaining,
            string rivalName,
            int rivalScore,
            float rivalDeltaMeters)
        {
            _hudScoreValue.text = score.ToString();
            _hudZoneLabel.text = Localization.Get("zone") + " " + (zoneIndex + 1) + " • " + Localization.GetZoneName(zoneIndex);

            _hudDuelBar.SetActive(isDuel);
            if (isDuel)
            {
                _hudDuelYouText.text = Localization.Get("mp_you") + ": " + score;
                _hudDuelTimerText.text = Mathf.CeilToInt(duelTimeRemaining) + "s";
                string dSign = rivalDeltaMeters >= 0f ? "+" : "";
                _hudDuelRivalText.text = rivalName + ": " + rivalScore + " (" + dSign + Mathf.RoundToInt(rivalDeltaMeters) + "m)";
                float total = Mathf.Max(1f, score + rivalScore);
                _hudDuelTugFill.fillAmount = Mathf.Clamp(score / total, 0.08f, 0.92f);
            }

            if (feverActive)
            {
                _hudBallsCount.text = "∞";
                _hudBallsCount.color = new Color(0.32f, 1f, 0.92f, 1f);
            }
            else
            {
                _hudBallsCount.text = balls.ToString();
                if (balls <= 6)
                {
                    float pulse = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 10f);
                    _hudBallsCount.color = new Color(1f, 0.25f * pulse, 0.25f * pulse, 1f);
                }
                else
                {
                    _hudBallsCount.color = Color.white;
                }
            }

            int mult = GameConfig.GetMultiBallCount(streak);
            _hudMultLabel.text = "x" + mult;

            if (mult >= 5)
            {
                _hudStreakFill.fillAmount = 1f;
            }
            else
            {
                int prev = GameConfig.GetPrevStreakThreshold(streak);
                int next = GameConfig.GetNextStreakThreshold(streak);
                _hudStreakFill.fillAmount = Mathf.Clamp01((float)(streak - prev) / Mathf.Max(1, next - prev));
            }

            _hudFeverFill.fillAmount = Mathf.Clamp01(feverCharge / 100f);
            if (feverActive)
            {
                _hudFeverFill.color = new Color(1f, 0.82f, 0.22f, 1f);
                _hudFeverLabel.text = Localization.Get("fever_active");
            }
            else
            {
                _hudFeverFill.color = new Color(0.22f, 0.92f, 1f, 0.92f);
                _hudFeverLabel.text = "FEVER " + Mathf.FloorToInt(feverCharge) + "%";
            }

            _hudBossBar.SetActive(bossActive);
            if (bossActive)
            {
                _hudBossHpFill.fillAmount = bossHpRatio;
                _hudBossWarnFill.fillAmount = bossWarnRatio;
            }

            if (shieldTimer > 0.05f)
            {
                _hudBuffBadge.SetActive(true);
                _hudBuffText.text = Localization.Get("shield_active") + " " + shieldTimer.ToString("F1") + "s";
            }
            else if (buff != PowerUpKind.None && buffTimer > 0.05f)
            {
                _hudBuffBadge.SetActive(true);
                string key = buff == PowerUpKind.Piercing ? "piercing_active"
                           : buff == PowerUpKind.SlowMo ? "slowmo_active"
                           : (buff == PowerUpKind.MegaBall ? "megaball_active" : "split_active");
                _hudBuffText.text = Localization.Get(key) + " " + buffTimer.ToString("F1") + "s";
            }
            else
            {
                _hudBuffBadge.SetActive(false);
            }
        }

        public void ShowTapReticle(Vector2 normalizedScreenPos)
        {
            if (_tapReticle == null) return;
            float cx = Mathf.Clamp(normalizedScreenPos.x, 0.08f, 0.92f);
            float cy = Mathf.Clamp(normalizedScreenPos.y, 0.08f, 0.92f);
            SetRect(_tapReticle.rectTransform, new Vector2(cx - 0.032f, cy - 0.018f), new Vector2(cx + 0.032f, cy + 0.018f), Vector2.zero, Vector2.zero);
            _tapReticle.color = new Color(0.45f, 0.96f, 1f, 0.82f);
            _tapReticle.gameObject.SetActive(true);
            _tapReticleTimer = 0.16f;
        }

        public void UpdateReviveCountdown(float remaining, float total)
        {
            _reviveCountdownText.text = Mathf.CeilToInt(remaining).ToString();
            _reviveBarFill.fillAmount = total > 0f ? Mathf.Clamp01(remaining / total) : 0f;
        }

        public void ShowAdOverlay(bool show, float remaining, float total)
        {
            _adPanel.SetActive(show);
            if (show) UpdateAdOverlay(remaining, total);
        }

        public void UpdateAdOverlay(float remaining, float total)
        {
            _adTimerText.text = Mathf.CeilToInt(remaining) + "s";
            _adProgressFill.fillAmount = total > 0f ? 1f - Mathf.Clamp01(remaining / total) : 1f;
        }

        public void PopulateGameOver(RunSummary summary, bool canDoubleShards)
        {
            if (summary.IsDuel)
            {
                _goTitle.text = summary.DuelWon ? Localization.Get("mp_victory") : Localization.Get("mp_defeat");
                _goTitle.color = summary.DuelWon ? new Color(0.28f, 1f, 0.65f, 1f) : new Color(1f, 0.42f, 0.48f, 1f);
                string deltaSign = summary.EloDelta >= 0 ? "+" : "";
                _goReasonText.text = summary.RivalName + ": " + summary.RivalScore + "  •  " + summary.NewElo + " ELO (" + deltaSign + summary.EloDelta + ")";
                _goPlayAgainLabel.text = Localization.Get("rematch");
            }
            else
            {
                _goTitle.text = Localization.Get("game_over");
                _goTitle.color = Color.white;
                _goReasonText.text = Localization.Get(summary.DeathReasonKey);
                _goPlayAgainLabel.text = Localization.Get("play_again");
            }

            _goNewRecordBadge.SetActive(summary.IsNewRecord);
            _goLevelUpBadge.SetActive(summary.LeveledUp);
            _goScoreText.text = summary.Score.ToString();
            _goBestText.text = summary.Mode == GameMode.DailyChallenge
                ? (Localization.Get("daily_best") + ": " + summary.DailyChallengeBest)
                : (Localization.Get("best_score") + ": " + summary.BestScore);

            int reqXp = GameConfig.GetXpRequiredForLevel(summary.NewLevel);
            _goXpLabel.text = Localization.Get("lv_short") + summary.NewLevel + " • +" + summary.XpEarned + " XP (" + SaveSystem.AccountXp + "/" + reqXp + ")";
            _goXpFill.fillAmount = reqXp > 0 ? Mathf.Clamp01((float)SaveSystem.AccountXp / reqXp) : 0f;

            _goDistanceText.text = Localization.Get("distance_label") + "\n" + Mathf.FloorToInt(summary.DistanceMeters) + "m";
            _goShattersText.text = Localization.Get("shatters_label") + "\n" + summary.TotalShatters;
            _goBossesText.text = Localization.Get("bosses_label") + "\n" + summary.BossesDefeated;
            _goShardsText.text = Localization.Get("earned_shards") + "\n+" + summary.ShardsEarned + " ◆";
            _goDoubleAdButton.gameObject.SetActive(canDoubleShards);
        }

        public void FlashDamageVignette()
        {
            _damageFlashAlpha = 0.55f;
        }

        public void ShowFloatingMessage(string msg, Color color)
        {
            for (int i = 0; i < _floatingPool.Count; i++)
            {
                if (!_floatingPool[i].gameObject.activeSelf)
                {
                    Text t = _floatingPool[i];
                    t.text = msg;
                    t.color = color;
                    SetRect(t.rectTransform, new Vector2(0.08f, 0.54f), new Vector2(0.92f, 0.64f), Vector2.zero, Vector2.zero);
                    t.gameObject.SetActive(true);
                    _floatingTimers[i] = 1.15f;
                    return;
                }
            }
        }

        private void Update()
        {
            if (_matchmakingTimer > 0f)
            {
                _matchmakingTimer -= Time.unscaledDeltaTime;
                if (_matchmakingTimer <= 0f)
                {
                    CloseAllModals();
                    _game.StartQuickDuel();
                }
            }

            if (_rainbowSwatchImage != null && _skinsPanel.activeSelf)
            {
                _rainbowSwatchImage.color = Color.HSVToRGB((Time.unscaledTime * 0.7f) % 1.0f, 0.85f, 1.0f);
            }

            if (_tapReticleTimer > 0f)
            {
                _tapReticleTimer -= Time.unscaledDeltaTime;
                Color c = _tapReticle.color;
                c.a = Mathf.Clamp01(_tapReticleTimer / 0.16f) * 0.75f;
                _tapReticle.color = c;
                if (_tapReticleTimer <= 0f) _tapReticle.gameObject.SetActive(false);
            }

            if (_damageFlash != null && _damageFlashAlpha > 0f)
            {
                _damageFlashAlpha = Mathf.Max(0f, _damageFlashAlpha - Time.unscaledDeltaTime * 1.6f);
                _damageFlash.color = new Color(0.95f, 0.12f, 0.16f, _damageFlashAlpha);
            }

            for (int i = 0; i < _floatingPool.Count; i++)
            {
                if (_floatingTimers[i] > 0f)
                {
                    _floatingTimers[i] -= Time.unscaledDeltaTime;
                    Text t = _floatingPool[i];
                    RectTransform rt = t.rectTransform;
                    rt.anchorMin += new Vector2(0f, Time.unscaledDeltaTime * 0.08f);
                    rt.anchorMax += new Vector2(0f, Time.unscaledDeltaTime * 0.08f);
                    Color c = t.color;
                    c.a = Mathf.Clamp01(_floatingTimers[i] * 1.4f);
                    t.color = c;

                    if (_floatingTimers[i] <= 0f)
                    {
                        t.gameObject.SetActive(false);
                    }
                }
            }
        }

        private static float NextStep(float current, float[] steps)
        {
            for (int i = 0; i < steps.Length; i++)
            {
                if (current < steps[i] - 0.02f) return steps[i];
                if (Mathf.Abs(current - steps[i]) <= 0.05f)
                {
                    return steps[(i + 1) % steps.Length];
                }
            }
            return steps[0];
        }

        private GameObject CreatePanel(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            StretchFull(rt);
            return go;
        }

        private GameObject CreateContainer(string name, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            SetRect(rt, aMin, aMax, oMin, oMax);
            return go;
        }

        private GameObject CreateCard(string name, Transform parent, Color bgColor, Color borderColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            AddOutline(go, borderColor, 2f);
            return go;
        }

        private Image CreateImage(string name, Transform parent, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = color;
            return img;
        }

        private Text CreateText(string name, Transform parent, string content, int fontSize, TextAnchor anchor, Color color, FontStyle style)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Text txt = go.AddComponent<Text>();
            txt.font = _font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = anchor;
            txt.color = color;
            txt.fontStyle = style;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        private Button CreateButton(string name, Transform parent, Color bgColor, out Text label, int fontSize, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = bgColor;

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            label = CreateText("Label", go.transform, "", fontSize, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            StretchFull(label.rectTransform);
            return btn;
        }

        private static void AddOutline(GameObject go, Color color, float dist)
        {
            Outline o = go.AddComponent<Outline>();
            o.effectColor = color;
            o.effectDistance = new Vector2(dist, -dist);
        }

        private static void AddShadow(GameObject go, Color color)
        {
            Shadow s = go.AddComponent<Shadow>();
            s.effectColor = color;
            s.effectDistance = new Vector2(3f, -3f);
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetRect(RectTransform rt, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = oMin;
            rt.offsetMax = oMax;
        }
    }
}
