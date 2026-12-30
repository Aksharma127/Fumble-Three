# Bellwater verification

Unity 6000.7.1f1 on Windows · URP 17.7.0 · [Controls](../README.md) · [Systems](GameBlueprint.md)

## Reproduce the editor checks

1. Open **Assets / Scenes / Bellwater** in Edit Mode. Save any work in other scenes before switching.
2. Choose **Fumble Three → Check outing rules**. Check the Console for `BELLWATER RULES PASS`.
3. Choose **Fumble Three → Test both routes in Play Mode**. The test uses an isolated record slot, an in-memory inventory and scripted input. It exits Play Mode after printing `BELLWATER PLAY TEST PASS` or the failed assertion.
4. For visual comparison, **Capture field guide** stages a trip in Play Mode and replaces the images in **Docs/FieldGuide**. Use it only when updating the reference images.

## Observed in the editor

| Check | Result |
| --- | --- |
| Select crew, ground contact, jump and pause | Passed. The outing clock froze while paused. |
| Borrow wind, fall into the water, restore bridge, deliver spent casing | Passed. Recovery stayed on the north bank with the globe. |
| Keep charge and follow the east road back | Passed. The road lit up and both records were read back from the test slot. |
| Enter bus, accelerate while steering, brake, exit | Passed using movement input in the scene. |
| Pitch, build fire, pack, open map, gather and build bench | Passed. The map asset was bound and the crafted objects activated. |
| Dig and recharge | Passed a geometry change on extraction and the one-refill limit in the rules. |
| Re-pitch with crafted bench on the north fork | Passed. The test positions the bus and player at a second pitch to isolate relocation from steering. |

[Evening camp](FieldGuide/Lanterns.png) · [Water reflection](FieldGuide/Shore.png) · [Camper](FieldGuide/Camper.png) · [Crew](FieldGuide/Crew.png) · [Day camp](FieldGuide/Camp.png) · [Road map](FieldGuide/Roads.png)

## Coach update checks in Play Mode

The test runs in the actual Bellwater scene. Scripted input and collision queries use the gameplay update at 60 steps per second.

- Started the two wind routes and verified both deliveries, then checked the campsite at two locations.
- Boarded, exited the parked vehicle before driving, boarded again, validated all nine pieces, walked the aisle, brewed tea and slept.
- Chose a bed in overhead mode. An out-of-bounds click kept its prior position. Placed it at a valid screen point, stowed a chair and returned it rotated 90 degrees.
- Activated the driver's camera, horn and lights. Accelerated, turned, braked and stood up. The bed stayed within 5 mm of the intended local position. Re-read the saved layout from an isolated PlayerPrefs slot after replacing its in-memory bed data.
- Checked dodge cooldown and the boar's warning, charge, knockback and retreat on hearing a horn.

[Interior](FieldGuide/Cabin.png) · [Layout](FieldGuide/Layout.png) · [Driver view](FieldGuide/Cockpit.png) · [Boar](FieldGuide/Wildlife.png)

## Windows build

Unity reported a successful 64-bit Windows build. The standalone game started on this machine. The live gameplay view showed the selected character in front of the bus, the bell, the bridge and the new control prompts. The startup log contained no script exceptions or missing shader reports. The route, furniture, wildlife and save checks above ran in the editor. Save readback was tested within Play Mode. A full quit and relaunch with a custom arrangement remains a hands-on check.

Unity's build log warned that pre-baked triangle collision was disabled on the Highlands terrain. The current editor still provides terrain collision. When updating Unity, check mesh baking settings and rerun the route tests before shipping.

## Next hands-on checks

- Drive the entire loop with the keyboard. Try stopping on a slope and between trees, then on a clear verge. A failed pitch should never cost supplies.
- On a fresh save, collect two caches, mine two glass, build all three upgrades, spend wind to cross, recharge at camp and deliver. Check that the road lights up without a timed record.
- Relaunch after gathering. Check that mined surfaces, empty crates and gear persist, and that the packed vehicle starts at the bell.
- Check sunset on the water while rotating the camera. Look for clipped treetops, water seams, dark outlines around the crew and unreadable road markers.
- Measure frame times on the target laptop and an Android device before choosing quality tiers. No frame rate or battery target has been certified.
