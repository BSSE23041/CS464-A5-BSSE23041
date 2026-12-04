# CS464 Assignment 05 · Fasiha Rohail · BSSE23041
**Video (90–180 s):** 
<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## Screenshots of every level

For each level the left picture is the whole arena and the right one is the gate with its lamp (the gate is shown open, like after the intro).

| Level | Whole arena | Gate and lamp |
|---|---|---|
| 1 · morning · baked lamp | <img src="Docs/level-1.png" width="360"> | <img src="Docs/levels/level-1-gate.png" width="360"> |
| 2 · golden hour · mixed lamps | <img src="Docs/levels/level-2-arena.png" width="360"> | <img src="Docs/levels/level-2-gate.png" width="360"> |
| 3 · campfire · realtime lamp | <img src="Docs/levels/level-3-arena.png" width="360"> | <img src="Docs/levels/level-3-gate.png" width="360"> |
| 4 · ice cavern · baked lamp | <img src="Docs/level-4.png" width="360"> | <img src="Docs/levels/level-4-gate.png" width="360"> |
| 5 · storm · realtime lamp | <img src="Docs/levels/level-5-arena.png" width="360"> | <img src="Docs/levels/level-5-gate.png" width="360"> |

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | The menu is just UI, so a plain white sun and a flat grey ambient keep it neutral. No fog because there is nothing far away to hide, and no lamps or shadows because nothing would receive them. |
| 1 | morning | #FFE4C0 · 1.10 | #7088A8 | #A4B4C8 · 0.000 | 1 · 6 m | baked | First level, so it is the brightest (1.10, the top of the range) and has no fog so you can read the whole maze. Warm sun from a low angle (35°) for long morning shadows, cool blue ambient fills them. One warm lamp over the gate (6 m reaches the gate and the goal), baked because it never moves. |
| 2 | golden hour | #FFB870 · 0.90 | #5C6A8A | #C4B49A · 0.006 | 2 · 5, 4 m | mixed | Orange sun very low (22°, the lowest in the game) and a bit dimmer (0.90) because the day is ending. Light dusty fog, 90% fogged at 253 m, so it only softens the far walls. One lamp at the gate (5 m) and one at the start (4 m) so both ends of the route are lit. Mixed: direct light is realtime so it stays sharp on the moving player, the bounce is baked. |
| 3 | campfire | #46587A · 0.28 | #222B42 | #0D121B · 0.012 | 1 · 9 m | realtime | Night, so the sun becomes moonlight: blue and the dimmest in the game (0.28, 1.10 ÷ 0.28 = 3.9 : 1). Very dark ambient and near-black fog (90% at 127 m) so the corridors you don't need are left dark on purpose. The fire by the gate is the only warm thing (9 m) and it flickers with Perlin noise, so it has to be realtime. It gets the only shadow in the level; the moon has none. |
| 4 | ice cavern | #BCE4FF · 0.55 | #3C5A78 | #15314A · 0.020 | 1 · 7 m | baked | Pale blue light falling nearly straight down (78°) like through a crack in the ice. Cold blue ambient and deep blue fog (90% at 76 m) make it feel closed in. One cyan crystal lamp at the gate (7 m), baked because it never changes; light probes carry it onto the player, coins and door. |
| 5 | storm | #C6CDDA · 0.50 | #535E6C | #394049 · 0.030 | 1 · 12 m | realtime | Grey flat sun (0.50) behind clouds, grey ambient, and the thickest fog (0.030, 90% at 51 m, the most in the game) so the far side of the biggest maze is left dark and lost in the rain. The storm lantern has the biggest range (12 m) so you can find it through the fog, and it flickers like the power is failing, so it is realtime with no shadow. |

## The door

| | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close reversed · 0.6 s · 92° | 0.6 s (36 frames) is quick enough that you never wait for it but slow enough to see it swing. 92° so it lies flat against the wall and doesn't block the corridor. Door_Close is the same keys backwards, so the two always match. |
| The curve | an ease out with a small overshoot: 68.7° at 0.15 s, 94.3° at 0.30 s, peak 96.9° at 0.38 s, settles at 92° at 0.6 s | Most of the swing happens in the first quarter, so it feels like it was pushed, then it goes 4.9° too far and settles back like a real heavy gate. A linear clip looked like a robot. |
| Close delay · range | 1.5 s · 3 m | 3 m means you press E from the cell next to the gate. 1.5 s after you walk away it shuts behind you, long enough to walk all the way through. |
| Blend · exit time | 0.08 s · at a clip's end only | 0.08 s is about 5 frames, just enough to hide the change between states. Opening→Open and Closing→Closed wait for the clip to end; the bool starts a swing straight away. |
| Animation Events | Door_Open 0.02 s (frame 1) door-open · Door_Close 0.58 s (frame 35) door-shut | The latch clicks on the first frame the door moves and the thud plays on the frame the door hits its frame. The clips own the sound, the script only plays what the event asks for. |

## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2 … (radians, coins in reading order) | coins switched off not destroyed, sparkle pooled, 8 prewarmed | 90° a second is one turn every 4 s, calm enough that it doesn't look frantic, and it uses Time.deltaTime so it is the same at 30 or 120 fps. 0.12 m is small next to a 0.8 m coin. 1.1 rad steps are not a nice fraction of a full wave, so no two coins line up. 8 sparkles because the most coins in a level is 7. |

## The frame, in a development build

All numbers are from the development build, not the editor: Level 5 (the biggest maze, 153 walls), collecting all 7 coins over about one minute, 3 runs before and 3 after, 1280×720 windowed. Frame time, Batches Count and GC Allocated In Frame are the same counters the Profiler shows (Batches is the one from the Rendering module), read by FrameStats. My target is 60 fps (16.7 ms), and the game already has lots of headroom, so I went after the spikes and the garbage.

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 2.31 ms | 2.31 ms | No change. The game is so light that the frame time is mostly fixed overhead; the fix was for spikes and garbage, not the average. |
| Worst frame | 12.9 ms | 11.4 ms | Median of the 3 runs. Before, the worst frame was the first coin pickup in 2 of 3 runs (13.3 and 12.9 ms; in the third it was 11.2 ms, just under a random 11.5 ms frame): `Instantiate` of the sparkle (5.3 KB of garbage) and the first time it is drawn. After the pool and a warm-up draw while the level opens, the first coin frame is only 8.5–9.9 ms. The worst frames left are on frames where nothing happens (no coin, 0 B, no GC), so that is Windows, not the game. One after run also had a single 230 ms stall like that; being one run out of three, it doesn't move the median. |
| Batches | 487 | 65 | Batching: walls, floor, goal pad and lamp posts marked Batching Static (Static Batching is on in Player Settings). All 153 walls share one material (Wall.mat), so they merge into a few draws. |
| GC Allocated In Frame | 76 B in a gameplay frame | 0 B | The HUD timer built a new string every frame. Now it uses TMP `SetText` with `{0}`, which allocates nothing. Coins use the pool. Before: 2 GC collections per minute. After: 0. |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** The sun is Realtime in every level, because LevelIntro changes its intensity every frame for the sunrise. It costs a shadow map every frame. In Level 3 I turned its shadows off, because the moon is too dim to show them. Level 1's lamp is Baked: it costs nothing while playing, but it can't move or flicker. It only reaches moving things through light probes, and I have to re-bake after moving any wall.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:** It has one bool, `Open`, hashed once into `OpenId`. True starts Closed→Opening and false starts Open→Closing. Only `Door.SetOpen` writes it, so the E key and the intro both go through the same method and `IsOpen` always matches the animator. The swing, its ease and the overshoot live in the clips, where I can see the curve and tune it frame by frame in the Animation window instead of guessing numbers in C#.

3. **What allocated in my Update, and what the fix was:** `LevelManager.Update` called `hud.SetTime` every frame, and that did `"Time: " + time.ToString("0.0") + " s"`. That is a new string every frame: 76 B, about 2 MB a minute at my frame rate, and two garbage collections a minute. Now `SetTime` only updates when the tenth changes and uses TMP's `SetText("Time: {0:1} s", value)`, which writes the number straight into TMP's own buffer. FrameStats shows 0 B in gameplay frames.

4. **My worst frame before the fix: what it was, what caused it, what it became:** In two of my three before runs it was the first coin pickup, at 13.3 and 12.9 ms. That frame did `Instantiate` on the sparkle prefab, 5.3 KB of garbage, and the next frame drew a particle system for the first time. Now the sparkles are made at Start, one is drawn hidden under the floor while the level opens, and a coin just switches off. That frame went down to 8.5–9.9 ms.

5. **What I cut, and why (Part D):** I left out a fade from black when a level loads. A fade would cover the first second, which is exactly when the sun comes up and the gate opens, so you would miss the intro I built. It would also look like the game is still loading, even though you can already move from the first frame. The loading bar already hides the scene change, so a fade on top of it was just extra.

## Credits

- All sound effects and the music (pickup, hit, click, win, lose, hazard hum, goal chime, music, door latch, door thud) · me, made from simple sine, square, triangle and noise waves with my `SoundMaker` editor script (Tools > Make Sounds) · `Assets/Editor/SoundMaker.cs` · my own work
- Liberation Sans font (comes with TextMeshPro) · Red Hat / Liberation Fonts project · https://github.com/liberationfonts/liberation-fonts · SIL Open Font License 1.1
