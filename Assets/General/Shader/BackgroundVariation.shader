Shader "Unlit/BackgroundVariation"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _NoiseTex ("Brightness Noise", 2D) = "white" {}

        _NoiseScale ("Noise Scale", Range(0,0.25)) = 0.1
        _VariationStrength ("Variation Strength", Range(0.1,0.75)) = 0.25

        _WarpAmount ("Warp Amount", Range(0.05, 0.75)) = 0.25
        _WarpScale ("Warp Scale", Range(0.25, 0.9)) = 0.5

        _TintColor ("Tint Color", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _MainTex_ST;
            float4 _TintColor;
            
            float _NoiseScale;
            float _VariationStrength;
            float _WarpAmount;
            float _WarpScale;

            v2f vert(appdata v)
            {
                v2f o;
                
                // Static distortion - no time component
                float warpX = sin(v.vertex.y * _WarpScale) * _WarpAmount;
                float warpY = cos(v.vertex.x * _WarpScale) * _WarpAmount;
                
                v.vertex.x += warpX;
                v.vertex.y += warpY;
                
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                
                // Still need world position for noise sampling
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                o.worldPos = worldPos.xy;
                
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // Use texture noise for brightness variation
                float2 noiseUV = i.worldPos * _NoiseScale;
                float noise = tex2D(_NoiseTex, noiseUV).r;
                
                float brightness = lerp(
                    1.0 - _VariationStrength,
                    1.0 + _VariationStrength,
                    noise
                );
                
                col.rgb *= brightness;
                col.rgb *= _TintColor.rgb;
                col.a *= _TintColor.a;
                
                return col;
            }
            ENDHLSL
        }
    }
}
