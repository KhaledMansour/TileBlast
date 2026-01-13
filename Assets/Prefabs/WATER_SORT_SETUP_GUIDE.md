# Water Sort Game Setup Guide

## Overview
This guide explains how to set up the 3D water sort puzzle game mechanic in Unity.

## Components Created

### Scripts
1. **WaterColor.cs** - Defines water colors and color helper functions
2. **WaterMask.cs** - Handles 3D water visualization with filling/pouring animations
3. **WaterTube.cs** - Main tube component with configurable water slots
4. **WaterSortGameManager.cs** - Game manager for level setup and tube interactions

### Prefabs
1. **WaterMask.prefab** - 3D water mask for visualization
2. **WaterTube.prefab** - Main tube prefab with water sort mechanics

## Setup Steps

### 1. Create Water Material
1. In Unity, create a new Material: `Assets/Materials/WaterMaterial.mat`
2. Set the material properties:
   - Shader: Standard (or use a water shader for better effects)
   - Rendering Mode: Transparent
   - Metallic: 0
   - Smoothness: 0.8-1.0
   - Enable "Emission" for glow effect (optional)

### 2. Configure WaterMask Prefab
1. Select `Assets/Prefabs/WaterMask.prefab`
2. In the Inspector, find the `WaterMask` component
3. Assign the `WaterMaterial` to the `Water Material` field
4. Adjust settings:
   - `Fill Speed`: 2 (how fast water fills)
   - `Pour Speed`: 3 (how fast water pours out)
   - `Fill Curve`: Animation curve for fill animation

### 3. Configure WaterTube Prefab
1. Select `Assets/Prefabs/WaterTube.prefab`
2. In the Inspector, find the `WaterTube` component
3. Configure settings:
   - `Max Water Slots`: 4 (number of water levels per tube)
   - `Slot Height`: 0.25 (height of each water slot)
   - `Is Selectable`: true (allows clicking)
   - `Water Mask Prefab`: Assign `WaterMask.prefab`
   - `Pour Animation Duration`: 0.5 seconds

### 4. Set Up Game Manager
1. Create an empty GameObject in your scene: `WaterSortGameManager`
2. Add the `WaterSortGameManager` component
3. Configure settings:
   - `Water Tube Prefab`: Assign `WaterTube.prefab`
   - `Tubes Per Row`: 6 (how many tubes per row)
   - `Tube Spacing`: 1.5 (spacing between tubes)
   - `Water Slots Per Tube`: 4 (default slots per tube)

### 5. Create Level Configurations
1. In the `WaterSortGameManager` Inspector, expand `Level Configurations`
2. Add level configurations with:
   - `Level Name`: e.g., "Level 1"
   - `Tube Count`: Number of tubes in this level
   - `Slots Per Tube`: Number of water slots per tube
   - `Initial Water Setup`: List of water colors for each tube

Example Level Setup:
```
Tube 0: [Red, Blue, Green, Yellow]
Tube 1: [Red, Blue, Green, Yellow]
Tube 2: [Purple, Pink, Orange, Brown]
Tube 3: [Purple, Pink, Orange, Brown]
Tube 4: [] (empty)
Tube 5: [] (empty)
```

### 6. Camera Setup (3D)
1. Ensure your camera is set to 3D (Perspective mode)
2. Position camera to view the tubes from an angle
3. Recommended camera settings:
   - Position: (0, 2, -5)
   - Rotation: (20, 0, 0)
   - Field of View: 60

### 7. Lighting Setup
1. Add a Directional Light to the scene
2. Position: (0, 3, 0)
3. Rotation: (50, -30, 0)
4. Intensity: 1.0
5. Enable shadows for 3D effect

## How It Works

### Water Mask System
- Each water slot has its own `WaterMask` GameObject
- Water masks are positioned and scaled to show 3D water levels
- Colors are automatically applied based on `WaterColor` enum
- Animations handle filling and pouring smoothly

### Tube System
- Tubes can hold multiple water slots (configurable)
- Each slot has a color and fill amount
- Water can only be poured if:
  - Source tube is not empty
  - Target tube is not full
  - Target tube is empty OR has matching top color

### Game Flow
1. Click a tube to select it (must have water)
2. Click another tube to pour water
3. Water automatically animates from source to target
4. Game checks win condition when all tubes are complete or empty

## Customization

### Adding New Colors
1. Edit `WaterColor.cs`
2. Add new color to `WaterColor` enum
3. Add color mapping in `WaterColorHelper.GetUnityColor()`

### Adjusting Water Appearance
1. Modify the `WaterMaterial` properties
2. Adjust `WaterMask` component settings
3. Change fill/pour speeds for different feel

### Changing Tube Appearance
1. Edit `WaterTube.prefab`
2. Replace the MeshFilter mesh with a custom tube model
3. Adjust materials and textures

## Performance Tips
- Keep water slot count reasonable (4-6 slots per tube)
- Use object pooling for water masks if creating many tubes
- Optimize water material shader for mobile devices
- Consider using LOD for tubes if many are visible

## Troubleshooting

### Water not showing
- Check that `WaterMask` prefab has material assigned
- Verify `WaterMaskContainer` is created in tube
- Check material transparency settings

### Pouring not working
- Ensure tubes are selectable
- Check that `WaterSortGameManager` is in scene
- Verify tube prefab has `WaterTube` component

### Colors not matching
- Check `WaterColorHelper.GetUnityColor()` implementation
- Verify material color is being set correctly
- Check material shader supports color changes
