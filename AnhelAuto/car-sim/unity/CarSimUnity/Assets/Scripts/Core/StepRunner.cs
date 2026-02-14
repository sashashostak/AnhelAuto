using System;
using System.Collections.Generic;
using UnityEngine;
using CarSim.Content;
using CarSim.ContentSystem;
using CarSim.Modes;

namespace CarSim.Core
{
    public class StepRunner : MonoBehaviour
    {
        [SerializeField] private string moduleId = "front_brakes";
        [SerializeField] private bool assemblyMode;
        [SerializeField] private ModeManager modeManager;

        private ModuleState moduleState;
        private List<StepDto> steps;
        private int currentIndex;

        public event Action<StepDto> StepChanged;
        public event Action<bool, string> ActionValidated;
        public event Action SequenceCompleted;

        public void LoadModule(string moduleIdOverride)
        {
            moduleId = moduleIdOverride;
            LoadSteps();
        }

        private void Awake()
        {
            moduleState = new ModuleState();
            if (modeManager == null)
            {
                modeManager = GetComponent<CarSim.Modes.ModeManager>();
            }
        }

        private void Start()
        {
            LoadSteps();
        }

        private void LoadSteps()
        {
            StepsDto stepsDto = assemblyMode
                ? ContentLoader.LoadAssemblySteps(moduleId)
                : ContentLoader.LoadDisassemblySteps(moduleId);

            steps = stepsDto != null ? stepsDto.steps : new List<StepDto>();
            currentIndex = 0;
            NotifyStepChanged();
        }

        public StepDto GetCurrentStep()
        {
            if (steps == null || steps.Count == 0 || currentIndex >= steps.Count)
            {
                return null;
            }

            return steps[currentIndex];
        }

        public void ResetModule()
        {
            moduleState.Reset();
            currentIndex = 0;
            NotifyStepChanged();
            ActionValidated?.Invoke(true, "Reset");
        }

        public void SetAssemblyMode(bool isAssembly)
        {
            assemblyMode = isAssembly;
            moduleState.Reset();
            LoadSteps();
        }

        public bool TryPerformAction(string partId)
        {
            var step = GetCurrentStep();
            if (step == null)
            {
                ActionValidated?.Invoke(false, "No steps available");
                return false;
            }

            if (step.part_id == partId)
            {
                if (step.action == "remove")
                {
                    moduleState.MarkRemoved(partId);
                }
                else if (step.action == "install")
                {
                    moduleState.MarkInstalled(partId);
                }

                currentIndex++;
                ActionValidated?.Invoke(true, $"Success: {step.description}");
                if (currentIndex >= steps.Count)
                {
                    SequenceCompleted?.Invoke();
                }
                NotifyStepChanged();
                return true;
            }

            ActionValidated?.Invoke(false, "Wrong part");
            return false;
        }

        public bool IsHintVisible()
        {
            return modeManager == null || modeManager.ShowHints;
        }

        private void NotifyStepChanged()
        {
            StepChanged?.Invoke(GetCurrentStep());
        }
    }
}
