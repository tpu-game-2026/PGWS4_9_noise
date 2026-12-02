// 陽炎用: 描き終わった画面(_BlitTexture)を、ずらした UV からバイリニアで読む。
// URP Sample Buffer ノードは整数ピクセルで読む(最近傍)ため、数ピクセルのずれが 1px の段差になる。
// ここでは補間して読み、画面の外は端の色を使う(clamp)。
#ifndef HAZE_SAMPLE_INCLUDED
#define HAZE_SAMPLE_INCLUDED

#ifndef SHADERGRAPH_PREVIEW
TEXTURE2D_X(_BlitTexture);
SAMPLER(sampler_haze_linear_clamp);
#endif

void HazeSample_float(float2 UV, out float4 Out)
{
#ifdef SHADERGRAPH_PREVIEW
    Out = float4(UV, 0, 1);
#else
    Out = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_haze_linear_clamp, saturate(UV), 0);
#endif
}

#endif
