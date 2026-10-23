Shader "SpaceDibeblos/HueShiftSprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
        _HueShift ("Hue shift", Range(-180, 180)) = 0
        _Saturation ("Saturation", Range(0, 2)) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment PaletteSpriteFrag
            #pragma target 2.0
            #pragma multi_compile_instancing
            #pragma multi_compile _ PIXELSNAP_ON
            #include "UnitySprites.cginc"

            float _HueShift;
            float _Saturation;

            fixed4 PaletteSpriteFrag(v2f IN) : SV_Target
            {
                fixed4 color = SampleSpriteTexture(IN.texcoord) * IN.color;
                float angle = radians(_HueShift);
                float cosine = cos(angle);
                float sine = sin(angle);
                const float3 axis = float3(0.577350269, 0.577350269, 0.577350269);
                float3 shifted = color.rgb * cosine
                    + cross(axis, color.rgb) * sine
                    + axis * dot(axis, color.rgb) * (1.0 - cosine);
                float luminance = dot(shifted, float3(0.2126, 0.7152, 0.0722));
                color.rgb = saturate(lerp(luminance.xxx, shifted, _Saturation));
                color.rgb *= color.a;
                return color;
            }
            ENDCG
        }
    }
}
