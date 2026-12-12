// A strip of shadow laid up a wall from the floor: black, with the ramp's alpha. Built-in pipeline.
Shader "Hidden/LiminalLeap/Seam"
{
    Properties
    {
        _MainTex ("Ramp", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue" = "Geometry+1" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Offset -1, -1

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;

            half4 frag(v2f_img i) : SV_Target
            {
                return half4(0, 0, 0, tex2D(_MainTex, i.uv).a);
            }
            ENDCG
        }
    }

    Fallback Off
}
