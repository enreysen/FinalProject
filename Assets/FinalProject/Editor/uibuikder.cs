using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class PauseMenuBuilder
{
    // ---- tweak these ----
    static readonly Color PanelTint = new Color(0.30f, 0.16f, 0.07f, 0.97f);
    static readonly Color ButtonTint = new Color(0.35f, 0.17f, 0.06f, 1f);
    static readonly Color Orange = new Color(1f, 0.62f, 0.1f, 1f);
    const float ButtonBorderScale = 0.4f; // sprite PPU 250 -> ~8px borders on canvas

    static Sprite sBtn, sHover, sPress, sHandle, sPanel, sFrame, sFill;

    [MenuItem("Tools/Build Pause Menu")]
    static void Build()
    {
        var old = GameObject.Find("PauseCanvas");
        if (old) Undo.DestroyObjectImmediate(old);

        SetBorder("Panel 1920x1080px", 12);
        SetBorder("Panel Frame 512px", 28);
        sBtn = S("Button Fram 256px");            // (sic) kit typo
        sHover = S("Button Frame Hover 256px");
        sPress = S("Button Frame Press 256px");
        sFill = S("Button Highlighted 256px");
        sHandle = S("Handle Solid 128px");
        sPanel = S("Panel 1920x1080px");
        sFrame = S("Panel Frame 512px");

        // Canvas
        var canvasGo = new GameObject("PauseCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasGo, "Build Pause Menu");
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        if (!Object.FindFirstObjectByType<EventSystem>())
            new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

        // Brightness overlay (always active, below the menu)
        var overlay = Child("BrightnessOverlay", canvasGo.transform);
        Fill(overlay, 0, 0, 0, 0);
        var oi = overlay.AddComponent<Image>();
        oi.color = new Color(0, 0, 0, 0);
        oi.raycastTarget = false;

        // Pause panel root
        var pause = Child("PausePanel", canvasGo.transform);
        Fill(pause, 0, 0, 0, 0);
        var tabs = pause.AddComponent<MenuTabs>();

        var dim = Child("Dim", pause.transform);
        Fill(dim, 0, 0, 0, 0);
        dim.AddComponent<Image>().color = new Color(0, 0, 0, 0.65f);

        var window = Child("Window", pause.transform);
        var wr = window.GetComponent<RectTransform>();
        wr.anchorMin = wr.anchorMax = new Vector2(0.5f, 0.5f);
        wr.sizeDelta = new Vector2(1400, 800);
        var wi = window.AddComponent<Image>();
        wi.sprite = sPanel; wi.type = Image.Type.Sliced; wi.color = PanelTint;

        var title = Label(window.transform, "PAUSED", 72, TextAlignmentOptions.Center, Orange);
        var tr = title.rectTransform;
        tr.anchorMin = tr.anchorMax = tr.pivot = new Vector2(0.5f, 1);
        tr.sizeDelta = new Vector2(800, 100);
        tr.anchoredPosition = new Vector2(0, -30);

        // Tab row
        var tabRow = Child("Tabs", window.transform);
        var trr = tabRow.GetComponent<RectTransform>();
        trr.anchorMin = new Vector2(0, 1); trr.anchorMax = new Vector2(1, 1); trr.pivot = new Vector2(0.5f, 1);
        trr.sizeDelta = new Vector2(-120, 80);
        trr.anchoredPosition = new Vector2(0, -150);
        var h = tabRow.AddComponent<HorizontalLayoutGroup>();
        h.spacing = 20; h.childControlWidth = h.childControlHeight = true;
        h.childForceExpandWidth = h.childForceExpandHeight = true;

        string[] names = { "Game", "Controls", "Settings" };
        var tabBtns = new Button[3];
        for (int i = 0; i < 3; i++) tabBtns[i] = MakeButton(tabRow.transform, names[i].ToUpper(), 0, 80, 36);

        // Content area
        var content = Child("Content", window.transform);
        var cr = content.GetComponent<RectTransform>();
        cr.anchorMin = Vector2.zero; cr.anchorMax = Vector2.one;
        cr.offsetMin = new Vector2(60, 60); cr.offsetMax = new Vector2(-60, -250);

        var gamePanel = Child("GamePanel", content.transform); Fill(gamePanel, 0, 0, 0, 0);
        var controlsPanel = Child("ControlsPanel", content.transform); Fill(controlsPanel, 0, 0, 0, 0);
        var settingsPanel = Child("SettingsPanel", content.transform); Fill(settingsPanel, 0, 0, 0, 0);

        // Game tab
        var v = gamePanel.AddComponent<VerticalLayoutGroup>();
        v.childAlignment = TextAnchor.MiddleCenter; v.spacing = 30;
        v.childControlWidth = v.childControlHeight = true;
        v.childForceExpandWidth = v.childForceExpandHeight = false;
        var resume = MakeButton(gamePanel.transform, "RESUME", 600, 90, 44); resume.name = "ResumeButton";
        var exit = MakeButton(gamePanel.transform, "EXIT GAME", 600, 90, 44); exit.name = "ExitButton";

        // Controls tab (scroll view)
        BuildControls(controlsPanel.transform);

        // Settings tab
        var sv = settingsPanel.AddComponent<VerticalLayoutGroup>();
        sv.childAlignment = TextAnchor.UpperCenter; sv.spacing = 30; sv.padding = new RectOffset(20, 20, 40, 0);
        sv.childControlWidth = sv.childControlHeight = true;
        sv.childForceExpandWidth = true; sv.childForceExpandHeight = false;
        var vol = Row(settingsPanel.transform, "Volume", "VolumeSlider");
        var sens = Row(settingsPanel.transform, "Mouse Sensitivity", "SensitivitySlider");
        var bri = Row(settingsPanel.transform, "Brightness", "BrightnessSlider");

        // Tab wiring
        var panels = new[] { gamePanel, controlsPanel, settingsPanel };
        tabs.panels = panels;
        tabs.tabImages = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            tabs.tabImages[i] = tabBtns[i].GetComponent<Image>();
            UnityEventTools.AddIntPersistentListener(tabBtns[i].onClick, tabs.ShowTab, i);
        }

        // Hook up PauseMenu by matching field names
        var pm = Object.FindFirstObjectByType<PauseMenu>();
        if (!pm) pm = canvasGo.AddComponent<PauseMenu>();
        Link(pm, new Dictionary<string, GameObject>
        {
            {"pausepanel", pause}, {"panel", pause}, {"menupanel", pause}, {"pausemenu", pause}, {"root", pause},
            {"controlspanel", controlsPanel},
            {"resumebutton", resume.gameObject}, {"resume", resume.gameObject},
            {"exitbutton", exit.gameObject}, {"exit", exit.gameObject}, {"quitbutton", exit.gameObject},
            {"volumeslider", vol.gameObject}, {"volume", vol.gameObject},
            {"sensitivityslider", sens.gameObject}, {"sensitivity", sens.gameObject},
            {"brightnessslider", bri.gameObject}, {"brightness", bri.gameObject},
            {"brightnessoverlay", overlay}, {"overlay", overlay},
        });

        pause.SetActive(false);
        EditorSceneManager.MarkSceneDirty(canvasGo.scene);
        Selection.activeGameObject = canvasGo;
        Debug.Log("Pause menu built. PausePanel is disabled; PauseMenu shows it on Esc.");
    }

    // ---------- pieces ----------
    static void BuildControls(Transform parent)
    {
        var res = new DefaultControls.Resources();
        var sc = DefaultControls.CreateScrollView(res);
        sc.name = "ControlsScroll";
        sc.transform.SetParent(parent, false);
        Fill(sc, 0, 0, 0, 0);
        Object.DestroyImmediate(sc.GetComponent<Image>());

        var scroll = sc.GetComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.scrollSensitivity = 30;
        if (scroll.horizontalScrollbar) Object.DestroyImmediate(scroll.horizontalScrollbar.gameObject);
        scroll.horizontalScrollbar = null;

        var vp = scroll.viewport.GetComponent<Image>();
        vp.color = new Color(0, 0, 0, 0.25f);

        var sb = scroll.verticalScrollbar;
        sb.GetComponent<Image>().sprite = sBtn;
        sb.GetComponent<Image>().type = Image.Type.Sliced;
        sb.GetComponent<Image>().pixelsPerUnitMultiplier = ButtonBorderScale;
        sb.GetComponent<Image>().color = new Color(0, 0, 0, 0.5f);
        var hi = sb.handleRect.GetComponent<Image>();
        hi.sprite = sBtn; hi.type = Image.Type.Sliced; hi.pixelsPerUnitMultiplier = ButtonBorderScale; hi.color = Orange;

        var c = scroll.content;
        var vlg = c.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(30, 30, 20, 20);
        vlg.childControlWidth = vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
        c.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var t = Label(c, ControlsText, 36, TextAlignmentOptions.TopLeft, Color.white);
        t.textWrappingMode = TextWrappingModes.Normal;
        t.lineSpacing = 20;
    }

    const string ControlsText =
        "<color=#FFA01A>WASD</color>   Move\n" +
        "<color=#FFA01A>Mouse</color>   Look\n" +
        "<color=#FFA01A>Space</color>   Jump\n" +
        "<color=#FFA01A>Shift</color>   Sprint (shrinks you)\n" +
        "<color=#FFA01A>Left Click</color>   Headbutt\n" +
        "<color=#FFA01A>Left Ctrl</color>   Dash\n" +
        "<color=#FFA01A>Q</color>   Stomp\n" +
        "<color=#FFA01A>Hold F</color>   Aim food shot\n" +
        "<color=#FFA01A>Right Click</color>   Fire food\n" +
        "<color=#FFA01A>E</color>   Interact / continue dialogue\n" +
        "<color=#FFA01A>Esc</color>   Pause";

    static Slider Row(Transform parent, string label, string sliderName)
    {
        var row = Child(label + "Row", parent);
        var hl = row.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 40; hl.childAlignment = TextAnchor.MiddleLeft;
        hl.childControlWidth = hl.childControlHeight = true;
        hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
        row.AddComponent<LayoutElement>().preferredHeight = 70;

        var l = Label(row.transform, label, 40, TextAlignmentOptions.MidlineLeft, Color.white);
        l.gameObject.AddComponent<LayoutElement>().preferredWidth = 450;

        var res = new DefaultControls.Resources();
        var go = DefaultControls.CreateSlider(res);
        go.name = sliderName;
        go.transform.SetParent(row.transform, false);
        var le = go.AddComponent<LayoutElement>();
        le.flexibleWidth = 1; le.preferredHeight = 50;

        var s = go.GetComponent<Slider>();
        s.minValue = 0; s.maxValue = 1; s.value = 1;

        var bg = go.transform.Find("Background").GetComponent<Image>();
        bg.sprite = sBtn; bg.type = Image.Type.Sliced; bg.pixelsPerUnitMultiplier = ButtonBorderScale;
        bg.color = new Color(0, 0, 0, 0.6f);

        var fill = s.fillRect.GetComponent<Image>();
        fill.sprite = sFill; fill.type = Image.Type.Simple; fill.color = Orange;

        var knob = s.handleRect.GetComponent<Image>();
        knob.sprite = sHandle; knob.type = Image.Type.Simple; knob.preserveAspect = true; knob.color = Orange;
        s.handleRect.sizeDelta = new Vector2(50, 0);
        return s;
    }

    static Button MakeButton(Transform parent, string text, float w, float h, float fontSize)
    {
        var go = Child(text + "Button", parent);
        var img = go.AddComponent<Image>();
        img.sprite = sBtn; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = ButtonBorderScale;
        img.color = ButtonTint;
        var b = go.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.SpriteSwap;
        b.spriteState = new SpriteState { highlightedSprite = sHover, selectedSprite = sHover, pressedSprite = sPress };
        var le = go.AddComponent<LayoutElement>();
        if (w > 0) le.preferredWidth = w;
        le.preferredHeight = h;

        var t = Label(go.transform, text, fontSize, TextAlignmentOptions.Center, Color.white);
        Fill(t.gameObject, 0, 0, 0, 0);
        t.raycastTarget = false;
        return b;
    }

    static TextMeshProUGUI Label(Transform parent, string text, float size, TextAlignmentOptions align, Color col)
    {
        var go = Child("Text", parent);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.alignment = align; t.color = col;
        return t;
    }

    // ---------- helpers ----------
    static GameObject Child(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    static void Fill(GameObject go, float l, float t, float r, float b)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
    }

    static string PathOf(string name)
    {
        foreach (var g in AssetDatabase.FindAssets(name + " t:Sprite"))
        {
            var p = AssetDatabase.GUIDToAssetPath(g);
            if (System.IO.Path.GetFileNameWithoutExtension(p) == name) return p;
        }
        return null;
    }

    static Sprite S(string name)
    {
        var p = PathOf(name);
        if (p == null) { Debug.LogError("Sprite not found: " + name); return null; }
        return AssetDatabase.LoadAssetAtPath<Sprite>(p);
    }

    static void SetBorder(string name, float b)
    {
        var p = PathOf(name);
        if (p == null) return;
        var imp = (TextureImporter)AssetImporter.GetAtPath(p);
        if (imp.spriteBorder == Vector4.zero)
        {
            imp.spriteBorder = new Vector4(b, b, b, b);
            imp.SaveAndReimport();
        }
    }

    static void Link(Component target, Dictionary<string, GameObject> map)
    {
        var so = new SerializedObject(target);
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        foreach (var f in target.GetType().GetFields(flags))
        {
            var prop = so.FindProperty(f.Name);
            if (prop == null || prop.propertyType != SerializedPropertyType.ObjectReference) continue;
            if (prop.objectReferenceValue != null) continue;
            if (!map.TryGetValue(f.Name.ToLower(), out var go)) { Debug.LogWarning("PauseMenu field NOT linked: " + f.Name); continue; }
            Object val = f.FieldType == typeof(GameObject) ? go : go.GetComponent(f.FieldType);
            if (val == null) { Debug.LogWarning("Type mismatch for " + f.Name); continue; }
            prop.objectReferenceValue = val;
            Debug.Log("Linked PauseMenu." + f.Name);
        }
        so.ApplyModifiedProperties();
    }
}