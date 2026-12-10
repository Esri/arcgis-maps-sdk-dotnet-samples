# List geodatabase versions

Connect to a service and list versions of the geodatabase.

![Image of list geodatabase versions](ListGeodatabaseVersions.jpg)

## Use case

As part of a multi-user editing scenario, you can check with the server to see how many versions of the geodatabase are outstanding before syncing.

## How to use the sample

When the sample loads, a list of geodatabase versions and their properties will be displayed.

## How it works

1. Create a geoprocessing task referring to a **GPServer** with a **ListVersions** task.
2. Use the task to create default parameters.
3. Use the created parameters to create a job.
4. Run the job to get a `GeoprocessingResult`.
5. Get a list of geoprocessing features from the **Versions** output parameter of the results.
6. Format the geodatabase versions for display.

## Relevant API

* [GeoprocessingFeatures.Features](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingFeatures.Features.html)
* [GeoprocessingFeatures](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingFeatures.html)
* [GeoprocessingJob](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingJob.html)
* [GeoprocessingParameters](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingParameters.html)
* [GeoprocessingResult.Outputs](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingResult.Outputs.html)
* [GeoprocessingResult](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingResult.html)
* [GeoprocessingTask.CreateDefaultParametersAsync](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingTask.CreateDefaultParametersAsync.html)
* [GeoprocessingTask.CreateJob](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingTask.CreateJob.html)
* [GeoprocessingTask](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Geoprocessing.GeoprocessingTask.html)
* [Job&lt;T&gt;.GetResultAsync](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Tasks.Job-1.GetResultAsync.html)

## About the data

The sample uses a [sample geoprocessing service](https://sampleserver6.arcgisonline.com/arcgis/rest/services/GDBVersions/GPServer/ListVersions) hosted on ArcGIS Online.

## Additional information

ArcGIS Server does not include a geoprocessing service for listing geodatabase versions. Instead, you must configure and publish one yourself using ArcGIS Pro. To learn more about geoprocessing services see [Web tools and geoprocessing services](https://enterprise.arcgis.com/en/server/latest/publish-services/linux/what-is-a-web-tool.htm) in the *ArcGIS Server* documentation.

## Tags

conflict resolution, data management, database, multi-user, sync, version
