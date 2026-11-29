Shader "Custom/UVRevealShader"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _RevealAmount ("Reveal Amount", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" }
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
            float _RevealAmount;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                // Determine the reveal threshold based on UV coordinates and _RevealAmount
                float threshold = _RevealAmount;
                float mask = step(i.uv.y, threshold); // Reveal from top to bottom

                half4 color = tex2D(_MainTex, i.uv);
                return color * mask;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
