# Identify layers

Identify features in all layers in a map.

![Image of Identify layers](IdentifyLayers.jpg)

## Use case

`IdentifyLayers` allows users to click on a map, returning features at that location across multiple layers. Because some layer types have sublayers, the sample recursively counts results for sublayers within each layer.

## How to use the sample

Tap to identify features. An alert will show all layers with features under the cursor, as well as a layer count.

## How it works

1. The tapped position is passed to `MapView.IdentifyLayersAsync`
2. For each `IdentifyLayerResult` in the results, features are counted.
    * Note: there is one identify result per layer with matching features; if the feature count is 0, that means a sublayer contains the matching features.

## Relevant API

* [GeoView.IdentifyLayersAsync](https://developers.arcgis.com/net/api-reference/api/netwin/winui/Esri.ArcGISRuntime.UI.Controls.GeoView.IdentifyLayersAsync.html)
* [IdentifyLayerResult.SublayerResults](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.IdentifyLayerResult.SublayerResults.html)
* [IdentifyLayerResult](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.IdentifyLayerResult.html)
* [ILayerContent.Name](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.ILayerContent.Name.html)

## Additional information

The GeoView supports two methods of identify: `IdentifyLayerAsync()`, which identifies features within a specific layer and `IdentifyLayersAsync()`, which identifies features for all layers in the current view.

## Tags

identify, recursion, recursive, sublayers
