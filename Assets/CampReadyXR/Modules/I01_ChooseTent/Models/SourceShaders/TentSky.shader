Shader "Tent/Alpine Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Payload { float4 position : SV_POSITION; float3 direction : TEXCOORD0; };
            float4 _TentSkyZenith, _TentSkyHorizon, _TentSkyRidge;
            Payload vert(appdata_base v)
            {
                Payload o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.direction = v.vertex.xyz;
                return o;
            }
            fixed4 frag(Payload i) : SV_Target
            {
                float3 dir = normalize(i.direction);
                float y = dir.y;
                float az = atan2(dir.x,dir.z);
                float h1 = 0.034 + 0.021 * sin(5*az+0.43) + 0.010 * sin(11*az-1.9)
                    + 0.007 * abs(sin(29*az)) + 0.003 * sin(50*az);
                float h2 = 0.013 + 0.012 * sin(4*az-2.5) + 0.006 * sin(13*az+0.4)
                    + 0.005 * abs(sin(31*az));
                float3 col = lerp(_TentSkyHorizon.rgb, _TentSkyZenith.rgb, pow(saturate(y*2.0),0.67));
                float3 first = lerp(_TentSkyRidge.rgb,_TentSkyHorizon.rgb,0.43);
                col = lerp(col,first,0.76*(1-smoothstep(h1-0.005,h1+0.002,y)));
                float fade = smoothstep(-0.12,0.015,y);
                float3 second = lerp(_TentSkyHorizon.rgb,_TentSkyRidge.rgb,0.56+0.28*fade);
                col = lerp(col,second,1-smoothstep(h2-0.003,h2+0.002,y));
                return fixed4(col,1);
            }
            ENDCG
        }
    }
}