// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

Shader "Custom/FloraSwayWithTint" 
{
    Properties 
    {
        _MainTex ("Texture", 2D) = "white" {}
        _SwayAmount ("Sway Amount", Float) = 1
        _WindSpeed ("Wind Speed", Float) = 1
        _TintColor ("Tint Color", Color) = (1, 1, 1, 1) // NEW: Default white (no tint)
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
            };

            float _SwayAmount;
            float _WindSpeed;
            float4 _TintColor; // NEW: Tint color variable

            v2f vert (appdata_t v) 
            {
                v2f o;

                float yPositionNormalized = (v.vertex.y - unity_ObjectToWorld._m20) / (unity_ObjectToWorld._m21 - unity_ObjectToWorld._m20);
                yPositionNormalized = clamp(yPositionNormalized, 0.0, 1.0);

                float swayAmount = sin(_Time.y * _WindSpeed + v.vertex.y * 2.0) * _SwayAmount * yPositionNormalized;
                v.vertex.x += swayAmount;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;

            fixed4 frag (v2f i) : SV_Target 
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col *= _TintColor; // NEW: Multiply sprite color by the Tint Color
                return col;  // Final color with tint applied
            }
            ENDCG
        }
    }
}
