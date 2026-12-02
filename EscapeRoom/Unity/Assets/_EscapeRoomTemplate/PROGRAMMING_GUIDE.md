# Escape Room Framework - Programming Guide


For the exhaustive architecture, authoring tutorials, API examples, VR workflow and troubleshooting reference, see [DOCUMENTACIO_COMPLETA.md](DOCUMENTACIO_COMPLETA.md).

## Safe setup workflow

The supported entry point is the `Escape Room Framework` menu. Setup commands are idempotent or request confirmation before replacing generated assets. Legacy scene generators, automatic package installation and direct destructive cleanup commands are intentionally hidden.

1. Run `Validation/Run Framework Smoke Tests`.
2. Run `Setup/Create or Update Main Menu Scene` once. It creates `MainMenu.unity` and `GameFlowSettings`. `MainMenu` is first unless an enabled `Intro` already exists; in that case the order remains `Intro → MainMenu`.
3. For VR, let Package Manager import OpenXR, XR Plug-in Management and XRI, then configure the desired OpenXR profiles in Project Settings.
4. Run `Setup/Create or Update VR Player Prefab`. It delegates the rig hierarchy to Unity's installed XRI version and saves `Player_VR.prefab`.
5. In each VR scene, run `Setup/Prepare Current Scene Interactables for VR`. Existing gameplay components are preserved.

## Scene options

Use `SceneFeatureOverride` to enable the flashlight for a room.

## Game flow and endings

`GameFlowManager` owns transitions, pause state and results, but no presentation, audio or rendering.

```csharp
GameFlowManager.EnsureInstance().StartNewGame();
GameFlowManager.EnsureInstance().ReturnToMainMenu();
GameFlowManager.EnsureInstance().CompleteGame(myEndingDefinition);
GameFlowManager.EnsureInstance().FailGame(myEndingDefinition);
```

An `ObjectiveSet` defines the room objectives and completion ending. Objectives can react to puzzle, item, note and interaction events, or custom code can call:

```csharp
ObjectiveManager.Instance.CompleteObjective("restore_power");
```

For a simple exit or defeat volume, use `GameEndTrigger`.

### Independent timed failure mechanics

Use `MovingHazard` and `GameOverTimer` independently. The moving component follows any authored 3D line between its `StartPoint` and `EndPoint`; the timer component publishes its state to the shared gameplay HUD and fails the game at zero. Neither component owns the other.

```csharp
movingHazard.StartHazard();   // wall, ceiling, floor or custom direction
movingHazard.StopHazard();
movingHazard.ResetHazard();

gameOverTimer.StartTimer();   // optional HUD countdown
gameOverTimer.StopTimer();
gameOverTimer.ResetTimer();
```

Create them from `Escape Room Framework > Create > Flow > Moving Hazard (Any Direction)` and `Game Over Timer (HUD)`. Both implement `ISaveable`. `TimedGameOverHazard` remains only as a compatibility component for existing scenes or prefabs.

## Inventory model

Storage and quick access are independent. `InventoryManager.Slots` is persistent storage; `GetQuickSlot` resolves a shortcut without duplicating an item; `AssignQuickSlot` changes only that shortcut. Version 1 saves migrate automatically.

`InventoryItemData` defines category, primary action, readable content, examination, dropping and combinations. UI labels and available actions derive from those capabilities.

Targets implement `IInventoryItemTarget`. `OfferCompatible` opens a filtered selector and never auto-solves. `SelectedOnly` preserves a harder classic mode. `AutoUseSingle` is an explicit accessibility option.

```csharp
public ItemUsePolicy UsePolicy => ItemUsePolicy.OfferCompatible;
public bool ConsumeItemOnUse => true;
public bool AcceptsItem(InventoryItemData item) => item.ItemId == requiredId;
public bool TryUseItem(InventoryItemData item) { Unlock(); return true; }
```

## PC and VR adapters

Gameplay code queries `PlayerPlatformRegistry.Current` instead of `Camera.main` or vendor APIs. It exposes the head, both hands and optional haptics.

The generated VR prefab contains `ModelSocket` children under its hands/controllers. Replace their model children without moving scripts on the rig root.

Unity 6.4 native world-space UI Toolkit is used for VR. `VRUIToolkitPresenter` clones PanelSettings at runtime, so the same prefabs and UXML remain screen-space on PC and world-space in VR. No Canvas dependency is introduced.

## Input and saves

`InputRouter` is the only gameplay input source. Add or rebind actions in `Resources/Input/EscapeRoomInputActions.inputactions`; PC, gamepad and XR bindings coexist without branching mechanics.

The runtime settings menu exposes the principal keyboard bindings through `InputRouter.StartInteractiveRebind`. Overrides are serialized in `GameSettingsData.bindingOverridesJson`, independently from game saves. Call `ResetBindingOverrides` to restore the authored defaults. Gamepad and XR defaults remain in the Input Actions asset so platform bindings cannot be overwritten accidentally by the keyboard screen.

## Newer puzzle types


```csharp
placementPuzzle.Connect("piece_a", "socket_a");
ChainedPuzzle second = multiStagePuzzle.GetPuzzle(1);
Debug.Log($"Current child: {multiStagePuzzle.CurrentPuzzleIndex}, next id: {second.id}");
slidingPuzzle.TryMoveTile("3");
pipePuzzle.RotateTile("pipe_a");
```

All four create from `Escape Room Framework > Create > Puzzles` with example data pre-filled, and all save/load from any state like every other `PuzzleController`. `PuzzleController.ResetPuzzle()` returns any of the eight puzzle types to `Unsolved` without reloading the scene. `CodePanelPuzzle`, `SequencePuzzle`, `PlacementPuzzle` and `PipePuzzle` can optionally randomize their content once per playthrough (seeded from `SaveManager.RunSeed`, so reloading never re-rolls an already-solved puzzle).

## Menu theming and accessibility

`MenuThemeSettings` (`Escape Room Framework` asset menu, or `Create > ScriptableObjects`) is an optional re-skin for `UIToolkitMenuController`: panel background, accent border, title/button colors and text, two `Font` fields and a logo `Sprite`. Assign it on the controller's `_theme` field — leaving it empty renders `EscapeRoomMenu.uss` exactly as authored. `EscapeRoomMenu.uss` also exposes its most-repeated colors as USS custom properties (`--color-accent`, `--color-text`, `--color-title`, `--color-button-bg`, `--color-button-bg-hover`) on `.menu-root` for anyone who'd rather hand-edit the stylesheet.

`GameSettingsData.highContrastMode` (exposed as a toggle in the Settings screen) forces a fixed black/white/yellow palette across every menu screen, and always wins over an assigned `MenuThemeSettings` — accessibility overrides branding, not the other way around.

## Localization

`LocalizationService.Tr(key)` resolves a string against `DefaultLocalizationCatalog.asset` (`Resources/DefaultLocalizationCatalog.asset`) for the language in `GameSettingsData.languageCode`, falling back to the catalog's fallback language, then to the key itself if nothing matches — so a call site is safe to add before its catalog entry exists.

```csharp
label.text = LocalizationService.Tr("Continuar");
LocalizationService.Instance.SetLanguage("en"); // persists via GameSettingsService, fires LanguageChanged
```
