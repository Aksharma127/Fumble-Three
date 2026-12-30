# Fumble Three
## Game and systems blueprint  •  03   /   Bellwater Highlands

Three friends borrow tomorrow's weather and have to live with the road they leave behind.

**North star**   A private playground you want to revisit with Akshit, Udit and Sahil. Fast hands, ridiculous recoveries and quiet drives should all fit in the same evening. Aim for one to five players on Android, with an offline world and invite-only co-op. Start on the installed Unity 6.7 Windows editor and the existing Universal Render Pipeline. The current build is an offline, single-player Windows prototype. The co-op and phone sections below describe later work.

![Inside the fitted bus](FieldGuide/Cabin.png)

[Playing and controls](../README.md) · [Road atlas](FieldGuide/Roads.png) · [Art and tooling references](Sources.md)

### What makes this trip different

Your bus carries the tools that can change a route. You can park at a lake and spend the evening furnishing camp. You can also set up a workbench near the bell before taking the wind. Driving the east road lets you keep the wind without using any supplies. For someone still learning the valley, a few scoops of weather glass make a second plan possible.

### The camper is your home

**Start with the bus.** Face the green coach at the bell. Get within boarding distance and use V to step into the parked cabin. The live landscape stays visible through its windows. Walk to the bed to rest or the kitchen to brew cedar tea. Tea shortens the interval between dodges for 90 seconds of active play.

**Arrange the room.** B switches to an overhead view of the same vehicle. The roof lifts off, the clock pauses and the white dot marks the player. Select an item by clicking, by name or by number. A preview follows the pointer. Rotate by 15 degrees with Q and R. Hold Shift for 5 cm increments. Red outlines explain blocked positions. Confirm on green. Cancel restores the last committed transform. Store pieces with X, then retrieve them from the list.

![Furniture mode](FieldGuide/Layout.png)

**Protect the layout.** Each of nine pieces has a position, angle and stowed flag in coach coordinates. Use the same footprints for mouse picking, validation and walking. Test all four rectangle axes against nearby furniture. Reserve space for the cab, entry and player. The rug can pass under objects. All other items occupy floor space. Saving occurs at a successful placement or stow, never during a preview.

**Take the wheel.** Pack the outdoor tent from outside. E takes the seat, C changes view, L switches headlights and H sounds the horn. The cabin is a child of the moving chassis. The wheel responds to steering and the engine to acceleration and speed. Brake and press V to stand up in the same furnished bus. E from the driver's seat exits to the nearest clear side when stopped, unless an expedition interaction takes priority.

![Driving from inside](FieldGuide/Cockpit.png)

**Read the warning.** The first ridge boar patrols south of camp. Five others forage near supply stops. Each faces a nearby traveller, lowers its head and locks a direction before charging. Move sideways or dodge using Left Ctrl. A hit adds three seconds and pushes you back. A passing vehicle or horn can scare an animal into retreat. Players keep their supplies and equipment.

![Ridge boar on a highland road](FieldGuide/Wildlife.png)

### First drive in the current build

1. **Orient.** Start at the bell. Pick a friend and look between the green bus and the striped rock beside the supply crate. The wooden bridge ahead is the optional challenge. The roads behind you lead into the highlands.
2. **Gather.** Collect three timber and two scrap per crate. Each of seven weather-glass deposits can be dug four times. The mesh changes after each cut. Your starting timber and one crate pay for both starter stations.
3. **Pitch.** Stop, step out and press **B**. The game checks up to eight pitches around the bus, rejecting water, slopes, obstructions and protected points. A successful pitch unloads canvas, chairs, the awning and lanterns. The bus must be packed before driving away.
4. **Make a choice.** Rest until sunset or dawn at the fire. Prepare a refill at the workbench or seek another crate for a solar roof. Rest is disabled while carrying a globe.
5. **Relocate.** Pack up with **B**. Open **M** to plan the next drive and close it to resume. Take the loop through Juniper Mill, Red Bluff, North Watch and Cedar Cove, or branch toward Ferry Ridge. A new pitch includes previously crafted equipment.

