Shader "Custom/EdgeCoverGradientFade"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _GradientStart ("Gradient Start", Range(0, 1)) = 0.95   // Adjusted default start point
        _GradientEnd ("Gradient End", Range(0, 1)) = 1.0    // Adjusted default end point
        _StartOpacity ("Start Opacity", Range(0, 1)) = 1.0     // Opacity at start of the gradient
        _EndOpacity ("End Opacity", Range(0, 1)) = 0.55         // Opacity at the end of the gradient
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
            float _GradientStart;
            float _GradientEnd;
            float _StartOpacity;
            float _EndOpacity;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                half4 texColor = tex2D(_MainTex, i.uv);

                float gradientFactor = saturate((i.uv.y - _GradientStart) / (_GradientEnd - _GradientStart));

                float opacity = lerp(_StartOpacity, _EndOpacity, gradientFactor);

                texColor.a *= opacity;
                return texColor;
            }
            ENDCG
        }
    }
    FallBack "Unlit/Transparent"
}

