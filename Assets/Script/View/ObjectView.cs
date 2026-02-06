using UnityEngine;

namespace TFP
{
    public class ObjectView : MonoBehaviour
    {
        [Header("FX")]
        [SerializeField] private ParticleSystem explosionFxPrefab; // 生成するParticleSystem(Prefab)

        private ObjectEntity entity;
        private LaneView lane;

        private bool initialized;
        private bool exploded;

        private ObjectViewPool ownerPool; // 自分を返す先（Presenterから設定する）

        public void Initialize(ObjectEntity entity, LaneView lane, ObjectViewPool pool)
        {
            this.entity = entity;
            this.lane = lane;
            this.ownerPool = pool;

            initialized = true;
            exploded = false;

            // 見た目を初期状態へ
            SetBodyVisible(true);

            // 表示前に初期位置を確定（プール復帰時の一瞬のチラつき防止）
            if (this.entity != null && this.lane != null)
            {
                float t = Time.time - this.entity.startTime;
                float dtToVanish = this.entity.vanishTime - t;
                transform.position = this.lane.EvaluatePosition(dtToVanish);
            }

            gameObject.SetActive(true);
        }

        void Update()
        {
            if (!initialized || exploded) return;
            if (entity == null || lane == null) return;

            float t = Time.time - entity.startTime;
            float dtToVanish = entity.vanishTime - t;
            transform.position = lane.EvaluatePosition(dtToVanish);
        }

        public void PlayExplode()
        {
            if (!initialized || exploded) return;
            exploded = true;

            // FXは別途生成して再生（ObjectView本体は即返却できる）
            SpawnExplosionFx();
            ReturnToPool();
        }

        public void Despawn()
        {
            if (!initialized) return;
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            initialized = false;
            exploded = false;

            SetBodyVisible(true);

            // プールが無いなら単に非表示
            if (ownerPool != null)
                ownerPool.Return(this);
            else
                gameObject.SetActive(false);
        }

        private void SpawnExplosionFx()
        {
            if (explosionFxPrefab == null) return;

            var ps = Instantiate(explosionFxPrefab, transform.position, transform.rotation);
            ps.gameObject.SetActive(true);
            ps.Play(true);

            var main = ps.main;

            // だいたいの再生時間で破棄（簡易で堅い）
            float delay = main.startDelay.constantMax;
            float duration = main.duration;
            float lifetime = main.startLifetime.constantMax;
            float total = Mathf.Max(0.05f, delay + duration + lifetime);

            Destroy(ps.gameObject, total);
        }

        private void SetBodyVisible(bool visible)
        {
            // キューブのRenderer等をまとめてON/OFF
            // 子にメッシュがあるならそこも含めたいので GetComponentsInChildren を使う
            var renderers = GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                // FXのRendererまで消したくない場合は explosionFx配下を除外してもOK
                r.enabled = visible;
            }
        }

        
    }

}