| Project | Cost | Effect |
| --- | --- | --- |
| Fire · 1 | 2 timber | Rest with T, local light and embers |
| Bench · 2 | 2 timber + 1 scrap | Enables refills and solar installation |
| Solar roof · 3 | Bench + 2 scrap | Increases top forward speed by 21% |
| Wind refill · G | Spent globe, bench and 2 glass | One per outing. Drops the bridge again. Excluded from time records. |

**Save boundary.** Local progress stores spent crates, glass cuts, inventory, equipment, the cabin layout, permanent road power and best times. Relaunching starts back at the bell with gear packed. Camp position, the active globe, bus position and current time are temporary. Future saves should support resuming a road trip after an interruption.

![The road circuit, supply stops and bus marker](FieldGuide/Roads.png)

### A future evening with friends

1. Pick a Fumple. Start alone or, later, join a friend's world. Wake up at the last safe shelter. The bus is already there. No mandatory quest, daily chore or class selection.
2. Read the valley. A lit weather station, a honking convoy, a friend pinging a ridge or a ferry crossing the sunset is an invitation. Follow one or drive past. Put the first interesting choice within ten seconds of gaining control.
3. Take something that changes the world. A globe has a station casing and one weather charge. Removing it alters a route for everyone. Bringing back even a spent shell counts toward that station's repair. Keeping the charge opens another possibility.
4. Improvise. One player may drive, one can scout or lay a line, another can run off alone. Anyone can do any job. Friends can rescue each other or challenge each other's times. Competition is opt-in.
5. Come back to a slightly different place. Light a lane, reopen a pier or spend an evening testing shortcuts. Save banked progress on delivery. Closing the world stops its clock. No offline losses or streak penalties.

### Optional wind run

The bridge and bell are close together at the centre of a 640 × 640 metre landscape. This diagram shows the short route choice. The wider road circuit remains open throughout.

```text
                   Wind station • globe
                          │             ╲
                      North quay ────────╲
                          ║               │
                    Wind bridge           │  East road
                      drops on            │  stays open
                       pickup             │
                          ║              ╱
             bus ──── Camp bell ────────╱
                       start / bank
```

| Moment | What the player sees | What must be true |
| --- | --- | --- |
| Choose | Three animated friends at the shore | Everyone has the same handling. A new run starts on input. |
| Explore | A beacon across the water and a camper bus | Walking, jumping and driving work before touching the story. The clock for a personal best begins on departure. |
| Borrow | The globe follows its carrier. The bridge sinks. | Only one casing exists. The east road still works on foot or by bus. |
| Spend | A gust lifts the direct bridge | Consume the charge once. A shell can still repair the signal. |
| Save | Follow the east road to camp with the glow intact | Power the road for future runs. Reward preservation separately from speed. |
| Refill | The workbench restores the glow and the bridge drops | A recovered charge powers the road. Neither time record changes. |
| Fumble | Splash and return to a safe bank | No soft lock, duplicated reward or lost permanent repair. A fall costs time. |
| Bank | Bell, lit signal and a result | Keep separate records for the two strategies. Offer another trip and crew selection. |

### Visual direction

Aim for a believable wooded valley with a stylised crew. Keep the muted green paint, dark tyres, worn timber, warm canvas and pale sky in the same light. Reserve saturated colour for navigation, the weather glass and the friends' silhouettes. Akshit has a rain hood and a heavy pack, Udit wears teal goggles and Sahil has a red cap. Their collision and ability sets match.

![Mountain ridges and conifers reflected in the lake](FieldGuide/Shore.png)

