Shader "VeBinh/RosterBackdrop"
{
    Properties { _MainTex("World", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 Frag(v2f_img input) : SV_Target
            {
                float2 uv = input.uv;
                float2 radius = float2(.0032, .0057);
                half3 soft = tex2D(_MainTex, uv).rgb * 4;
                soft += tex2D(_MainTex, uv + float2(radius.x, 0)).rgb * 2;
                soft += tex2D(_MainTex, uv - float2(radius.x, 0)).rgb * 2;
                soft += tex2D(_MainTex, uv + float2(0, radius.y)).rgb * 2;
                soft += tex2D(_MainTex, uv - float2(0, radius.y)).rgb * 2;
                soft += tex2D(_MainTex, uv + radius).rgb + tex2D(_MainTex, uv - radius).rgb;
                radius.x = -radius.x;
                soft += tex2D(_MainTex, uv + radius).rgb + tex2D(_MainTex, uv - radius).rgb;
                soft *= .0625;
                half3 color = lerp(dot(soft, half3(.21, .72, .07)).xxx, soft, .63);
                half vignette = saturate(1 - dot(uv - .5, uv - .5) * 1.3);
                return half4(lerp(half3(.006, .016, .023), color, .111 * vignette), 1);
            }
            ENDCG
        }
    }
}
