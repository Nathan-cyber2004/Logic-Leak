# Logic-Leak
Game for MakerMindz Organization

## Quiz options

The main menu's **FAST-PACED QUIZ** button toggles the question countdown. It is on by default; turning it off removes the timer and prevents timeout damage. The choice is saved between sessions. Each battle also provides two hints: a hint shows the question's explanation as a clue and removes up to two incorrect choices. A hint can be used once per question.

## Character assets

The project uses Unity 6 with URP and a Canvas-based quiz interface. Character art can be added without changing the existing game style:

1. Import licensed character artwork under `Assets/Sprites/Characters/`. For 2D artwork, set each texture's **Texture Type** to **Sprite (2D and UI)** and adjust pixels per unit, filtering, and compression for the target display.
2. Create a character prefab under `Assets/Prefabs/Characters/`. Use a `SpriteRenderer` for a character in the 2D scene, or a `UI > Image` when the character belongs inside a Canvas panel. Set the appropriate sorting layer/order for scene sprites.
3. For animated characters, add an `Animator` and an `Animator Controller` to the prefab. Define animation states and parameters in the controller, then trigger them from the scene's character or dialogue script. Keep the visual prefab separate from quiz logic so it can be reused across levels.
4. Place the prefab in the relevant level scene and wire its references through the Inspector. For dialogue or story panels, use a Canvas `Image` for the portrait and TextMeshPro text for dialogue; show and update those elements from a dedicated dialogue component as the story progresses.
5. `WorldData` already exposes a `monster` Sprite field for level-specific artwork. The current `LevelOneFlow` does not automatically display that field, so connect it to an `Image`/`SpriteRenderer` in the scene (or add that binding to the flow) if it should appear during a quiz.

Keep character art, animation controllers, prefabs, and dialogue presentation in their own assets and components. This makes it possible to add character-led storytelling later without forcing every level to share the same visual design.