- **Land.** Bake seeded terrain into 64 cells with two mesh detail levels. Keep full collision independent of the rendered mesh. Roads and stop coordinates come from `TrailAtlas`. Forests switch detail by region. Smooth, excavatable rock uses local voxel fields and surface nets. The surrounding ground remains fixed.
- **Surface.** Generate a repeatable noise height profile, differentiate it for normals and pack roughness and cavity shading with the result. Screen-space ambient occlusion adds contact detail. Use a thin-surface light transmission approximation on foliage and fleece. This approximates subsurface scattering without a diffusion pass.
- **Light.** Sample a high dynamic range sky, tint it through the day, soften directional shadows, use ACES tone mapping and split-tone the shadows and highlights. The lake uses a mirrored camera with a clipped view, ripples and view-dependent reflectivity. Cap reflection width at 896 pixels on desktop and 480 on mobile.
- **Air.** Pollen floats around the player and sparks rise from the campfire. For a later fog pass, test short shafts of scattered light in the trees against the cost of an extra full-screen pass on a phone.

**Sound direction**   Use the starter project's effects for feedback. Give a charged arrival, a dry shell and a splash distinct cues. Later add two distant ferry calls, a bus horn that can answer, tyre noise per surface and directional wind. Visual feedback must carry every important cue with audio muted.

### Systems and ownership

| System | Current build | Extension contract |
| --- | --- | --- |
| Input | Keyboard, pointer and landscape touch produce move, look and action intents | Bind by local seat. Buffer jump. Send intent and sequence numbers, never a remote reward request. |
| Movement | Sweep a capsule, apply gravity, orient the visible model independently, spring the camera | Predict the owning player's motion. Host checks speed, ground and safe anchors. |
| Bus | An arcade bus with two driving cameras, steering, braking, headlights and a horn | Fixed-step suspension, lateral grip, surface types, passengers, towing and loose cargo. Transfer seat control atomically. |
| Expedition | One state machine owns casing, charge, clock and finish | Host owns one instance per station and records unique delivery IDs. Joining clients receive phase, carrier, bridge and time together. |
| TravellingCamp | Owns pitch checks, inventory, gear, map and rest. Driftstone rebuilds each mined surface. | Assign one inventory to a bus. Validate costs and placements on the host. Give every crate and deposit a stable ID. |
| World | Three lakes, a forest loop, a bridge, an east crossing and a sky ferry | Stream cells around each active player. Keep road and weather state independent of loaded artwork. |
| Progress | Local versioned record keys for best times, repair and road power | Separate shared world save from personal cosmetics. Write an atomic checkpoint with backup, revision and schema migrations. |
| Feedback | Camera, animation, HUD and sound read gameplay state | Presentation can lag or be replaced without changing the collision result. Give color cues a symbol or label. |

```text
  keyboard / touch → local intent → motor or driver → collision + safe bank
                           │                              │
                           └── interact / spend ──────────┘
                                          ↓
          choose → outbound → charged ⇄ spent
                                 │        │
                                 └─ bank ─┘ → result → next outing
                                      ↓
                          station record + road power
                                      ↓
                         bridge / lights / HUD / sound
```

**Rules to protect**   Spending cannot destroy the casing. An intact delivery cannot be credited twice. Losing the driver cannot strand the globe. A route must exist after any weather change. Timing uses active play only. Test the boring edge cases first, including standing on the crossing as it changes and quitting at the instant of delivery.

### Beyond Bellwater

**The Last Ferry**   Every evening the empty sky ferry calls twice. Answer from the bus to discover its route. Return the casings of three silent stations to guide it home. The first wind station moves bridges. Rain drains a canal but floods a lower tunnel. Frost turns a busy waterway into a skateable shortcut but maroons boats. Every station gets a safe fallback road. Each returned casing restores a visible part of the route. Intact charges can power alternate travel options. The final ferry carries years of undelivered parcels, including a picture of the orchard that once stood at camp. Plant it or leave the stunt ramp. The world remains playable after the ending.

**A day in the valley**   One real minute per game hour. Morning brings market deliveries and calm roads. Afternoon brings convoys and thermals. At dusk the ferry descends. Night reveals new routes, lantern races and roaming creatures. A friend can fish through the entire chase. Keep activities available without campaign progress and give a warning before the world changes underneath somebody.

