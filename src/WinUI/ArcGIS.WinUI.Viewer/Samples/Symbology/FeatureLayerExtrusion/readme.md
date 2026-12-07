# Feature layer extrusion

Extrude features based on their attributes.

![Image of feature layer extrusion](FeatureLayerExtrusion.jpg)

## Use case

Extrusion is the process of stretching a flat, 2D shape vertically to create a 3D object in a scene. For example, you can extrude building polygons by a height value to create three-dimensional building shapes.

## How to use the sample

Press the button to switch between using population density and total population for extrusion. Higher extrusion directly corresponds to higher attribute values.

## How it works

1. Create a `ServiceFeatureTable` from a URL.
2. Create a feature layer from the service feature table.
    * Make sure to set the rendering mode to dynamic.
3. Apply a `SimpleRenderer` to the feature layer.
4. Set `ExtrusionMode` of render, `renderer.SceneProperties.ExtrusionMode = SceneProperties.ExtrusionMode.BaseHeight`.
5. Set extrusion expression of renderer, `renderer.SceneProperties.ExtrusionExpression = "[POP2007]/ 10"`.

## Relevant API

* [ExtrusionMode](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.ExtrusionMode.html)
* [FeatureLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.FeatureLayer.html)
* [RendererSceneProperties.ExtrusionExpression](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.RendererSceneProperties.ExtrusionExpression.html)
* [RendererSceneProperties](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.RendererSceneProperties.html)
* [ServiceFeatureTable](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.ServiceFeatureTable.html)
* [SimpleRenderer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.SimpleRenderer.html)

## Tags

3D, extrude, extrusion, extrusion expression, height, renderer, scene
