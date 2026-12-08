**2026-11-19**  
I worked on adding three enemies to the game: Wolf, Albasty, and Bura. During implementation, I noticed that some enemy behaviors and attack mechanics did not work as expected. I reviewed the generated code, corrected the incorrect behavior, and adjusted the enemy mechanics to fit the gameplay.

**2026-11-20**  
I noticed that the boss's lasso attack hitbox was much longer than the rope shown on the screen. This made the attack unfair because the player could get hit even when standing outside the visible rope. I reduced the hitbox length from 3.5 to 0.5.

**2026-11-20 — Playtest 1 (old build)**  
I tested the game with players and recorded the number of attempts needed to complete each level.

* Level 1: 2 and 3 attempts.
* Level 2: 5 and 6 attempts.
* Level 3: 7 and 9 attempts.

I observed that most deaths on Level 2 were caused by Bura and Albasty, while the boss caused difficulties on Level 3. On Level 1, players often fell from platforms and did not understand the light mechanic.

**2026-11-21**  
After testing the boss fight myself, I found another issue with the lasso attack. Players could stand on the right side of the boss and avoid being hit completely. I adjusted the lasso hitbox to cover approximately 85% of the visible light beam (3.4). I also fixed the boss's targeting so that it could throw the lasso toward the player's position on either side.

**2026-11-21 — Gameplay Improvements**  
Based on the first playtest and my own testing, I made several gameplay adjustments:

* Increased Bura's vertical detection tolerance from 1.5 to 3 so it could detect the player more reliably.
* Fixed Bura's wind-up animation so that jumping would not cancel its attack.
* Increased the wolf's chase speed from 4 to 7.2 to make its movement more effective.
* Increased Bura's maximum charge time from 1.2 to 1.8 seconds.
* Replaced the original joystick with TouchStick after experiencing freezing issues. I could not consistently reproduce the freezing problem, but decided to change the joystick implementation.

**2026-11-21 — Playtest 2 (new build, approximately 04:00)**  
I tested the updated build again with the same tester who had played the previous version.

* Level 1: 1 attempt.
* Level 2: 3 attempts.
* Level 3: 2 attempts.

The results showed improvement compared with the first playtest. However, the tester had already played the game before, so familiarity with the levels may also have influenced the results.

## Week 11 - Assignment 11: Data and Saves

**2026-11-23**
I asked the agent to move all balance numbers out of the scripts into ScriptableObject assets. Now the player, the four enemies (Wolf, Albasty, Bura, Boss) and the pickups read their values from assets in Assets/Data/Stats. Shared enemy values are in EnemyStats, and each enemy has its own subclass for its special numbers. I checked that the game plays the same as before, and that changing the wolf's speed in the asset during Play changes the game immediately.

**2026-11-23**
The three levels are now built from LevelData assets: enemies, spawn points, stars needed, start oil and a target time. One LevelLoader script loads any level. Two problems came up: the boss summon points were objects in the scene, so the boss could not be spawned from data. They became offsets inside the boss prefab. The heroine is not spawned again; she is moved to the start point, because the HUD, pause and camera already reference her. The GDD did not have a target time or a score, but the brief asks for time and best score, so I added a score based on stars and time.

**2026-11-23**
Progress, best score, unlocked levels and volume settings are saved to save.json in persistentDataPath. The game saves after a level, when settings change and when the app is paused. The file is written to a temporary file first and then replaces save.json. If save.json is broken, the game copies it to save\_broken.json and starts with default values instead of crashing. I added a Reset Progress button with a confirm panel and a level select that shows locked levels.

**2026-11-24 - UI fixes**
The agent hid the star on the menu logo with an Image "Filled" trick. It worked, but it was hard to explain and easy to break, so I replaced it with a separate logo sprite without the star. I also stopped the menu background from stretching, swapped the pause buttons (Continue at the bottom, Settings as a gear icon), put Play, Settings and Quit in one row, and made the main menu hide behind the settings window.

**2026-11-24 - Phone test**
I built the APK and tested it on an Android phone. I finished Level 1, changed the music and SFX volume, closed the app completely and opened it again. Level 2 was still unlocked and the volume settings were restored.

## Week 12: Sound Pass (A12)

**2026-11-24**
I asked the agent to make all sounds with a Python script, with no downloads. I listened to them and they sounded fake and cheap, nothing like the steppe mood of the game. I switched to the ElevenLabs tool and regenerated every sound from text prompts (wolf growl, camel snort, crystal chime for the star, dombra for the music). I also chose the sound style myself: game-like, not realistic.

**2026-11-24**
For the boss I asked for a lasso sound, but the first version was a sword being drawn. I changed the prompt to a cartoon-style whirling lasso and a separate snap sound for the throw, because the boss attacks with a lasso, not a sword.

**2026-11-24**
The agent wanted to skip the beam attack sound, because the lantern beam only freezes enemies and does not damage them. I did not want to lose the sound, so I told it to play it when a Zharqyl hit lands on an enemy that survives. When the enemy dies, a separate dispel sound plays.

**2026-11-24**
The agent suggested playing the enemy dispel sound on the enemy itself. The sound was cut off when the enemy was destroyed. The other option, PlayClipAtPoint, creates a source without a mixer group, which breaks the requirement that every source goes through the mixer. I told the agent to play it through the player's SfxPlayer instead.

