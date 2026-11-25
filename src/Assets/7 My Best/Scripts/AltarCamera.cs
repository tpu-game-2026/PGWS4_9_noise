using UnityEngine;

// 祭壇を見るカメラ。すべて 8 秒周期の位相 p だけで動くので、録画の 0 秒目と 8 秒目が同じ構図になる。
//  ・正面(-z 側)を中心に ±swingDeg の振り子
//  ・宝玉が生まれる瞬間(p = 0〜0.35)にぐっと寄り、出現の衝撃で小さく揺れる
//  ・焼失(p = 0.6〜1)のあいだは少し引く
// あわせて、陽炎(HeatHaze)のシェーダーに「宝玉と炎のあたりが画面のどこに映っているか」を渡す。
[RequireComponent(typeof(Camera))]
public class AltarCamera : MonoBehaviour
{
    [Header("構図")]
    [SerializeField] Vector3 target = Vector3.zero;
    [SerializeField] float radius = 8.5f;
    [SerializeField] float height = 2.6f;
    [SerializeField] float lookAtHeight = 1.75f;
    [SerializeField] float swingDeg = 30f;
    [SerializeField] float bobAmplitude = 0.12f;
    [SerializeField] float fieldOfView = 36f;

    [Header("演出")]
    [SerializeField] float pushIn = 1.8f;       // 出現の瞬間に寄る距離 [m]
    [SerializeField] float pullOut = 0.8f;      // 焼失のあいだに引く距離 [m]
    [SerializeField] float fovPunch = 3f;       // 寄るときに狭める画角 [度]
    [SerializeField] float shake = 0.05f;       // 出現の衝撃の揺れ [m]

    [Header("陽炎")]
    [SerializeField] Vector3 hazeCenter = new Vector3(0f, 1.8f, 0f);
    [SerializeField] float hazeRadius = 3.6f;   // ゆがませる範囲の半径 [m]
    [SerializeField] float hazeStrength = 1f;

    Camera cam;

    void Awake() => cam = GetComponent<Camera>();

    void OnDisable() => Shader.SetGlobalFloat("_HazeStrength", 0f);

    void LateUpdate()
    {
        float p = AltarClock.Phase;
        float w = p * 2f * Mathf.PI;

        float push = Smooth(0f, 0.1f, p) * (1f - Smooth(0.1f, 0.35f, p));
        float pull = Smooth(0.6f, 0.8f, p) * (1f - Smooth(0.85f, 1f, p));
        float impact = Smooth(0f, 0.015f, p) * (1f - Smooth(0.015f, 0.14f, p));

        float r = radius - pushIn * push + pullOut * pull;
        float angle = (-90f + swingDeg * Mathf.Sin(w)) * Mathf.Deg2Rad;
        float y = height + bobAmplitude * Mathf.Sin(w * 2f) - 0.3f * push;
        // 整数回の sin を重ねた揺れ(8 秒で必ず元に戻る)
        Vector3 jolt = shake * impact * new Vector3(
            Mathf.Sin(w * 37f), Mathf.Sin(w * 53f + 1.3f), Mathf.Sin(w * 29f + 2.1f));

        transform.position = target + new Vector3(Mathf.Cos(angle) * r, y, Mathf.Sin(angle) * r) + jolt;
        transform.LookAt(target + Vector3.up * (lookAtHeight + 0.25f * push) + jolt * 0.5f);
        cam.fieldOfView = fieldOfView - fovPunch * push;

        SendHaze(p);
    }

    void SendHaze(float p)
    {
        Vector3 c = cam.WorldToViewportPoint(hazeCenter);
        Vector3 edge = cam.WorldToViewportPoint(hazeCenter + transform.up * hazeRadius);
        float rad = Mathf.Max(0.01f, Vector2.Distance(new Vector2(c.x, c.y), new Vector2(edge.x, edge.y)));
        // 光の柱が立つ前後(p = 0.8〜1〜0.2)は熱が強い
        float heat = Mathf.Max(Smooth(0.8f, 1f, p), 1f - Smooth(0f, 0.2f, p));
        Shader.SetGlobalFloat("_HazeX", c.x);
        Shader.SetGlobalFloat("_HazeY", c.y);
        Shader.SetGlobalFloat("_HazeRadius", rad);
        Shader.SetGlobalFloat("_HazeAspect", cam.aspect);
        Shader.SetGlobalFloat("_HazeStrength", c.z > 0f ? hazeStrength * (0.6f + 0.9f * heat) : 0f);
    }

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
