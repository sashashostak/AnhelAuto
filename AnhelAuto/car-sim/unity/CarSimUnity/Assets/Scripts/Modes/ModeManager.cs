using System;
using UnityEngine;

namespace CarSim.Modes
{
    public class ModeManager : MonoBehaviour
    {
        public enum Mode
        {
            Learn,
            Test
        }

        [SerializeField] private Mode startMode = Mode.Learn;

        public Mode CurrentMode { get; private set; }
        public bool ShowHints => CurrentMode == Mode.Learn;

        public event Action<Mode> ModeChanged;

        private void Awake()
        {
            CurrentMode = startMode;
        }

        public void SetLearnMode()
        {
            SetMode(Mode.Learn);
        }

        public void SetTestMode()
        {
            SetMode(Mode.Test);
        }

        public void ToggleMode()
        {
            SetMode(CurrentMode == Mode.Learn ? Mode.Test : Mode.Learn);
        }

        private void SetMode(Mode mode)
        {
            if (CurrentMode == mode)
            {
                return;
            }

            CurrentMode = mode;
            ModeChanged?.Invoke(mode);
        }
    }
}
