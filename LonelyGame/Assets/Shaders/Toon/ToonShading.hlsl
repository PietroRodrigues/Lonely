void ToonShading_float(in float3 Normal, in float ToonRampSmoothness, in float3 ClipSpacePos, in float3 WorldPos, in float4 ToonRampTinting,in float ToonRampOffset, out float3 ToonRampOutput, out float3 Direction){
   
   #ifdef SHADERGRAPH_PREVIEW
      ToonRampOutput = float3(0.5,0.5,0);
      Direction = float3(0.5,0.5,0);
   #else
     
     //Pega as cordenadas das sombras
      #if SHADOWS_SCREEN
         half4 shadowCoord = ComputeScreanPos(ClipSpacePos);
      #else
         half4 shadowCoord = TransformWorldToShadowCoord(WorldPos);
      #endif

      // Pega a minha Liz
      #if _MAIN_LIGHT_SHADOWS_CASCADE || _MAIN_LIGHT_SHADOWS
         Light light = GetMainLight(shadowCoord);
      #else
         Light light = GetMainLight();
      #endif

      //produto escalar para toonramp
      half d = dot(Normal, light.direction) * 0.5 + 0.5;

      //toonramp em um passo suave
      half toonRamp = smoothstep(ToonRampOffset, ToonRampOffset+ ToonRampSmoothness, d );
      //toonramp em um passo suave
      toonRamp *= light.shadowAttenuation;

      //adicione luzes e tingimento extra
      ToonRampOutput = light.color * (toonRamp + ToonRampTinting);

      //direção de saída para rimlight
      Direction = light.direction;

   #endif

}