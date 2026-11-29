Shader "Custom/SwirlingFog"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _FogColor ("Fog Color", Color) = (0.5, 0.6, 0.8, 1)
        _DistortionAmount ("Distortion Amount", Float) = 0.05
        _SwirlSpeed ("Swirl Speed", Float) = 0.5
        _SwirlDensity ("Swirl Density", Float) = 2.0
        _SwirlScale ("Swirl Scale", Float) = 3.0
        _NoiseScale ("Noise Scale", Float) = 5.0
        _FogOpacity ("Fog Opacity", Range(0, 1)) = 0.5
        _TransparencyTexture ("Transparency Mask", 2D) = "white" {}
        _TransparencyContrast ("Transparency Contrast", Range(0.1, 3)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 200

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            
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
                float2 worldUV : TEXCOORD1;
            };

            sampler2D _MainTex;
            sampler2D _TransparencyTexture;
            float4 _MainTex_ST;
            float4 _FogColor;
            float _DistortionAmount;
            float _SwirlSpeed;
            float _SwirlDensity;
            float _SwirlScale;
            float _NoiseScale;
            float _FogOpacity;
            float _TransparencyContrast;

            // Simple pseudo-random function
            float random(float2 st)
            {
                return frac(sin(dot(st.xy, float2(12.9898, 78.233))) * 43758.5453123);
            }

            // 2D Noise based on random
            float noise(float2 st)
            {
                float2 i = floor(st);
                float2 f = frac(st);
                float a = random(i);
                float b = random(i + float2(1.0, 0.0));
                float c = random(i + float2(0.0, 1.0));
                float d = random(i + float2(1.0, 1.0));
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            // FBM (Fractal Brownian Motion) for more complex distortion
            float fbm(float2 p, int octaves)
            {
                float value = 0.0;
                float amplitude = 0.5;
                float frequency = 1.0;
                for (int i = 0; i < 4; i++)
                {
                    value += amplitude * noise(p * frequency);
                    frequency *= 2.0;
                    amplitude *= 0.5;
                }
                return value;
            }

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldUV = v.uv; // Pass UV for transparency texture
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Use the sprite's UV coordinates instead of screen space
                float2 uv = i.uv;
                
                // Create swirling distortion centered on the sprite
                float time = _Time.y * _SwirlSpeed;
                
                // Calculate swirl angle based on position from center of sprite
                float2 center = float2(0.5, 0.5);
                float2 dir = uv - center;
                float radius = length(dir);
                
                // Swirl angle - the further from center, the more rotation
                float angle = time + radius * _SwirlScale;
                
                // Create spiral pattern
                float2 swirlOffset = float2(
                    cos(angle + _SwirlDensity * uv.y),
                    sin(angle + _SwirlDensity * uv.x)
                ) * radius * _DistortionAmount;
                
                // Add some noise-based distortion for organic feel
                float noiseVal = fbm(uv * _NoiseScale + time * 0.1, 4);
                float2 noiseOffset = float2(
                    cos(noiseVal * 6.28 + time),
                    sin(noiseVal * 6.28 + time * 0.7)
                ) * _DistortionAmount * 0.5;
                
                // Combine distortions
                float2 distortedUV = uv + swirlOffset + noiseOffset;
                
                // Clamp UVs to prevent edge bleeding
                distortedUV = clamp(distortedUV, 0.001, 0.999);
                
                // Sample texture with distortion
                fixed4 col = tex2D(_MainTex, distortedUV);
                
                // Sample transparency mask texture
                float4 transMask = tex2D(_TransparencyTexture, i.worldUV);
                
                // Convert to grayscale (luminance)
                float grayValue = dot(transMask.rgb, float3(0.299, 0.587, 0.114));
                
                // Apply contrast to make the transition sharper or softer
                grayValue = pow(grayValue, _TransparencyContrast);
                
                // Create pulsing fog density based on sprite position
                float fogDensity = 0.7 + 0.3 * sin(time * 0.5 + radius * 3.0);
                fogDensity *= (0.8 + 0.2 * noiseVal);
                
                // Combine grayscale mask with fog density
                float finalAlpha = grayValue * fogDensity * _FogOpacity;
                
                // Clamp alpha to valid range
                finalAlpha = saturate(finalAlpha);
                
                // Apply fog color with calculated alpha
                float4 fogColor = _FogColor;
                fogColor.a = finalAlpha;
                
                // Blend fog with original texture
                col = lerp(col, fogColor, fogColor.a);
                
                return col;
            }
            ENDCG
        }
    }
    
    FallBack "Transparent/VertexLit"
}