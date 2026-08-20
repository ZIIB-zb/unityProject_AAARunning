using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VoicePaveRunner
{
    /// <summary>
    /// 持续铺路器。挂在玩家身上。
    /// 长按时不生成新对象，而是按 X 坐标顺序逐个激活场景中预置的 Road_Invisible（RoadActivatable）。
    /// </summary>
    public class ContinuousRoadBuilder : MonoBehaviour
    {
        [Header("Activation")]
        [Tooltip("每多少秒激活一块")]
        public float buildInterval = 0.08f;
        [Tooltip("只激活玩家前方多少单位内的方块")]
        public float aheadRange = 4f;

        [Header("Optional FX")]
        public GameObject wavePrefab;
        public string wavePoolKey = "SoundWave";

        private bool building;
        private float intervalTimer;
        private List<RoadActivatable> pendingRoads = new List<RoadActivatable>();
        private int nextIndex = 0;

        void Start()
        {
            // 收集场景中所有 RoadActivatable（根节点始终 active），按 X 坐标排序
            pendingRoads = FindObjectsOfType<RoadActivatable>(true)
                .OrderBy(r => r.transform.position.x)
                .ToList();
        }

        void OnEnable()
        {
            if (App.I?.MicInput == null) return;
            App.I.MicInput.OnBlowStart += OnBlowStart;
            App.I.MicInput.OnBlowEnd += OnBlowEnd;
        }

        void OnDisable()
        {
            if (App.I?.MicInput == null) return;
            App.I.MicInput.OnBlowStart -= OnBlowStart;
            App.I.MicInput.OnBlowEnd -= OnBlowEnd;
        }

        void OnBlowStart()
        {
            building = true;
            intervalTimer = 0f;
        }

        void OnBlowEnd()
        {
            building = false;
        }

        void Update()
        {
            if (!building) return;

            intervalTimer -= Time.deltaTime;
            if (intervalTimer > 0f) return;

            float playerX = transform.position.x;

            // 从上次位置向后搜索，激活第一个处于玩家前方且未激活的块
            for (int i = nextIndex; i < pendingRoads.Count; i++)
            {
                var r = pendingRoads[i];
                if (r == null) { nextIndex = i + 1; continue; }
                if (r.IsActivated) { nextIndex = i + 1; continue; }

                float rx = r.transform.position.x;
                if (rx < playerX - 0.5f) { nextIndex = i + 1; continue; }
                if (rx > playerX + 1f) break; // 玩家还没走到，不提前激活

                r.Activate();
                intervalTimer = buildInterval;
                nextIndex = i + 1;

                if (wavePrefab != null)
                {
                    var wave = Instantiate(wavePrefab, r.transform.position + Vector3.up * 0.5f, Quaternion.identity);
                    var fx = wave.GetComponent<SoundWaveEffect>();
                    if (fx != null) fx.Play();
                }
                else if (!string.IsNullOrEmpty(wavePoolKey))
                {
                    var wave = App.I?.ObjectPool?.Get(wavePoolKey);
                    if (wave != null)
                    {
                        wave.transform.position = r.transform.position + Vector3.up * 0.5f;
                        var fx = wave.GetComponent<SoundWaveEffect>();
                        if (fx != null) fx.Play();
                    }
                }
                break;
            }
        }
    }
}
