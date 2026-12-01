// Second Opinion - soft additive light halos. Each glow is a quad whose four
// vertices sit at its centre; TEXCOORD0.xy is the corner (-1..1), .z the size.
// The vertex shader spreads the corners in view space, so halos always face the camera.
Shader "SecondOpinion/Glow"
{
    Properties { }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend One One
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };

            v2f vert (appdata v)
            {
                v2f o;
                float3 vp = UnityObjectToViewPos(v.vertex.xyz);
                vp.xy += v.uv.xy * v.uv.z;
                o.pos = mul(UNITY_MATRIX_P, float4(vp, 1.0));
                o.color = v.color;
                o.uv = v.uv.xy;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float d = saturate(1.0 - length(i.uv));
                float a = d * d * (3.0 - 2.0 * d);
                float3 c = i.color.rgb * i.color.a * a;
                UNITY_APPLY_FOG_COLOR(i.fogCoord, c, fixed4(0, 0, 0, 0));
                return float4(c, 1.0);
            }
            ENDCG
        }
    }
}
