# Unity Guidelines — MVP

## Unity Version
- Unity 2022.3 LTS or newer.

## Folder Structure
- `Assets/Scenes` — scenes
- `Assets/Scripts/Core` — core systems
- `Assets/Scripts/Content` — DTOs and loader
- `Assets/Scripts/Modes` — mode logic
- `Assets/Scripts/UI` — UI presenters
- `Assets/Resources/Content/front_brakes` — JSON content
- `Assets/Prefabs`, `Assets/Models`, `Assets/Materials`

## Script Conventions
- One public class per file.
- PascalCase class names.
- Serialized fields use `[SerializeField]`.
- Public methods are minimal and clear.

## Naming Conventions
- Part IDs: snake_case (e.g., `wheel_fl`).
- Steps: `step_#`.
- Modules: lowercase (e.g., `front_brakes`).
