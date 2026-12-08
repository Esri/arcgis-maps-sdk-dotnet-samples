# Map rotation

Rotate a map.

![Image of map rotation](MapRotation.jpg)

## Use case

A user may wish to view the map in an orientation other than north-facing.

## How to use the sample

Use the slider to rotate the map.

## How it works

1. Instantiate an `Map` object.
2. Set the map in the `MapView` object.
3. Use `SetViewpointRotationAsync` to indicate the rotation angle.

## Relevant API

* [Compass](https://github.com/Esri/arcgis-maps-sdk-dotnet-toolkit/blob/main/docs/compass.md)
* [Map](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.Map.html)
* [MapView](https://developers.arcgis.com/net/api-reference/api/netwin/winui/Esri.ArcGISRuntime.UI.Controls.MapView.html)

## Tags

rotate, rotation, viewpoint
