# Project Architecture Guide

## Folder Structure

```
Assets/
├── Scenes/                 # All Unity scenes
│   └── MainScene.unity     # Main gameplay scene
├── Scripts/                # All C# scripts
│   ├── Core/              # Core generation logic
│   │   ├── FloorPlanGenerator.cs
│   │   └── WallGenerator.cs
│   └── FPV/               # First-Person View controller
│       └── FPVController.cs
├── Resources/             # Runtime resources
│   └── floorplan.json     # Floorplan data (loaded at runtime)
└── README.md              # This file

## Module Separation

### Core Generation (Independently maintained)
- **FloorPlanGenerator.cs**: Generates 3D geometry from JSON floorplan data
  - No dependencies on FPV system
  - Configurable scale and wall height
  - Automatically adds Rigidbody components for collision
  - Adds Tags to the generated geometry

- **WallGenerator.cs**: Alternative wall generation system
  - Can work independently of FloorPlanGenerator

### FPV Controller (Independent Player Module)
- **FPVController.cs**: Complete first-person player controller
  - Works independently of generation modules
  - Can be added to any project without breaking existing systems
  - Full mouse/keyboard input handling
  - Scalable player height for different world scales

## How to Avoid Conflicts

1. **Don't modify Core modules** unless updating floorplan generation logic
2. **Don't modify FPV module** unless updating player controls
3. **Keep Scripts/Core and Scripts/FPV separate** - they should never reference each other
4. **Use layer masks** to control collision between player and environment

## Team Workflow

- Frontend Developer: Works only in `Scripts/FPV/`
- Backend Developer: Works only in `Scripts/Core/`
- Level Designer: Works in `Scenes/` and configures generators
- No conflicts as long as modules remain independent
