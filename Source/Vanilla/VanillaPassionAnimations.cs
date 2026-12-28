using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace SkillIcons;

[StaticConstructorOnStartup]
public static class VanillaPassionAnimations
{
    private const int MinorFrameCount = 16;
    private const int MajorFrameCount = 16;
    private const float FramesPerSecond = 10f;

    private static readonly Dictionary<string, Texture2D[]> Frames = new(StringComparer.Ordinal);
    private static readonly HashSet<string> Missing = new(StringComparer.Ordinal);

    private static readonly FieldInfo LevelLabelWidthField =
        AccessTools.Field(typeof(SkillUI), "levelLabelWidth");

    private static Texture2D noneIcon;
    private static bool noneIconTried;
    private static Texture2D NoneIcon
    {
        get
        {
            if (noneIconTried) return noneIcon;
            noneIconTried = true;
            noneIcon = ContentFinder<Texture2D>.Get("Passions/PassionNone", false);
            return noneIcon;
        }
    }

    private static Texture2D minorGrayIcon;
    private static bool minorGrayTried;
    private static Texture2D MinorGrayIcon
    {
        get
        {
            if (minorGrayTried) return minorGrayIcon;
            minorGrayTried = true;
            minorGrayIcon = ContentFinder<Texture2D>.Get("UI/Icons/PassionMinorGray", false)
                ?? WidgetsWork.PassionWorkboxMinorIcon;
            return minorGrayIcon;
        }
    }

    private static Texture2D majorGrayIcon;
    private static bool majorGrayTried;
    private static Texture2D MajorGrayIcon
    {
        get
        {
            if (majorGrayTried) return majorGrayIcon;
            majorGrayTried = true;
            majorGrayIcon = ContentFinder<Texture2D>.Get("UI/Icons/PassionMajorGray", false)
                ?? WidgetsWork.PassionWorkboxMajorIcon;
            return majorGrayIcon;
        }
    }

    static VanillaPassionAnimations()
    {
        var harmony = new Harmony("nelim.skillicons");

        harmony.Patch(
            AccessTools.Method(typeof(SkillUI), nameof(SkillUI.DrawSkill), new[]
            {
                typeof(SkillRecord), typeof(Rect), typeof(SkillUI.SkillDrawMode), typeof(string)
            }),
            transpiler: new HarmonyMethod(typeof(VanillaSkillUiPatch), nameof(VanillaSkillUiPatch.Transpiler)),
            postfix: new HarmonyMethod(typeof(VanillaSkillUiPatch), nameof(VanillaSkillUiPatch.Postfix)));

        harmony.Patch(
            AccessTools.Method(typeof(WidgetsWork), "DrawWorkBoxBackground"),
            transpiler: new HarmonyMethod(typeof(VanillaWorkTabPatch), nameof(VanillaWorkTabPatch.Transpiler)),
            postfix: new HarmonyMethod(typeof(VanillaWorkTabPatch), nameof(VanillaWorkTabPatch.Postfix)));
    }

    public static Texture2D SkillUiMinorIcon() => AnimatedOrFallback("PassionMinor", MinorFrameCount, SkillUI.PassionMinorIcon);

    public static Texture2D SkillUiMajorIcon() => AnimatedOrFallback("PassionMajor", MajorFrameCount, SkillUI.PassionMajorIcon);

    public static Texture2D SkillUiIcon(Passion passion) => passion switch
    {
        Passion.Minor => SkillUiMinorIcon(),
        Passion.Major => SkillUiMajorIcon(),
        _ => SkillIconsMod.Settings?.showNonePassion == true ? NoneIcon : null
    };

    public static Texture2D WorkBoxMinorIcon() => WorkBoxIcon(Passion.Minor);

    public static Texture2D WorkBoxMajorIcon() => WorkBoxIcon(Passion.Major);

    public static Texture2D WorkBoxIcon(Passion passion)
    {
        if (passion == Passion.None)
            return SkillIconsMod.Settings?.showNonePassion == true ? NoneIcon : null;

        if (EnCouleur(passion))
            return SkillUiIcon(passion);

        return passion == Passion.Major
            ? MajorGrayIcon
            : MinorGrayIcon;
    }

    private static bool EnCouleur(Passion passion)
    {
        switch (SkillIconsMod.Settings?.workTabMode ?? SkillIconsSettings.ModeMixte)
        {
            case SkillIconsSettings.ModeCouleur: return true;
            case SkillIconsSettings.ModeGris: return false;
            // Matches VSE mode: Major has learnRateFactor > 1f (1.5x), Minor is 1.0x.
            default: return passion == Passion.Major;
        }
    }

