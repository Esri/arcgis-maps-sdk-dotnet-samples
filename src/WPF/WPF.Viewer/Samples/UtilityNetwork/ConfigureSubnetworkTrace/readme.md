# Configure subnetwork trace

Get a server-defined trace configuration for a given tier and modify its traversability scope, add new condition barriers and control what is included in the subnetwork trace result.

![Image of configure subnetwork trace](ConfigureSubnetworkTrace.jpg)

## Use case

While some traces are built from an ad-hoc group of parameters, many are based on a variation of the trace configuration taken from the subnetwork definition. For example, an electrical trace will be based on the trace configuration of the subnetwork, but may add additional clauses to constrain the trace along a single phase. Similarly, a trace in a gas or electric design application may include features with a status of "In Design" that are normally excluded from trace results.

## How to use the sample

The sample loads with a server-defined trace configuration from a tier. Check or uncheck which options to include in the trace - such as containers or barriers. Use the selection boxes to define a new condition network attribute comparison, and then use 'Add' to add the it to the trace configuration. Click 'Trace' to run a subnetwork trace with this modified configuration from a default starting location.

Example barrier conditions for the default dataset:

* 'Transformer Load' Equal '15'
* 'Phases Current' DoesNotIncludeTheValues 'A'
* 'Generation KW' LessThan '50'

## How it works

1. Create a `ServiceGeodatabase` with a feature service URL.
2. Create and load a `UtilityNetwork` using the service geodatabase, then get an asset type and a tier by their names.
3. Populate the choice list for the comparison source with the non-system defined `Definition.NetworkAttributes`.  Populate the choice list for the comparison operator with the enum values from `UtilityAttributeComparisonOperator`.
4. Create a `UtilityElement` from this asset type to use as the starting location for the trace.
5. Update the selected barrier expression and the checked options in the UI using this tier's `TraceConfiguration`.
6. When 'Network Attribute' is selected, if its `Domain` is a `CodedValueDomain`, populate the choice list for the comparison value with its `CodedValues`.  Otherwise, display a free-form textbox for entering an attribute value.
7. When 'Add' is clicked, create a new `UtilityNetworkAttributeComparison` using the selected comparison source, operator, and selected or typed value. Use the selected source's `NetworkAttribute.DataType` to convert the comparison value to the correct data type.
8. If the Traversability's list of `Barriers` is not empty, create a `UtilityTraceOrCondition` with the existing `Barriers` and the new comparison from Step 7.
9. When 'Trace' is clicked, create `UtilityTraceParameters` passing in `UtilityTraceType.Subnetwork` and the default starting location.  Set its `TraceConfiguration` with the modified options, selections, and expression; then run a `UtilityNetwork.TraceAsync`.
10. When `Reset` is clicked, set the trace configurations expression back to its original value.
11. Display the count of returned `UtilityElementTraceResult.Elements`.

## Relevant API

* [CodedValueDomain](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Data.CodedValueDomain.html)
* [UtilityAssetType](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityAssetType.html)
* [UtilityAttributeComparisonOperator](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityAttributeComparisonOperator.html)
* [UtilityCategory](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityCategory.html)
* [UtilityCategoryComparison](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityCategoryComparison.html)
* [UtilityCategoryComparisonOperator](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityCategoryComparisonOperator.html)
* [UtilityDomainNetwork](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityDomainNetwork.html)
* [UtilityElement](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityElement.html)
* [UtilityElementTraceResult](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityElementTraceResult.html)
* [UtilityNetwork](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityNetwork.html)
* [UtilityNetworkAttribute](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityNetworkAttribute.html)
* [UtilityNetworkAttributeComparison](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityNetworkAttributeComparison.html)
* [UtilityNetworkDefinition](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityNetworkDefinition.html)
* [UtilityTerminal](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTerminal.html)
* [UtilityTier](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTier.html)
* [UtilityTraceAndCondition](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTraceAndCondition.html)
* [UtilityTraceConfiguration](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTraceConfiguration.html)
* [UtilityTraceOrCondition](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTraceOrCondition.html)
* [UtilityTraceParameters](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTraceParameters.html)
* [UtilityTraceResult](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTraceResult.html)
* [UtilityTraceType](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTraceType.html)
* [UtilityTraversability](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.UtilityNetworks.UtilityTraversability.html)

## About the data

The [Naperville electrical](https://sampleserver7.arcgisonline.com/server/rest/services/UtilityNetwork/NapervilleElectric/FeatureServer) network feature service, hosted on ArcGIS Online, contains a utility network used to run the subnetwork-based trace shown in this sample.

## Additional information

Using utility network on ArcGIS Enterprise 10.8 requires an ArcGIS Enterprise member account licensed with the [Utility Network user type extension](https://enterprise.arcgis.com/en/portal/latest/administer/windows/license-user-type-extensions.htm#ESRI_SECTION1_41D78AD9691B42E0A8C227C113C0C0BF). Please refer to the [utility network services documentation](https://enterprise.arcgis.com/en/server/latest/publish-services/windows/utility-network-services.htm).

## Tags

category comparison, condition barriers, network analysis, network attribute comparison, subnetwork trace, trace configuration, traversability, utility network, validate consistency
