Shader "Custom/GhostFloatShader"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _Amplitude ("Float Amplitude", Range(0,2)) = 0.3
        _Frequency ("Float Frequency", Range(0,10)) = 2
        _Speed ("Float Speed", Range(0,5)) = 1
        _Alpha ("Transparency", Range(0,1)) = 0.7
    }
    SubShader
{
    Tags 
    { 
        "Queue"="Transparent"
        "RenderType"="Transparent"
        "IgnoreProjector"="True"
    }

    ZWrite Off
    Cull Off
    Blend SrcAlpha OneMinusSrcAlpha

    Pass
    {
        CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float _Amplitude;
            float _Frequency;
            float _Speed;
            float _Alpha;
            float _TimeY; // Unity built-in _Time.y = time*2

            v2f vert(appdata_t v)
            {
                v2f o;
                // Sinusoidal vertical displacement
                float offsetY = sin(_Time.y * _Speed + v.vertex.x) * _Amplitude;
                v.vertex.y += offsetY;

                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 col = tex2D(_MainTex, i.uv);
                col.a *= _Alpha; // apply ghost transparency
                return col;
            }
            ENDCG
        }
    }
    FallBack "Transparent/Diffuse"
}
