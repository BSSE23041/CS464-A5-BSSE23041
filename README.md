# CS464 Assignment 05 · Fasiha Rohail · BSSE23041
**Video (90–180 s):** 
<p>
<img src="Docs/level-1.png" width="320" alt="Top-down view of Level 1 in soft morning light: a small dark-green maze with the white capsule player at the top-left start, five gold coins along the corridors, one purple hazard block in the middle and a small glowing lamp beside the teal gate in the bottom-right corner">
<img src="Docs/level-4.png" width="320" alt="Top-down view of Level 4, the ice cavern: a bigger maze in cold blue light with the player at the top-left, five coins spread around, purple hazard blocks and a long purple bar, and the cyan crystal lamp lighting up the gate in the bottom-right corner">
<img src="Docs/build-framestats.png" width="240" alt="Level 5 running in the development build, a few seconds after it starts: the player is at the start of the maze with a coin and a purple hazard block ahead, the HUD shows full health, 3 lives, score 0 and the timer, and the FrameStats box in the bottom-left reads 2.2 ms per frame (worst 3.5), 68 batches and 0 B of GC allocation">
</p>

## Screenshots of every level

For each level, the left picture shows the whole arena and the right one is a close up of the gate and its lamp. The gate is open in these shots, the way it is right after the intro.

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
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | The menu is only UI, so I kept it neutral with a plain white sun and a flat grey ambient. There's nothing far away to hide, so no fog, and nothing would catch a lamp or a shadow, so there aren't any. |
| 1 | morning | #FFE4C0 · 1.10 | #7088A8 | #A4B4C8 · 0.000 | 1 · 6 m | baked | It's the first level, so I made it the brightest one (1.10, the top of my range) and left out fog so you can see the whole maze at once. The warm sun sits low at 35° to give long morning shadows, and the cool blue ambient fills them in. There's one warm lamp over the gate, and 6 m is enough to reach both the gate and the goal. It never moves, so I baked it. |
| 2 | golden hour | #FFB870 · 0.90 | #5C6A8A | #C4B49A · 0.006 | 2 · 5, 4 m | mixed | The day is ending here, so the sun is orange, a bit dimmer (0.90) and very low (22°, the lowest in the game). The fog is light and dusty. It only reaches 90% at 253 m, so it just softens the far walls. I put one lamp at the gate (5 m) and one at the start (4 m) so both ends of the route are lit. They're mixed: the direct light is realtime so it stays sharp on the moving player, and the bounce is baked. |
| 3 | campfire | #46587A · 0.28 | #222B42 | #0D121B · 0.012 | 1 · 9 m | realtime | This one is night, so the sun turns into moonlight. It's blue and the dimmest in the game (0.28, so 1.10 ÷ 0.28 = 3.9 : 1). The ambient is very dark and the fog is almost black (90% at 127 m), and that's on purpose: the corridors you don't need just stay dark. The fire by the gate is the only warm thing in the level (9 m). It flickers with Perlin noise, so it has to be realtime. It's also the only light here with a shadow; the moon doesn't get one. |
| 4 | ice cavern | #BCE4FF · 0.55 | #3C5A78 | #15314A · 0.020 | 1 · 7 m | baked | I wanted pale blue light coming almost straight down (78°), like it's falling through a crack in the ice. The cold blue ambient and deep blue fog (90% at 76 m) make the cave feel closed in. There's one cyan crystal lamp at the gate (7 m). It never changes, so it's baked, and light probes carry its light onto the player, the coins and the door. |
| 5 | storm | #C6CDDA · 0.50 | #535E6C | #394049 · 0.030 | 1 · 12 m | realtime | The sun is grey and flat (0.50), like it's stuck behind clouds, with a grey ambient to match. This level has the thickest fog in the game (0.030, 90% at 51 m), so the far side of the biggest maze gets lost in the rain. I gave the storm lantern the biggest range (12 m) so you can still find it through the fog. It flickers like the power is about to go, so it's realtime, and it has no shadow. |

## The door

| | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close reversed · 0.6 s · 92° | At 0.6 s (36 frames) you never feel like you're waiting for it, but you still see it swing. I went with 92° so it ends up flat against the wall and doesn't block the corridor. Door_Close is just the same keys played backwards, so the two always match. |
| The curve | an ease out with a small overshoot: 68.7° at 0.15 s, 94.3° at 0.30 s, peak 96.9° at 0.38 s, settles at 92° at 0.6 s | Most of the swing happens in the first quarter, so it feels like someone actually pushed it. Then it goes 4.9° too far and settles back, the way a real heavy gate does. When I tried a linear clip it looked like a robot. |
| Close delay · range | 1.5 s · 3 m | With 3 m you can press E from the cell right next to the gate. Once you walk away it waits 1.5 s and then shuts behind you, which is long enough to get all the way through. |
| Blend · exit time | 0.08 s · at a clip's end only | 0.08 s is roughly 5 frames, just enough to hide the switch between states. Opening→Open and Closing→Closed wait for their clip to finish, but changing the bool starts a swing straight away. |
| Animation Events | Door_Open 0.02 s (frame 1) door-open · Door_Close 0.58 s (frame 35) door-shut | You hear the latch click on the very first frame the door moves, and the thud lands on the frame it hits the frame. The clips decide when the sounds happen, and the script just plays whatever the event asks for. |

## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2 … (radians, coins in reading order) | coins switched off not destroyed, sparkle pooled, 8 prewarmed | 90° a second is one full turn every 4 s, which is calm and doesn't look frantic. It uses Time.deltaTime, so it spins at the same speed at 30 or 120 fps. 0.12 m of bob is small next to a 0.8 m coin. I step the phase by 1.1 rad because that isn't a neat fraction of a full wave, so no two coins ever line up. I prewarm 8 sparkles because the most coins any level has is 7. |

## The frame, in a development build

I measured everything in the development build. For each run I played Level 5, since it's the biggest maze (153 walls), and picked up all 7 coins, which took about a minute. I did 3 runs before my fixes and 3 after, in a 1280×720 window. FrameStats reads the same counters as the Profiler (frame time, Batches Count from the Rendering module, and GC Allocated In Frame). I was going for 60 fps (16.7 ms) but the game was already way under that, so I worked on the spikes and the garbage instead.

The FrameStats screenshot at the top was taken a few seconds into Level 5. It says 2.2 ms a frame and 0 B of garbage, pretty much what's in the table. The "worst 3.5" there is just the worst frame in the last quarter of a second, because FrameStats resets 4 times a second. It isn't the worst frame of the whole run. Batches says 68 in the screenshot and 65 in the table, because the number changes a bit depending on what the camera can see. When I walked around the start of the maze it went between 68 and 73.

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 2.31 ms | 2.31 ms | This didn't change. The game is light enough that most of the frame is fixed overhead, and my fixes were aimed at spikes and garbage, not the average. |
| Worst frame | 12.9 ms | 11.4 ms | This is the median of the 3 runs. Before the fix, the worst frame was the first coin pickup in 2 of the 3 runs (13.3 and 12.9 ms). In the third run it was 11.2 ms, just behind a random 11.5 ms frame. The cause was the `Instantiate` of the sparkle (5.3 KB of garbage) plus the first time it gets drawn. With the pool and a warm-up draw while the level opens, that first coin frame is now only 8.5–9.9 ms. The worst frames that are left happen when nothing is going on (no coin, 0 B, no GC), so that's Windows, not my game. One of the after runs also had a single 230 ms stall like that, but it's one run out of three, so it doesn't move the median. |
| Batches | 487 | 65 | This came from batching. I marked the walls, floor, goal pad and lamp posts as Batching Static (Static Batching is on in Player Settings). All 153 walls share one material, Wall.mat, so they merge into just a few draws. |
| GC Allocated In Frame | 76 B in a gameplay frame | 0 B | The HUD timer was building a new string every frame. Now it uses TMP's `SetText` with `{0}`, which doesn't allocate anything, and the coins use the pool. Before, I was getting 2 GC collections a minute. Now I get 0. |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** The sun is Realtime in every level, because LevelIntro changes its intensity every frame for the sunrise. The cost is a shadow map every frame. In Level 3 I turned its shadows off, since the moon is too dim to show them anyway. Level 1's lamp is Baked. It costs nothing while you play, but it can't move or flicker, it only reaches moving things through light probes, and I have to re-bake every time I move a wall.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:** There's just one bool, `Open`, and I hash it once into `OpenId`. Setting it to true starts Closed→Opening, and false starts Open→Closing. The only thing that writes it is `Door.SetOpen`, so the E key and the intro both go through the same method and `IsOpen` always matches the animator. I kept the swing, the ease and the overshoot in the clips because there I can actually see the curve and tune it frame by frame in the Animation window, instead of guessing numbers in C#.

3. **What allocated in my Update, and what the fix was:** `LevelManager.Update` was calling `hud.SetTime` every frame, and that did `"Time: " + time.ToString("0.0") + " s"`. That makes a new string every single frame: 76 B, about 2 MB a minute at my frame rate, and two garbage collections a minute. Now `SetTime` only updates when the tenths digit changes, and it uses TMP's `SetText("Time: {0:1} s", value)`, which writes the number straight into TMP's own buffer. FrameStats shows 0 B in gameplay frames now.

4. **My worst frame before the fix: what it was, what caused it, what it became:** In two of my three before runs it was the first coin pickup, at 13.3 and 12.9 ms. On that frame the game called `Instantiate` on the sparkle prefab, which made 5.3 KB of garbage, and on the next frame it drew a particle system for the first time. Now the sparkles are created at Start, one gets drawn hidden under the floor while the level opens, and picking up a coin just switches it off. That frame dropped to 8.5–9.9 ms.

5. **What I cut, and why (Part D):** I dropped the fade from black when a level loads. A fade would cover the first second, and that's exactly when the sun comes up and the gate opens, so you'd miss the intro I built. It would also make the game look like it's still loading, even though you can already move on the very first frame. The loading bar already hides the scene change, so a fade on top of it was just extra.

## Credits

- All sound effects and the music (pickup, hit, click, win, lose, hazard hum, goal chime, music, door latch, door thud) · me. I made them from simple sine, square, triangle and noise waves with my own `SoundMaker` editor script (Tools > Make Sounds) · `Assets/Editor/SoundMaker.cs` · my own work
- Liberation Sans font (comes with TextMeshPro) · Red Hat / Liberation Fonts project · https://github.com/liberationfonts/liberation-fonts · SIL Open Font License 1.1