**2026-11-25**
The level restarted after death with a fixed timer, and the death animation could be cut in the middle. I asked the agent to remove the timer and call RestartLevel from an Animation Event on the last frame of the death animation. Now the restart always comes after the animation.

**2026-11-25**
On death I heard two sounds at once: the death sound and the lose jingle. I replaced the death sound with my own voice recording and removed the separate lose jingle. In my game death restarts the level at once, so death and lose are the same moment and one sound is clearer. I also replaced the win sound with a simpler, shorter one, because the first version was too long.

## Assignment 13 — Juice Pass

**What I asked the agent to do.** First an on-screen FPS counter, so I could measure the game before any effects. Then particles on five events (light hit, star pickup, player death, landing dust, level win), a hit-flash shader in Shader Graph, screen shake and hit stop, a URP post-processing volume (bloom, color adjustments, vignette), and an Effects ON/OFF switch so I can record the same moment with and without effects.

**Baseline.** Before any effects the game ran at 58–60 FPS on the Android Studio emulator, including the boss fight. I also set the target frame rate to 60, because Android limits Unity games to 30 FPS by default.

**Where the agent was wrong, and what I changed**

1. **Bloom did nothing.** The agent set the bloom threshold to 1.2, but sprites are never brighter than 1.0, so nothing glowed. We lowered the threshold to 0.9. We also lowered contrast from 12 to 6 and vignette from 0.2 to 0.15, because the corners became about 40% darker and the night looked too heavy.
2. **Particles were wrong twice.** The first version was too small to see. The "brighter" version was too strong. I asked for something in the middle, closer to the first version: about half the particles (6–18 per effect), smaller size, shorter lifetime, lower alpha on additive particles. Bloom adds more glow later, so the base effect stays modest.
3. **The pause menu was messy.** The agent put the Effects and FPS switches into the pause window wherever there was free space, so they hung under the title and touched the frame. I moved both switches to Settings and rebuilt the pause menu as one clean column: Continue, Restart, Settings, Menu.
4. **Volume sliders looked broken.** The yellow bar was squeezed when the value changed, and then the handle did not match the end of the bar. I asked for a Filled image, so the bar is cut like the oil bar instead of squeezed, and for the fill and the handle to use the same track.
5. **Hit flash.** It uses a MaterialPropertyBlock, so no new material is created on every hit. The flash lasts 0.1 s: white on enemies, red on the player. The player now starts blinking only after a 0.1 s pause, otherwise the red flash would never be visible.

**Safety decisions**

* Hit stop is 0.05 s and returns using real time. I tested hit stop followed by pause, and hit stop followed by player death and restart: time scale always returned to 1. A second hit stop cannot start while one is active.
* Win particles on Levels 1–2 start when the gate opens, not when the player enters it, because the results screen stops time and the particles would freeze.
* Effects OFF disables everything: particles, fireflies, hit flash, shake, hit stop and the post-processing volume.

**Measurements.** The FPS screenshot and the Profiler capture were taken on the Android Studio emulator (Pixel 8), because I do not have a suitable Android phone for these criteria. With all effects on, the emulator shows about 39–58 FPS, above the 30 FPS target. The emulator runs on a PC, so these numbers show the load of the effects, not real phone speed. In the Profiler, GC allocation per frame is only 32 B.

**Not checked yet.** I have not confirmed by eye that the boss flash and shake look right, that the Bura wind-up and the boss rope stay readable with bloom, and that the landing dust is visible enough.

## Assignment 14–15 — Release Sprint

**2026-12-06 — Object pooling**
I asked the agent to put the Zharqyl projectile and the particle effects into ObjectPools instead of Instantiate/Destroy. After pooling, one Zharqyl counts only one hit, even if it touches two objects in the same physics step. Before, it could hit two. I kept this, because one shot = one hit is fairer and easier to explain. I did not pool the Albasty projectile, two pools were enough.

**2026-12-06 — Unexpected changes**
Before committing, I saw that HitFlash.cs and the HitFlash shader graph were changed since December 2, but I did not ask for that. I reverted both files to the A13 version, because that version was tested and submitted. Then I checked that the hit flash still works on enemies and on Aru.

**2026-12-06 — Languages**
The game now has Kazakh, Russian and English. The agent checked the font: LiberationSans already has all Kazakh letters (ә ғ қ ң ө ұ ү һ і), so we only rebuilt the font atlas and did not add a new font. The language is saved in save.json, and old saves without this field still load.

**2026-12-06 — Ads**
Only Google's test ad IDs are used. Banner only in the menus, interstitial only between levels and not more often than every 180 seconds, rewarded ad gives +50 oil in the pause menu once per level. The oil is given only in the reward callback: if the ad is closed early, there is no reward. I tested all three ad types on my Android phone.

**2026-12-07 — Build**
The first APK build failed after 43 minutes. The university network replaced Google's certificates, so Gradle could not download the ad libraries. The second build worked in less than 2 minutes. I created the keystore myself and keep it outside the project folder, so it is not in the repository. I checked with keytool that the AAB is signed with my key.

**Not done yet**
The level hints still show keyboard keys (E, A / D) instead of the on-screen buttons, and the WIN text is not translated. I want to fix this after the submission.

\*\*2026-12-08 — Phone test in class\*\*

I showed the APK on a phone in class. The teacher played the game himself: menu, levels, ads and languages worked.



