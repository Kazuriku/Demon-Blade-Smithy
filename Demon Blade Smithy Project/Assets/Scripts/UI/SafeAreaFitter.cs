using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class SafeAreaFitter : MonoBehaviour
{
    private struct ChildAnchorRecord
    {
        public RectTransform rect;
        public Vector2 baseAnchorMin;
        public Vector2 baseAnchorMax;
    }

    private readonly List<ChildAnchorRecord> trackedChildren = new List<ChildAnchorRecord>();
    private Rect lastSafeArea = Rect.zero;
    private Vector2Int lastScreenSize = Vector2Int.zero;
    private bool initialized = false;

    private void Awake()
    {
        CacheBaseAnchors();
        ApplySafeArea(true);
    }

    private void OnEnable()
    {
        CacheBaseAnchors();
        ApplySafeArea(true);
    }

    private void Update()
    {
        if (Screen.safeArea != lastSafeArea || Screen.width != lastScreenSize.x || Screen.height != lastScreenSize.y)
        {
            ApplySafeArea(false);
        }
    }

    private void CacheBaseAnchors()
    {
        if (initialized) return;
        initialized = true;
        trackedChildren.Clear();

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child == null) continue;

            // Fullscreen background and dimmer images stay edge-to-edge across the entire screen
            string n = child.name;
            if (n == "Background" || n == "Dimmer") continue;

            RectTransform rt = child.GetComponent<RectTransform>();
            if (rt == null) continue;

            trackedChildren.Add(new ChildAnchorRecord
            {
                rect = rt,
                baseAnchorMin = rt.anchorMin,
                baseAnchorMax = rt.anchorMax
            });
        }
    }

    public void ApplySafeArea(bool force)
    {
        if (Screen.width <= 0 || Screen.height <= 0) return;

        Rect safeArea = Screen.safeArea;
        if (!force && safeArea == lastSafeArea && Screen.width == lastScreenSize.x && Screen.height == lastScreenSize.y)
        {
            return;
        }

        lastSafeArea = safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);

        Vector2 safeMin = safeArea.position;
        Vector2 safeMax = safeArea.position + safeArea.size;
        safeMin.x = Mathf.Clamp01(safeMin.x / Screen.width);
        safeMin.y = Mathf.Clamp01(safeMin.y / Screen.height);
        safeMax.x = Mathf.Clamp01(safeMax.x / Screen.width);
        safeMax.y = Mathf.Clamp01(safeMax.y / Screen.height);

        for (int i = 0; i < trackedChildren.Count; i++)
        {
            ChildAnchorRecord rec = trackedChildren[i];
            if (rec.rect == null) continue;

            rec.rect.anchorMin = new Vector2(
                Mathf.Lerp(safeMin.x, safeMax.x, rec.baseAnchorMin.x),
                Mathf.Lerp(safeMin.y, safeMax.y, rec.baseAnchorMin.y)
            );
            rec.rect.anchorMax = new Vector2(
                Mathf.Lerp(safeMin.x, safeMax.x, rec.baseAnchorMax.x),
                Mathf.Lerp(safeMin.y, safeMax.y, rec.baseAnchorMax.y)
            );
        }
    }
}
