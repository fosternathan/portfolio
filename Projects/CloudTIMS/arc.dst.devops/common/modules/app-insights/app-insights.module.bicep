metadata name = 'App Insights Module'
metadata description = 'Module that creates a new app insights'

//#region Parameters

@description('THe type of application being monitored.')
@allowed([
  'other'
  'web'
])
param applicationType string = 'web'

@description('Kind of application this application insights is for.')
param kind string = ''

@description('Azure region to create the application insights in.  Defaults to the same region as the resource group.')
param location string = resourceGroup().location

@description('Unique name for this application insights instance.')
@minLength(1)
@maxLength(260)
param name string

@description('Name/Value pair of tags to be applied to this application insights.')
param tags object = {}

@description('Unique identifier of the log analytics workspace for this application insights.')
param workspaceId string

//#endregion

//#region Resources

resource appInsightsInstance 'Microsoft.Insights/components@2020-02-02' = {
  name: name
  location: location
  tags: tags
  kind: kind
  properties: {
    Application_Type: applicationType
    WorkspaceResourceId: workspaceId
    Flow_Type: 'Bluefield'
    Request_Source: 'rest'
  }
}

//#endregion

//#region Outputs

output id string = appInsightsInstance.id
output instrumentationKey string = appInsightsInstance.properties.InstrumentationKey

//#endregion
