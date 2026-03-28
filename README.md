M4 Refactoring

- Implemented Cinemachine, removing the script that constrained the main camera, and added mouse scroll to adjust the FOV.

- Utilized the Singleton pattern for audio logic by adding an AudioManager, centralizing sound management and removing individual audio components from most objects.

- Fixed the "sticky wall" issue by adding a Physics Material to prevent the player from sticking to walls mid-air.

- Fixed the jittery movement issue by projecting the movement direction along the floor's surface normal.

- Implemented 3D characters with their respective animations (Player, NPC).

- Implemented a JSON-based save system.

- Implemented the NPC dialogue system (using Ink/Inky & UI).

- Added aesthetic details such as textures and VFX.

- Tweaked and balanced the player's run and jump values.

- Code refactoring and Hierarchy cleanup.
