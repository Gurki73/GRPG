Shader "Custom/CaveDark_NoMask"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Darkness ("Darkness", Range(0,1)) = 0.5
        _Desaturate ("Desaturate", Range(0,1)) = 0.3
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }

        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float _Darkness;
            float _Desaturate;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                half4 col = tex2D(_MainTex, i.uv);

                // Convert to grayscale and lerp for desaturation
                float gray = dot(col.rgb, float3(0.3, 0.59, 0.11));
                col.rgb = lerp(col.rgb, gray.xxx, _Desaturate);

                // Apply darkness
                col.rgb *= _Darkness;

                return col;
            }
            ENDCG
        }
    }
}
