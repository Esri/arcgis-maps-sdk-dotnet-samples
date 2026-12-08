# Set initial map location

Display a basemap centered at an initial location and scale.

![Image of set initial map location](SetInitialMapLocation.jpg)

## Use case

You can set a map's initial location when you want to highlight a particular feature or area to establish the context.

## How to use the sample

When the map loads, note the specific location and scale of the initial map view.

## How it works

1. Create a `Map`, specifying a basemap type, latitude and longitude in WGS84, and a level of detail.
2. Display the map in a map view.

## Relevant API

* [BasemapStyle](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.BasemapStyle.html)
* [Map](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.Map.html)
* [MapView](https://developers.arcgis.com/net/api-reference/api/netwin/winui/Esri.ArcGISRuntime.UI.Controls.MapView.html)

## About the data

The map opens with satellite imagery of a guitar-shaped field in the Pampas region of north central Argentina.

## Tags

basemap, center, envelope, extent, initial, lat, latitude, level of detail, location, LOD, long, longitude, scale, zoom level
