using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DuneGame : MonoBehaviour
{
    private const int MapWidth = 12;
    private const int MapHeight = 8;
    private const float CellX = 0.92f;
    private const float CellY = 0.62f;

    private readonly List<Unit> units = new List<Unit>();
    private readonly List<GameObject> spicePatches = new List<GameObject>();
    private Unit selected;
    private int credits = 500;
    private int spice = 0;
    private Text hudText;
    private Camera gameCamera;
    private Sprite diamondSprite;
    private Sprite circleSprite;

    private sealed class Unit
    {
        public GameObject root;
        public Vector3 destination;
        public bool moving;
    }

    private void Start()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        gameCamera = Camera.main;
        if (gameCamera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            gameCamera = cameraObject.AddComponent<Camera>();
        }
        gameCamera.orthographic = true;
        gameCamera.transform.position = new Vector3(0f, 0f, -10f);
        gameCamera.backgroundColor = new Color(0.10f, 0.075f, 0.045f);
        gameCamera.clearFlags = CameraClearFlags.SolidColor;

        diamondSprite = MakeDiamondSprite();
        circleSprite = MakeCircleSprite();
        BuildMap();
        CreateUnit(new Vector2Int(2, 2), new Color(0.22f, 0.72f, 0.82f), "Harvester");
        CreateUnit(new Vector2Int(3, 2), new Color(0.78f, 0.84f, 0.88f), "Light Tank");
        selected = units[0];
        UpdateSelection();
        FitCamera();
        BuildHud();
        RefreshHud();
    }

    private void Update()
    {
        foreach (Unit unit in units)
        {
            if (unit.moving && unit.root != null)
            {
                unit.root.transform.position = Vector3.MoveTowards(
                    unit.root.transform.position, unit.destination, Time.deltaTime * 2.8f);
                if (Vector3.Distance(unit.root.transform.position, unit.destination) < 0.025f)
                    unit.moving = false;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;
            Vector3 point = gameCamera.ScreenToWorldPoint(Input.mousePosition);
            HandleMapTap(point);
        }
    }

    private void BuildMap()
    {
        for (int y = 0; y < MapHeight; y++)
        {
            for (int x = 0; x < MapWidth; x++)
            {
                Vector3 p = GridToWorld(new Vector2Int(x, y));
                GameObject tile = new GameObject("Sand tile " + x + "-" + y);
                tile.transform.position = p;
                SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = diamondSprite;
                float variation = ((x * 17 + y * 31) % 7) * 0.012f;
                sr.color = new Color(0.67f + variation, 0.43f + variation, 0.22f + variation);
                sr.sortingOrder = 0;

                if ((x * 7 + y * 11) % 19 == 0 && x > 3 && y > 1)
                {
                    GameObject patch = new GameObject("Spice field");
                    patch.transform.position = p + new Vector3(0f, 0f, -0.1f);
                    patch.transform.localScale = new Vector3(0.52f, 0.52f, 1f);
                    SpriteRenderer ps = patch.AddComponent<SpriteRenderer>();
                    ps.sprite = circleSprite;
                    ps.color = new Color(1f, 0.48f, 0.08f, 0.88f);
                    ps.sortingOrder = 2;
                    spicePatches.Add(patch);
                }
            }
        }

        GameObject baseMarker = new GameObject("Command post");
        baseMarker.transform.position = GridToWorld(new Vector2Int(1, 1)) + new Vector3(0f, 0f, -0.2f);
        baseMarker.transform.localScale = new Vector3(0.72f, 0.72f, 1f);
        SpriteRenderer baseRenderer = baseMarker.AddComponent<SpriteRenderer>();
        baseRenderer.sprite = diamondSprite;
        baseRenderer.color = new Color(0.25f, 0.18f, 0.13f);
        baseRenderer.sortingOrder = 1;
    }

    private void CreateUnit(Vector2Int cell, Color color, string label)
    {
        GameObject go = new GameObject(label);
        go.transform.position = GridToWorld(cell) + new Vector3(0f, 0.08f, -0.3f);
        go.transform.localScale = new Vector3(0.34f, 0.34f, 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = circleSprite;
        sr.color = color;
        sr.sortingOrder = 5;
        Unit unit = new Unit { root = go, destination = go.transform.position };
        units.Add(unit);
    }

    private void HandleMapTap(Vector3 world)
    {
        Unit tapped = null;
        float best = 0.55f;
        foreach (Unit unit in units)
        {
            float distance = Vector2.Distance(world, unit.root.transform.position);
            if (distance < best)
            {
                best = distance;
                tapped = unit;
            }
        }

        if (tapped != null)
        {
            selected = tapped;
            UpdateSelection();
            return;
        }

        if (selected == null) return;
        Vector2Int cell = WorldToGrid(world);
        if (cell.x < 0 || cell.x >= MapWidth || cell.y < 0 || cell.y >= MapHeight) return;
        selected.destination = GridToWorld(cell) + new Vector3(0f, 0.08f, -0.3f);
        selected.moving = true;
    }

    private Vector3 GridToWorld(Vector2Int cell)
    {
        float x = (cell.x - (MapWidth - 1) * 0.5f) * CellX;
        float y = (cell.y - (MapHeight - 1) * 0.5f) * CellY;
        return new Vector3(x, y, 0f);
    }

    private Vector2Int WorldToGrid(Vector3 world)
    {
        int x = Mathf.RoundToInt(world.x / CellX + (MapWidth - 1) * 0.5f);
        int y = Mathf.RoundToInt(world.y / CellY + (MapHeight - 1) * 0.5f);
        return new Vector2Int(x, y);
    }

    private void UpdateSelection()
    {
        foreach (Unit unit in units)
        {
            if (unit.root == null) continue;
            unit.root.transform.localScale = unit == selected
                ? new Vector3(0.46f, 0.46f, 1f)
                : new Vector3(0.34f, 0.34f, 1f);
        }
    }

    private void FitCamera()
    {
        float mapWidth = MapWidth * CellX;
        float mapHeight = MapHeight * CellY;
        float verticalForWidth = mapWidth / (2f * Mathf.Max(1f, gameCamera.aspect));
        gameCamera.orthographicSize = Mathf.Max(mapHeight * 0.58f, verticalForWidth * 1.05f);
    }

    private void BuildHud()
    {
        GameObject canvasObject = new GameObject("Touch HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject eventObject = new GameObject("EventSystem");
        eventObject.AddComponent<EventSystem>();
        eventObject.AddComponent<StandaloneInputModule>();

        hudText = CreateText(canvas.transform, "HUD", "DUNE II  |  Credits: 500  |  Spice: 0",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f),
            new Vector2(900f, 64f), 28, TextAnchor.MiddleCenter);

        CreateButton(canvas.transform, "HARVEST", "COLLECT SPICE", new Vector2(0.78f, 0.10f),
            new Vector2(260f, 78f), HarvestSpice);
        CreateButton(canvas.transform, "BUILD", "BUILD SCOUT  (100)", new Vector2(0.94f, 0.10f),
            new Vector2(300f, 78f), BuildScout);

        CreateText(canvas.transform, "Hint", "Tap a unit, then tap the map to move",
            new Vector2(0.03f, 0.08f), new Vector2(0f, 0f), new Vector2(20f, 20f),
            new Vector2(560f, 48f), 20, TextAnchor.MiddleLeft);
    }

    private Text CreateText(Transform parent, string objectName, string value,
        Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        Text text = go.AddComponent<Text>();
        text.font = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.text = value;
        return text;
    }

    private void CreateButton(Transform parent, string objectName, string caption,
        Vector2 anchor, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-18f, 18f);
        rt.sizeDelta = size;
        Image image = go.AddComponent<Image>();
        image.color = new Color(0.30f, 0.12f, 0.055f, 0.96f);
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        Text label = CreateText(go.transform, "Label", caption, new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), Vector2.zero, size, 22, TextAnchor.MiddleCenter);
        label.raycastTarget = false;
    }

    private void HarvestSpice()
    {
        if (spicePatches.Count == 0) return;
        GameObject patch = spicePatches[spicePatches.Count - 1];
        spicePatches.RemoveAt(spicePatches.Count - 1);
        Destroy(patch);
        spice += 100;
        credits += 75;
        RefreshHud();
    }

    private void BuildScout()
    {
        if (credits < 100) return;
        credits -= 100;
        CreateUnit(new Vector2Int(1, 2), new Color(0.88f, 0.78f, 0.55f), "Scout");
        selected = units[units.Count - 1];
        UpdateSelection();
        RefreshHud();
    }

    private void RefreshHud()
    {
        if (hudText != null)
            hudText.text = "DUNE II  |  Credits: " + credits + "  |  Spice: " + spice;
    }

    private Sprite MakeDiamondSprite()
    {
        const int w = 96, h = 64;
        Texture2D texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        Color[] pixels = new Color[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float nx = Mathf.Abs((x + 0.5f - w * 0.5f) / (w * 0.5f));
            float ny = Mathf.Abs((y + 0.5f - h * 0.5f) / (h * 0.5f));
            pixels[y * w + x] = nx + ny <= 1f ? Color.white : Color.clear;
        }
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 96f);
    }

    private Sprite MakeCircleSprite()
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = x + 0.5f - size * 0.5f;
            float dy = y + 0.5f - size * 0.5f;
            pixels[y * size + x] = dx * dx + dy * dy <= size * size * 0.22f
                ? Color.white : Color.clear;
        }
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
