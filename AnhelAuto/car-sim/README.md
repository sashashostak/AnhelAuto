# Car Disassembly Simulator (MVP)

Unity-based MVP for step-by-step disassembly/assembly of the Skoda Octavia A7 front brakes module. Data-driven content via JSON.

## Quick Start

1. Open Unity Hub and add the project at `unity/CarSimUnity`.
2. Open the scene `Assets/Scenes/FrontBrakes.unity`.
3. Press Play to interact with parts.

## Validation

Run:

```
python tools/validate_steps.py content/skoda/octavia_a7/modules/front_brakes
```

Expected output: `OK`.
