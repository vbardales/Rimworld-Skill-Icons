---
localization: complete
translation_en: complete
translation_fr: complete
settings_audit: passed
mod:          Skill Icons
packageId:    nelim.skillicons
repo:         Rimworld-Skill-Icons
visibility:   public
detached:     yes
workflow_stage: playTests[1.1.0]
code_review_sha: 56a2cca1b9decf16207613f2a7195c44cca6ed37  # 2026-10-10, /code-review low on c91d66b..HEAD (Source/, Mod/): 1 finding (dead .steamignore entry), fixed in this commit
publication_changelog_review_sha: c0310e40c0708bf5d1ec81900784ed719eb98fa7  # 2026-10-10, owner (Virginie) in the chat: validated after the three wording changes
licence:      original
licence_at:   original work, MIT; Oracle's Skill Icon Retextures credited for the visual language only, no texture reused (verified against ATTRIBUTION.md and the generator)
upstream_mod_remotes:
  - https://github.com/Vanilla-Expanded/VanillaSkillsExpanded
  - N/A (Alpha Skills and Oracle's Skill Icon Retextures: no git repository found, 2026-10-08)
dependencies: declared
showcase:     complete
tested_on:    2026-10-10, headless WSL, sha 0332ec3 (1.0.3 code), 13 tickets, summary in docs/runs/2026-10-10-0332ec3-summary.md; non-regression 2026-10-11 on 85278dd, docs/runs/2026-10-11-85278dd-nonregression.md. Green: sans-facultatifs (the 2 reds are the by-design 13 and 16), avec-alphaskills 7 of 7, Oracle 15 and 16, RIMMSQOL 4 of 4, restart 12 then 13, Krypt, Better, Compact and Enhanced Work Tab (2 passed, 1 skipped each: the Bio tab scenario needs Alpha Skills), French 02, 09 and 10, French persistence 08. Older runs: docs/runs/2026-09-20-2319-summary.md, docs/runs/2026-09-23-44fde64-summary.md, docs/runs/status-history-2026-09-to-10.md.
workshop:     3805383957, created 2026-09-21 00:07, switched to public the same night. Page
              checked as an anonymous visitor: title "Skill Icons", 1.6, 1.897 MB, the Preview
              and the work tab screenshot in place, and the description rendering its four
              blocks with the GitHub link live. The item went up ahead of the now-completed test
              chain. PUBLICATION.md
              holds what the page needs. The three thank-you comments have been posted.
remaining:
  - results 2026-10-19 (tree frozen on 4093e8a): 1.6 restart 12 then 13 (20261019-115640-881-8cfa) green, summaries kept in Tests/Pickle/Evidence/1019-restart (replaces 1010-restart, deleted). 1.7 diagnostic (20261019-113358-827-dc7e, sans-facultatifs, net472 DLL) failed: exit=99 launcher threw, no report, folder deleted; cause not read. Refiled 2026-10-19 (owner go via TM): 20261019-212632-187-d467, tree frozen on a6e05fc, Inbox/1-7-sans-facultatifs. On green 1.7: tested_1_7 yes, then <li>1.7</li>, CHANGELOG 1.1.0, Preview badge in one commit.
  - 2026-11-03: d467 DONE, exit 5, evidence Tests/Pickle/Inbox/1-7-sans-facultatifs: run NOT complete (exitReason in-progress, Pickle code 137), 14 scenarios seen: 7 passed, 4 failed, 3 skipped. Fails = 5 s step timeouts ("I open the SkillIcons settings dialog" x2, "I open the Character inspect tab", MainButtonDef reveal); log shows GLFW Wayland PlatformUnavailable errors and low tick rate. Cause not yet read: 1.7 defect vs tool slowness unproven. Next: read junit.xml/stdout around those steps, refile the 4 failed scenarios alone (-Filter) with a longer step timeout.
  - 2026-11-03 resume: d467 summary.md lists 15 scenarios, 5 failed (the 4 above plus "no control reads as a raw key", also a 5 s settings-dialog step timeout). All 5 are 5 s step timeouts, none an assertion. No step-timeout flag in docs/SUBMIT.md (-Extra lists only scenario timeout, film, retry, seed): ask TM how to raise it, or refile with `-Filter` on the 5 titles plus `-pickle-retry=1` to see if it is tool slowness.
  - 2026-11-03 check of d467: the run itself dates from 2026-10-21 (evidence-complete 12:06, tree a6e05fc), not 11-03. summary.json is a mid-run snapshot (14/4), summary.md and junit.xml are final (15/5). Log: `GpuProbe incomplete after 8846 ms, low tier`; the dialog step is `Dialog_ModSettings` + `WaitFrames(3)` (Tests/Pickle/Source/SettingsSteps.cs:24), so 5 s means >1.6 s per frame (software render slowness is plausible, not proven). "Character inspect tab" failure: `Nelim's Pickle Tools - Inspect tabs did not load any content` on 1.7 = tool gap (NPT), not this mod. Next: refile the 4 other scenarios with -pickle-retry=1.
  - 2026-11-03: NPT answered (5 s = Pickle default step timeout; Inspect tabs "did not load any content" is harmless, InspectTabs green on 1.7 2026-10-12). `@timeout:30` added on features 02, 07, 09, 10 (692992e). Ticket 20261103-123313-138-7b27 filed (1.7, -Game /home/nelim/rimworld17, sans-facultatifs map, -Filter the 4 features, -pickle-retry=1, evidence Tests/Pickle/Inbox/1-7-retry). Still red after 30 s: send NPT the Player.log lines.
  - 2026-11-03 (TM): no ticket of mine queued. Evidence sort when due: first move everything from Evidence/, evidence/, Kept/ into Tests/Pickle/Inbox/, then `scripts/Prune-Evidence.ps1 -Mod SkillIcons` (dry run, then -Apply). d467 folder in Inbox/ still to read and sort.
  - 2026-12-28 (branch `feat/optional-vse`): Vanilla Skills Expanded made optional via `loadFolders.xml` (`IfModActive="vanillaexpanded.skills"` -> `1.6/VSE`, `IfModNotActive` -> `1.6/Vanilla`), vanilla assembly built (`Mod/1.6/Vanilla/Assemblies/SkillIcons.dll`, 0 VSE ref), `SkillIcons.PickleSteps.dll` decoupled from VSE, `18-vanilla-sans-vse.feature` + `wsl-deps.vanilla-sans-vse.map` added, docs (`PUBLICATION.md`, `About.xml`, `CHANGELOG.md`, `.github/publish.config.json`) updated. Queued for batched Azure Pickle passes (with VSE + without VSE) and code review before merge to `main`.
  - 2026-11-03: Preview regenerated (echo.width/height removed), echo checked (bottom left, no clipping, title clear), badge 1.6.
  - known limit, not a defect (docs/TESTING.md "Enhanced Work Tab"): under Enhanced Work Tab the Work tab modes, size and opacity have no visible effect, the replacement draws its own cell and passion marker.
  - known, not a defect: a plain run of the whole suite is red. 16 fails without Oracle staged and 13 refuses to pass when 12 ran in the same process, both by design; they are run by name.
  - declarations 2026-10-11: scripts to Audit (rows in scripts/LOCAL_SCRIPTS.md); Pickle steps to NPT (no format, Elsewhere/SkillIcons.md exists, steps stay local); `.github` regenerated to template stamp 7a8f3a601751 (CICD.md: CI-owned, not declared), publication items sent to CI/CD for information.
session:      local_44ffc092-9e34-441b-936d-02d01889828c
updated:      2026-10-11 (1.0.3 published, followUp, cleanup 14.c/14.d, local scripts declared); 2026-10-10 (playTests closed on 0332ec3); 2026-10-09 (strings reworded, FRENCH_REVIEW.md regenerated); older entries in docs/runs/status-history-2026-09-to-10.md.
history:     updated_1 to updated_9 and the dated sections before 2026-10-08 are folded into docs/runs/status-history-2026-09-to-10.md (2026-10-09)
dry_run:     2026-10-11, run 38092173750 (green, read in the log), SHA 85278dd4bed146ddeaacbe7bd69a633a0f047792, version 1.0.3, options update_preview=true update_description=true (a publish needs the same options). Log: `Publishing 85278dd... as version 1.0.3`; no build project, tracked Mod/ ships as is (1024 files, 2.03 MB); change note from PUBLICATION.md 1.0.3 (first line `[h3]1.0.3 - Skill Icons[/h3]`); preview to send 190006 bytes sha256 426a8578... (the page serves 64321 bytes, it would be replaced); description 4504 bytes from PUBLICATION.md `## Steam description` converted to BBCode. CHANGELOG dated `## [1.0.3] - 2026-10-11` in that commit. Rollback target: tag v1.0.2 (0b601d8). PUBLISHED 2026-10-11 (22:43 UTC 2026-10-10): publish run 38092317984 approved by the owner, green, read in the log (new content ManifestID 3335308165184046039 and new preview uploaded to item 3805383957); tag v1.0.3 on 85278dd and GitHub release created by the CI; Workshop page read as an anonymous visitor: new preview image, description with the GitHub link and "If I go quiet", change note "1.0.3 - Skill Icons" present. PublishedFileId unchanged. Gallery uploaded by hand and subscription test of the item done by the owner (said "fait" in the chat, 2026-10-11). Non-regression 14.a 2026-10-11 on 85278dd: whole suite twice (75ac sans-facultatifs 14 passed 2 failed 12 skipped, e092 avec-alphaskills 19 passed 2 failed 7 skipped), the two reds are the by-design 13 and 16, no regression; docs/runs/2026-10-11-85278dd-nonregression.md.
echo_review_sha: 88a212cf0076f7e5dcad75e2e714ff6adcae87ef
social_preview_sha256: 7f78425fa32e38f35adc196e177e311ff3bc38bd6b01bd589ac7a386c8e38854  # 2026-10-19, uploaded by the session through Claude in Chrome (repository settings), og:image downloaded and compared (191113 bytes), Preview at 6df0bcb
protocols_read_sha: 729c9f4c25a4a581ebb52266cdfa058d16ef4906
---
# Skill Icons — status

## State

**2026-10-15: chain reopened for 1.7 tag, `playTests[1.1.0]`** (owner say in chat: bump minor, move to 1.7). Tag 1.7 = MINOR version (AUDIT.md, "Passe 1.7"): `1.0.3` become `1.1.0`, publish with `update_tags=true`. Stages `code` to `writeTests` unchanged, confirmed by this line: no commit of `Source/` or `Mod/` since `code_review_sha` (56a2cca), settings, translations, dependencies untouched. Open: 1.7 pass itself (diagnostic, variant of `playTests`). First test current `net472` DLL on 1.7 (Harmony, `UnityEngine`, reflection on private members assumed, not verified). English only (1.7 install ship no French pack). RIMMSQOL have no 1.7 version, so its scenarios skipped, reason in `docs/runs/`. `<li>1.7</li>` NOT in `supportedVersions`, `CHANGELOG.md` have no 1.1.0 entry yet: both come after green 1.7 run, same commit as Preview badge refresh. `tested_1_7` stay absent until then. Not run: no 1.7 Pickle ticket filed yet. Previous state: `dormant` since 2026-10-11 (cleanup 14.c, 14.d done). 1.0.3 published (sha 85278dd, tag v1.0.3, run 38092317984), page, gallery, subscription test checked, non-regression green on 85278dd (only reds = by-design 13 and 16). Rollback target: tag v1.0.2 (0b601d8).

Gates: `code_review_sha` and `publication_changelog_review_sha` valid, `settings_audit: passed`, `translation_en/fr: complete` (French validated by owner 2026-10-09, `FRENCH_REVIEW.md` regenerated by `scripts/Make-FrenchReview.ps1`), GitHub social preview equal `Mod/About/Preview.png`, Gallery 0 to 7 accepted.

Where things are: Steam description in `PUBLICATION.md` `## Steam description` (CI convert it, `.github/publish.config.json`); Pickle runs in `docs/runs/` and `Tests/Pickle/Evidence/`; earlier audits (2026-10-08 to 2026-10-11) in `docs/runs/status-audits-2026-10-08-to-11.md`; older history in `docs/runs/status-history-2026-09-to-10.md`.

Local scripts declared to Audit session 2026-10-11 (`scripts/LOCAL_SCRIPTS.md`): `Run-Tests.ps1` now on shared harness, `preview.js` reduced to text-free Preview background, `Run-Pickle.ps1` and three `animation-source/Tools/Build-*.ps1` deleted. `.github` regenerated from current template (75 tests green, `Check-CiTemplate.ps1`: identical).

## Cleanup 2026-10-11 (AUDIT 14.c, 14.d)

Branches: `ci/pin-scripts-and-idempotence`, `ci/steam-publish-tag`, `docs/dispatch-script`, `docs/publish-by-ci` deleted (local and origin, all merged); kept `ci/dry-run-folders-and-links` and `tmpl-src` (not mine to delete). Evidence: 9 folders pruned (227.7 MB: 1010 Work Tab matrices, 1010-french, 1010-french-persistence, 1010-f01-*, 1010-avec-alphaskills); 8 stay. Docs: STATUS, TESTING, PUBLICATION folded into `docs/runs/` (status-audits-2026-10-08-to-11, testing-history-2026-09-to-10, publication-sent-texts-2026-09-to-10); BACKLOG kept (both ideas still open). WSL: two Workshop items of cache named by this mod's maps (3250322299, 3552152340) also named by WorkStudio's `wsl-deps`, so nothing removed, machine lock not needed.