using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Optional scene-level master switch for perception debug visualization.</summary>
    public sealed class AIPerceptionDebugSettings : MonoBehaviour
    {
        public static AIPerceptionDebugSettings Instance { get; private set; }

        [SerializeField] private bool debugEnabled = true;
        public bool DebugEnabled => debugEnabled;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple AIPerceptionDebugSettings instances found. The newest instance will not take ownership.", this);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SetDebugEnabled(bool enabled) => debugEnabled = enabled;
    }
}
