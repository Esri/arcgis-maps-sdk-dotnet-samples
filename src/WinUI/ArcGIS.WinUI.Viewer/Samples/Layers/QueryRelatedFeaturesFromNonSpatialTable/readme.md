# Query related features from non spatial table

Find features in a spatial table related to features in a non-spatial table.

![Image of map image layer tables](QueryRelatedFeaturesFromNonSpatialTable.jpg)

## Use case

The non-spatial tables contained by a map service may contain additional information about sublayer features. Such information can be accessed by traversing table relationships defined in the service.

## How to use the sample

Once the map image layer loads, a list view will be populated with comment data from non-spatial features. Click on one of the comments to query related spatial features and display the first result on the map.

## How it works

1. Create an `ArcGISMapImageLayer` with the URL of a map image service.
2. Load the layer and get one of its tables with `imageLayer.Tables[index]`.
3. To query the table, create a `QueryParameters` object.You can set `queryParameters.WhereClause` to filter the request features.
4. Use `table.QueryFeaturesAsync(parameters)` to get a `FeatureQueryResult` object.
5. The `FeatureQueryResult` is an iterable, so simply loop through it to get each result `Feature`.
6. To query for related features, get the table's relationship info with `table.LayerInfo.RelationshipInfos`. This returns a list of `RelationshipInfo` objects. Choose which one to base your query on.
7. Now create `RelatedQueryParameters` passing in the `RelationshipInfo`. To query related features, use `table.QueryRelatedFeaturesAsync(feature, relatedQueryParameters)`.
8. This returns a list of `RelatedFeatureQueryResult` objects, each containing a set of related features.

## Relevant API

* [ArcGISFeature](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.ArcGISFeature.html)
* [ArcGISMapImageLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.ArcGISMapImageLayer.html)
* [Feature](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.Feature.html)
* [FeatureQueryResult](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.FeatureQueryResult.html)
* [QueryParameters](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.QueryParameters.html)
* [RelatedFeatureQueryResult](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.RelatedFeatureQueryResult.html)
* [RelatedQueryParameters](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.RelatedQueryParameters.html)
* [RelationshipInfo](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.ArcGISServices.RelationshipInfo.html)
* [ServiceFeatureTable](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.ServiceFeatureTable.html)

## About the data

This sample uses the [ServiceRequests map image server](https://sampleserver6.arcgisonline.com/arcgis/rest/services/ServiceRequest/MapServer), which is used to collect non-emergency requests for service from the general public.

## Additional information

You can use `arcGISMapImageLayer.LoadTablesAndLayersAsync()` to recursively load all sublayers and tables associated with a map image layer.

## Tags

features, query, related features, search
