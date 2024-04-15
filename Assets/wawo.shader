Shader "Unlit/wawo"
{
    Properties
    {
        _Topcolour("Top gradient Color: ", color) = (1,1,1,1)
        _Bottomcolour("Bottom gradient Color: ", color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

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
                float4 colour : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float height;
            float4 _Topcolour;
            float4 _Bottomcolour;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.colour = lerp(_Bottomcolour,_Topcolour,(v.vertex.y-0)/(15-0));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return i.colour;
            }
            ENDCG
        }
    }
}
