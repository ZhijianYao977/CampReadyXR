Shader "Tent/Insect Net"
{
    Properties
    {
        _Color ("Thread tint", Color) = (0.64,0.66,0.60,1)
        _CellScale ("Mesh cells per metre", Range(30,200)) = 133
        _TentTransmission ("Lantern transmission", Float) = 0
        [HideInInspector] _TentLampPower ("Lantern power", Float) = 0
        [HideInInspector] _TentLampWorld ("Lantern position", Vector) = (0,0,0,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+8" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            struct Vertex { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD1; };
            struct Payload
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                half3 normal : TEXCOORD2;
                UNITY_FOG_COORDS(3)
            };
            fixed4 _Color;
            float _CellScale, _TentLampPower, _TentTransmission;
            float4 _TentLampWorld;
            Payload vert(Vertex v)
            {
                Payload o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.world = mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                UNITY_TRANSFER_FOG(o,o.position);
                return o;
            }
            fixed4 frag(Payload i) : SV_Target
            {
                float2 uv = mul(float2x2(0.86,-0.5,0.5,0.86),i.uv) * _CellScale;
                float2 d = abs(frac(uv + 0.5) - 0.5);
                float2 aa = clamp(fwidth(uv), 0.008, 0.30);
                float2 wires = 1.0 - smoothstep(0.063 - aa * 0.64, 0.063 + aa * 0.64, d);
                float wire = max(wires.x,wires.y);
                wire = lerp(wire,0.28,saturate((max(fwidth(uv).x,fwidth(uv).y) - 0.19) * 2.6));
                half3 n = normalize(i.normal);
                float diffuse = 0.34 + saturate(abs(dot(n, _WorldSpaceLightPos0.xyz))) * 0.65;
                half3 light = UNITY_LIGHTMODEL_AMBIENT.rgb * 1.55 + _LightColor0.rgb * diffuse;
                float3 ray = i.world - _TentLampWorld.xyz;
                float dist = dot(ray,ray);
                half3 glow = float3(1.0,0.41,0.13) * _TentLampPower * _TentTransmission
                    * exp(-dist * 1.6) / (0.4 + dist * 4.0);
                fixed4 col = fixed4(_Color.rgb * light + glow, 0.16 + wire * 0.54);
                UNITY_APPLY_FOG(i.fogCoord,col);
                return col;
            }
            ENDCG
        }
    }
}