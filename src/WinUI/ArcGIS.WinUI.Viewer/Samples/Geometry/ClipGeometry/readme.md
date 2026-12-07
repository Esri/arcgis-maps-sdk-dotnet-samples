# Clip geometry

Clip a geometry with another geometry.

![Image of clip geometry](ClipGeometry.jpg)

## Use case

Create a new set of geometries for analysis (e.g. displaying buffer zones around abandoned coal mine shafts in an area of planned urban development) by clipping intersecting geometries.

## How to use the sample

Click the "Clip" button to clip the blue graphic with the red dashed envelopes.

## How it works

1. Use the static extension method `GeometryEngine.Clip()` to generate a clipped `Geometry`, passing in an existing `Geometry` and an `Envelope` as parameters.  The existing geometry will be clipped where it intersects an envelope.
2. Create a new `Graphic` from the clipped geometry and add it to a `GraphicsOverlay` on the `MapView`.

## Relevant API

* [Envelope](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Geometry.Envelope.html)
* [Geometry](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Geometry.Geometry.html)
* [GeometryEngine.Clip](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Geometry.GeometryEngine.Clip.html)
* [Graphic](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.Graphic.html)
* [GraphicsOverlay](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.GraphicsOverlay.html)

## Additional information

Note: the resulting geometry may be null if the envelope does not intersect the geometry being clipped.

## Tags

analysis, clip, geometry
