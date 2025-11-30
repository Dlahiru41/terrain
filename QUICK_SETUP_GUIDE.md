# Quick Setup Guide

## Step-by-Step Setup

### 1. Create Basic Material
1. In Unity, right-click in Project window → Create → Material
2. Name it "TerrainMaterial"
3. Set Shader to "Standard" or "Unlit/Color"
4. If using Standard shader, set:
   - Metallic: 0
   - Smoothness: 0.2-0.3

### 2. Create Terrain GameObject
1. Right-click in Hierarchy → Create Empty
2. Name it "ProceduralTerrain"
3. Add Component → ProceduralTerrainGenerator
4. Drag the TerrainMaterial to the "Terrain Material" slot

### 3. Setup Camera
1. Select Main Camera in Hierarchy
2. Position it above terrain (e.g., position: 128, 50, 128)
3. Rotate to look down at terrain (e.g., rotation: 30, 0, 0)
4. Add Component → TerrainCameraController (for free look)

### 4. Configure Terrain Generator

#### Basic Settings:
- Width: 128 (start small for testing)
- Height: 128
- Scale: 20
- Height Multiplier: 10
- Seed: Any number (change for different terrain)

#### Noise Layers (click plus to add):
**Layer 1 - Base Terrain:**
- Name: "Base"
- Noise Type: Perlin
- Octaves: 4
- Persistence: 0.5
- Lacunarity: 2
- Scale: 50
- Strength: 1.0

**Layer 2 - Detail:**
- Name: "Detail"
- Noise Type: Simplex
- Octaves: 5
- Persistence: 0.5
- Lacunarity: 2
- Scale: 20
- Strength: 0.5

#### Height Texturing:
- Enable "Use Height Texturing"
- Default regions should be pre-configured:
  - Water (blue): 0.0 - 0.3
  - Sand (tan): 0.3 - 0.4
  - Grass (green): 0.4 - 0.65
  - Rock (gray): 0.65 - 0.85
  - Snow (white): 0.85 - 1.0

### 5. Generate Terrain
1. Click "Generate Terrain" button in inspector
2. Wait for mesh generation (may take a few seconds)
3. Click "Randomize Seed" for new terrain

### 6. Add Lighting (Optional)
1. Window → Rendering → Lighting
2. Environment tab → Skybox Material: Default-Skybox
3. Add Directional Light if not present
4. Position at (0, 50, 0), Rotation (50, -30, 0)

## Testing Different Configurations

### Smooth Rolling Hills
```
- Width/Height: 256
- Height Multiplier: 8
- Layer 1: Perlin, Scale 60, Strength 1.0, Octaves 4
- Layer 2: Simplex, Scale 30, Strength 0.3, Octaves 5
```

### Dramatic Mountains
```
- Width/Height: 256
- Height Multiplier: 20
- Layer 1: Perlin, Scale 80, Strength 0.8, Octaves 3
- Layer 2: Simplex, Scale 40, Strength 1.5, Octaves 5, Use Ridged: True
- Enable Slope Coloring, Cliff Threshold: 0.4
```

### Island/Archipelago
```
- Width/Height: 256
- Height Multiplier: 15
- Layer 1: Simplex, Scale 50, Strength 1.0, Octaves 4, Domain Warp: True, Warp: 0.15
- Enable Voronoi Segmentation, Point Count: 20, Influence: 0.3
```

### Alien Terrain
```
- Width/Height: 256
- Height Multiplier: 12
- Layer 1: Worley, Scale 40, Strength 0.8, Octaves 3
- Layer 2: Simplex, Scale 25, Strength 0.6, Octaves 4, Use Billowed: True
- Adjust texture colors to alien palette (purples, greens, etc.)
```

## Camera Controls
- **WASD**: Move
- **E/Space**: Up
- **Q/Ctrl**: Down
- **Shift**: Sprint
- **Right Mouse**: Look around
- **Arrow Keys**: Rotate

## Optimization Tips

### For Better Performance:
- Start with 128x128 terrain while testing
- Use 2-3 noise layers initially
- Reduce octaves (3-4 is usually enough)
- Disable auto-update during configuration

### For Better Quality:
- Increase terrain size to 256x256 or 512x512
- Add more noise layers for complexity
- Increase octaves (5-7) for fine detail
- Use height curve to adjust elevation distribution
- Enable flat shading for stylized look

## Common Issues

**Terrain is all one color:**
- Ensure "Use Height Texturing" is enabled
- Check that texture regions cover full 0-1 range
- Verify terrain material is assigned

**Terrain is too spiky:**
- Reduce height multiplier
- Increase noise scale
- Reduce noise layer strength values

**Terrain is too smooth:**
- Add more octaves
- Add detail layers with smaller scale
- Reduce noise scale on base layer

**Generation is slow:**
- Reduce terrain dimensions
- Reduce octave count
- Disable auto-update

**Terrain looks stretched:**
- Ensure width and height are equal
- Adjust scale values
- Try different noise types (Simplex vs Perlin)

## Next Steps

1. Experiment with different layer combinations
2. Try domain warping for organic shapes
3. Use Voronoi segmentation for biomes
4. Combine ridged and billowed noise
5. Adjust height curve for custom elevation
6. Enable slope coloring for realistic cliffs
7. Create custom texture regions
8. Export terrain mesh for use in other projects

## Advanced Experiments

### Domain Warping:
Add domain warp to Layer 1:
- Enable "Use Domain Warp"
- Warp Strength: 0.1 (subtle) to 0.3 (extreme)

### Voronoi Biomes:
- Enable Voronoi Segmentation
- Point Count: 15-30
- Influence: 0.2-0.5
- Great for creating distinct regions

### Hybrid Noise:
Combine all three types:
- Layer 1: Perlin (base shape)
- Layer 2: Simplex Ridged (mountains)
- Layer 3: Worley (features)

Happy terrain generation!

