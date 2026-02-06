using UnityEngine;

namespace TFP
{
    public class LaneView : MonoBehaviour
    {
        [Header("Lane Geometry")]
        public Transform spawnPoint; // 画面外や開始位置
        public Transform vanishPoint;    // VanishPointの見た目位置

        [Header("Timing")]
        public float travelTimeToVanishPoint = 2.0f; // dtToVanishPoint=travelTimeToVanishPoint のとき spawnPoint にいる想定

        /// <summary>
        /// VanishPointまでの残り時間 dtToVanishPoint を受け取り、表示座標を返す
        /// dtToVanishPoint <= 0 なら VanishPoint位置
        /// dtToVanishPoint >= travelTimeToVanishPoint なら spawn位置
        /// </summary>
        public Vector3 EvaluatePosition(float dtToVanishPoint)
        {
            if (spawnPoint == null || vanishPoint == null)
                return transform.position;

            float u = 1f - Mathf.Clamp01(dtToVanishPoint / Mathf.Max(0.0001f, travelTimeToVanishPoint));
            // u=0 -> spawn, u=1 -> VanishPoint
            return Vector3.Lerp(spawnPoint.position, vanishPoint.position, u);
        }
    }
}
