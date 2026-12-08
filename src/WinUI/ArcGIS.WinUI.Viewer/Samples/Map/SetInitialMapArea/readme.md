# Map initial extent

Display the map at an initial viewpoint representing a bounding geometry.

![Image of map initial extent](SetInitialMapArea.jpg)

## Use case

Setting the initial viewpoint is useful when a user wishes to first load the map at a particular area of interest.

## How to use the sample

When the sample loads, note that the map view opens at the initial viewpoint defined on the map.

## How it works

1. Instantiate a `Map` object.
2. Instantiate a `Viewpoint` object using an `Envelope` object.
3. Set the starting location of the map with `map.InitialViewpoint`.
4. Set the map in the `MapView`.

## Relevant API

* [Envelope](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Geometry.Envelope.html)
* [Map](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.Map.html)
* [MapView](https://developers.arcgis.com/net/api-reference/api/netwin/winui/Esri.ArcGISRuntime.UI.Controls.MapView.html)
* [Point](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Geometry.MapPoint.html)
* [Viewpoint](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.Viewpoint.html)

## Tags

envelope, extent, initial, viewpoint, zoom
