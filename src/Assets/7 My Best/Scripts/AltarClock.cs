using UnityEngine;

// 溶岩の祭壇の時計。シェーダーと同じ Time.time から 8 秒周期の位相を計算し、
// 宝玉の回転・浮遊と、ライトの明るさを動かす。
// deltaTime を積算しないので、どのフレームから録画しても 8 秒でループする。
public class AltarClock : MonoBehaviour
{
    public const float LoopSeconds = 8f;

    [SerializeField] Transform orb;
    [SerializeField] Light orbLight;
    [SerializeField] Light[] circleLights;
    [SerializeField] float orbHeight = 2.6f;
    [SerializeField] float bobAmplitude = 0.05f;
    [SerializeField] float lightIntensity = 8f;
    [SerializeField, Range(0f, 1f)] float lightWhenAbsent = 0.15f;
    [SerializeField] float flashIntensity = 16f;   // 宝玉が生まれる瞬間の閃光
    [SerializeField] float circleIntensity = 2.5f;

    public static float Phase => Mathf.Repeat(Time.time, LoopSeconds) / LoopSeconds;

    void Update()
    {
        float p = Phase;
        float theta = p * 2f * Mathf.PI;

        if (orb != null)
        {
            orb.localPosition = new Vector3(0f, orbHeight + bobAmplitude * Mathf.Sin(theta * 2f), 0f);
            orb.localRotation = Quaternion.Euler(0f, p * 360f, 0f);
        }

        // 光の柱のシェーダーと同じ曲線。p = 0 をはさんで 1 になり、p = 0 と p = 1 で同じ値になる
        float flash = Mathf.Max(Smooth(0.97f, 1f, p), 1f - Smooth(0f, 0.06f, p));
        float charge = Mathf.Max(Smooth(0.8f, 1f, p), 1f - Smooth(0f, 0.2f, p));

        if (orbLight != null)
        {
            // シェーダーの出現・焼失と同じ曲線 D(p)
            float visible = Mathf.Clamp01(Smooth(0f, 0.25f, p) - Smooth(0.625f, 0.875f, p));
            float pulse = 1f + 0.2f * Mathf.Sin(theta * 2f);
            orbLight.intensity = lightIntensity * Mathf.Lerp(lightWhenAbsent, 1f, visible) * pulse
                               + flashIntensity * flash;
        }

        if (circleLights != null)
        {
            foreach (var l in circleLights)
                if (l != null) l.intensity = circleIntensity * (1f + 0.6f * charge + 1.5f * flash);
        }
    }

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
