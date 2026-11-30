# Logic Leak: A Python Learning Adventure

Logic Leak is a retro cyberpunk educational game that introduces students to Python concepts through short lessons and quiz battles. Players read code examples and choose what the code does or which Python concept applies. The game uses a rule-based quiz system; it does not run a Python interpreter.

## Levels

| # | Level | Python concept | Learning objective |
|---|---|---|---|
| 1 | The Power Grid | Variables and data types | Recognize values, types, arithmetic, and string concatenation. |
| 2 | The Security Gate | Conditions | Compare values and understand `if`, `else`, and Boolean values. |
| 3 | The Supply Chain | Lists | Use indexes, `len()`, and `append()` with lists. |
| 4 | The Data Drill | Loops | Understand `range()`, loop values, and loop syntax. |
| 5 | The System Core | Debugging | Practice arithmetic, comparison operators, and reading printed values. |

Each level has short tutorial cards followed by quiz battles. Correct answers damage the opponent; incorrect answers cost player health. Questions use multiple-choice answers and explain the relevant rule after an answer.

## Game options

- **Fast-paced** enables the question timer. Timed mode also makes the Freeze button available.
- **Casual** removes the timer and hides the Freeze button.
- The Hint button opens a question-specific clue. Hints can be opened repeatedly and do not remove answer choices.
- The Options menu volume slider controls and saves the master audio volume.

## How questions work

The game does not execute Python code. A question provides a code example, an expected answer, distractor answers, and an explanation or hint. The quiz flow compares the selected answer with the expected answer. Question and lesson content is stored in `WorldData` assets under `Assets/Resources/Levels/`.

## Tech stack

| | |
|---|---|
| Engine | Unity 6 (`6000.0.37f1`) |
| Language | C# |
| UI | Unity UI Canvas and TextMeshPro |
| Rendering | Universal Render Pipeline (URP), including a 2D renderer |
| Data | `WorldData` ScriptableObject assets and saved player preferences |
| Current build target | WebGL |

## Repository structure

```text
Assets/
  Resources/Levels/  Lesson, question, and level data assets
  Scenes/            Main menu and individual level scenes
  Scripts/           Menu, lesson, quiz, world, and UI logic
  Fonts/             TextMeshPro font assets
  Music/             Background music
  Settings/          URP and scene-template settings
ProjectSettings/     Unity project and build settings
```

## Getting started

### Requirements

- Unity Hub
- Unity 6.0.37f1 (or a compatible Unity 6 editor)
- The WebGL Build Support module if you plan to make a WebGL build
- Git

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/Nathan-cyber2004/Logic-Leak.git
   ```

2. In Unity Hub, choose **Add project from disk** and select the cloned folder.
3. Open the project with the compatible Unity editor and allow the initial asset import to finish.
4. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

## Adding or editing level content

Level content is stored in `WorldData` assets. The existing assets are named `LevelOne` through `LevelFive` in `Assets/Resources/Levels/`.

To edit a level, select its asset and update its lessons, questions, or boss questions in the Inspector. A question includes a tag, prompt, code sample, correct answer, distractor answers, explanation, and hint. The `WorldData` asset also stores timing, health, and damage settings.

To add a new level, create a `WorldData` asset using **Create > LogicLeak > World**, create and configure its scene, add the scene to the build scene list, and connect it to the main menu. The menu currently has explicit scene-loading methods for the five existing levels.

## Creating character assets

Character art can be added as a separate visual layer without changing quiz validation or lesson data.

1. Add licensed artwork under `Assets/Sprites/Characters/`. For 2D art, set **Texture Type** to **Sprite (2D and UI)** and choose filtering, compression, and pixels per unit for the intended display size.
2. Create a reusable prefab under `Assets/Prefabs/Characters/`.
   - Use a `SpriteRenderer` for a character placed in the 2D world.
   - Use a Canvas `Image` for a portrait or character inside a UI panel.
3. For animation, add an `Animator` and an Animator Controller to the prefab. Define animation states and parameters in the controller, then trigger them from a character or dialogue component.
4. Place the prefab in the relevant level scene and assign its references in the Inspector. Keep character presentation separate from question and answer logic so the character can be reused across levels.
5. `WorldData` has a `monster` Sprite field for level-specific artwork. The current `LevelOneFlow` does not display that field automatically. To show it, add an `Image` or `SpriteRenderer` to the scene and connect it to the level data in the relevant flow component.

For dialogue, use a Canvas panel with a portrait `Image` and TextMeshPro text, then show and update it from a dedicated dialogue component.

## Building

For the current WebGL target:

1. Install WebGL Build Support for the project's Unity editor version.
2. Open **File > Build Profiles** (or **Build Settings**, depending on the editor layout) and select **WebGL**.
3. Confirm the main menu and all five level scenes are included in the build scene list.
4. Choose **Build** and select an output folder.

When validating a build, check the Game view at the target resolution and confirm that the UI remains readable at other aspect ratios. The WebGL build uses IL2CPP, so the editor machine needs enough memory to complete code generation.

## Design notes

- **Art direction:** neon green and pink, dark backgrounds, monospaced fonts, and a terminal-inspired interface.
- **Learning flow:** each level introduces one concept in tutorial cards, then reinforces it through questions and explanations.
- **Character presentation:** character art and dialogue can be added independently from the quiz system.

## Contributing

1. Create a feature branch: `git checkout -b feature/your-change`.
2. Keep scene, asset, and script changes focused on the feature.
3. Commit with a clear message and open a pull request describing the change.

## Contact

Nathan Pereira — nathanpereira204@gmail.com
