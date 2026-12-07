# Apply map algebra

Apply map algebra to an elevation raster to floor, mask, and categorize the elevation values into discrete integer-based categories.

![Apply map algebra sample](ApplyMapAlgebra.jpg)

## Use case

Categorizing raster data, such as elevation values, into distinct categories is a common spatial analysis workflow. This often involves applying threshold‑based logic or algebraic expressions to transform continuous numeric fields into discrete, integer‑based categories suitable for downstream analytical or computational operations. These operations can be specified and applied using map algebra.

## How to use the sample

When the sample opens, it displays the source elevation raster. Select the **Categorize** button to generate a raster with three distinct ice age related geomorphological categories (raised shore line areas in blue, ice free high ground in brown and areas covered by ice in teal). After processing completes, use the radio buttons to switch between the map algebra results raster and the original elevation raster.

## How it works

1. Create a `ContinuousField` from a raster file using `ContinuousField.CreateAsync`.
2. Create a `ContinuousFieldFunction` from the continuous field, using `ContinuousFieldSupplier`, and mask values below sea level using `IsGreaterThanOrEqualTo`.
3. Round elevation values down to the lowest 10-meter interval with map algebra operators
    `((continuousFieldFunction / 10).Floor() * 10)`, and then convert the result to a `DiscreteFieldFunction` with
    `ToDiscreteFieldFunction`.
4. Create `BooleanFieldFunction`s for each category by defining a range with map algebra operators such as
    `IsGreaterThanOrEqualTo`, `LogicalAnd`, and `IsLessThan`.
5. Create a new `DiscreteField` by chaining `ReplaceIf` operations into discrete category values and evaluating the
    result with `EvaluateAsync`.
6. Export the discrete field to files with `ExportToFilesAsync` and create a `Raster` with the result. Use it to create
    a `RasterLayer`.
7. Apply a `ColormapRenderer` to the raster and display it in the map view.

## Relevant API

* [BooleanFieldFunction](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Analysis.BooleanFieldFunction.html)
* [ColormapRenderer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Rasters.ColormapRenderer.html)
* [ColorRamp](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Rasters.ColorRamp.html)
* [ContinuousField](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Analysis.ContinuousField.html)
* [ContinuousFieldFunction](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Analysis.ContinuousFieldFunction.html)
* [ContinuousFieldSupplier](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Analysis.ContinuousFieldSupplier.html)
* [DiscreteField](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Analysis.DiscreteField.html)
* [DiscreteFieldFunction](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Analysis.DiscreteFieldFunction.html)
* [MinMaxStretchParameters](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Rasters.MinMaxStretchParameters.html)
* [Raster](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Rasters.Raster.html)
* [RasterLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.RasterLayer.html)
* [StretchRenderer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Rasters.StretchRenderer.html)

## Offline data

This sample downloads the following items from ArcGIS Online automatically:

* [Isle of Arran 10m resolution digital terrain elevation raster](https://www.arcgis.com/home/item.html?id=aa97788593e34a32bcaae33947fdc271)

## About the data

The elevation raster of the Isle of Arran, Scotland is a 10m resolution digital terrain model.
(Data Copyright Scottish Government and SEPA (2014)).

## Tags

elevation, map algebra, raster, spatial analysis, terrain
