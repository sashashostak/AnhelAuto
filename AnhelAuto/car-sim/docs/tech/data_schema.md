# JSON Data Schema

## BOM (bill of materials)

```json
{
  "module_id": "front_brakes",
  "parts": [
    { "id": "wheel_fl", "name": "Front Left Wheel" },
    { "id": "caliper_fl", "name": "Front Left Caliper" },
    { "id": "brake_disc_fl", "name": "Front Left Brake Disc" }
  ]
}
```

### Fields
- `module_id` (string)
- `parts` (array of Part)

Part:
- `id` (string)
- `name` (string)

## Steps

```json
{
  "module_id": "front_brakes",
  "steps": [
    {
      "id": "step_1",
      "part_id": "wheel_fl",
      "action": "remove",
      "description": "Remove front left wheel"
    }
  ]
}
```

### Fields
- `module_id` (string)
- `steps` (array of Step)

Step:
- `id` (string)
- `part_id` (string)
- `action` ("remove" | "install")
- `description` (string)

## Faults

```json
{
  "module_id": "front_brakes",
  "faults": [
    {
      "id": "fault_1",
      "part_id": "brake_disc_fl",
      "description": "Brake disc thickness below limit"
    }
  ]
}
```

### Fields
- `module_id` (string)
- `faults` (array of Fault)

Fault:
- `id` (string)
- `part_id` (string)
- `description` (string)
