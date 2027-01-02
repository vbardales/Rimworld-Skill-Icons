# Changelog

Format inspired by [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
This file serves the repository and the writing of Steam patch notes; RimWorld does not display it in game.

## [1.2.0] - 2027-01-02

### Added

- RimWorld 1.7 support, declared in `Mod/About/About.xml`. The same assemblies serve 1.6 and 1.7, with or without Vanilla Skills Expanded.

## [1.1.0] - 2026-12-28

### Added

- Standalone vanilla mode without Vanilla Skills Expanded: `loadFolders.xml` now loads `1.6/VSE/Assemblies/SkillIcons.dll` when `vanillaexpanded.skills` is active and `1.6/Vanilla/Assemblies/SkillIcons.dll` when it is absent, preserving the same settings contract, work-tab controls, animations (Minor/Major), optional "no passion" icon, and RIMMSQOL shortcut.

### Changed

- Vanilla Skills Expanded is now an optional mod (`loadAfter`) instead of a required dependency in `Mod/About/About.xml`.

## [1.0.3] - 2026-10-11

### Fixed

- Wording pass on `SkillIcons.AnimatedDesc`, `WorkTabGreyDesc` and `WorkTabMixedDesc` (English) and `WorkTabMixedDesc` (French): clearer, more consistent terms.
- The French `SkillIcons.WorkTabMixedDesc` string used an em dash; replaced with a comma, matching the rest of the mod's French strings.
- The French `SkillIcons.ShowNoneDesc` string used the masculine-only article ("un colon"); reworded without a gendered subject ("lorsqu'aucune passion n'est associée à une compétence").

### Changed

- New mod icon and Preview, and a retaken Workshop gallery (work tab modes, settings page and skill list, photographed on the Sanctuary of Nelim).
- Alpha Skills is now an optional mod (`loadAfter`) instead of a required dependency: nothing in the code references it, so players without it are no longer forced to download it. With it installed nothing changes.
- The settings gallery now maintains a minimum height in short windows. A misleading comment about the Work tab patch was also corrected.

## [1.0.2] — 2026-09-24

### Changed

- The displayed mod title is now **Skill Icons** in the mod list, settings category and optional MainButtons shortcut. Technical identifiers stay the same.
- The Workshop settings and Bio screenshots were retaken against PickleTools' zen studio and visually reviewed.
- The description and credits now match the publishing rules, including clear development-tool acknowledgements and the corrected explanation of the remaining Alpha Skills icon choice.

### Fixed

- The distributed `ATTRIBUTION.md` now matches the repository copy and no longer describes the three retired Alpha Skills patches as active.

### Verification

- The RIMMSQOL integration, a genuine two-process settings restart, and Better, Compact, Enhanced and Krypt Work Tab compatibility matrices passed in the shared headless test game. Every required review screenshot was opened.

## [1.0.1] — 2026-09-22

### Changed

- Three of the four Alpha Skills def fixes are retired: Sarg Bjornson fixed the copy-pasted "nudist (active)" description, the mislabelled "pain-driven (active)", and the missing "frozen" work-tab icon upstream within a day of being told — the last two matching this mod's own values exactly. Left in place, those patches would have kept silently overwriting or duplicating his own corrected fields forever. Only the separate icons for the two blindness tiers remain, which is not a fix: Sarg confirmed sharing one icon there is his own intentional design, and this mod keeps its own divergence anyway.

## [1.0.0] — 2026-09-21

First release.

### Added

- A unified passion icon set for Vanilla Skills Expanded and Alpha Skills: 85 textures, drawn from scratch by `_tools/gen.js`. Every passion owns a hue of its own, spread across the colour wheel, and that hue is carried by the main shape rather than by an accessory — at 24 px an accessory disappears.
- Animations for 40 passions, 920 frames. Each one is a gesture that says something about the passion rather than a generic wobble: the padlock opens, the pendulum swings, the signal runs the circuit, the sand drains.
- Work tab controls. Vanilla Skills Expanded draws work tab passions small and desaturated, which is where the grid becomes unreadable. Three modes — colour, greyed, or (the default) colour while the bonus is running and grey while it sleeps — plus separate size and opacity sliders, because size helps you see the passion while opacity gives the priority digit back to the text.
- An optional faint icon for "no passion", off by default. Ten skills out of twelve carry it, and that empty space is what lets you spot the passionate ones at a glance.
- A gallery in the mod settings listing every passion with both its skill-list icon and its work-tab icon, animating live.
- A hidden MainButtons shortcut to the mod settings, for RIMMSQOL and other button-customization mods; not visible on a clean install.
- English and French. Every string shown in the settings goes through `.Translate()`.

### Fixed

- Alpha Skills: `AS_NudistPassion_Active` carried a description copy-pasted from "nomadic"; `AS_PainDrivenPassion_Active` kept its dormant label, making the two states indistinguishable in the tooltip; `AS_FrozenPassion` had no `workBoxIconPath`; and both blindness tiers shared one icon despite granting different bonuses (0.5×/1.5× against 1×/2×).
- Vanilla Skills Expanded: `VSE_Apathy` had no `workBoxIconPath`.

Each fix is an independent operation declaring `<success>Always</success>`, so a def repaired upstream makes its own fix go quietly inert instead of logging errors — and without taking the other fixes down with it, which a single `PatchOperationSequence` would have done.
