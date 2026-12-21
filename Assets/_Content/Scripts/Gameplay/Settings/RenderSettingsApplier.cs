using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Content.Scripts.Gameplay.Settings
{
    public sealed class RenderSettingsApplier : ISettingsApplier
    {
        public void Apply(GameSettings settings)
        {
            var pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

            if (pipeline != null)
                pipeline.msaaSampleCount = (int)settings.AntiAliasing;

            var camera = Camera.main;

            if (camera == null)
                return;

            camera.GetUniversalAdditionalCameraData().renderPostProcessing = settings.PostEffects;
        }
    }
}