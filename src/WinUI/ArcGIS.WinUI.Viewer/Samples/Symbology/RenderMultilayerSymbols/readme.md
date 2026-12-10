# Render multilayer symbols

Show different kinds of multilayer symbols on a map similar to some pre-defined 2D simple symbol styles.

![Image of render multilayer symbols](RenderMultilayerSymbols.jpg)

## Use case

Allows you to customize a graphic with a multilayer symbol. For example, you may want more customizable symbols than the one that is provided with the API to display a unique representation of a landmark.

## How to use the sample

The sample loads multilayer symbols for points, polylines, and polygons.

## How it works

1. Create multilayer symbols for each predefined 2D simple symbol style.
    * For multilayer point symbols, use the `MultilayerPoint` constructor.
    * For multilayer polyline symbols, use the `MultiLayerPolyline` constructor.
    * For multilayer polygon symbols, use the `MultiLayerPolygon` constructor.
2. Create graphics by passing in a geometry and the associated symbol.
3. Add graphics to the graphics overlay with `graphicsOverlay.Graphics.Add(graphic)`

## Relevant API

* [Graphic](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.Graphic.html)
* [GraphicsOverlay](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UI.GraphicsOverlay.html)
* [MultilayerPointSymbol](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.MultilayerPointSymbol.html)
* [MultilayerPolygonSymbol](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.MultilayerPolygonSymbol.html)
* [MultilayerPolylineSymbol](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.MultilayerPolylineSymbol.html)
* [PictureMarkerSymbolLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.PictureMarkerSymbolLayer.html)
* [SolidFillSymbolLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.SolidFillSymbolLayer.html)
* [SolidStrokeSymbolLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.SolidStrokeSymbolLayer.html)
* [VectorMarkerSymbolLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Symbology.VectorMarkerSymbolLayer.html)

## Tags

graphic, marker, multilayer, picture, symbol
