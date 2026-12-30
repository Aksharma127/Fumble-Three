# Fumble Three • Bellwater Highlands / 03

An offline third-person road trip for one player. [Game blueprint and roadmap](Docs/GameBlueprint.md) · [Playtest notes](Docs/Playtest.md) · [Map](Docs/FieldGuide/Roads.png) · [Art sources and software](Docs/Sources.md)

![Inside the coach](Docs/FieldGuide/Cabin.png)

## Play

On Windows, launch **Builds / Bellwater / Fumble Three.exe** from the project. If using the ZIP, extract the entire folder and launch **Bellwater / Fumble Three.exe**. Keep the data folder, runtime and executable together. In Unity 6000.7.1f1, open **Assets / Scenes / Bellwater** and press Play. Double-click the Game tab for a larger view. Choose Akshit, Udit or Sahil. Each one handles the same.

### Start inside your bus

1. Press **Enter** to set out. Walk toward the green bus in front of you. Press **V** to step inside. You can also press **V** from the driver's seat when stopped. **E** at the bus is the driving shortcut.
2. Walk down the aisle with **WASD**. Hold the right mouse button and drag to look around or use the arrows. **Tab** faces the rear. Stand near the bed and press **T** to sleep. Deliver any borrowed globe before resting. Near the stove **F** brews cedar tea, which speeds up dodge recovery for 90 seconds.
3. Press **B** to lift off the roof. The white dot marks your feet. Pick a piece from the list, press its number, or click its footprint. Move the mouse over the floor. **Q / R** rotate in 15-degree increments. Hold **Shift** for optional 5 cm spacing. Green means the footprint fits. Click or press **E** to secure it. Right-click cancels. **X** stows a selected item. Pick the name again to unpack it.
4. Press **B** again or click **Done**. Take the wheel with **E** or step outdoors with **V**. Pack any pitched tent from outside before driving. Rearrange while parked. Equipment stays attached while you drive. The layout automatically saves on each placement or stow.
5. **C** switches between the chase camera and the driver's seat. **L** switches on the headlights. Brake with **Space** and use **V** to stand up inside or **E** to step outside.

![The floor plan and equipment list](Docs/FieldGuide/Layout.png)

### Wildlife and travel

Try the road south of the bell or visit a supply stop. Six ridge boars roam the highlands. When a boar lowers its head, wait for it to commit and dodge sideways with **Left Ctrl** and a direction. **Shift** sprints. A hit knocks you back and costs three seconds. The bus protects you. **H** from the driver's seat scares nearby boars away.

![Looking out across the highlands](Docs/FieldGuide/Cockpit.png)

### Try your first camp

1. Stand by the starting bell and face the bridge. Walk to the crate to the right of the bell and press **F** to take three timber and two scrap. The blue-banded weather glass beside it can be mined four times with **F**. Walk right up to it.
2. Come back to the bus and press **B**. Look for clear, flat ground. The roof load moves to a pitch next to the vehicle. You get a canvas shelter, chairs, striped awning and lanterns. **1** builds a fire for two timber and **2** a bench for two timber and one scrap. These stay with the bus. You start with two timber.
3. Rest with **T** at the fire. Daylight advances to sunset. Evening advances to dawn. Press **B** to pack everything, then **E** beside the bus to drive. Brake with **Space**, stop and press **E** to step out.
4. Open **M** for the road map. Follow a fork to a gold supply marker. Get out beside a level stretch and pitch again. Build the solar roof with **3** once you have a bench and two spare scrap. It increases the bus's forward speed by 21%.

### Try the optional wind run

The wooden bridge leads to the lighthouse. **E** takes the globe and the bridge sinks. **Q** spends the charge to raise it. To keep the charge, come back via the paved road on the east side. At the starting circle, **E** rings the bell. Both paths restore the signal. A charged arrival permanently powers the east road.

There is a third way. Cross with the empty casing, pitch camp by your bus and press **G** at a workbench with two weather glass. Your globe refills and the bridge sinks again. A refill is available once per trip. It can power the road but cannot set a route record. There is no requirement to accept or finish this run to go camping.

| Input | Use |
| --- | --- |
| A / D, arrows, 1–3 or click | Choose a Fumple |
| Enter or Play | Start, interact or run again |
| W A S D | Move, walk the aisle or drive |
| V | Enter the parked bus or step outside |
| B inside | Open or close the furnishing view |
| 1–9, Q / R, X | Select furniture, rotate, stow in layout mode |
| C / H / L driving | Camera, horn, lights |
| Shift / Left Ctrl | Sprint or dodge outdoors |
| Right mouse drag or left / right arrows | Orbit the camera |
| Tab | Face the weather objective |
| Space | Jump or brake |
| E | Drive, exit when stopped, take globe or ring bell |
| B | Pitch or pack within reach of the bus |
| F | Take supplies or excavate nearby glass |
| 1 / 2 / 3 at camp | Craft a fire, workbench or solar roof |
| T / G at camp | Rest by the fire or recharge at the bench |
| Q | Spend wind to restore the bridge |
| M | Toggle the map, which pauses the outing |
| R | Rescue with a three-second penalty |
| Escape / C | Pause, then C for character choice |

Supplies, dug deposits, gear and records are local. New trips start at the bell with gear packed. A campsite's position and a journey in progress do not persist. The editor and Windows player may have separate saves. Terrain shaping is limited to seven diggable deposits. The bus uses arcade steering and a simplified collision capsule. This version has nine individual furniture pieces on the cabin floor. The rug can go under furniture. The door, driving area and your current standing space stay clear. Outdoor camp gear still packs as a set. The cabin controls are built for Windows. Online play and Android remain future work.

## Develop

- **Assets/FumbleThree/Scripts** contains the motor and expedition rules, the travelling camp, the voxel deposits, field map, character animation, lake mirror and HUD. The original starter scene is intact.
- **Fumble Three → Check outing rules** checks charge, time, fall and delivery invariants. Open Bellwater in Edit Mode for **Test both routes in Play Mode**. Checks use temporary times, a separate furniture save and in-memory camp inventory.
- **Capture field guide** plays a scripted showcase, writes Unity screenshots to **Docs/FieldGuide** and returns to Edit Mode. The evening view shows the full kit. The screenshots include staged camera angles. The cabin, furnishing view and cockpit use the gameplay cameras.
- **Build or regenerate Bellwater** overwrites the generated scene, meshes, materials and character prefabs from the Editor scripts. Duplicate custom edits before regenerating. Playing requires no regeneration.
- **Build Windows player** creates a local, single-scene executable. Builds and local import caches are excluded from Git. Touch input is prototyped for landscape screens and needs verification on hardware.
