# Scene properties expressions

Update the orientation of a graphic using expressions based on its attributes.

![Image of scene properties expressions](ScenePropertiesExpressions.jpg)

## Use case

Instead of reading the attribute and changing the rotation on the symbol for a single graphic (a manual CPU operation), you can bind the rotation to an expression that applies to the whole overlay (an automatic GPU operation). This usually results in a noticeable performance boost (smooth rotations).

## How to use the sample

Adjust the heading and pitch sliders to rotate the cone.

## How it works

1. Create a new graphics overlay.
2. Create a simple renderer and set its scene properties.
3. Set the heading expression to `[HEADING]`.
4. Apply the renderer to the graphics overlay.
5. Create a graphic and add it to the overlay.
6. To update the graphic's rotation, update the  **HEADING** or **PITCH** property in the graphic's attributes.

## Relevant API

* [GeoElement.Attributes](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.GeoElement.Attributes.html)
* [GraphicsOverlay](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.GraphicsOverlay.html)
* [Renderer.SceneProperties](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.Renderer.SceneProperties.html)
* [RendererSceneProperties.HeadingExpression](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.RendererSceneProperties.HeadingExpression.html)
* [RendererSceneProperties.PitchExpression](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.RendererSceneProperties.PitchExpression.html)
* [RendererSceneProperties](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.RendererSceneProperties.html)
* [SimpleRenderer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.SimpleRenderer.html)

## Tags

3D, expression, graphics, heading, pitch, rotation, scene, symbology
