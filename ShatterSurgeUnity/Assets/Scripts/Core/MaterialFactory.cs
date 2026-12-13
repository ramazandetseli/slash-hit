using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShatterSurge
{
    public static class MaterialFactory
    {
        private static Shader _cachedLitShader;
        private static Shader _cachedUnlitShader;
        private static Font _cachedFont;
        private static readonly Dictionary<string, Material> _cache = new Dictionary<string, Material>();

        public static void ClearCache()
        {
            _cache.Clear();
            _cachedLitShader = null;
            _cachedUnlitShader = null;
        }

        public static Font GetDefaultFont()
        {
            if (_cachedFont != null) return _cachedFont;

            _cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_cachedFont == null)
            {
                _cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            if (_cachedFont == null)
            {
                _cachedFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
            }
            return _cachedFont;
        }

        public static Shader GetLitShader()
        {
            if (_cachedLitShader != null) return _cachedLitShader;

            string[] candidates = new string[]
            {
                "Universal Render Pipeline/Lit",
                "Standard",
                "Mobile/Diffuse",
                "Sprites/Default"
            };

            for (int i = 0; i < candidates.Length; i++)
            {
                Shader s = Shader.Find(candidates[i]);
                if (s != null)
                {
                    _cachedLitShader = s;
                    return s;
                }
            }
            return Shader.Find("Hidden/InternalErrorShader");
        }

        public static Shader GetUnlitShader()
        {
            if (_cachedUnlitShader != null) return _cachedUnlitShader;

            string[] candidates = new string[]
            {
                "Universal Render Pipeline/Unlit",
                "Unlit/Color",
                "Sprites/Default",
                "Standard"
            };

            for (int i = 0; i < candidates.Length; i++)
            {
                Shader s = Shader.Find(candidates[i]);
                if (s != null)
                {
                    _cachedUnlitShader = s;
                    return s;
                }
            }
            return GetLitShader();
        }

        public static Material CreateOpaque(string key, Color color, float metallic, float smoothness, Color emission)
        {
            if (!string.IsNullOrEmpty(key) && _cache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            Material mat = new Material(GetLitShader());
            ConfigureOpaque(mat, color, metallic, smoothness, emission);

            if (!string.IsNullOrEmpty(key))
            {
                _cache[key] = mat;
            }
            return mat;
        }

        public static Material CreateTransparent(string key, Color color, float smoothness, Color emission)
        {
            if (!string.IsNullOrEmpty(key) && _cache.TryGetValue(key, out Material cached) && cached != null)
            {
                return cached;
            }

            Material mat = new Material(GetLitShader());
            ConfigureTransparent(mat, color, smoothness, emission);

            if (!string.IsNullOrEmpty(key))
            {
                _cache[key] = mat;
            }
            return mat;
        }

        public static Material CreateTrailMaterial(Color color)
        {
            Material mat = new Material(GetUnlitShader());
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            return mat;
        }

        public static void ConfigureOpaque(Material mat, Color color, float metallic, float smoothness, Color emission)
        {
            if (mat == null) return;
            SetBaseColor(mat, color);

            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 0f);
            if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 0f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);

            ApplyEmission(mat, emission);

            mat.SetOverrideTag("RenderType", "Opaque");
            mat.SetInt("_SrcBlend", (int)BlendMode.One);
            mat.SetInt("_DstBlend", (int)BlendMode.Zero);
            mat.SetInt("_ZWrite", 1);
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Geometry;
        }

        public static void ConfigureTransparent(Material mat, Color color, float smoothness, Color emission)
        {
            if (mat == null) return;
            SetBaseColor(mat, color);

            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
            if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 3f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.1f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);

            ApplyEmission(mat, emission);

            mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent;
        }

        public static void SetBaseColor(Material mat, Color color)
        {
            if (mat == null) return;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        }

        public static void ApplyEmission(Material mat, Color emission)
        {
            if (mat == null) return;
            bool hasEmission = emission.maxColorComponent > 0.01f;
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.SetColor("_EmissionColor", emission);
                if (hasEmission)
                {
                    mat.EnableKeyword("_EMISSION");
                }
                else
                {
                    mat.DisableKeyword("_EMISSION");
                }
            }
        }
    }
}
