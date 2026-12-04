# Update basemap for contrast accessibility

Display a map view that updates between authored light, dark, and high-contrast basemaps.

![Image of Update basemap for contrast accessibility](UpdateBasemapForContrastAccessibility.jpg)

## Use case

Use this pattern when your app needs contrast-responsive basemaps to switch between light, dark, and high-contrast states. This is especially useful with basemaps authored for accessibility, along with reference layers for the associated base layer.

## How to use the sample

When the sample is launched, it displays the chosen contrast basemap. When automatic mode is selected, changing the Windows app theme between light and dark, or turning high contrast on and off, will result in the appropriate basemap being loaded to match settings. Toggle the Windows settings to see the different basemaps.

Switch to manual mode to choose Light, Dark, High contrast light, or High contrast dark directly. Show or hide the basemap's reference layers to compare how labels and boundaries read in each contrast appearance mode.

## How it works

1. Provide four authored basemaps that represent the supported contrast appearances: Light, Dark, High contrast light, and High contrast dark.
2. Resolve which contrast appearance should be active based on the current mode and Windows settings.
    * In manual mode, use the appearance selected in the supporting pane.
    * In automatic mode, resolve the appearance from Windows' current theme and high-contrast settings. This sample subscribes to `Windows.UI.ViewManagement.UISettings.ColorValuesChanged` for theme changes and `Microsoft.UI.System.ThemeSettings.Changed` for high-contrast changes.
3. Assign the chosen `Basemap` to the `Map`'s `Basemap` property.
4. Walk the basemap's `ReferenceLayers` collection and set each layer's `IsVisible` to match the reference layers switch.

## Relevant API

* [Basemap](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.Basemap.html)
* [BasemapStyle](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.BasemapStyle.html)
* [Map](https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/Esri.ArcGISRuntime.Mapping.Map.html)

## About the data

This sample uses four ArcGIS Living Atlas web maps authored for regular light, regular dark, high-contrast light, and high-contrast dark presentation states.

* [Enhanced Contrast Map](https://www.arcgis.com/home/item.html?id=084291b0ecad4588b8c8853898d72445)
* [Enhanced Contrast Dark Map](https://www.arcgis.com/home/item.html?id=3e23478909194c54992eaaee78b5f754)
* [Dark Gray Canvas](https://www.arcgis.com/home/item.html?id=358ec1e175ea41c3bf5c68f0da11ae2b)
* [Light Gray Canvas](https://www.arcgis.com/home/item.html?id=979c6cc89af9449cbeb5342a439c6a76)

The enhanced contrast web maps are designed for accessibility-focused presentation workflows, and the light and dark canvas maps provide the regular contrast companions. You can use these web maps as a starting reference for your own contrast-specific basemap workflows.

## Additional information

For more background information on the cartographic approach behind the enhanced contrast basemaps, see [Working with Enhanced Contrast basemaps to improve accessibility](https://www.esri.com/arcgis-blog/products/arcgis-living-atlas/mapping/working-with-enhanced-contrast-basemaps-to-improve-accessibility/).

On WinUI, automatic mode responds to Windows app theme changes and to high-contrast settings. Toggle the app theme from *Settings > Personalization > Colors* and high contrast from *Settings > Accessibility > Contrast themes* to see automatic mode respond. High-contrast state is read from `Microsoft.UI.System.ThemeSettings.HighContrast`. Outside high contrast, the current theme is read from `UISettings.GetColorValue(UIColorType.Background)` (white = light, black = dark). In high contrast, the system window color is read via Win32 `GetSysColor` and classified as light or dark using a weighted RGB sum that approximates Rec. 601 perceived luma. 

## Tags

accessibility, accessible, basemap, colorblind, contrast, dark, enhanced, high, inclusive, legibility, light, living atlas, readability, vision, visual impairment, WCAG
