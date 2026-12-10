# Feature collection layer (query)

Create a feature collection layer to show a query result from a service feature table.

![Image of feature collection layer](featurecollectionlayerfromquery.jpg)

## Use case

Consider a national wireless telecommunications company who wants to improve connectivity within areas of poor coverage. Their cell towers, cell tower radii and state boundaries data are held within service feature tables, which can be queried for states that don't meet a certain threshold of coverage. The query result can be used to create and display a single feature collection layer for analysis of areas requiring improved coverage.

## How to use the sample

When launched, this sample displays a map with point features as a feature collection layer. Pan and zoom to explore the map.

## How it works

1. Perform a query using the `QueryFeaturesAsync()` method on a `ServiceFeatureTable`.
2. Instantiate a `FeatureCollectionTable` with the result of the query.
3. Create a `FeatureCollection` and add the feature collection table to it.
4. Create a `FeatureCollectionLayer` from the feature collection.
5. Add the feature collection layer to the map's `OperationalLayers` list.

## Relevant API

* [FeatureCollection](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.FeatureCollection.html)
* [FeatureCollectionLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.FeatureCollectionLayer.html)
* [FeatureCollectionTable](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.FeatureCollectionTable.html)
* [FeatureLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.FeatureLayer.html)
* [FeatureQueryResult](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.FeatureQueryResult.html)
* [FeatureTable](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.FeatureTable.html)
* [QueryParameters](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.QueryParameters.html)
* [ServiceFeatureTable](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.ServiceFeatureTable.html)

## About the data

This application utilizes data from the wildfire feature service. It loads at full extent with features indicating wildfire response point features across the world.

## Tags

layer, query, search, table
