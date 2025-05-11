# ORLibrary.txt Converter

This tool allows to convert the `ORLibrary.txt` file from
[davidmchapman/3DContainerPacking](https://github.com/davidmchapman/3DContainerPacking/blob/master/src/CromulentBisgetti.ContainerPackingTests/DataFiles/ORLibrary.txt)
to a better understandable and parseable JSON format.

Pass the path to the file as the sole argument. The converted file is printed
to stdout.

An entry in the input file looks like this:

```text
1 2502505
1 112 104 88.47 89.52 1
587 233 220
3
1 108 0 76 0 30 1 40
2 110 0 43 1 25 1 33
3 92 1 81 1 55 1 39
```

Fist line is an identifier.

The second line is the expected result in the following format:

| Set | Total Items | Packed Items | Container Volume Utilization | Packed Volume of all Items | Solution Time |
|----:|------------:|-------------:|-----------------------------:|---------------------------:|--------------:|
|   1 |         112 |          104 |                      88.47 % |                    89.52 % |         1 sec |

Third line is the size of the container.

Fourth line denotes the number of items `N` to pack that follow.

The next `N` lines are the items to pack into the container.

| ID | Dim 1 | ? | Dim 2 | ? | Dim 3 | ? | Quantity |
|---:|------:|--:|------:|--:|------:|--:|---------:|
|  1 |   108 | 0 |    76 | 0 |    30 | 1 |       40 |
|  2 |   110 | 0 |    43 | 1 |    25 | 1 |       33 |
|  3 |    92 | 1 |    81 | 1 |    55 | 1 |       39 |

The output file format is as follows:

```json
[
  {
    "Id": "1 2502505",
    "ContainerDimensions": {
      "Width": 587,
      "Height": 233,
      "Depth": 220
    },
    "ItemsToPack": [
      {
        "Id": 1,
        "Dimensions": {
          "Width": 108,
          "Height": 76,
          "Depth": 30
        },
        "Quantity": 40
      },
      {
        "Id": 2,
        "Dimensions": {
          "Width": 110,
          "Height": 43,
          "Depth": 25
        },
        "Quantity": 33
      },
      {
        "Id": 3,
        "Dimensions": {
          "Width": 92,
          "Height": 81,
          "Depth": 55
        },
        "Quantity": 39
      }
    ],
    "ExpectedResults": [
      {
        "Set": "1",
        "TotalItems": 112,
        "PackedItems": 104,
        "ContainerVolumeUtilizationFactor": 0.8847,
        "PackedItemsVolumeFactor": 0.8952
      }
    ]
  }
]
```
