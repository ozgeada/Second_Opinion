// Second Opinion - two-colour gradient sky (used as the skybox material).
Shader "SecondOpinion/SkyGradient"
{
    Properties
    {
        _Top ("Top", Color) = (0.43, 0.53, 0.61, 1)
        _Bottom ("Horizon", Color) = (0.72, 0.76, 0.78, 1)
        _Ground ("Below horizon", Color) = (0.3, 0.3, 0.3, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Top, _Bottom, _Ground;
            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float y = normalize(i.dir).y;
                fixed4 up = lerp(_Bottom, _Top, saturate(pow(saturate(y), 0.6)));
                fixed4 down = lerp(_Bottom, _Ground, saturate(-y * 3.0));
                return y >= 0 ? up : down;
            }
            ENDCG
        }
    }
}