**Failure and rescue**   Prototype falls return you immediately. In co-op a fall or creature can down you for 25 seconds. Ping, crawl, take a three-second friend rescue, use one free self-rescue per outing or respawn at a shelter. Place loose cargo at the last reachable ledge. Return a globe to its station if the whole expedition wipes. Never reset another group's activity. A disconnect releases seats and drops the casing at a safe marker. Skipping a job forgoes its bonus and costs nothing already earned.

**Why come back**   Pair a forgiving free drive with an optional split-time challenge. Rotate wind, traffic, cargo and routes. Publish a seed and rules for friends who want equal conditions. Keep separate clean, charged and assisted records. A ghost is more useful than grinding a faster engine. Open the harbor, lake and overgrown city one road loop at a time. Measure travel by interesting decisions per minute before choosing map size.

### Build order and exit tests

| Order | Ship to the test group | Pass before expanding |
| --- | --- | --- |
| 01 • Bellwater | Local vertical slice with all three looks, road and wind choice | A newcomer can find the globe, try both returns, fall, recover, drive, finish and replay. Confirm records survive a restart. |
| 02 • Travelling camp | Windows build with roads, mining, mobile camp, crafting, map, lighting and reflections | Pitch, mine and craft. Pack, move and pitch again. Check the assisted finish and save boundary. |
| 03 • A home on wheels | Current build. Walk the cabin, furnish the floor, take the wheel and avoid boars. | Preserve room coordinates during a turn, reject invalid placements, re-enter after braking and read back the layout. |
| 03b • Living at camp | Next, move individual outdoor pieces, add cabinet storage and resume a drive away from the bell. | Pack outdoors without duplication. Restore the parked bus, cabin and camp together on relaunch. |
| 04 • Feel on a phone | Install Android support, landscape build, adjustable touch zones, camera sensitivity, safe area, haptics toggle and controller remapping | Run 20 minutes on the slowest actual phone. Aim for a stable 30 fps there and 60 on faster devices. Check heat, battery, app suspension, no repeated frame allocations in the motor and no unreadable prompts. |
| 05 • Two friends, one globe | Private host, join code, input prediction and snapshot sync. Prototype with Unity networking and transport before choosing a hosted service. No public matchmaking. | At simulated 150 ms latency and 3% loss, simultaneously grab, get in, spend, crash, reconnect and bank. Exactly one owner, one reward and the same bridge for both. Host exit saves and ends the room until migration is tested. |
| 06 • Whole crew | Scale to three, then five. Add passengers, independent expeditions, ping, revive, shelter and consent-based races. | One person explores alone while two rescue each other and the others drive. A late join or disconnect cannot reset the world. |
| 07 • Living road | Harbor loop, NPC traffic, delivery events, glider, more wildlife, physical bus tuning and weather transitions | The loop is fun with mission prompts off. A road closure never blocks all routes. Pool traffic and VFX. Cull by distance, use LODs, batch props by cell, and profile the busiest intersection. |
| 08 • Last Ferry | Remaining stations, optional narrative, permanent upgrades and post-story parcels | Finish alone and as a crew in different orders. Migrate an old save. Restore after interruption. Replay the world after the credits. |
| 09 • Release candidate | Settings, accessibility, privacy review, save recovery, device matrix, signed builds and closed testing | Fresh install, update and offline launch pass. Review crash logs and playtest evidence before deciding on public release. |

### Questions for the first drive

- Can a new player see what to gather, get camp packed and put it up in a different place unaided?
- Is there a view worth stopping for before the player has a reason to stop?
- Can someone explain what the charge does without reading this document?
- Does the detour earn enough to tempt a fast driver away from the bridge?
- Where did you laugh, get lost or fight the camera? Time those moments before adding land.
- Would you invite a friend to settle a route argument tomorrow?

Watch a new player take two trips. Record where the first pitch fails, what travels with them and when they open the map. Fix friction in that loop before expanding the number of pieces.
