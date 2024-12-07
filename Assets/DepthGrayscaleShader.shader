Shader "Custom/DepthGrayscale"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" { }
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // Declare the depth texture
            sampler2D _CameraDepthTexture;

            // Structure to pass UV coordinates to fragment shader
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
            };

            // Vertex shader (just passing UV coordinates)
            v2f vert(appdata v)
            {
                v2f o;
                o.uv = v.uv;
                return o;
            }

            // Fragment shader
            float4 frag(v2f i) : SV_Target
            {
                // Sample the depth texture
                float depth = tex2D(_CameraDepthTexture, i.uv).r;

                // Map the depth value to grayscale color
                return float4(depth, depth, depth, 1.0);
            }
            ENDCG
        }
    }

    Fallback "Diffuse"
}
