Shader "Custom/FloraSway" 
{
    Properties 
    {
        _MainTex ("Texture", 2D) = "white" {}
        _SwayAmount ("Sway Amount", Float) = 1
        _WindSpeed ("Wind Speed", Float) = 1
        _TintColor ("Tint Color", Color) = (1, 1, 1, 1)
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
            float4 _TintColor;

            v2f vert (appdata_t v) 
            {
                v2f o;
                float sway = sin(_Time.y * _WindSpeed + v.vertex.y * 2.0) * _SwayAmount;
                v.vertex.x += sway;  // Sway on the X-axis
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;

            fixed4 frag (v2f i) : SV_Target 
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col *= _TintColor; // NEW: Multiply sprite color by the Tint Color
                return col;  // Use the original sprite's color
            }
            ENDCG
        }
    }
}
