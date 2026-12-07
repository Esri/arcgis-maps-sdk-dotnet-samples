# Edit feature attachments

Add, delete, and download attachments for features from a service.

![Image of edit feature attachments](editfeatureattachments.jpg)

## Use case

Attachments provide a flexible way to manage additional information that is related to your features. Attachments allow you to add files to individual features, including: PDFs, text documents, or any other type of file. For example, if you have a feature representing a building, you could use attachments to add multiple photographs of the building taken from several angles, along with PDF files containing the building's deed and tax information.

## How to use the sample

Tap a feature to load its attachments. Use the buttons to save, delete, or add attachments.

## How it works

1. Create a `ServiceFeatureTable` from a URL.
2. Create a `FeatureLayer` object from the service feature table.
3. Select features from the feature layer with `FeatureLayer.SelectFeatures()`.
4. To fetch the feature's attachments, cast to an `ArcGISFeature` and use`ArcGISFeature.GetAttachmentsAsync()`.
5. To add an attachment to the selected ArcGISFeature, create an attachment and use `ArcGISFeature.AddAttachmentAsync()`.
6. To delete an attachment from the selected ArcGISFeature, use the `ArcGISFeature.DeleteAttachmentAsync()`.
7. After a change, apply the changes to the server using `ServiceFeatureTable.ApplyEditsAsync()`.

## Relevant API

* [ApplyEditsAsync](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.ServiceFeatureTable.ApplyEditsAsync.html#Esri_ArcGISRuntime_Data_ServiceFeatureTable_ApplyEditsAsync)
* [Attachment.GetDataAsync](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.Attachment.GetDataAsync.html)
* [AttachmentsFormElement.FetchAttachmentsAsync](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.FeatureForms.AttachmentsFormElement.FetchAttachmentsAsync.html)
* [DeleteAttachmentAsync](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.ArcGISFeature.DeleteAttachmentAsync.html)
* [FeatureLayer](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.FeatureLayer.html)
* [ServiceFeatureTable](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.ServiceFeatureTable.html)
* [UpdateFeatureAsync](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.FeatureTable.UpdateFeatureAsync.html)

## Additional information

Attachments can only be added to and accessed on service feature tables when their `HasAttachments` property is true.

## Tags

data, image, JPEG, PDF, picture, PNG, TXT
