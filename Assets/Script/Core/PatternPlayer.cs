using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

namespace TFP
{
    public class PatternPlayer : MonoBehaviour
    {
        private readonly Subject<ObjectEntity> objectSpawnedSubject = new();
        private readonly Subject<ObjectEntity> objectExplodedSubject = new();
        private readonly Subject<Unit> patternFinishedSubject = new();

        public IObservable<ObjectEntity> OnObjectSpawned => objectSpawnedSubject;
        public IObservable<ObjectEntity> OnObjectExploded => objectExplodedSubject;
        public IObservable<Unit> OnPatternFinished => patternFinishedSubject;

        private readonly List<ObjectEntity> activeObjects = new();

        void Update()
        {
            if (activeObjects.Count == 0) return;

            // BP到達チェック（各オブジェクトは個別に startTime を持つ）
            for (int i = 0; i < activeObjects.Count; i++)
            {
                var obj = activeObjects[i];
                if (obj == null || obj.exploded) continue;

                float t = Time.time - obj.startTime;
                if (t >= obj.vanishTime)
                {
                    obj.exploded = true;
                    objectExplodedSubject.OnNext(obj);
                }
            }

            // 全部 exploded なら終了
            bool allDone = true;
            for (int i = 0; i < activeObjects.Count; i++)
            {
                if (activeObjects[i] != null && !activeObjects[i].exploded)
                {
                    allDone = false;
                    break;
                }
            }

            if (allDone)
            {
                activeObjects.Clear();
                patternFinishedSubject.OnNext(Unit.Default);
            }
        }

        private void OnDestroy()
        {
            objectSpawnedSubject.OnCompleted();
            objectExplodedSubject.OnCompleted();
            patternFinishedSubject.OnCompleted();

            objectSpawnedSubject.Dispose();
            objectExplodedSubject.Dispose();
            patternFinishedSubject.Dispose();
        }

        public void Play(PatternSO pattern)
        {
            if (pattern == null)
            {
                Debug.LogError("PatternSO is null");
                return;
            }

            float startTime = Time.time;

            // ObjectEntity生成（既存を消さずに加算）
            foreach (var def in pattern.objects)
            {
                var entity = new ObjectEntity(startTime, def.bpTime + pattern.offsetTime, def.lane);
                activeObjects.Add(entity);
                objectSpawnedSubject.OnNext(entity);
            }
        }
    }
}
