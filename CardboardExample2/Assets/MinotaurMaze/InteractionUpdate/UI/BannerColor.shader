Shader "MinotaurMaze/Banner Color"
{
    Properties { _Color ("Color", Color) = (0.7, 0.04, 0.07, 1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            struct Vertex { float4 position : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Pixel { float4 position : SV_POSITION; UNITY_VERTEX_OUTPUT_STEREO };
            fixed4 _Color;
            Pixel vert(Vertex input)
            {
                Pixel output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_OUTPUT(Pixel, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.position = UnityObjectToClipPos(input.position);
                return output;
            }
            fixed4 frag(Pixel input) : SV_Target { return _Color; }
            ENDCG
        }
    }
}
