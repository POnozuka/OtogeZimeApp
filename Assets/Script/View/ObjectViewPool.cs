using System.Collections.Generic;
using UnityEngine;

namespace TFP
{
    public class ObjectViewPool : MonoBehaviour
    {
        public ObjectView prefab;
        public int prewarm = 16;

        private readonly Queue<ObjectView> pool = new();

        void Awake()
        {
            for (int i = 0; i < prewarm; i++)
            {
                var v = Instantiate(prefab, transform);
                v.gameObject.SetActive(false);
                pool.Enqueue(v);
            }
        }

        public ObjectView Rent()
        {
            if (pool.Count > 0) return pool.Dequeue();
            var v = Instantiate(prefab, transform);
            v.gameObject.SetActive(false);
            return v;
        }

        public void Return(ObjectView view)
        {
            view.gameObject.SetActive(false);
            pool.Enqueue(view);
        }
    }
}
