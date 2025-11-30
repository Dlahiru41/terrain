# Advanced Procedural Terrain Generation System

## Overview
This terrain generation system implements multiple advanced procedural generation techniques for creating realistic, varied terrain in Unity.

## Features Implemented

### 1. **Multiple Noise Functions**
- **Perlin Noise**: Classic gradient noise, smooth and natural
- **Simplex Noise**: Improved Perlin with fewer directional artifacts and better performance
- **Worley (Cellular) Noise**: Creates cell-like patterns, useful for special terrain features
- **Voronoi Noise**: Region-based segmentation for biome-like terrain divisions

### 2. **Fractal Noise (Octave-Based)**
- **Standard fBm (Fractal Brownian Motion)**: Layers multiple noise frequencies for detail
- **Ridged Noise**: Inverted and sharpened noise creating mountain ridges
- **Billowed Noise**: Creates puffy, cloud-like terrain features

#### Octave Parameters:
- **Octaves**: Number of noise layers (more = more detail)
- **Persistence**: How much each octave contributes (0.5 = each is half as strong)
- **Lacunarity**: Frequency multiplier between octaves (2.0 = each is twice as frequent)
- **Scale**: Base scale of the noise pattern

### 3. **Noise Layer Composition**
- Combine multiple noise layers with different parameters
- Each layer can use different noise types
- Support for domain warping (distorting sampling coordinates)
- Per-layer strength and special effects (ridged, billowed, inverted)

### 4. **Voronoi-Based Terrain Segmentation**
- Divides terrain into distinct regions
- Useful for creating biome boundaries
- Adjustable influence on final terrain
- Edge detection for creating region borders

### 5. **Height-Based Terrain Texturing**
- Automatic coloring based on elevation
- Smooth blending between height regions
- Configurable color regions:
  - Water (low elevation)
  - Sand/Beach
  - Grass/Plains
  - Rock/Mountains
  - Snow (peaks)
- Optional texture noise modulation for variation

### 6. **Slope-Based Coloring**
- Detects steep slopes for cliff/rock coloring
- Blends smoothly with height-based colors
- Configurable cliff threshold

### 7. **Domain Warping**
- Distorts sampling coordinates using additional noise
- Creates more organic, natural-looking terrain
- Configurable per layer

## Usage Instructions

### Basic Setup

1. **Create Terrain GameObject**:
   - Create new GameObject in scene
   - Add `ProceduralTerrainGenerator` component
   - The script will automatically add required MeshFilter and MeshRenderer

2. **Configure Basic Settings**:
   ```
   Width: 256 (terrain grid width)
   Height: 256 (terrain grid height)
   Scale: 20 (affects noise frequency)
   Height Multiplier: 10 (vertical exaggeration)
   ```

3. **Set Up Noise Layers**:
   - **Base Layer**: Use Perlin/Simplex with large scale (50-100) for main terrain shape
   - **Detail Layer**: Add Simplex with smaller scale (10-30) and lower strength (0.3-0.7)
   - **Feature Layer**: Optional Worley or ridged noise for special features

### Example Configurations

#### Rolling Hills
```
Noise Layer 1:
  - Type: Perlin
  - Octaves: 4
  - Scale: 60
  - Strength: 1.0

Noise Layer 2:
  - Type: Simplex
  - Octaves: 5
  - Scale: 25
  - Strength: 0.4
```

#### Mountain Ranges
```
Noise Layer 1:
  - Type: Perlin
  - Octaves: 3
  - Scale: 80
  - Strength: 0.8

Noise Layer 2:
  - Type: Simplex
  - Use Ridged: True
  - Octaves: 5
  - Scale: 40
  - Strength: 1.2
```

#### Island Terrain
```
Noise Layer 1:
  - Type: Simplex
  - Octaves: 4
  - Scale: 50
  - Strength: 1.0
  - Use Domain Warp: True
  - Warp Strength: 0.15

Voronoi Segmentation:
  - Enable: True
  - Point Count: 15
  - Influence: 0.4
```

### Height-Based Texturing

Configure texture regions in the inspector:
1. Set height ranges (0-1) for each region
2. Assign colors for each region
3. Adjust blend range for smooth transitions (0.05-0.15 recommended)
4. Enable texture noise for variation

### Advanced Features

#### Domain Warping
- Enable on individual noise layers
- Start with warp strength of 0.05-0.2
- Higher values create more distortion

#### Voronoi Segmentation
- Great for creating distinct biome regions
- Lower influence (0.2-0.4) for subtle effect
- Higher influence (0.5-0.8) for distinct regions

#### Slope-Based Coloring
- Enable for realistic cliff faces
- Set cliff threshold to 0.3-0.6
- Choose appropriate cliff color (grays/browns)

## Technical Details

### Noise Algorithms

**Simplex Noise**:
- 2D implementation with gradient table
- Faster than Perlin, fewer artifacts
- Output normalized to [0, 1]

**Worley Noise**:
- Cell-based pattern generation
- Three distance functions: F1, F2-F1, F2
- Cached cell points for performance

**Voronoi**:
- Point-based region segmentation
- Distance calculations for cell assignment
- Edge detection support

### Performance Considerations

- Terrain generation is done once at start
- Mesh generation complexity: O(width × height)
- More octaves = more computation time
- Cache clearing available for memory management

### Mesh Generation

- Vertex colors for texturing (no texture maps needed)
- UV mapping for future texture support
- Normal recalculation for lighting
- Optional flat shading for low-poly look

## Controls (with TerrainCameraController)

- **WASD**: Move camera
- **E/Space**: Move up
- **Q/Ctrl**: Move down
- **Shift**: Fast movement
- **Right Mouse + Drag**: Look around
- **Arrow Keys**: Rotate camera

## Scripts Overview

1. **SimplexNoise.cs**: Simplex noise implementation
2. **WorleyNoise.cs**: Cellular/Worley noise generator
3. **VoronoiNoise.cs**: Voronoi diagram generation
4. **FractalNoise.cs**: Octave-based noise (fBm, ridged, billowed)
5. **NoiseLayerCombiner.cs**: Multi-layer noise composition
6. **TerrainTexturing.cs**: Height and slope-based coloring
7. **ProceduralTerrainGenerator.cs**: Main terrain generator
8. **ProceduralTerrainGeneratorEditor.cs**: Custom Unity editor
9. **TerrainCameraController.cs**: Camera movement
10. **TerrainPresets.cs**: Example configurations

## Extending the System

### Adding New Noise Types
1. Create new noise function in appropriate file
2. Add to `FractalNoise.NoiseType` enum
3. Update switch statements in noise generation

### Custom Texturing
1. Modify `TerrainTexturing.cs`
2. Add new texture regions
3. Implement custom blending modes

### Additional Features
- Erosion simulation
- Cave generation (3D noise)
- River/water flow
- Vegetation placement based on terrain

## References

This implementation is based on:
- Ken Perlin's noise algorithms
- Stefan Gustavson's Simplex noise
- Steven Worley's cellular texture basis functions
- Fractal Brownian Motion techniques from procedural generation literature

## Troubleshooting

**Terrain looks too flat**: Increase height multiplier or noise strength
**Too noisy/bumpy**: Reduce octaves or increase scale
**Sharp transitions**: Increase blend range in texture regions
**Performance issues**: Reduce terrain size or octave count
**Stretching artifacts**: Adjust scale values or use Simplex instead of Perlin

