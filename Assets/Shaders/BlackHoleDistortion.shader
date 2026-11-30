Shader "Custom/BlackHoleDistortion"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlackHolePosition ("Black Hole Position", Vector) = (0.5, 0.5, 0, 0)
        _DistortionStrength ("Distortion Strength", Range(0, 0.1)) = 0.02
        _DistortionRadius ("Distortion Radius", Range(0, 0.5)) = 0.1
    }
    
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        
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
                float4 grabPos : TEXCOORD1;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            
            float4 _BlackHolePosition;
            float _DistortionStrength;
            float _DistortionRadius;
            
            sampler2D _GrabTexture;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.grabPos = ComputeGrabScreenPos(o.vertex);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                // Calculate vector from pixel to black hole
                float2 uv = i.grabPos.xy / i.grabPos.w;
                float2 dir = _BlackHolePosition.xy - uv;
                float dist = length(dir);
                
                // Apply distortion effect based on distance
                float2 offset = float2(0, 0);
                if (dist < _DistortionRadius && dist > 0.001)
                {
                    // Non-linear distortion (stronger closer to black hole)
                    float factor = 1.0 - (dist / _DistortionRadius);
                    factor = factor * factor; // Square to make the effect stronger near the center
                    offset = normalize(dir) * factor * _DistortionStrength;
                }
                
                // Sample the screen with distortion
                float4 col = tex2D(_GrabTexture, uv + offset);
                return col;
            }
            ENDCG
        }
    }
}