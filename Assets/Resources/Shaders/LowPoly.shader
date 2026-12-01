// Second Opinion - flat-shaded low-poly surface shader (Built-in Render Pipeline).
// Colour comes from the vertex colour (already linear). UV2 holds the material:
//   x = emission strength, y = gloss (0..1 shiny, >1.5 = rainy window glass).
Shader "SecondOpinion/LowPoly"
{
    Properties
    {
        _SpecColor ("Specular colour", Color) = (0.55, 0.55, 0.55, 1)
        _Rain ("Rain on glass", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        LOD 200
        Cull Back

        CGPROGRAM
        #pragma surface surf BlinnPhong vertex:vert fullforwardshadows addshadow
        #pragma target 3.0

        float _Rain;

        struct Input
        {
            float4 vc;
            float2 mat;
            float3 worldPos;
        };

        void vert (inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.vc = v.color;
            o.mat = v.texcoord2.xy;
        }

        float hash21 (float2 p)
        {
            p = frac(p * float2(123.34, 456.21));
            p += dot(p, p + 45.32);
            return frac(p.x * p.y);
        }

        void surf (Input IN, inout SurfaceOutput o)
        {
            float3 c = IN.vc.rgb;
            float em = IN.mat.x;
            float gl = IN.mat.y;
            if (gl > 1.5)
            {
                // rain running down a window: thin bright streaks that slide over time
                float2 p = float2(IN.worldPos.x + IN.worldPos.z, IN.worldPos.y);
                float col = floor(p.x * 38.0);
                float speed = 0.35 + hash21(float2(col, 1.7)) * 0.9;
                float y = frac(p.y * 2.2 + _Time.y * speed + hash21(float2(col, 9.1)));
                float streak = smoothstep(0.86, 1.0, y) * step(0.55, hash21(float2(col, 3.3)));
                float drops = step(0.985, hash21(floor(p * float2(60.0, 40.0)) + floor(_Time.y * 0.5)));
                c += (streak * 0.22 + drops * 0.18) * _Rain;
                gl = 0.9;
            }
            o.Albedo = c * (1.0 - saturate(em) * 0.55);
            o.Emission = c * em;
            o.Specular = 0.12 + saturate(gl) * 0.6;
            o.Gloss = saturate(gl) * 0.85;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
