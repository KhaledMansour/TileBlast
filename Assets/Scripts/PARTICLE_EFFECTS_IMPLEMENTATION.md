# Particle Effects System Implementation

## Overview
A comprehensive particle effects system has been implemented to add vibrant visual feedback similar to Royal Match and Candy Crush games when tiles are matched and destroyed.

## Files Created

### 1. ParticleEffectsManager.cs
**Location**: `Assets/Scripts/ParticleEffectsManager.cs`

**Features**:
- Singleton pattern for easy access throughout the game
- Object pooling system for optimal performance
- Color-matching system that automatically matches particle colors to tile colors
- Intensity scaling based on match size (Default, GroupA, GroupB, GroupC)
- Support for multiple effect types:
  - Match Explosion
  - Sparkles
  - Star Burst
  - Trail Effect
  - Combo Effect

**Key Methods**:
- `PlayMatchExplosion()` - Main explosion when tiles are destroyed
- `PlaySparkles()` - Sparkles around matched tiles
- `PlayStarBurst()` - Star particles for larger matches
- `PlayTrailEffect()` - Trail when tiles fall
- `PlayComboEffect()` - Rainbow effect for very large matches

## Files Modified

### 1. GameGridHandler.cs
**Changes**:
- Added `particleEffectsManager` field
- Integrated particle effects in `OnTileDestroyed()` method
- Effects trigger based on match category:
  - **Default**: Basic explosion + sparkles
  - **GroupA**: Explosion + sparkles (1.5x intensity)
  - **GroupB**: Explosion + sparkles + star burst (2x intensity)
  - **GroupC**: All effects + combo effect (3x intensity)

### 2. TileBehaviour.cs
**Changes**:
- Added `trailParticle` field to track active trail effects
- Integrated trail effects in `MoveTileToCell()` method
- Trail effects automatically start when tiles begin moving
- Trail effects automatically stop when tiles finish moving or are returned to pool

## Unity Editor Setup Required

### Step 1: Create Particle System Prefabs
1. In Unity Editor, create 5 particle system prefabs:
   - `MatchExplosion.prefab`
   - `Sparkles.prefab`
   - `StarBurst.prefab`
   - `TrailEffect.prefab`
   - `ComboEffect.prefab`

2. Save them in: `Assets/Prefabs/Particles/`

3. See `PARTICLE_SETUP_GUIDE.txt` for detailed configuration recommendations.

### Step 2: Add ParticleEffectsManager to Scene
1. Select the `Environment` GameObject in the scene
2. Add the `ParticleEffectsManager` component
3. Assign the particle prefabs to the corresponding fields:
   - Match Explosion
   - Sparkles
   - Star Burst
   - Trail Effect
   - Combo Effect

4. Set Pool Size (default: 20, adjust based on performance needs)

### Step 3: Test
1. Play the game
2. Match tiles to see particle effects
3. Effects should automatically trigger based on match size

## Color System
The system automatically matches particle colors to tile colors:
- Blue → Blue particles
- Green → Green particles
- Pink → Pink particles
- Purple → Purple particles
- Red → Red particles
- Yellow → Yellow particles

## Performance Features
- Object pooling prevents excessive instantiation
- Configurable pool size
- Automatic cleanup after effects complete
- Efficient particle reuse

## Effect Intensity Scaling
Effects automatically scale based on match category:
- **Default**: Standard intensity
- **GroupA**: 1.5x intensity
- **GroupB**: 2x intensity
- **GroupC**: 3x intensity + rainbow combo effect

## Notes
- All particle systems must be created in Unity Editor (not code-generated)
- The system gracefully handles missing prefabs (no errors if prefabs aren't assigned)
- Trail effects are automatically cleaned up when tiles are destroyed or returned to pool
- Particle colors are dynamically set based on tile colors at runtime
