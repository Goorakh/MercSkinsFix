using System;
using System.Collections;
using System.Collections.Generic;
using HG;
using RoR2;
using UnityEngine;

namespace MercSkinsFix
{
    public static class RebakeSkin
    {
        static readonly Dictionary<SkinDefParams, (CharacterModel.RendererInfo[] RendererInfos, SkinDefParams.MeshReplacement[] MeshReplacements)> _originalSkinData = [];

        public static void SetApplyToSkin(SkinDef skin, bool apply)
        {
            // SkinCatalog creates params for skins that only use the obsolete SkinDef fields, so modded skins are always baked from these
            SkinDefParams skinDefParams = skin.skinDefParams;
            if (!skinDefParams || apply == _originalSkinData.ContainsKey(skinDefParams))
                return;

            if (apply)
            {
                _originalSkinData.Add(skinDefParams, (skinDefParams.rendererInfos, skinDefParams.meshReplacements));
                ApplyPreDevotionRenderers(skin, skinDefParams);
            }
            else
            {
                (skinDefParams.rendererInfos, skinDefParams.meshReplacements) = _originalSkinData[skinDefParams];
                _originalSkinData.Remove(skinDefParams);
            }

            if (skin.runtimeSkin != null)
            {
                RebakeSkinAsync(skin);
            }
        }

        static void ApplyPreDevotionRenderers(SkinDef skin, SkinDefParams skinDefParams)
        {
            GameObject modelRoot = BodyCatalog.FindBodyPrefab("MercBody").GetComponent<ModelLocator>().modelTransform.gameObject;

            Renderer[] renderers = modelRoot.GetComponentsInChildren<Renderer>(true);

            Renderer[] preDevotionRenderersList = [
                modelRoot.transform.Find("MercArmature/ROOT/base/stomach/chest/PreDashEffect/ContractingEnergy")?.GetComponent<Renderer>(),
                modelRoot.transform.Find("MercArmature/ROOT/base/stomach/chest/PreDashEffect/FireEmission")?.GetComponent<Renderer>(),
                modelRoot.transform.Find("MercArmature/ROOT/base/stomach/chest/PreDashEffect/BrightRing")?.GetComponent<Renderer>(),
                modelRoot.transform.Find("MercMesh")?.GetComponent<Renderer>(),
                modelRoot.transform.Find("MercSwordMesh")?.GetComponent<Renderer>(),
            ];

            // The original arrays are restored when the fix is turned off, and can be shared with the skin this one was copied from, don't modify them in place
            skinDefParams.rendererInfos = ArrayUtils.Clone(skinDefParams.rendererInfos);
            skinDefParams.meshReplacements = ArrayUtils.Clone(skinDefParams.meshReplacements);

            for (int i = 0; i < skinDefParams.rendererInfos.Length; i++)
            {
                ref CharacterModel.RendererInfo rendererInfo = ref skinDefParams.rendererInfos[i];
                if (!rendererInfo.renderer)
                    continue;

                int rendererIndex = Array.IndexOf(renderers, rendererInfo.renderer);
                if (rendererIndex >= 0 && rendererIndex < preDevotionRenderersList.Length)
                {
                    Log.Info($"Changing {skin.name} RendererInfo renderer {rendererInfo.renderer} -> {preDevotionRenderersList[rendererIndex]}");
                    rendererInfo.renderer = preDevotionRenderersList[rendererIndex];
                }
            }

            for (int i = 0; i < skinDefParams.meshReplacements.Length; i++)
            {
                ref SkinDefParams.MeshReplacement meshReplacement = ref skinDefParams.meshReplacements[i];
                if (!meshReplacement.renderer)
                    continue;

                int rendererIndex = Array.IndexOf(renderers, meshReplacement.renderer);
                if (rendererIndex >= 0 && rendererIndex < preDevotionRenderersList.Length)
                {
                    Log.Info($"Changing {skin.name} MeshReplacement renderer {meshReplacement.renderer} -> {preDevotionRenderersList[rendererIndex]}");
                    meshReplacement.renderer = preDevotionRenderersList[rendererIndex];
                }
            }
        }

        public static void RebakeSkinAsync(SkinDef orig)
        {
            orig._runtimeSkin = null;

            // cursed
            IEnumerator enumerator = orig.BakeAsync();
            while (enumerator.MoveNext())
            {
            }
        }
    }
}
