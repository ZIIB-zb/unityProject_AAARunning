using System.Collections.Generic;
using UnityEngine;

namespace VoicePaveRunner
{
    public class ObjectPool : MonoBehaviour
    {
        [System.Serializable]
        public class PoolDef
        {
            public string key;
            public GameObject prefab;
            public int prefill;
        }

        public List<PoolDef> defs = new List<PoolDef>();
        private Dictionary<string, Queue<GameObject>> pools = new Dictionary<string, Queue<GameObject>>();
        private bool initialized;

        void Awake()
        {
            EnsureInit();
        }

        public void EnsureInit()
        {
            if (initialized) return;
            initialized = true;
            foreach (var d in defs)
            {
                if (d.prefab == null) continue;
                if (!pools.ContainsKey(d.key))
                    pools[d.key] = new Queue<GameObject>();
                for (int i = 0; i < d.prefill; i++)
                    Create(d.key, d.prefab);
            }
        }

        public void Register(string key, GameObject prefab, int prefill)
        {
            if (prefab == null) return;
            var existing = defs.Find(d => d.key == key);
            if (existing != null)
            {
                existing.prefab = prefab;
                existing.prefill = prefill;
            }
            else
            {
                defs.Add(new PoolDef { key = key, prefab = prefab, prefill = prefill });
            }
            if (initialized)
            {
                if (!pools.ContainsKey(key))
                    pools[key] = new Queue<GameObject>();
                int current = pools[key].Count;
                for (int i = current; i < prefill; i++)
                    Create(key, prefab);
            }
        }

        GameObject Create(string key, GameObject prefab)
        {
            var go = Instantiate(prefab, transform);
            go.SetActive(false);
            pools[key].Enqueue(go);
            return go;
        }

        public GameObject Get(string key)
        {
            EnsureInit();
            if (pools.TryGetValue(key, out var q) && q.Count > 0)
            {
                var go = q.Dequeue();
                go.SetActive(true);
                return go;
            }

            var def = defs.Find(d => d.key == key);
            if (def != null && def.prefab != null)
            {
                var go = Instantiate(def.prefab, transform);
                go.SetActive(true);
                return go;
            }
            return null;
        }

        public void Return(string key, GameObject go)
        {
            EnsureInit();
            go.SetActive(false);
            go.transform.SetParent(transform);
            go.transform.localPosition = Vector3.zero;
            if (!pools.ContainsKey(key))
                pools[key] = new Queue<GameObject>();
            pools[key].Enqueue(go);
        }
    }
}
