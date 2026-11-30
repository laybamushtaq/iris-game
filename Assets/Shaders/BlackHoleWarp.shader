Shader "Custom/BlackHoleWarp"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Center ("Center", Vector) = (0.5, 0.5, 0, 0)
        _Radius ("Radius", Range(0, 1)) = 0.2
        _Strength ("Strength", Range(0, 1)) = 0.1
    }
    
    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always
        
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
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            sampler2D _MainTex;
            float4 _Center;
            float _Radius;
            float _Strength;
            
            fixed4 frag (v2f i) : SV_Target
            {
                float2 dir = _Center.xy - i.uv;
                float dist = length(dir);
                
                float2 offset = float2(0, 0);
                if(dist < _Radius) {
                    float power = (1.0 - dist/_Radius);
                    float strength = power * power * _Strength;
                    offset = dir * strength;
                }
                
                fixed4 col = tex2D(_MainTex, i.uv + offset);
                return col;
            }
            ENDCG
        }
    }
}