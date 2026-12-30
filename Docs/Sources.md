# Bellwater • Credits and technical references

## Included resources

- [Rock Face](https://polyhaven.com/a/rock_face) by Greg Zaal and Dario Barresi, Poly Haven, CC0. The 1K diffuse, OpenGL normal and packed ambient occlusion, roughness and metalness maps are projected over mountain slopes. The shader blends them against the grass and snow using height and slope.
- [Wood Table 001](https://polyhaven.com/a/wood_table_001) by Dimitrios Savva and Rico Cilliers, Poly Haven, CC0. The coach floor, fittings and cabinetry use the 1K colour, normal and packed maps in local coordinates. All six texture downloads were checked against the hashes published by Poly Haven.
- The footstep recordings come from the project's existing TimmyRobot effects. Short horn and engine waveforms are created in CoachCabin. No soundtrack was added.

- [FastNoiseLite for C#](https://github.com/Auburn/FastNoiseLite/blob/master/CSharp/FastNoiseLite.cs) by Jordan Peck and contributors. The editor uses seeded ridged OpenSimplex2 to generate the mountain profile. The original MIT notice stays in Assets/FumbleThree/Editor/ThirdParty/FastNoiseLite.cs. Git blob 9b52a2e1633678b031587ffe1474a093f2c6aff1.
- [Kloofendal 48d Partly Cloudy, Pure Sky](https://polyhaven.com/a/kloofendal_48d_partly_cloudy_puresky), Greg Zaal, Poly Haven, CC0. The 2K Radiance HDR panorama is saved in Assets/FumbleThree/Art/Kloofendal.hdr. The custom sky shader changes its exposure and tint during the day.
- The Inter font, land, pickup and respawn effects came with the existing Unity project. Geometry, maps, shader code, character models and the bus were authored for Bellwater. The screenshots are Unity renders.

## Design and engineering reading

- [Outbound](https://store.steampowered.com/app/2681030/Outbound/) makes the vehicle a home that evolves through furnishing and crafting. This suggested a short transition between walking, arranging and driving. Bellwater's overhead plan lets you see the entire small room and use numbered controls when a prop is hidden.
- [Raft](https://store.steampowered.com/app/648800/Raft/) pairs a mobile home with hazards during supply gathering. Here, furnishing stays peaceful while a timed charge makes leaving the bus to gather supplies a decision.
- [Pacific Drive](https://store.steampowered.com/app/1458140/Pacific_Drive/) centres the player's survival around a car. The cabin camera, functional horn, brake lamps and gauges make the same bus part of how you read and respond to the world. All new meshes and interactions were built for this project.


- [Square Glade's interview about Outbound](https://unity.com/blog/square-glade-games-outbound-community-choice-award) informed the idea of travelling with a base. Bellwater's distinctive choice is whether to carry weather, consume it, or use camp to make it again.
- [Ironwood Studios' discussion of Pacific Drive](https://www.reddit.com/r/pacificDrive/comments/1i3pxtd/) informed the driving and return loop.
- [Terrain3D](https://github.com/TokisanGames/Terrain3D) and [Voxel Tools](https://github.com/Zylann/godot_voxel) target Godot. They were references for terrain regions, levels of detail and smooth surfaces. [Marching Cubes for Unity](https://github.com/Scrawk/Marching-Cubes) was reviewed as another approach. The actual Unity scene uses a generated height field and a separate surface-nets implementation for editable weather glass. None of these three engines or tools is a runtime dependency.