    public static void DrawWorkBoxPassion(Rect rect, Texture texture)
    {
        if (texture == null) return;
        var s = SkillIconsMod.Settings?.workTabScale ?? 1f;
        if (s > 1.001f)
        {
            var centre = rect.center;
            rect = new Rect(0f, 0f, rect.width * s, rect.height * s) { center = centre };
        }

        var avant = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, SkillIconsMod.Settings?.workTabOpacity ?? 1f);
        GUI.DrawTexture(rect, texture);
        GUI.color = avant;
    }

    internal static void DrawSkillNonePassion(SkillRecord skill, Rect holdingRect)
    {
        if (SkillIconsMod.Settings?.showNonePassion != true) return;
        if (skill == null || skill.passion != Passion.None || skill.TotallyDisabled) return;
        var tex = NoneIcon;
        if (tex == null) return;

        var labelWidth = LevelLabelWidthField?.GetValue(null) is float lw ? lw : 0f;
        var x = holdingRect.x + 6f + labelWidth + 4f;
        var y = holdingRect.y + (holdingRect.height - 24f) / 2f;
        GUI.DrawTexture(new Rect(x, y, 24f, 24f), tex);
    }

    internal static void DrawWorkBoxNonePassion(Rect rect, Pawn p, WorkTypeDef workDef)
    {
        if (SkillIconsMod.Settings?.showNonePassion != true) return;
        if (p?.skills == null || workDef == null || p.WorkTypeIsDisabled(workDef)) return;
        if (p.skills.MaxPassionOfRelevantSkillsFor(workDef) != Passion.None) return;
        var tex = NoneIcon;
        if (tex == null) return;

        DrawWorkBoxPassion(rect, tex);
    }

    private static Texture2D AnimatedOrFallback(string assetKey, int frameCount, Texture2D fallback)
    {
        if (SkillIconsMod.Settings?.enabled != true) return fallback;
        var frames = GetFrames(assetKey, frameCount);
        if (frames == null || frames.Length == 0) return fallback;

        var speed = Mathf.Clamp(SkillIconsMod.Settings.speed, 0.5f, 1.5f);
        var index = Mathf.FloorToInt(Time.realtimeSinceStartup * FramesPerSecond * speed) % frames.Length;
        return frames[index];
    }

    private static Texture2D[] GetFrames(string assetKey, int frameCount)
    {
        if (Frames.TryGetValue(assetKey, out var cached)) return cached;
        if (Missing.Contains(assetKey)) return null;

        var loaded = new Texture2D[frameCount];
        for (var i = 0; i < loaded.Length; i++)
        {
            var path = $"Passions/Animated/{assetKey}_{i:00}";
            loaded[i] = ContentFinder<Texture2D>.Get(path, false);
            if (loaded[i] == null)
            {
                Missing.Add(assetKey);
                return null;
            }
        }

        Frames[assetKey] = loaded;
        return loaded;
    }
}

public static class VanillaSkillUiPatch
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var minorField = AccessTools.Field(typeof(SkillUI), nameof(SkillUI.PassionMinorIcon));
        var majorField = AccessTools.Field(typeof(SkillUI), nameof(SkillUI.PassionMajorIcon));
        var minorGetter = AccessTools.Method(typeof(VanillaPassionAnimations), nameof(VanillaPassionAnimations.SkillUiMinorIcon));
        var majorGetter = AccessTools.Method(typeof(VanillaPassionAnimations), nameof(VanillaPassionAnimations.SkillUiMajorIcon));

        var remplaces = 0;
        foreach (var instruction in instructions)
        {
            if (instruction.LoadsField(minorField))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = minorGetter;
                remplaces++;
            }
            else if (instruction.LoadsField(majorField))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = majorGetter;
                remplaces++;
            }
            yield return instruction;
        }

        if (remplaces == 0)
            Log.Warning("[SkillIcons] No load of SkillUI.PassionMinorIcon/PassionMajorIcon found in "
                + "SkillUI.DrawSkill: vanilla passion animations will not play.");
    }

    public static void Postfix(SkillRecord skill, Rect holdingRect)
    {
        VanillaPassionAnimations.DrawSkillNonePassion(skill, holdingRect);
    }
}

public static class VanillaWorkTabPatch
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var minorField = AccessTools.Field(typeof(WidgetsWork), nameof(WidgetsWork.PassionWorkboxMinorIcon));
        var majorField = AccessTools.Field(typeof(WidgetsWork), nameof(WidgetsWork.PassionWorkboxMajorIcon));
        var minorGetter = AccessTools.Method(typeof(VanillaPassionAnimations), nameof(VanillaPassionAnimations.WorkBoxMinorIcon));
        var majorGetter = AccessTools.Method(typeof(VanillaPassionAnimations), nameof(VanillaPassionAnimations.WorkBoxMajorIcon));
        var ourDraw = AccessTools.Method(typeof(VanillaPassionAnimations), nameof(VanillaPassionAnimations.DrawWorkBoxPassion));

        static bool EstDessinTexture(CodeInstruction ci)
        {
            if (ci.operand is not MethodInfo m) return false;
            if (m.DeclaringType != typeof(GUI) || m.Name != nameof(GUI.DrawTexture)) return false;
            var p = m.GetParameters();
            return p.Length == 2
                && p[0].ParameterType == typeof(Rect)
                && typeof(Texture).IsAssignableFrom(p[1].ParameterType);
        }

        var attendDessin = false;
        var remplaces = 0;
        var dessinsDetournes = 0;
        foreach (var instruction in instructions)
        {
            if (instruction.LoadsField(minorField))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = minorGetter;
                attendDessin = true;
                remplaces++;
            }
            else if (instruction.LoadsField(majorField))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = majorGetter;
                attendDessin = true;
                remplaces++;
            }
            else if (attendDessin && EstDessinTexture(instruction))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = ourDraw;
                attendDessin = false;
                dessinsDetournes++;
            }
            yield return instruction;
        }

        if (remplaces == 0)
            Log.Warning("[SkillIcons] No load of WidgetsWork.PassionWorkboxMinorIcon/MajorIcon found in "
                + "DrawWorkBoxBackground: Work tab passion icons will stay vanilla.");
        else if (dessinsDetournes == 0)
            Log.Warning("[SkillIcons] WorkBox passion icon hijacked " + remplaces + " times, but no "
                + "recognised draw call followed: Work tab size and opacity settings will have no effect.");
    }

    public static void Postfix(Rect rect, Pawn p, WorkTypeDef workDef)
    {
        VanillaPassionAnimations.DrawWorkBoxNonePassion(rect, p, workDef);
    }
}
