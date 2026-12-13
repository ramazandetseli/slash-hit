using System;
using System.Collections;
using UnityEngine;

namespace ShatterSurge
{
    public interface IRewardedAdProvider
    {
        bool IsReady { get; }
        void Initialize();
        void ShowRewardedAd(string placementId, Action onRewarded, Action onFailedOrSkipped);
    }

    public class SimulatedRewardedAdProvider : IRewardedAdProvider
    {
        private readonly MonoBehaviour _runner;
        private readonly UIManager _ui;
        private readonly ProceduralAudio _audio;
        private bool _showing;

        public bool IsReady { get { return !_showing; } }

        public SimulatedRewardedAdProvider(MonoBehaviour runner, UIManager ui, ProceduralAudio audio)
        {
            _runner = runner;
            _ui = ui;
            _audio = audio;
        }

        public void Initialize()
        {
            // No external SDK initialization needed for built-in test simulation.
        }

        public void ShowRewardedAd(string placementId, Action onRewarded, Action onFailedOrSkipped)
        {
            if (_showing || _runner == null)
            {
                if (onFailedOrSkipped != null) onFailedOrSkipped();
                return;
            }
            _runner.StartCoroutine(SimulateAdRoutine(onRewarded));
        }

        private IEnumerator SimulateAdRoutine(Action onRewarded)
        {
            _showing = true;
            const float duration = 3.0f;
            float remaining = duration;

            if (_ui != null)
            {
                _ui.ShowAdOverlay(true, remaining, duration);
            }

            int lastWhole = 3;
            while (remaining > 0f)
            {
                remaining -= Time.unscaledDeltaTime;
                int whole = Mathf.CeilToInt(Mathf.Max(0f, remaining));
                if (whole != lastWhole && whole > 0)
                {
                    lastWhole = whole;
                    if (_audio != null) _audio.PlayTick(1.1f);
                }

                if (_ui != null)
                {
                    _ui.UpdateAdOverlay(Mathf.Max(0f, remaining), duration);
                }
                yield return null;
            }

            if (_ui != null)
            {
                _ui.ShowAdOverlay(false, 0f, duration);
            }

            _showing = false;
            if (onRewarded != null) onRewarded();
        }
    }

#if UNITY_ADS_ENABLED
    // To enable Unity LevelPlay / Unity Ads:
    // 1. Install com.unity.ads from Package Manager.
    // 2. Add UNITY_ADS_ENABLED to Project Settings -> Scripting Define Symbols.
    public class UnityAdsRewardedProvider : IRewardedAdProvider
    {
        public bool IsReady { get { return UnityEngine.Advertisements.Advertisement.isInitialized; } }
        public void Initialize() { /* Advertisement.Initialize(gameId, testMode); */ }
        public void ShowRewardedAd(string placementId, Action onRewarded, Action onFailedOrSkipped)
        {
            // Hook Advertisement.Show(placementId, listener) here and invoke onRewarded on Completed.
            if (onFailedOrSkipped != null) onFailedOrSkipped();
        }
    }
#endif

#if ADMOB_ENABLED
    // To enable Google Mobile Ads (AdMob):
    // 1. Import GoogleMobileAds Unity package.
    // 2. Add ADMOB_ENABLED to Scripting Define Symbols.
    public class AdMobRewardedProvider : IRewardedAdProvider
    {
        public bool IsReady { get { return false; } }
        public void Initialize() { /* MobileAds.Initialize(...); */ }
        public void ShowRewardedAd(string placementId, Action onRewarded, Action onFailedOrSkipped)
        {
            if (onFailedOrSkipped != null) onFailedOrSkipped();
        }
    }
#endif

    public class AdManager : MonoBehaviour
    {
        private IRewardedAdProvider _provider;

        public void Initialize(UIManager ui, ProceduralAudio audio, IRewardedAdProvider customProvider = null)
        {
            if (customProvider != null)
            {
                _provider = customProvider;
            }
            else
            {
                _provider = new SimulatedRewardedAdProvider(this, ui, audio);
            }
            _provider.Initialize();
        }

        public bool IsRewardedAdReady()
        {
            return _provider != null && _provider.IsReady;
        }

        public void ShowRewardedAd(string placementId, Action onRewarded, Action onFailedOrSkipped)
        {
            if (_provider == null || !_provider.IsReady)
            {
                if (onFailedOrSkipped != null) onFailedOrSkipped();
                return;
            }
            _provider.ShowRewardedAd(placementId, onRewarded, onFailedOrSkipped);
        }
    }
}
