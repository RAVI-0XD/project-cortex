using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Cortex.Space
{
    /// <summary>
    /// Replicates the MNML Speed Gauge in the bottom-left corner (0-120-240 arc,
    /// blue gradient sweep + thin white needle, red 90 badge, D1-D5 gear, green km bar)
    /// plus custom sci-fi markers for the 2 nearest space stations.
    /// </summary>
    public class SpaceHudUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SpaceshipController shipController;
        [SerializeField] private Transform stationsRoot;
        [SerializeField] private SpaceSectorSkyboxController sectorController;

        [Header("Scale Conversion")]
        [SerializeField] private float unitsToKm = 0.01f;
        [SerializeField] private float maxDisplaySpeed = 240f;
        [SerializeField] private float shipMaxUnitsPerSec = 95f;

        private struct StationEntry
        {
            public Transform transform;
            public string displayName;
            public Sprite icon;
            public Color color;
        }

        private class MarkerWidget
        {
            public RectTransform root;
            public Image iconImage;
            public Image ringImage;
            public Text labelText;
            public Text distText;
        }

        private readonly List<StationEntry> _stations = new List<StationEntry>();
        private readonly MarkerWidget[] _markers = new MarkerWidget[2];

        private Text _speedValueText;
        private Text _gearText;
        private Text _rangeText;
        private Image _blueSweepFill;
        private RectTransform _needlePivot;
        private RectTransform _canvasRect;
        private Camera _cam;
        private float _displaySpeed;

        private static readonly Color CyanAccent = new Color(0.25f, 0.90f, 1.0f, 1f);
        private static readonly Color BoostAccent = new Color(1.0f, 0.52f, 0.14f, 1f);
        private static readonly Color DangerRed = new Color(0.92f, 0.20f, 0.18f, 1f);
        private static readonly Color GoldAccent = new Color(1.0f, 0.82f, 0.25f, 1f);
        private static readonly Color MnmlBlue = new Color(0.24f, 0.48f, 0.98f, 0.92f);
        private static readonly Color MnmlGreen = new Color(0.45f, 0.88f, 0.24f, 1f);

        private void Start()
        {
            if (shipController == null)
            {
                var shipObj = GameObject.Find("PlayerShip");
                if (shipObj != null) shipController = shipObj.GetComponent<SpaceshipController>();
            }
            if (stationsRoot == null)
            {
                var stObj = GameObject.Find("SpaceStations");
                if (stObj != null) stationsRoot = stObj.transform;
            }
            if (sectorController == null)
            {
                sectorController = FindFirstObjectByType<SpaceSectorSkyboxController>();
            }

            _cam = Camera.main;
            PopulateStations();
            BuildHudCanvas();
        }

        private void PopulateStations()
        {
            _stations.Clear();
            if (stationsRoot == null) return;

            var presets = new (string name, int iconType, Color color)[]
            {
                ("SKULL HAVEN",    0, DangerRed),
                ("IRON ARMORY",    1, BoostAccent),
                ("AETHER-09",      2, CyanAccent),
                ("VANGUARD HUB",   3, GoldAccent),
                ("HELIOS RELAY",   4, CyanAccent),
                ("BLACKOUT PORT",  0, DangerRed),
                ("GUNRUNNER-4",    1, BoostAccent),
                ("ZENITH CITADEL", 5, CyanAccent),
                ("NOVA OUTPOST",   2, GoldAccent),
                ("ECLIPSE GATE",   3, CyanAccent)
            };

            Sprite[] icons = new Sprite[6];
            for (int k = 0; k < 6; k++) icons[k] = CreateStationIconSprite(k);

            for (int i = 0; i < stationsRoot.childCount; i++)
            {
                var p = presets[i % presets.Length];
                _stations.Add(new StationEntry
                {
                    transform = stationsRoot.GetChild(i),
                    displayName = p.name,
                    icon = icons[p.iconType],
                    color = p.color
                });
            }
        }

        private void BuildHudCanvas()
        {
            GameObject canvasGo = new GameObject("SpaceHUDCanvas");
            canvasGo.transform.SetParent(transform, false);

            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            _canvasRect = canvasGo.GetComponent<RectTransform>();

            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Segoe UI", 16);

            // --- Bottom-Left MNML Circular Speed Gauge ---
            GameObject dialGo = CreateUIObject("SpeedometerDial", _canvasRect);
            RectTransform dialRt = dialGo.GetComponent<RectTransform>();
            dialRt.anchorMin = new Vector2(0f, 0f);
            dialRt.anchorMax = new Vector2(0f, 0f);
            dialRt.pivot = new Vector2(0f, 0f);
            dialRt.anchoredPosition = new Vector2(38f, 36f);
            dialRt.sizeDelta = new Vector2(240f, 240f);

            // Subtle dark circle backdrop for readability over bright nebulae
            Image bgImg = dialGo.AddComponent<Image>();
            bgImg.sprite = CreateRingSprite(128, 0f, 0.98f);
            bgImg.color = new Color(0.08f, 0.09f, 0.11f, 0.55f);

            // Wide Blue Sweep Arc (filled radially from bottom-left -135 deg)
            GameObject sweepGo = CreateUIObject("BlueSweepArc", dialRt);
            RectTransform sweepRt = sweepGo.GetComponent<RectTransform>();
            sweepRt.anchorMin = Vector2.zero;
            sweepRt.anchorMax = Vector2.one;
            sweepRt.sizeDelta = Vector2.zero;
            _blueSweepFill = sweepGo.AddComponent<Image>();
            _blueSweepFill.sprite = CreateBlueBandSprite(256, 0.72f, 0.92f);
            _blueSweepFill.type = Image.Type.Filled;
            _blueSweepFill.fillMethod = Image.FillMethod.Radial360;
            _blueSweepFill.fillOrigin = (int)Image.Origin360.Bottom;
            _blueSweepFill.fillClockwise = true;
            _blueSweepFill.fillAmount = 0f;
            _blueSweepFill.color = MnmlBlue;
            sweepRt.localRotation = Quaternion.Euler(0f, 0f, -45f);

            // Crisp Outer White Arc + Inner Grey Track + Red Zone + Top Tick
            GameObject frameGo = CreateUIObject("GaugeFrame", dialRt);
            RectTransform frameRt = frameGo.GetComponent<RectTransform>();
            frameRt.anchorMin = Vector2.zero;
            frameRt.anchorMax = Vector2.one;
            frameRt.sizeDelta = Vector2.zero;
            Image frameImg = frameGo.AddComponent<Image>();
            frameImg.sprite = CreateMnmlFrameSprite(512);
            frameImg.color = Color.white;

            // Thin White Needle Line
            GameObject needlePivotGo = CreateUIObject("NeedlePivot", dialRt);
            _needlePivot = needlePivotGo.GetComponent<RectTransform>();
            _needlePivot.anchorMin = new Vector2(0.5f, 0.5f);
            _needlePivot.anchorMax = new Vector2(0.5f, 0.5f);
            _needlePivot.sizeDelta = Vector2.zero;

            GameObject needleGo = CreateUIObject("NeedleLine", _needlePivot);
            RectTransform needleRt = needleGo.GetComponent<RectTransform>();
            needleRt.anchorMin = new Vector2(0.5f, 0.5f);
            needleRt.anchorMax = new Vector2(0.5f, 0.5f);
            needleRt.anchoredPosition = new Vector2(0f, 94f);
            needleRt.sizeDelta = new Vector2(2f, 34f);
            needleGo.AddComponent<Image>().color = Color.white;

            // Scale Labels: 0, 120, 240
            Text lbl0 = CreateText("Label_0", dialRt, uiFont, 11, TextAnchor.MiddleCenter, new Color(0.85f, 0.87f, 0.90f, 0.9f));
            lbl0.rectTransform.anchoredPosition = new Vector2(-68f, -68f);
            lbl0.rectTransform.sizeDelta = new Vector2(30f, 18f);
            lbl0.text = "0";

            Text lbl120 = CreateText("Label_120", dialRt, uiFont, 11, TextAnchor.MiddleCenter, new Color(0.85f, 0.87f, 0.90f, 0.9f));
            lbl120.rectTransform.anchoredPosition = new Vector2(0f, 94f);
            lbl120.rectTransform.sizeDelta = new Vector2(40f, 18f);
            lbl120.text = "120";

            Text lbl240 = CreateText("Label_240", dialRt, uiFont, 11, TextAnchor.MiddleCenter, DangerRed);
            lbl240.rectTransform.anchoredPosition = new Vector2(68f, -68f);
            lbl240.rectTransform.sizeDelta = new Vector2(36f, 18f);
            lbl240.text = "240";

            // Red Circle "90" Badge (left of speed number)
            GameObject badgeGo = CreateUIObject("LimitBadge90", dialRt);
            RectTransform badgeRt = badgeGo.GetComponent<RectTransform>();
            badgeRt.anchoredPosition = new Vector2(-74f, 4f);
            badgeRt.sizeDelta = new Vector2(24f, 24f);
            Image badgeImg = badgeGo.AddComponent<Image>();
            badgeImg.sprite = CreateRingSprite(64, 0.80f, 0.96f);
            badgeImg.color = DangerRed;

            Text badgeTxt = CreateText("Limit90Text", badgeRt, uiFont, 10, TextAnchor.MiddleCenter, DangerRed);
            badgeTxt.fontStyle = FontStyle.Bold;
            badgeTxt.rectTransform.sizeDelta = new Vector2(24f, 24f);
            badgeTxt.text = "90";

            // Center Bold Speed Number
            _speedValueText = CreateText("SpeedValue", dialRt, uiFont, 50, TextAnchor.MiddleCenter, Color.white);
            _speedValueText.fontStyle = FontStyle.BoldAndItalic;
            _speedValueText.rectTransform.anchoredPosition = new Vector2(-2f, 6f);
            _speedValueText.rectTransform.sizeDelta = new Vector2(140f, 60f);
            _speedValueText.text = "0";

            // "KM/S" Sub-label
            Text unitText = CreateText("SpeedUnit", dialRt, uiFont, 10, TextAnchor.MiddleCenter, new Color(0.65f, 0.68f, 0.72f, 0.9f));
            unitText.rectTransform.anchoredPosition = new Vector2(0f, -28f);
            unitText.rectTransform.sizeDelta = new Vector2(80f, 18f);
            unitText.text = "KM/S";

            // Gear / Mode Label (D1 - D5) right of speed number
            _gearText = CreateText("GearText", dialRt, uiFont, 14, TextAnchor.MiddleCenter, Color.white);
            _gearText.fontStyle = FontStyle.Bold;
            _gearText.rectTransform.anchoredPosition = new Vector2(74f, 4f);
            _gearText.rectTransform.sizeDelta = new Vector2(40f, 24f);
            _gearText.text = "D1";

            // Bottom Green Range Bar + "574 km"
            GameObject barBg = CreateUIObject("RangeBarBg", dialRt);
            RectTransform barBgRt = barBg.GetComponent<RectTransform>();
            barBgRt.anchoredPosition = new Vector2(4f, -104f);
            barBgRt.sizeDelta = new Vector2(88f, 3f);
            barBg.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.16f);

            GameObject barFill = CreateUIObject("RangeBarFill", barBgRt);
            RectTransform barFillRt = barFill.GetComponent<RectTransform>();
            barFillRt.anchorMin = new Vector2(0f, 0f);
            barFillRt.anchorMax = new Vector2(0.78f, 1f);
            barFillRt.sizeDelta = Vector2.zero;
            barFill.AddComponent<Image>().color = MnmlGreen;

            _rangeText = CreateText("RangeText", dialRt, uiFont, 9, TextAnchor.MiddleCenter, MnmlGreen);
            _rangeText.rectTransform.anchoredPosition = new Vector2(4f, -94f);
            _rangeText.rectTransform.sizeDelta = new Vector2(80f, 14f);
            _rangeText.text = "574 km";

            // --- Nearest 2 Station Markers ---
            for (int i = 0; i < 2; i++)
            {
                _markers[i] = CreateStationMarker($"StationMarker_{i}", _canvasRect, uiFont);
            }
        }

        private MarkerWidget CreateStationMarker(string name, RectTransform parent, Font font)
        {
            GameObject rootGo = CreateUIObject(name, parent);
            RectTransform rt = rootGo.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(160f, 64f);

            GameObject ringGo = CreateUIObject("IconRing", rt);
            RectTransform ringRt = ringGo.GetComponent<RectTransform>();
            ringRt.anchoredPosition = new Vector2(0f, 12f);
            ringRt.sizeDelta = new Vector2(36f, 36f);
            Image ringImg = ringGo.AddComponent<Image>();
            ringImg.sprite = CreateRingSprite(64, 0.78f, 0.96f);
            ringImg.color = CyanAccent;

            GameObject iconGo = CreateUIObject("Icon", rt);
            RectTransform iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchoredPosition = new Vector2(0f, 12f);
            iconRt.sizeDelta = new Vector2(22f, 22f);
            Image iconImg = iconGo.AddComponent<Image>();

            Text lbl = CreateText("Name", rt, font, 12, TextAnchor.UpperCenter, Color.white);
            lbl.fontStyle = FontStyle.Bold;
            lbl.rectTransform.anchoredPosition = new Vector2(0f, -13f);
            lbl.rectTransform.sizeDelta = new Vector2(160f, 18f);

            Text dst = CreateText("Distance", rt, font, 11, TextAnchor.UpperCenter, CyanAccent);
            dst.rectTransform.anchoredPosition = new Vector2(0f, -28f);
            dst.rectTransform.sizeDelta = new Vector2(160f, 16f);

            return new MarkerWidget
            {
                root = rt,
                iconImage = iconImg,
                ringImage = ringImg,
                labelText = lbl,
                distText = dst
            };
        }

        private void LateUpdate()
        {
            if (_cam == null) _cam = Camera.main;
            UpdateSpeedometer();
            UpdateNearestStationMarkers();
        }

        private void UpdateSpeedometer()
        {
            if (shipController == null || _speedValueText == null) return;

            float norm = Mathf.Clamp01(shipController.CurrentSpeed / Mathf.Max(1f, shipMaxUnitsPerSec));
            float targetDisplay = norm * maxDisplaySpeed;
            _displaySpeed = Mathf.Lerp(_displaySpeed, targetDisplay, 1f - Mathf.Exp(-14f * Time.deltaTime));

            _speedValueText.text = Mathf.RoundToInt(_displaySpeed).ToString();

            bool boosting = shipController.IsBoosting;
            if (boosting) _gearText.text = "D5";
            else if (_displaySpeed > 150f) _gearText.text = "D4";
            else if (_displaySpeed > 80f) _gearText.text = "D3";
            else if (_displaySpeed > 25f) _gearText.text = "D2";
            else _gearText.text = "D1";

            float fillNorm = Mathf.Clamp01(_displaySpeed / maxDisplaySpeed);
            // 270-degree sweep = 0.75 of 360
            _blueSweepFill.fillAmount = fillNorm * 0.75f;
            _blueSweepFill.color = boosting ? new Color(0.28f, 0.56f, 1.0f, 0.98f) : MnmlBlue;

            if (_needlePivot != null)
            {
                float angle = Mathf.Lerp(135f, -135f, fillNorm);
                _needlePivot.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        private void UpdateNearestStationMarkers()
        {
            if (shipController == null || _cam == null || _stations.Count == 0) return;

            Vector3 shipPos = shipController.transform.position;
            int firstIdx = -1, secondIdx = -1;
            float firstDist = float.MaxValue, secondDist = float.MaxValue;

            for (int i = 0; i < _stations.Count; i++)
            {
                if (_stations[i].transform == null) continue;
                float d = (shipPos - _stations[i].transform.position).sqrMagnitude;
                if (d < firstDist)
                {
                    secondDist = firstDist;
                    secondIdx = firstIdx;
                    firstDist = d;
                    firstIdx = i;
                }
                else if (d < secondDist)
                {
                    secondDist = d;
                    secondIdx = i;
                }
            }

            int[] nearest = { firstIdx, secondIdx };
            for (int m = 0; m < 2; m++)
            {
                int idx = nearest[m];
                MarkerWidget widget = _markers[m];
                if (widget == null) continue;

                if (idx < 0)
                {
                    widget.root.gameObject.SetActive(false);
                    continue;
                }

                widget.root.gameObject.SetActive(true);
                StationEntry st = _stations[idx];
                float distKm = Vector3.Distance(shipPos, st.transform.position) * unitsToKm;

                widget.iconImage.sprite = st.icon;
                widget.iconImage.color = st.color;
                widget.ringImage.color = st.color;
                widget.labelText.text = st.displayName;
                widget.distText.text = $"{distKm:0.0} km";
                widget.distText.color = st.color;

                Vector3 screenPos = _cam.WorldToScreenPoint(st.transform.position);
                if (screenPos.z < 0f)
                {
                    screenPos.x = Screen.width - screenPos.x;
                    screenPos.y = Screen.height - screenPos.y;
                }

                screenPos.x = Mathf.Clamp(screenPos.x, 75f, Screen.width - 75f);
                screenPos.y = Mathf.Clamp(screenPos.y, 55f, Screen.height - 55f);

                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _canvasRect,
                    new Vector2(screenPos.x, screenPos.y),
                    null,
                    out Vector2 localPoint
                );
                widget.root.anchoredPosition = localPoint;
            }
        }

        private static Sprite CreateMnmlFrameSprite(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);

                    // Angle in degrees where 0 is right, 90 is top, -90 is bottom
                    float deg = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                    // Open gap at the bottom between -135 and -45
                    bool inGap = deg > -135f && deg < -45f;

                    Color col = new Color(0, 0, 0, 0);
                    if (!inGap)
                    {
                        // Crisp white outer ring
                        float outerLine = Mathf.Clamp01(1f - Mathf.Abs(r - 0.945f) * 140f);
                        // Subtle dark-grey inner track ring
                        float innerTrack = Mathf.Clamp01(1f - Mathf.Abs(r - 0.895f) * 140f);
                        // Red warning arc in the last 32 degrees (-13 to -45)
                        bool inRedZone = deg <= -13f && deg >= -45f;

                        if (outerLine > 0.01f)
                        {
                            col = new Color(0.95f, 0.96f, 0.98f, outerLine);
                        }
                        if (innerTrack > 0.01f)
                        {
                            Color trackCol = inRedZone
                                ? new Color(0.92f, 0.20f, 0.18f, innerTrack * 0.95f)
                                : new Color(0.35f, 0.38f, 0.44f, innerTrack * 0.55f);
                            col = Color.Lerp(col, trackCol, trackCol.a);
                        }

                        // Small top center tick at 120 (90 deg)
                        if (Mathf.Abs(deg - 90f) < 0.75f && r >= 0.89f && r <= 0.945f)
                        {
                            col = Color.white;
                        }
                    }

                    tex.SetPixel(x, y, col);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private static Sprite CreateBlueBandSprite(int size, float innerR, float outerR)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float r = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half)) / half;
                    float band = Mathf.Clamp01((r - innerR) / (outerR - innerR));
                    float outerMask = Mathf.Clamp01((outerR - r) * 35f);
                    float innerMask = Mathf.Clamp01((r - innerR) * 8f);
                    // Fade softly from inner edge to outer edge like the reference glow
                    float alpha = outerMask * innerMask * Mathf.Pow(band, 0.65f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private static Sprite CreateRingSprite(int size, float innerR, float outerR)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float r = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half)) / half;
                    float outerAlpha = Mathf.Clamp01((outerR - r) * 28f);
                    float innerAlpha = innerR <= 0.001f ? 1f : Mathf.Clamp01((r - innerR) * 28f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, outerAlpha * innerAlpha));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private static Sprite CreateStationIconSprite(int type)
        {
            string[] grid;
            switch (type)
            {
                case 0: // Skull
                    grid = new[] {
                        "....########....",
                        "..############..",
                        ".##############.",
                        ".##############.",
                        ".###..####..###.",
                        ".##....##....##.",
                        ".##....##....##.",
                        ".#####.##.#####.",
                        "..#####..#####..",
                        "...##########...",
                        "...#.#.#.#.#....",
                        "...#########....",
                        "....#######.....",
                        "................",
                        "................",
                        "................"
                    };
                    break;
                case 1: // Gun / Blaster
                    grid = new[] {
                        "................",
                        "................",
                        "................",
                        "..############..",
                        ".##############.",
                        ".#############..",
                        ".######.........",
                        ".#####..........",
                        ".####...........",
                        ".####...........",
                        ".###............",
                        ".###............",
                        "................",
                        "................",
                        "................",
                        "................"
                    };
                    break;
                case 2: // Star
                    grid = new[] {
                        ".......##.......",
                        ".......##.......",
                        "......####......",
                        "......####......",
                        ".##############.",
                        "..############..",
                        "...##########...",
                        "....########....",
                        "....########....",
                        "...####..####...",
                        "..###......###..",
                        ".##..........##.",
                        "................",
                        "................",
                        "................",
                        "................"
                    };
                    break;
                case 3: // Shield
                    grid = new[] {
                        "..############..",
                        ".##############.",
                        ".##############.",
                        ".######..######.",
                        ".#####....#####.",
                        ".######..######.",
                        "..############..",
                        "..############..",
                        "...##########...",
                        "....########....",
                        ".....######.....",
                        "......####......",
                        ".......##.......",
                        "................",
                        "................",
                        "................"
                    };
                    break;
                case 4: // Lightning Bolt
                    grid = new[] {
                        "........#####...",
                        ".......#####....",
                        "......#####.....",
                        ".....#####......",
                        "....##########..",
                        "...##########...",
                        "......#####.....",
                        ".....#####......",
                        "....#####.......",
                        "...####.........",
                        "..###...........",
                        ".##.............",
                        "................",
                        "................",
                        "................",
                        "................"
                    };
                    break;
                default: // Crosshair
                    grid = new[] {
                        ".......##.......",
                        ".....######.....",
                        "...###.##.###...",
                        "..##........##..",
                        "..#..........#..",
                        ".#.....##.....#.",
                        ".#....####....#.",
                        "###...####...###",
                        ".#.....##.....#.",
                        ".#............#.",
                        "..#..........#..",
                        "..##........##..",
                        "...###.##.###...",
                        ".....######.....",
                        ".......##.......",
                        "................"
                    };
                    break;
            }

            const int size = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = new Color(0, 0, 0, 0);
            for (int y = 0; y < size; y++)
            {
                string row = grid[size - 1 - y];
                for (int x = 0; x < size; x++)
                {
                    tex.SetPixel(x, y, row[x] == '#' ? Color.white : clear);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private static GameObject CreateUIObject(string name, RectTransform parent)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            return go;
        }

        private static Text CreateText(string name, RectTransform parent, Font font, int fontSize, TextAnchor align, Color color)
        {
            GameObject go = CreateUIObject(name, parent);
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }
    }
}
