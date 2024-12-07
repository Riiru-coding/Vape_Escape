Shader "Custom/DepthOfField_Mobile"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _FocusDistance ("Focus Distance", Float) = 5.0
        _BlurIntensity ("Blur Intensity", Float) = 2.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _CameraDepthTexture;

            float _FocusDistance;
            float _BlurIntensity;

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 pos : SV_POSITION;
            };

            v2f vert (appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float sceneDepth = Linear01Depth(tex2D(_CameraDepthTexture, i.uv).r);
                float focusRange = abs(_FocusDistance - sceneDepth);
                float blurAmount = saturate(focusRange * _BlurIntensity);

                float2 offset1 = float2(blurAmount / 700.0, 0);
                float2 offset2 = float2(0, blurAmount / 700.0);

                fixed4 color = tex2D(_MainTex, i.uv);
                color += tex2D(_MainTex, i.uv + offset1);
                color += tex2D(_MainTex, i.uv - offset1);
                color += tex2D(_MainTex, i.uv + offset2);
                color += tex2D(_MainTex, i.uv - offset2);

                return color / 5;
            }
            ENDCG
        }
    }
}
