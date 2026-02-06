using System.Collections.Generic;
using System;
using UniRx;
using UnityEngine;

namespace TFP
{
    public class LanePresenter : MonoBehaviour
    {
        public PatternPlayer player;
        public LaneView[] lanes;
        public ObjectViewPool pool;

        private readonly Dictionary<ObjectEntity, ObjectView> map = new();
        private readonly CompositeDisposable subscriptions = new();

        void OnEnable()
        {
            subscriptions.Clear();

            player.OnObjectSpawned
                .Subscribe(HandleSpawn)
                .AddTo(subscriptions);

            player.OnObjectExploded
                .Subscribe(HandleExplode)
                .AddTo(subscriptions);

            player.OnPatternFinished
                .Subscribe(_ => HandleFinish())
                .AddTo(subscriptions);
        }

        void OnDisable()
        {
            subscriptions.Clear();
        }

        private void HandleSpawn(ObjectEntity e)
        {
            var view = pool.Rent();
            view.Initialize(e, ResolveLane(e), pool);
            map[e] = view;
        }

        private LaneView ResolveLane(ObjectEntity e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));

            if (lanes == null || lanes.Length == 0)
                throw new InvalidOperationException("LanePresenter.lanes is not set or empty.");

            int idx = e.lane;
            if (idx < 0 || idx >= lanes.Length)
                throw new IndexOutOfRangeException($"Lane index out of range: {idx}. lanes.Length={lanes.Length}");

            var resolved = lanes[idx];
            if (resolved == null)
                throw new InvalidOperationException($"LanePresenter.lanes[{idx}] is null.");

            return resolved;
        }

        private void HandleExplode(ObjectEntity e)
        {
            if (!map.TryGetValue(e, out var view)) return;

            view.PlayExplode();
            map.Remove(e);
        }

        private void HandleFinish()
        {
            // TODO: 終了演出をここで呼ぶ or 別コンポーネントにイベントで渡す
            Debug.Log("Pattern finished");
        }
    }

}
