Shader "Tent/Woven Fabric"
{
    Properties
    {
        _Color ("Fabric", Color) = (0.62,0.57,0.46,1)
        _ThreadScale ("Threads per metre", Range(20,180)) = 105
        [HideInInspector] _WeaveMap ("UV scale", 2D) = "white" {}
        _Weave ("Weave relief", Range(0,0.25)) = 0.12
        _Smoothness ("Smoothness", Range(0,1)) = 0.16
        _TentTransmission ("Lantern transmission", Range(0,1.6)) = 0
        [HideInInspector] _TentLampPower ("Lantern power", Float) = 0
        [HideInInspector] _TentLampWorld ("Lantern position", Vector) = (0,0,0,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Standard fullforwardshadows addshadow
        fixed4 _Color;
        half _ThreadScale, _Weave, _Smoothness, _TentTransmission, _TentLampPower;
        float4 _TentLampWorld;

        struct Input
        {
            float2 uv2_WeaveMap;
            float3 worldPos;
            float facing : VFACE;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float2 coord = IN.uv2_WeaveMap * _ThreadScale;
            float2 blur = fwidth(coord);
            float2 detail = saturate(1.0 - blur * 1.6);
            float a = sin(coord.x * 6.2831853) * detail.x;
            float b = sin(coord.y * 6.2831853) * detail.y;
            float ripstop = sin(coord.x * 1.0472) * sin(coord.y * 1.0472)
                * saturate(1.0 - max(blur.x, blur.y) * 0.6);
            float weave = 1.0 + _Weave * (0.24 * a + 0.24 * b + 0.21 * a * b + 0.19 * ripstop);
            o.Albedo = _Color.rgb * weave;
            o.Normal = float3(a * _Weave * 0.13, b * _Weave * 0.13, IN.facing >= 0 ? 1.0 : -1.0);
            o.Smoothness = _Smoothness;
            float3 delta = IN.worldPos - _TentLampWorld.xyz;
            delta *= float3(1.0, 0.94, 0.82);
            float d2 = dot(delta, delta);
            float glow = exp(-d2 * 1.46) / (0.37 + d2 * 3.6);
            float3 warmth = float3(1.0, 0.367, 0.101);
            float pigmentation = dot(_Color.rgb, float3(0.299,0.587,0.114));
            o.Emission = warmth * _TentLampPower * _TentTransmission * glow * 2.43
                * (0.43 + pigmentation * 0.53) * weave;
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}