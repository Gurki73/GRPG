Shader "Custom/RegionMask_FogOutside"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _FogStrength ("Fog Strength", Range(0,1)) = 0.4
        _FogColor ("Fog Color", Color) = (0.8,0.85,0.9,1)

        _MaskMinY ("Mask Min Y", Float) = -10
        _MaskMaxY ("Mask Max Y", Float) = 10
        _MaskMinX ("Mask Min X", Float) = -100
        _MaskMaxX ("Mask Max X", Float) = 100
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
                float3 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float _FogStrength;
            float4 _FogColor;

            float _MaskMinY;
            float _MaskMaxY;
            float _MaskMinX;
            float _MaskMaxX;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                half4 col = tex2D(_MainTex, i.uv);

                bool inside =
                    i.worldPos.x >= _MaskMinX &&
                    i.worldPos.x <= _MaskMaxX &&
                    i.worldPos.y >= _MaskMinY &&
                    i.worldPos.y <= _MaskMaxY;

                if (inside)
                {
                    col.rgb = lerp(col.rgb, _FogColor.rgb, _FogStrength);
                }

                return col;
            }
            ENDCG
        }
    }
}
