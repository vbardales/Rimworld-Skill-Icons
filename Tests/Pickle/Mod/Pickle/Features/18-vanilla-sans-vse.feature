# Vanilla mode without Vanilla Skills Expanded (loadFolders.xml IfModNotActive="vanillaexpanded.skills").
# Proves the vanilla assembly loads cleanly without VSE, exposes the same settings & MainButtonDef
# shortcut, animates Minor/Major passions, keeps None static when enabled, and draws Bio/Work tabs.
@timeout:30
Feature: SkillIcons works in vanilla mode without Vanilla Skills Expanded

  Scenario: the mod loads after Harmony with the settings shortcut declared
    Then mod "nelim.skillicons" is loaded
    And mod "nelim.skillicons" loads after "brrainz.harmony"
    And def "SkillIcons_Settings" of type "MainButtonDef" exists

  Scenario: vanilla animated passions advance frames while no-passion stays static
    Given SkillIcons settings are at their documented defaults
    And SkillIcons no-passion icon is turned "on"
    Then SkillIcons passion "Minor" shows a different frame after 30 frames
    And SkillIcons passion "Major" shows a different frame after 30 frames
    And SkillIcons passion "None" shows the same frame after 30 frames

  @review @requires:nelim.pickletools.inspecttabs
  Scenario: screenshots of vanilla passions in the Bio tab and Work tab without VSE
    Given the save "test-colony" is loaded
    And a colonist "Passionate" exists
    And SkillIcons settings are at their documented defaults
    And SkillIcons clears "Passionate" skill "Shooting" passion
    And SkillIcons sets "Passionate" skill "Mining" passion to "Minor"
    And SkillIcons sets "Passionate" skill "Cooking" passion to "Major"
    And I close all dialogs
    When I select "Passionate"
    And Nelim's Pickle Tools: I open the "Character" inspect tab
    Then Nelim's Pickle Tools: the "Character" inspect tab is open
    When I wait 30 ticks
    And I take a screenshot "vanilla bio tab passions"
    And I close all dialogs
    And I select "Passionate"
    And I open the "Work" tab
    Then SkillIcons sees the active Work tab window open
    When I wait 30 ticks
    And I take a screenshot "vanilla work tab passions"
