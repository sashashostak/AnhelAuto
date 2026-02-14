# MVP Scope — Front Brakes Module

## Goal
Provide a minimal, functional simulator for disassembly/assembly of the **Skoda Octavia A7 front brakes module**.

## Included Features
- Step-by-step disassembly flow.
- Step-by-step assembly flow (reverse order).
- Learn and Test modes.
- Clickable parts with success/fail feedback.
- Reset module state.
- JSON-based content (BOM, steps, faults).

## Excluded Features
- Physics simulation.
- Advanced animations.
- Complex tooling or UI polish.
- Multiple modules.
- Multiplayer or networking.
- ECS/DOTS.

## Module Definition
Module: **Front Brakes (front left)**

Minimum parts:
- `wheel_fl`
- `caliper_fl`
- `brake_disc_fl`
