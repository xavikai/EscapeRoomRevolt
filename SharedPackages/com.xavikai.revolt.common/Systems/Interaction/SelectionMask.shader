Shader "Hidden/EscapeRoom/SelectionMask"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "SelectionMask"
            ZWrite Off
            ZTest LEqual
            Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float surfaceDepth = input.positionHCS.z;
                float sceneDepth = SampleSceneDepth(GetNormalizedScreenSpaceUV(input.positionHCS));
                // Allow small differences between the depth copy and this pass on the same surface.
                #if UNITY_REVERSED_Z
                    clip(surfaceDepth - sceneDepth + 0.000002);
                #else
                    clip(sceneDepth - surfaceDepth + 0.000002);
                #endif
                return half4(1, 1, 1, 1);
            }
            ENDHLSL
        }
    }
}
