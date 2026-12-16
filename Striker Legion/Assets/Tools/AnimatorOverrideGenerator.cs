using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System;
using System.Collections.Generic;
using System.IO;

public class AnimatorOverrideGenerator : EditorWindow
{
    private AnimatorController baseController;
    private DefaultAsset animationFolder;
    private DefaultAsset outputFolder;

    [MenuItem("Tools/Animation/Generate Override Controllers")]
    private static void Open()
    {
        GetWindow<AnimatorOverrideGenerator>("Override Generator");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Animator Override Generator", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Animation clips should be named <CharacterName>_<ActionName>. " +
            "For example, Leopard_Attack replaces the base controller's Elephant_Attack clip.",
            MessageType.Info);

        baseController = (AnimatorController)EditorGUILayout.ObjectField(
            "Base Controller", baseController, typeof(AnimatorController), false);
        animationFolder = (DefaultAsset)EditorGUILayout.ObjectField(
            "Animation Folder", animationFolder, typeof(DefaultAsset), false);
        outputFolder = (DefaultAsset)EditorGUILayout.ObjectField(
            "Output Folder", outputFolder, typeof(DefaultAsset), false);

        EditorGUILayout.Space();

        string animationPath = animationFolder != null
            ? AssetDatabase.GetAssetPath(animationFolder)
            : string.Empty;
        string outputPath = outputFolder != null
            ? AssetDatabase.GetAssetPath(outputFolder)
            : string.Empty;

        bool validInputs = baseController != null &&
                           AssetDatabase.IsValidFolder(animationPath) &&
                           AssetDatabase.IsValidFolder(outputPath);
        GUI.enabled = validInputs;

        if (GUILayout.Button("Generate Override Controllers"))
            Generate(animationPath, outputPath);

        GUI.enabled = true;
    }

    private void Generate(string animationPath, string outputPath)
    {
        if (baseController == null)
        {
            EditorUtility.DisplayDialog("Missing Base Controller", "Choose an Animator Controller.", "OK");
            return;
        }

        if (!AssetDatabase.IsValidFolder(animationPath) || !AssetDatabase.IsValidFolder(outputPath))
        {
            EditorUtility.DisplayDialog("Invalid Folder", "Choose valid animation and output folders.", "OK");
            return;
        }

        var baseOverrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
        var probe = new AnimatorOverrideController(baseController);
        probe.GetOverrides(baseOverrides);
        DestroyImmediate(probe);

        var baseClips = new List<AnimationClip>();
        foreach (KeyValuePair<AnimationClip, AnimationClip> pair in baseOverrides)
        {
            if (pair.Key != null && !baseClips.Contains(pair.Key))
                baseClips.Add(pair.Key);
        }

        if (baseClips.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "No Base Animation Clips",
                "The base controller does not contain any animation clips to replace.",
                "OK");
            return;
        }

        // Find imported clips in models, then match their action suffix to the base clip.
        // The shared controller may use names like Elephant_Attack while another character's
        // corresponding model clip is named Leopard_Attack.
        string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { animationPath });
        var replacementsByCharacter = new Dictionary<string, Dictionary<AnimationClip, AnimationClip>>(
            StringComparer.OrdinalIgnoreCase);

        foreach (string guid in modelGuids)
        {
            string modelPath = AssetDatabase.GUIDToAssetPath(guid);
            foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(modelPath))
            {
                AnimationClip replacement = asset as AnimationClip;
                // Unity imports synthetic preview clips with the real clip name appended,
                // for example "__preview__Elephant_Attack". Never use these as replacements.
                if (replacement == null || replacement.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
                    continue;

                foreach (AnimationClip baseClip in baseClips)
                {
                    string actionName = GetActionName(baseClip.name);
                    string suffix = "_" + actionName;
                    if (!replacement.name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                        continue;

                    string character = replacement.name.Substring(0, replacement.name.Length - suffix.Length);
                    if (string.IsNullOrWhiteSpace(character))
                        continue;

                    if (!replacementsByCharacter.TryGetValue(character, out var characterReplacements))
                    {
                        characterReplacements = new Dictionary<AnimationClip, AnimationClip>();
                        replacementsByCharacter.Add(character, characterReplacements);
                    }

                    if (characterReplacements.TryGetValue(baseClip, out AnimationClip previous) && previous != replacement)
                    {
                        Debug.LogWarning(
                            $"More than one clip matches {character}_{baseClip.name}. " +
                            $"Keeping '{previous.name}' and skipping '{replacement.name}'.", replacement);
                        continue;
                    }

                    characterReplacements[baseClip] = replacement;
                }
            }
        }

        if (replacementsByCharacter.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "No Matching Clips",
                "No animation clips matched the naming pattern <CharacterName>_<ActionName> " +
                "for actions used by clips in the base controller.",
                "OK");
            return;
        }

        int generated = 0;
        foreach (KeyValuePair<string, Dictionary<AnimationClip, AnimationClip>> characterEntry in replacementsByCharacter)
        {
            var controller = new AnimatorOverrideController(baseController);
            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            controller.GetOverrides(overrides);

            for (int i = 0; i < overrides.Count; i++)
            {
                AnimationClip original = overrides[i].Key;
                if (original != null && characterEntry.Value.TryGetValue(original, out AnimationClip replacement))
                {
                    overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(original, replacement);
                }
            }
            controller.ApplyOverrides(overrides);

            string safeName = MakeSafeFileName(characterEntry.Key);
            string assetPath = $"{outputPath}/{safeName}.overrideController";
            AnimatorOverrideController existing = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(assetPath);

            if (existing != null)
            {
                existing.runtimeAnimatorController = baseController;
                existing.ApplyOverrides(overrides);
                EditorUtility.SetDirty(existing);
                DestroyImmediate(controller);
            }
            else if (AssetDatabase.LoadMainAssetAtPath(assetPath) != null)
            {
                Debug.LogError($"Cannot create '{assetPath}' because another asset already uses that path.");
                DestroyImmediate(controller);
                continue;
            }
            else
            {
                AssetDatabase.CreateAsset(controller, assetPath);
            }

            generated++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Generated or updated {generated} Animator Override Controllers in '{outputPath}'.");
        EditorUtility.DisplayDialog(
            "Generation Complete",
            $"Generated or updated {generated} override controller(s).",
            "OK");
    }

    private static string MakeSafeFileName(string name)
    {
        foreach (char invalid in Path.GetInvalidFileNameChars())
            name = name.Replace(invalid, '_');
        return name.Trim();
    }

    private static string GetActionName(string clipName)
    {
        int separator = clipName.IndexOf('_');
        return separator >= 0 && separator < clipName.Length - 1
            ? clipName.Substring(separator + 1)
            : clipName;
    }
}
