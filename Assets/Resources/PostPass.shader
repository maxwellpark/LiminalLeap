// One full-screen pass: a half-resolution bloom of what is brighter than a threshold, then the
// place's colour grade. Built-in pipeline, drawn by PostPassEffect.
Shader "Hidden/LiminalLeap/PostPass"
{
    Properties
    {
        _MainTex ("", 2D) = "white" {}
        _Bloom ("", 2D) = "black" {}
    }

    CGINCLUDE
    #include "UnityCG.cginc"

    sampler2D _MainTex;
    float4 _MainTex_TexelSize;
    sampler2D _Bloom;
    float4 _Tint;
    float _Saturation;
    float _Exposure;
    float _BloomAmount;
    float _Threshold;
    float2 _Step;

    half3 Grade(half3 c)
    {
        half l = dot(c, half3(0.299, 0.587, 0.114));
        c = lerp(half3(l, l, l), c, _Saturation);
        return c * _Tint.rgb * _Exposure;
    }

    // Four taps between the texels, so the half-resolution target gets a box average.
    half4 FragPrefilter(v2f_img i) : SV_Target
    {
        float2 d = _MainTex_TexelSize.xy * 0.5;
        half3 c = tex2D(_MainTex, i.uv + float2(-d.x, -d.y)).rgb
                + tex2D(_MainTex, i.uv + float2(d.x, -d.y)).rgb
                + tex2D(_MainTex, i.uv + float2(-d.x, d.y)).rgb
                + tex2D(_MainTex, i.uv + float2(d.x, d.y)).rgb;
        c = min(c * 0.25, half3(2.0, 2.0, 2.0));
        half peak = max(c.r, max(c.g, c.b));
        half keep = saturate((peak - _Threshold) / max(0.001, 1.0 - _Threshold));
        return half4(c * keep, 1);
    }

    // Nine taps in five fetches; _Step is one texel along the blur's direction.
    half4 FragBlur(v2f_img i) : SV_Target
    {
        half3 c = tex2D(_MainTex, i.uv).rgb * 0.227027;
        float2 a = _Step * 1.3846154;
        float2 b = _Step * 3.2307692;
        c += (tex2D(_MainTex, i.uv + a).rgb + tex2D(_MainTex, i.uv - a).rgb) * 0.3162162;
        c += (tex2D(_MainTex, i.uv + b).rgb + tex2D(_MainTex, i.uv - b).rgb) * 0.0702703;
        return half4(c, 1);
    }

    half4 FragComposite(v2f_img i) : SV_Target
    {
        half4 c = tex2D(_MainTex, i.uv);
        c.rgb += tex2D(_Bloom, i.uv).rgb * _BloomAmount;
        c.rgb = Grade(c.rgb);
        return c;
    }

    half4 FragGrade(v2f_img i) : SV_Target
    {
        half4 c = tex2D(_MainTex, i.uv);
        c.rgb = Grade(c.rgb);
        return c;
    }
    ENDCG

    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment FragPrefilter
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment FragBlur
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment FragComposite
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment FragGrade
            ENDCG
        }
    }

    Fallback Off
}
