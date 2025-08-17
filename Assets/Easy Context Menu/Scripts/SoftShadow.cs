namespace PixeLadder.UIHelpers
{
    using UnityEngine;
    using UnityEngine.UI;

#if UNITY_EDITOR
    using UnityEditor;
#endif

    /// <summary>
    /// A runtime component that automatically creates and manages a soft-edged shadow
    /// as a child of a UI Image. The shadow intelligently ignores layout groups.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform), typeof(Image))]
    public class SoftShadow : MonoBehaviour
    {
        [Header("Shadow Settings")]
        [Tooltip("The color tint of the shadow image.")]
        public Color shadowColor = new Color(0, 0, 0, 0.5f);

        [Tooltip("How much larger the shadow is than the source image, creating the soft edge effect.")]
        public float padding = 25f;

        // --- Private State ---
        private Image sourceImage;
        private RectTransform parentRt;
        private RectTransform shadowRt;
        private Image shadowImage;
        private Sprite shadowSprite;
        private const string ShadowObjectName = "[Auto Soft Shadow]";
        private const string ShadowSpritePath = "SoftShadowSprite"; // Make sure this sprite is in a Resources folder

        private void OnEnable()
        {
            sourceImage = GetComponent<Image>();
            parentRt = transform as RectTransform;
            LoadSprite();
            FindOrCreateShadow();
            UpdateShadow();
        }

        private void OnDisable()
        {
            // Clean up the shadow object when this component is disabled or destroyed.
            if (shadowRt != null)
            {
                if (Application.isPlaying) Destroy(shadowRt.gameObject);
                else DestroyImmediate(shadowRt.gameObject);
            }
        }

        private void OnValidate()
        {
            // This ensures the shadow updates in the editor when you change properties.
            if (sourceImage == null) sourceImage = GetComponent<Image>();
            if (parentRt == null) parentRt = transform as RectTransform;
            LoadSprite();
            FindOrCreateShadow();
            UpdateShadow();
        }

        private void LateUpdate()
        {
            // LateUpdate is the safest time to adjust visuals based on a parent's state.
            UpdateShadow();
        }

        private void LoadSprite()
        {
            if (shadowSprite == null)
            {
                shadowSprite = Resources.Load<Sprite>(ShadowSpritePath);
                if (shadowSprite == null)
                {
                    Debug.LogError($"SoftShadow Error: Could not find sprite at 'Assets/Resources/{ShadowSpritePath}'.", this);
                }
            }
        }

        private void FindOrCreateShadow()
        {
            if (shadowRt != null) return;

            var existingShadow = transform.Find(ShadowObjectName);
            GameObject shadowGo;

            if (existingShadow)
            {
                shadowGo = existingShadow.gameObject;
            }
            else
            {
                shadowGo = new GameObject(ShadowObjectName);
                shadowGo.transform.SetParent(transform, false);
            }

            shadowRt = shadowGo.GetComponent<RectTransform>();
            if (shadowRt == null) shadowRt = shadowGo.AddComponent<RectTransform>();

            shadowImage = shadowGo.GetComponent<Image>();
            if (shadowImage == null) shadowImage = shadowGo.AddComponent<Image>();

            // This is the key feature: the shadow will not affect the parent's layout.
            LayoutElement layoutElement = shadowGo.GetComponent<LayoutElement>();
            if (layoutElement == null) layoutElement = shadowGo.AddComponent<LayoutElement>();
            layoutElement.ignoreLayout = true;

            // Hide the auto-generated object in the hierarchy to keep it clean.
            shadowGo.hideFlags = HideFlags.HideInHierarchy;
            shadowRt.SetAsFirstSibling(); // Ensure shadow is rendered behind the source image

            // Configure the shadow's RectTransform to perfectly match the parent.
            shadowRt.anchorMin = Vector2.zero;
            shadowRt.anchorMax = Vector2.one;
            shadowRt.pivot = new Vector2(0.5f, 0.5f);
            shadowRt.offsetMin = Vector2.zero;
            shadowRt.offsetMax = Vector2.zero;

            shadowImage.raycastTarget = false;
        }

        private void UpdateShadow()
        {
            if (shadowRt == null || parentRt == null || shadowSprite == null || sourceImage == null) return;

            // Sync shadow properties with the source image
            shadowImage.sprite = shadowSprite;
            shadowImage.color = shadowColor * sourceImage.color;
            shadowImage.type = sourceImage.type;
            shadowImage.preserveAspect = sourceImage.preserveAspect;
            shadowImage.pixelsPerUnitMultiplier = sourceImage.pixelsPerUnitMultiplier;

            // Sync properties for Filled image types
            if (sourceImage.type == Image.Type.Filled)
            {
                shadowImage.fillMethod = sourceImage.fillMethod;
                shadowImage.fillAmount = sourceImage.fillAmount;
                shadowImage.fillOrigin = sourceImage.fillOrigin;
                shadowImage.fillClockwise = sourceImage.fillClockwise;
            }

            // Apply the padding
            shadowRt.sizeDelta = new Vector2(padding, padding);
        }
    }

#if UNITY_EDITOR
    /// <summary>
    /// An editor script that adds a convenient menu item to create a shadowed image.
    /// </summary>
    public class SoftShadowCreator
    {
        private const string MainSpritePath = "MainImageSprite"; // Example sprite in a Resources folder

        [MenuItem("GameObject/UI/PixeLadder/Image with Soft Shadow")]
        public static void CreateShadowedImage()
        {
            Sprite mainSprite = Resources.Load<Sprite>(MainSpritePath);
            if (mainSprite == null)
            {
                EditorUtility.DisplayDialog("Missing Sprite",
                    $"Could not find a default sprite at 'Assets/Resources/{MainSpritePath}'. Please create one to use this shortcut.", "OK");
                return;
            }

            GameObject go = new GameObject("Image with Shadow");
            Image mainImage = go.AddComponent<Image>();
            mainImage.sprite = mainSprite;
            mainImage.rectTransform.sizeDelta = new Vector2(100, 100);
            go.AddComponent<SoftShadow>();
            PlaceUIElement(go);
        }

        private static void PlaceUIElement(GameObject element)
        {
            // Use the modern, correct API to find the Canvas.
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGo = new GameObject("Canvas");
                canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGo.AddComponent<CanvasScaler>();
                canvasGo.AddComponent<GraphicRaycaster>();
            }
            element.transform.SetParent(canvas.transform, false);
            Undo.RegisterCreatedObjectUndo(element, "Create " + element.name);
            Selection.activeObject = element;
        }
    }
#endif
}