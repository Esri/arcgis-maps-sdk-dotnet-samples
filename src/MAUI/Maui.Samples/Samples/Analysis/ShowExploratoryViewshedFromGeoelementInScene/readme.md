# Show exploratory viewshed from geoelement in scene

Analyze the exploratory viewshed for an object (GeoElement) in a scene.

![Image of show exploratory viewshed from geoelement in scene](showexploratoryviewshedfromgeoelementinscene.jpg)

## Use case

An exploratory viewshed analysis is a type of visual analysis you can perform at the current rendered resolution of a scene. The exploratory viewshed aims to answer the question 'What can I see from a given location?'. The output is an overlay with two different colors - one representing the visible areas (green) and the other representing the obstructed areas (red).

Note: This analysis is a form of "exploratory analysis", which means the results are calculated on the current scale of the data, and the results are generated very quickly but not persisted. If persisted analysis performed at the full resolution of the data is required, consider using a `ViewshedFunction` to perform a viewshed calculation instead.

## How to use the sample

Tap to set a destination for the vehicle (a GeoElement). The vehicle will 'drive' towards the tapped location. The exploratory viewshed analysis will update as the vehicle moves.

## How it works

1. Create and show the scene, with an elevation source and a buildings layer.
2. Add a model (the `GeoElement`) to represent the observer (in this case, a tank).
    * Use a `SimpleRenderer` which has a heading expression set in the `GraphicsOverlay`. This way you can relate the viewshed's heading to the `GeoElement` object's heading.
3. Create an `ExploratoryGeoElementViewshed` with configuration for the viewshed analysis.
4. Add the viewshed to an `AnalysisOverlay` and add the overlay to the scene.
5. Configure the SceneView `CameraController` to orbit the vehicle.

## Relevant API

* [AnalysisOverlay](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.GeoAnalysis.AnalysisOverlay.html)
* [ExploratoryGeoElementViewshed](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.GeoAnalysis.ExploratoryGeoElementViewshed.html)
* [GeodeticDistanceResult](https://developers.arcgis.com/net/api-reference/api/net/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Geometry.GeodeticDistanceResult.html)
* [GeometryEngine.DistanceGeodetic (used to animate the vehicle)](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Geometry.GeometryEngine.DistanceGeodetic.html)
* [ModelSceneSymbol](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.ModelSceneSymbol.html)
* [OrbitGeoElementCameraController](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.OrbitGeoElementCameraController.html)

## Offline data

This sample downloads the following items from ArcGIS Online automatically:

* [bradley_low_3ds.zip](https://www.arcgis.com/home/item.html?id=07d62a792ab6496d9b772a24efea45d0) - Model Scene Symbol for use in ArcGIS Maps SDK for Native Apps samples

## About the data

This sample shows a [Johannesburg, South Africa Scene](https://www.arcgis.com/home/item.html?id=eb4dab9e61b24fe2919a0e6f7905321e) from ArcGIS Online. The sample uses a [Tank model scene symbol](http://www.arcgis.com/home/item.html?id=07d62a792ab6496d9b772a24efea45d0) hosted as an item on ArcGIS Online.

## Tags

3D, analysis, buildings, exploratory viewshed, model, scene, visibility analysis
