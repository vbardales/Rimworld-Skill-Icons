using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using RimWorld;
using RimWorks.Pickle;
using UnityEngine;
using Verse;

namespace SkillIcons.PickleSteps
{
    /// <summary>
    /// Verifies that animated passions actually advance frames in real time and static passions
    /// stay fixed. Works both with Vanilla Skills Expanded (via PassionDef.Icon) and in vanilla
    /// mode (via VanillaPassionAnimations.SkillUiIcon), with no compile-time VSE reference.
    /// </summary>
    [PickleSteps]
    public class AnimationSteps
    {
        private static Func<Texture2D> ResolveIconGetter(PickleContext ctx, string defName)
        {
            var passionDefType = GenTypes.GetTypeInAnyAssembly("VSE.Passions.PassionDef");
            if (passionDefType != null)
            {
                var dbType = typeof(DefDatabase<>).MakeGenericType(passionDefType);
                var allProp = dbType.GetProperty("AllDefs", BindingFlags.Public | BindingFlags.Static);
                var def = ((IEnumerable)allProp.GetValue(null)).Cast<Def>()
                    .FirstOrDefault(d => d.defName == defName);
                ctx.Require(def != null, $"no PassionDef named '{defName}' is loaded");
                var iconProp = passionDefType.GetProperty("Icon", BindingFlags.Public | BindingFlags.Instance);
                ctx.Require(iconProp != null, "PassionDef.Icon property not found");
                return () => iconProp.GetValue(def) as Texture2D;
            }

            ctx.Require(Enum.TryParse(defName, true, out Passion passion),
                $"VSE is not loaded and '{defName}' is not a vanilla Passion (None, Minor, Major)");
            var vanillaType = GenTypes.GetTypeInAnyAssembly("SkillIcons.VanillaPassionAnimations");
            ctx.Require(vanillaType != null,
                "SkillIcons.VanillaPassionAnimations is not loaded in vanilla mode");
            var method = vanillaType.GetMethod("SkillUiIcon", BindingFlags.Public | BindingFlags.Static,
                null, new[] { typeof(Passion) }, null);
            ctx.Require(method != null, "VanillaPassionAnimations.SkillUiIcon(Passion) not found");
            return () => method.Invoke(null, new object[] { passion }) as Texture2D;
        }

        private static async System.Threading.Tasks.Task<(Texture2D first, Texture2D second)>
            TwoFrames(PickleContext ctx, string defName, int frames)
        {
            var getter = ResolveIconGetter(ctx, defName);
            var first = getter();
            ctx.Require(first != null, $"'{defName}' has no icon at all, animated or not");
            await ctx.WaitFrames(frames);
            return (first, getter());
        }

        [Then("SkillIcons passion {string} shows a different frame after {int} frames")]
        public async System.Threading.Tasks.Task Moves(PickleContext ctx, string defName, int frames)
        {
            var (first, second) = await TwoFrames(ctx, defName, frames);
            ctx.Assert(!ReferenceEquals(first, second),
                $"'{defName}' drew the same texture ({first.name}) {frames} frames apart: its animation is not running");
        }

        [Then("SkillIcons passion {string} shows the same frame after {int} frames")]
        public async System.Threading.Tasks.Task DoesNotMove(PickleContext ctx, string defName, int frames)
        {
            var (first, second) = await TwoFrames(ctx, defName, frames);
            ctx.Assert(ReferenceEquals(first, second),
                $"'{defName}' has no animation, yet it drew '{first.name}' then '{second.name}' {frames} frames apart - " +
                "so a changing texture here does not prove an animation is running");
        }
    }
}
