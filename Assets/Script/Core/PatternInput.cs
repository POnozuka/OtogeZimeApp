using UnityEngine;

namespace TFP
{
    public class PatternInput : MonoBehaviour
    {
        [Header("Refs")]
        public PatternPlayer player;

        [Header("Patterns")]
        public PatternSO patternA;
        public PatternSO patternS;
        public PatternSO patternD;
        public PatternSO patternF;
        public PatternSO patternJ;
        public PatternSO patternK;
        public PatternSO patternL;
        public PatternSO patternSemicolon;
        public PatternSO pattern1;
        public PatternSO pattern2;
        public PatternSO pattern3;
        public PatternSO pattern4;

        private void TryPlay(PatternSO pattern, string name)
        {
            if (pattern == null)
            {
                Debug.LogError($"{name} is null");
                return;
            }
            player.Play(pattern);
        }

        void Update()
        {
            if (player == null) return;

            if (Input.GetKeyDown(KeyCode.A)) TryPlay(patternA, nameof(patternA));
            if (Input.GetKeyDown(KeyCode.S)) TryPlay(patternS, nameof(patternS));
            if (Input.GetKeyDown(KeyCode.D)) TryPlay(patternD, nameof(patternD));
            if (Input.GetKeyDown(KeyCode.F)) TryPlay(patternF, nameof(patternF));
            if (Input.GetKeyDown(KeyCode.J)) TryPlay(patternJ, nameof(patternJ));
            if (Input.GetKeyDown(KeyCode.K)) TryPlay(patternK, nameof(patternK));
            if (Input.GetKeyDown(KeyCode.L)) TryPlay(patternL, nameof(patternL));
            if (Input.GetKeyDown(KeyCode.Semicolon)) TryPlay(patternSemicolon, nameof(patternSemicolon));

            if (Input.GetKeyDown(KeyCode.Alpha1)) TryPlay(pattern1, nameof(pattern1));
            if (Input.GetKeyDown(KeyCode.Alpha2)) TryPlay(pattern2, nameof(pattern2));
            if (Input.GetKeyDown(KeyCode.Alpha3)) TryPlay(pattern3, nameof(pattern3));
            if (Input.GetKeyDown(KeyCode.Alpha4)) TryPlay(pattern4, nameof(pattern4));

            if (Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.H))
            {
                TryPlay(patternF, nameof(patternF));
                TryPlay(patternJ, nameof(patternJ));
            }
        }
    }
}
