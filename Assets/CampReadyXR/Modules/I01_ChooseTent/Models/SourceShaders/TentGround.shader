Shader "Tent/Alpine Ground"
{
    Properties { _Color ("Slate and earth", Color) = (0.40,0.41,0.36,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Standard fullforwardshadows
        fixed4 _Color;
        struct Input { float3 worldPos; };

        float sampleHash(float2 p) { return frac(sin(dot(p,float2(79.19,13.17)))*43758.5453); }
        float noise(float2 p)
        {
            float2 id=floor(p), f=frac(p);
            f=f*f*(3-2*f);
            return lerp(lerp(sampleHash(id),sampleHash(id+float2(1,0)),f.x),
                lerp(sampleHash(id+float2(0,1)),sampleHash(id+float2(1,1)),f.x),f.y);
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float2 p = IN.worldPos.xz;
            float rock = noise(p * 1.42) * .62 + noise(p * 5.12) * .26 + noise(p * 17) * .12;
            float grit = noise(p * 84);
            float moss = smoothstep(.47,.70,noise(p * .82) * .73 + noise(p * 3.3) * .27);
            float dust = smoothstep(.38,.74,rock);
            o.Albedo = lerp(_Color.rgb * (0.81 + dust * .36),_Color.rgb * float3(.82,.90,.65),moss * .71)
                * (.94 + grit * .12);
            o.Normal = normalize(float3(ddx(grit) * .095,ddy(grit) * .095,1));
            o.Smoothness = .10;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}