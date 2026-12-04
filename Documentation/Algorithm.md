# Packman 3D Bin Packing Algorithm

## Algorithm Foundation

### Core Principles

The algorithm is fundamentally a layer-based 3D bin packing approach that operates on these key principles:

1. **Layered Packing**: Items are packed into horizontal layers within the container
2. **Gap-Filling**: Available spaces (gaps) within each layer are systematically filled
3. **Multi-Orientation**: Both containers and items are tried in all possible orientations
4. **Greedy Best-Fit**: Items are selected based on dimensional proximity to available gaps
5. **Layer-in-Layer**: Items exceeding layer height trigger nested layer creation

### Academic Foundation

The algorithm implements the methodology described in:
- **Primary Source**: Baltacioglu, E. (2001). "The Distributer's Three-Dimensional Pallet-Packing Problem: A Human Intelligence-Based Heuristic Approach." MS Thesis, Air Force Institute of Technology. [DTIC ADA391201](https://apps.dtic.mil/sti/citations/ADA391201)
- **Implementation Heritage**: Inspired by proven EB-AFIT algorithm implementations with modern enhancements

## Algorithm Architecture

### High-Level Flow

```
1. Generate Iterations
   ├── For each container orientation (up to 6)
   └── For each candidate layer height

2. Execute Iterations (in parallel)
   ├── Initialize layer at Y=0 with proposed height
   ├── Pack items into current layer using gap-filling
   ├── Handle layer-in-layer for oversized items
   └── Create next layer and repeat until container full

3. Select Best Result
   └── Compare all results using configurable criteria
```

### Core Components

#### 1. Iteration Generation (`Iteration.cs`)

The algorithm explores the solution space by generating all possible combinations of:

- **Container Orientations**: Up to 6 unique orientations of the container
- **Initial Layer Heights**: Candidate heights derived from item dimensions

The iteration generator uses a nested loop approach:
```
FOR each unique container orientation:
    FOR each candidate layer height:
        YIELD new Iteration(orientation, height)
```

This creates a comprehensive search space where each iteration represents one specific way to attempt packing the items.

#### 2. Layer Management (`Layer.cs`)

The Layer class provides a high-level interface for packing items into a single horizontal layer within the container. It encapsulates all gap management and item placement logic.

**Public API**:
```csharp
// Factory method to create a layer
Layer<TItem> Layer<TItem>.Create(Dimensions containerDimensions, Length yOffset, Length height)

// Main packing operation
PackedItem<TItem>? TryPackNextItem(UnpackedItems<TItem> unpackedItems)

// Layer height management for layer-in-layer optimization
void IncreaseHeightTo(Length newHeight)

// Layer dimensions access
Dimensions Dimensions { get; }
```

**Core Behavior**:
- **`TryPackNextItem()`**: Attempts to pack the best-fitting item from the available items into the next available gap
- **Gap Management**: Internally manages gaps using the LayerGaps system with leftmost-deepest-first selection
- **Item Selection**: Automatically selects the best-fitting item considering all possible rotations
- **Returns**: PackedItem with final location and orientation, or null if no item can be packed
- **Encapsulation**: All gap-finding and item-placement details are internal implementation

#### 3. Layer Candidate Selection (`LayerCandidate.cs`)

Layer candidates are scored based on dimensional compatibility with available items. The scoring algorithm works as follows:

```
FOR each item:
    score1 = |item.width - candidateHeight|
    score2 = |item.height - candidateHeight|  
    score3 = |item.depth - candidateHeight|
    itemScore = MIN(score1, score2, score3)

totalScore = SUM of all itemScores
```

**Selection Criteria**:
- Lower scores indicate better dimensional fit
- Candidates that waste less space are preferred
- All possible item orientations are considered

#### 4. Layer-Based Packing (`PackingAlgorithm.cs`)

The main packing loop operates layer by layer:

```
WHILE (space remains in container AND items remain unpacked):
    1. Pack current layer using layer.TryPackNextItem() in a loop
    2. Add packed items to result
    3. Move to next vertical position (layerYOffset += actualLayerHeight)
    4. Calculate optimal height for next layer based on remaining items
    5. Repeat until container full or no more items fit
```

Each layer is packed independently using the Layer class's simplified API. The layer height is dynamically determined based on the remaining items and available space. The Layer class handles all internal gap management and item selection logic.

## Gap Management System

The gap management system is an internal implementation detail of the Layer class. It is responsible for tracking available spaces within a layer and selecting optimal placement positions for items.

### Gap Representation

Packman uses a simplified gap management approach based on tracking gap corner positions:

**Key Concepts**:
- **GapOffset**: Represents the front-left corner of an available space using (X, Z) coordinates
- **LinkedList**: Maintains gaps in order for efficient access and merging
- **Dynamic Calculation**: Gap dimensions are calculated on-demand based on neighboring offsets

### Gap Finding Algorithm

The gap finding algorithm implements the leftmost-deepest-first strategy:

```
bestGap = first gap in list
FOR each subsequent gap in list:
    IF gap.Z < bestGap.Z THEN
        bestGap = gap

Calculate gap dimensions:
    gapWidth = nextOffsetX - currentOffsetX
    gapDepth = MIN(prevOffsetZ, nextOffsetZ) - currentOffsetZ
    
RETURN gap with calculated dimensions
```

**Selection Strategy**:
1. **Primary**: Smallest Z coordinate (closest to front)
2. **Secondary**: Smallest X coordinate (leftmost position)
3. **Rationale**: Maintains left-to-right, front-to-back packing order

### Gap Updates and Merging

When an item is placed into a gap, the gap structure is updated to reflect the new topology:

```
newGapBehind = (currentX, currentZ + item.depth)

IF item.width < gap.width THEN
    // Item doesn't fill full width - create side gap
    CREATE gap at (currentX + item.width, currentZ) 
    INSERT newGapBehind before current gap
ELSE
    // Item fills full width - just update current gap
    UPDATE current gap to newGapBehind

MERGE any neighboring gaps with identical Z coordinates
```

**Gap Update Logic**:
- **Behind Item**: Always create new gap offset behind placed item
- **Beside Item**: Create side gap only if item doesn't fill full width
- **Automatic Merging**: Merge gaps with identical Z coordinates

## Item Selection System

### Multi-Criteria Selection

The algorithm selects items according to the following precedence rules:

1. Prefer items that fit within layer height over those that exceed it
2. Among items with same height compliance, prefer item with height closest to gap height
3. Among items with same height difference, prefer item with width closest to gap width
4. Among items with same height and width differences, prefer item with depth closest to gap depth

Items that exceed any of the remaining container dimensions, or that exceed the gap width are excluded.

Every item is rotated in all up to 6 valid and unique orientations and each rotation is scored separately.

## Layer-in-Layer Algorithm

As an optimization, the algorithm implements a "layer-in-layer" strategy that allows filling an item in a gap that exceeds the current layer height. If such an item is selected, the layer height is expanded to accomodate the item. The space created by this expansion above previously packed items is then treated as a new nested layer, which can be recursively packed with remaining items.

### Implementation Details

The layer-in-layer algorithm follows this process:

```
CREATE layer with initial height
INITIALIZE nested layer info as empty

WHILE items can be packed into layer:
    packedItem = layer.TryPackNextItem(unpackedItems)
    IF packedItem is not null:
        ADD packedItem to result
        
        IF packedItem.height > layer.height:
            UPDATE nested layer info with packedItem dimensions
            EXPAND layer height to accommodate packedItem
    ELSE:
        BREAK (no more items can be packed)

IF nested layer info exists:
    nestedOffset = currentOffset + initialLayerHeight  
    nestedHeight = maxItemHeight - initialLayerHeight
    nestedDepth = depth from first oversized item
    
    RECURSIVELY pack nested layer with reduced dimensions
    ADD nested results to packed items

RETURN (packed items, final layer height)
```

### Layer-in-Layer Process

1. **Initial Layer Packing**: Pack items normally into the layer
2. **Height Expansion**: When an item exceeds layer height, expand the layer dynamically
3. **Nested Space Tracking**: Track the expanded space that becomes available for nested packing
4. **Recursive Packing**: Recursively pack the nested space with remaining items
5. **Space Optimization**: The nested layer has reduced dimensions based on already-placed items

### Nested Layer Information

The nested layer tracking system maintains essential information about the expanded vertical space:

**Key Properties**:
- **Height**: Maximum height of oversized items in the layer (grows as taller items are added)
- **Depth**: Z-position of the nested space (inherited from first oversized item's location)
- **Width**: Inherited from parent layer (full container width)

**Update Logic**: When an oversized item is placed, the system updates the maximum height and sets the depth boundary if not already established.

## Key Semantic Differences vs Reference Implementation

### Gap Tracking and Selection

**Reference Implementations**:
- Track layer topology using detailed edge coordinates (right-corner positions)
- Use 4 distinct situational cases when placing items into gaps
- Maintain precise geometric topology of layer boundaries

**Packman**:
- Track gaps using front-left corner coordinates only
- Use simplified 2-case logic when placing items (fills width vs. doesn't fill width)
- Automatically merge adjacent gaps with identical Z coordinates

**Impact**: The different gap tracking approaches can lead to different gap selections in complex packing scenarios, potentially affecting which items get placed where and the overall packing efficiency.

### Compatibility Goal

`PackingGoal.Compatibility` closes these differences where they change how much is packed, so that it packs the same number of items and the same volume as the reference C# implementation. It runs the same algorithm with `WallGapAlignment.Compatibility`, which:

- aligns items like `PreferNeighbour`, except that in a gap between two columns of equal depth the item goes to the side chosen by the free space to either wall (SUBSITUATION-4A);
- merges a column filled to its full width between two columns of different depth with its left neighbour only (SUBSITUATION-4B), so the two equally deep columns stay apart;
- scores an item's depth against the gap's left neighbour whenever it has one.

It also tries the container orientations in the reference's order and, in `PackOptimal`, keeps the earliest packing with the largest volume, which together decide which of two equally voluminous packings is returned. `KnownSolutionTests` holds it to the reference's packed count and volume on the whole corpus, and `CompatibilityTests` compares it with the reference on random inputs.

