# Show exploratory viewshed from point in scene

Perform an exploratory viewshed analysis from a defined vantage point.

![Image of exploratory show viewshed from point in scene](ShowExploratoryViewshedFromPointInScene.jpg)

## Use case

An exploratory viewshed analysis is a type of visual analysis you can perform at the current rendered resolution of a scene. The exploratory viewshed shows what can be seen from a given location. The output is an overlay with two different colors - one representing the visible areas (green) and the other representing the obstructed areas (red).

Note: This analysis is a form of "exploratory analysis", which means the results are calculated on the current scale of the data, and the results are generated very quickly but not persisted. If persisted analysis performed at the full resolution of the data is required, consider using a `ViewshedFunction` to perform a viewshed calculation instead.

## How to use the sample

Use the sliders to change the properties (heading, pitch, etc.) of the exploratory viewshed and see them updated in real time. Click on the map to move the exploratory viewshed.

## How it works

1. Create an `ExploratoryLocationViewshed` passing in the observer location, heading, pitch, horizontal/vertical angles, and min/max distances.
2. Set the property values on the exploratory viewshed instance for location, direction, range, and visibility properties.

## Relevant API

* [AnalysisOverlay](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.GeoAnalysis.AnalysisOverlay.html)
* [ArcGISSceneLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.ArcGISSceneLayer.html)
* [ArcGISTiledElevationSource](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.ArcGISTiledElevationSource.html)
* [ExploratoryLocationViewshed](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.GeoAnalysis.ExploratoryLocationViewshed.html)
* [ExploratoryViewshed](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.GeoAnalysis.ExploratoryViewshed.html)

## About the data

The scene shows a [buildings layer in Brest, France](https://www.arcgis.com/home/item.html?id=b343e14455fe45b98a2c20ebbceec0b0) hosted on ArcGIS Online.

## Tags

3D, exploratory viewshed, frustum, scene, visibility analysis
