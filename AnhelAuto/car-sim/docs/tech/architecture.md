# Architecture — MVP

## Systems

### ContentLoader
Loads JSON from Resources and deserializes into DTOs.

### ModuleState
Tracks removed/installed parts during disassembly/assembly.

### StepRunner
Holds step list, current index, validates actions, and advances the flow.

### ModeManager
Switches between Learn and Test modes (hint on/off).

### PartInteractor
Raycasts from camera, finds `PartTag`, and forwards part actions to `StepRunner`.

### UI Layer
Displays current step, status feedback, and Reset button.

## Interaction Flow
1. `ContentLoader` loads BOM and step lists for the module.
2. `StepRunner` initializes and sets the active sequence.
3. `PartInteractor` detects clicks on `PartTag` objects.
4. `StepRunner` validates the clicked part against the current step.
5. `ModuleState` updates removed/installed parts.
6. UI updates status and current step text.
7. `ModeManager` toggles hints in Learn vs Test mode.
