Shader "Unlit/CircleBlurShader"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Center("Center", Vector) = (0.5, 0.5, 0, 0)
        _Radius("Radius", Range(0.01, 0.5)) = 0.2
        _SoftEdgeSize("Soft Edge Size", Range(0.001, 0.1)) = 0.02
        _AspectRatio("Aspect Ratio", Float) = 1.7777 // Default 16:9
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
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
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Center;
            float _Radius;
            float _SoftEdgeSize;
            float _AspectRatio;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float2 center = _Center.xy;
                
                // Adjust for aspect ratio - stretch the x coordinate
                float2 adjustedUV = float2(uv.x * _AspectRatio, uv.y);
                float2 adjustedCenter = float2(center.x * _AspectRatio, center.y);
                
                // Calculate distance with aspect ratio correction
                float dist = distance(adjustedUV, adjustedCenter) / _AspectRatio;
                
                // Create a clear circle with black outside
                float alpha = smoothstep(_Radius - _SoftEdgeSize, _Radius, dist);
                
                // Output black with calculated alpha
                return fixed4(0, 0, 0, alpha);
            }
            ENDCG
        }
    }
}