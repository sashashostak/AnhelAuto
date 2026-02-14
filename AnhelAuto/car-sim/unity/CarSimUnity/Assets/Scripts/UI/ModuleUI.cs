using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using CarSim.Content;
using CarSim.Core;
using CarSim.Modes;

namespace CarSim.UI
{
    public class ModuleUI : MonoBehaviour
    {
        [SerializeField] private StepRunner stepRunner;
        [SerializeField] private ModeManager modeManager;

        private Text stepText;
        private Text statusText;
        private Button resetButton;
        private Button learnButton;
        private Button testButton;
        private Button disassemblyButton;
        private Button assemblyButton;

        private void Start()
        {
            if (stepRunner == null)
            {
                stepRunner = GetComponent<StepRunner>();
            }

            if (modeManager == null)
            {
                modeManager = GetComponent<ModeManager>();
            }

            EnsureEventSystem();
            BuildUI();

            if (stepRunner != null)
            {
                stepRunner.StepChanged += OnStepChanged;
                stepRunner.ActionValidated += OnActionValidated;
            }

            if (modeManager != null)
            {
                modeManager.ModeChanged += OnModeChanged;
            }

            RefreshStepText();
        }

        private void OnDestroy()
        {
            if (stepRunner != null)
            {
                stepRunner.StepChanged -= OnStepChanged;
                stepRunner.ActionValidated -= OnActionValidated;
            }

            if (modeManager != null)
            {
                modeManager.ModeChanged -= OnModeChanged;
            }
        }

        private void BuildUI()
        {
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            stepText = CreateText(canvasGo.transform, "StepText", new Vector2(10, -10));
            statusText = CreateText(canvasGo.transform, "StatusText", new Vector2(10, -40));

            resetButton = CreateButton(canvasGo.transform, "Reset", new Vector2(10, -80));
            resetButton.onClick.AddListener(() => stepRunner?.ResetModule());

            learnButton = CreateButton(canvasGo.transform, "Learn", new Vector2(120, -80));
            learnButton.onClick.AddListener(() => modeManager?.SetLearnMode());

            testButton = CreateButton(canvasGo.transform, "Test", new Vector2(210, -80));
            testButton.onClick.AddListener(() => modeManager?.SetTestMode());

            disassemblyButton = CreateButton(canvasGo.transform, "Disassemble", new Vector2(10, -120));
            disassemblyButton.onClick.AddListener(() => stepRunner?.SetAssemblyMode(false));

            assemblyButton = CreateButton(canvasGo.transform, "Assemble", new Vector2(120, -120));
            assemblyButton.onClick.AddListener(() => stepRunner?.SetAssemblyMode(true));
        }

        private Text CreateText(Transform parent, string name, Vector2 anchoredPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 18;
            text.alignment = TextAnchor.UpperLeft;
            var rect = text.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(600, 30);
            return text;
        }

        private Button CreateButton(Transform parent, string label, Vector2 anchoredPos)
        {
            var go = new GameObject(label + "Button");
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            var button = go.AddComponent<Button>();

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(110, 30);

            var text = CreateText(go.transform, "Label", new Vector2(5, -5));
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.sizeDelta = Vector2.zero;
            return button;
        }

        private void OnStepChanged(StepDto step)
        {
            RefreshStepText();
        }

        private void OnModeChanged(ModeManager.Mode mode)
        {
            RefreshStepText();
        }

        private void RefreshStepText()
        {
            if (stepText == null)
            {
                return;
            }

            if (stepRunner == null)
            {
                stepText.text = "Step: -";
                return;
            }

            if (!stepRunner.IsHintVisible())
            {
                stepText.text = "Test mode: hint hidden";
                return;
            }

            var step = stepRunner.GetCurrentStep();
            stepText.text = step == null ? "Sequence complete" : $"Step: {step.description}";
        }

        private void OnActionValidated(bool success, string message)
        {
            if (statusText == null)
            {
                return;
            }

            statusText.text = success ? $"OK: {message}" : $"Fail: {message}";
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }
    }
}
