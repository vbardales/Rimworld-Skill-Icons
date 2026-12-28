using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using RimWorld;
using RimWorks.Pickle;
using Verse;

namespace SkillIcons.PickleSteps
{
    /// <summary>
    /// Setting a colonist's skill passion state. Works both with Vanilla Skills Expanded
    /// (PassionDef resolved by reflection so this assembly loads cleanly without VSE) and in
    /// vanilla mode (None/Minor/Major).
    /// </summary>
    [PickleSteps]
    public class PassionSteps
    {
        [Given("SkillIcons sets {string} skill {string} passion to {string}")]
        public void SetPassion(PickleContext ctx, string nickname, string skillDefName, string level)
        {
            var skill = Skill(ctx, nickname, skillDefName);
            ctx.Require(Enum.TryParse(level, true, out Passion passion),
                $"'{level}' is not a Passion - write None, Minor or Major");
            skill.passion = passion;
            ctx.Assert(skill.passion == passion,
                $"setting '{skillDefName}' passion on '{nickname}' did not stick: reads {skill.passion}");
        }

        [Given("SkillIcons clears {string} skill {string} passion")]
        public void ClearPassion(PickleContext ctx, string nickname, string skillDefName)
        {
            Skill(ctx, nickname, skillDefName).passion = Passion.None;
        }

        [Given("SkillIcons grants {string} skill {string} the passion def {string}")]
        public void GrantPassionDef(PickleContext ctx, string nickname, string skillDefName, string passionDefName)
        {
            var passionDefType = GenTypes.GetTypeInAnyAssembly("VSE.Passions.PassionDef");
            ctx.Require(passionDefType != null,
                "VSE.Passions.PassionDef is not loaded: GrantPassionDef requires Vanilla Skills Expanded");

            var pawn = Colonist(ctx, nickname);
            var skill = Skill(ctx, nickname, skillDefName);

            var dbType = typeof(DefDatabase<>).MakeGenericType(passionDefType);
            var getNamed = dbType.GetMethod("GetNamedSilentFail", BindingFlags.Public | BindingFlags.Static);
            var def = getNamed.Invoke(null, new object[] { passionDefName });
            if (def == null)
            {
                var allProp = dbType.GetProperty("AllDefsListForReading", BindingFlags.Public | BindingFlags.Static);
                var all = ((IEnumerable)allProp.GetValue(null)).Cast<Def>().Select(d => d.defName);
                ctx.Require(false, $"no PassionDef is named '{passionDefName}'; installed: " + string.Join(", ", all));
            }

            var indexField = passionDefType.GetField("index", BindingFlags.Public | BindingFlags.Instance);
            var index = Convert.ToByte(indexField.GetValue(def));
            skill.passion = (Passion)index;

            var hediffField = passionDefType.GetField("hediffToAdd", BindingFlags.Public | BindingFlags.Instance);
            var hediffDef = hediffField?.GetValue(def) as HediffDef;
            if (hediffDef != null)
            {
                var hediff = HediffMaker.MakeHediff(hediffDef, pawn);
                pawn.health.AddHediff(hediff);
                ctx.Require(pawn.health.hediffSet.HasHediff(hediffDef),
                    $"granting '{hediffDef.defName}' to '{nickname}' did not take");
            }
        }

        internal static Pawn Colonist(PickleContext ctx, string nickname)
        {
            var pawn = PawnsFinder.AllMaps_FreeColonists.FirstOrDefault(p =>
                string.Equals(p.Name?.ToStringShort, nickname, StringComparison.OrdinalIgnoreCase));
            ctx.Require(pawn != null, $"no free colonist is called '{nickname}'");
            return pawn;
        }

        private static SkillRecord Skill(PickleContext ctx, string nickname, string skillDefName)
        {
            var pawn = Colonist(ctx, nickname);
            var def = DefDatabase<SkillDef>.GetNamedSilentFail(skillDefName);
            ctx.Require(def != null, $"no skill is named '{skillDefName}'");
            var record = pawn.skills?.GetSkill(def);
            ctx.Require(record != null, $"'{nickname}' has no skill record for '{skillDefName}'");
            return record;
        }
    }
}
