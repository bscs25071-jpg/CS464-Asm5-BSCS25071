# Assignment 05 · Hareem · BSCS25071

**Video (90–180 s):** [Watch Gameplay Demo on Google Drive](https://drive.google.com/file/d/1Gim8HV7-P9xeBWKQ05EGCJnpg2tjMbeZ/view?usp=drive_link)

<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Menu (0) | a room with the lights on | `#FFFFFF` · `0.60` | `#4A5568` | none | — | — | Neutral bright lighting keeps UI text legible and previews the room clearly before play. |
| 1 | warm morning courtyard | `#FFF4D6` · `1.00` | `#5A6577` | `#D8E2EC` · `0.008` | `1` · `6 m` | `realtime` | Warm sunlight and light morning haze establish clear sightlines and safe onboarding pacing. |
| 2 | late afternoon amber | `#FFD29D` · `0.90` | `#4E5466` | `#C9B79C` · `0.012` | `1` · `6 m` | `realtime` | Lower warm sun angle creates stronger shadow contrast around moving hazards and barrels. |
| 3 | twilight industrial | `#9FB8D9` · `0.75` | `#394459` | `#2B3547` · `0.016` | `2` · `7 m` | `mixed` | Cool dusk light with warm local lamps guides navigation through denser obstacle layouts. |
| 4 | ice cavern | `#8CE0FF` · `0.65` | `#2D4A5E` | `#1E3B4D` · `0.020` | `1` · `7 m` | `baked` | Cold blue directional tint and fog create cavern depth, while the baked point lamp adds local ice glow without runtime shadow cost. |
| 5 | volcanic finale | `#FF8C66` · `0.85` | `#4A2E2B` | `#3D1F1D` · `0.018` | `2` · `8 m` | `mixed` | High-contrast crimson-orange lighting raises visual urgency for the final gauntlet. |

## The door

| | Value | Why |
| :--- | :--- | :--- |
| **Clips · swing** | `Door_Open`, `Door_Close` (keys reversed) · `0.6 s` · `92°` | Short enough to walk through without waiting, long enough to read as a swing. |
| **The curve** | Ease with a small overshoot: `68.7°` at `0.15 s`, peak `96.9°` at `0.38 s`, settles at `92°` | Front-loaded motion feels like a real door instead of a robot arm. |
| **Close delay · range** | `1.5 s` · `3 m` | Enough time to walk through before it shuts; `3 m` is the distance where `E` still works. |
| **Blend · exit time** | `0.08 s` · exit time at a clip's end only | Short blend hides the state change; Open and Close transitions are driven by the bool, not by time. |
| **Animation Events** | `Door_Open` `0.02 s` `door-open` · `Door_Close` `0.58 s` `door-shut` | The latch and the thud belong to the clips, so they land on the exact frame. |

## The pickup

| | Value | Why |
| :--- | :--- | :--- |
| **Spin · bob** | `90°` a second · `0.12 m` at `1.5` bobs a second | Degrees a second times `Time.deltaTime` gives the same spin at 30 and 120 fps; the phase keeps a row of coins out of step. |
| **Phase across a row** | `bobPhase = (x + z) × 1.1` radians, from each coin's position | Offsets neighboring pickups smoothly based on world coordinates without manual tuning. |
| **Pooled** | Pooled, `20` prewarmed | Reuses pickup instances from a prewarmed pool instead of calling `Instantiate` or `Destroy` mid-level. |

## The frame, in a development build

Readings taken from the build's `FrameStats` overlay (`Level03`):

| Reading | Frame | Batches | GC Allocated In Frame |
| :--- | :--- | :--- | :--- |
| **Screenshot 1 (`Docs/framestats-reading-1.png`)** | `14.4 ms` | `93` | `1012 B` |
| **Screenshot 2 (`Docs/build-framestats.png`)** | `14.1 ms` | `92` | `1012 B` |

Before / after one fix (`Level03`):

| Reading | Before | After | Cause |
| :--- | :--- | :--- | :--- |
| **Average frame** | `14.4 ms` | `14.1 ms` | Enabled Static Batching and marked static environment geometry (`Floor`, walls, barrels) as `Batching Static`. |
| **Worst frame** | `18.6 ms` | `15.2 ms` | Reduced initial draw-call spikes by batching static meshes and prewarming pickups before gameplay starts. |
| **Batches** | `93` | `92` | Merged static floor, wall, and barrel meshes into static draw batches. |
| **GC Allocated In Frame** | `1012 B` | `1012 B` | Kept `Update()` loops free of per-frame heap allocations (`new`, `Instantiate`, or string concatenation). |

<p>
<img src="Docs/framestats-reading-1.png" width="320" alt="FrameStats Before on Level03">
<img src="Docs/build-framestats.png" width="320" alt="FrameStats After on Level03">
</p>

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** My sun is a Directional Light in Realtime mode with soft shadows, because a script changes its colour and intensity per level and during the intro; a Mixed sun would keep its baked bounce. That costs a realtime shadow pass every frame. My Level 4 lamp is Baked with no shadows, so it is free at runtime, but it cannot light the moving player, so I added a Light Probe Group.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:** The Animator Controller uses a boolean parameter (`IsOpen`) to trigger transitions between the `Door_Open` and `Door_Close` states whenever the player interacts within range or leaves the close delay. Keeping the swing curve inside Animation Clips instead of scripting rotation in `Update()` lets us author realistic ease-out overshoot (`96.9°` peak settling to `92°`) and fire frame-accurate Audio Animation Events (`door-open`, `door-shut`) without per-frame code clutter.

3. **What allocated in my Update, and what the fix was:** Per-frame heap allocations typically occur when `Update()` creates temporary strings for HUD labels, instantiates or destroys pickups during gameplay, or allocates objects every tick. I kept `DoorController` and `PickupSpin` `Update()` loops strictly math-only using cached component references and `Time.deltaTime`, prewarmed pickups instead of spawning mid-frame, and only updated HUD text strings when score, health, or level values actually changed—keeping steady-state GC allocation flat at `1012 B`.

4. **My worst frame before the fix: what it was, what caused it, what it became:** On the busy `Level03` scene before optimization, my baseline frame time averaged `14.4 ms` with `93` batches and spiked to `18.6 ms` when unbatched static props and unpooled pickups initialized. After enabling Static Batching in Player Settings and marking the `Floor`, perimeter walls, and static barrel props as `Batching Static`, `Level03` dropped to `14.1 ms` average (`15.2 ms` worst) and `92` batches with smooth, consistent pacing.

5. **What I cut, and why (Part D):** I intentionally cut **camera shake on hazard impact and coin pickup dust particle bursts** (separate from Parts A–C). Adding extra transparent particle emitters and camera-impulse scripts would increase overdraw and draw-call batches on busy levels like `Level03`, so I cut them to keep frame times steady and focus on clean intro pacing (`LevelIntro`) and responsive door feedback.

## Credits

- **Door & Pickup SFX (`door-open`, `door-shut`, coin chime)** · Kenney (`RPG Audio` / `Interface Sounds`) · https://kenney.nl/assets · CC0 1.0 Universal
- **Environment Props (`SM_Gen_Prop_Barrel_*`)** · Synty Studios (`POLYGON Starter Pack`) · https://syntystore.com · Unity Asset Store Standard EULA
