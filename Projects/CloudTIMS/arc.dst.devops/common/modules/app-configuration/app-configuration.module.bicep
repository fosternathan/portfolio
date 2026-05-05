metadata name = 'App Configuration Module'
metadata description = 'Module to create an app configuration resource in Azure.'

//#region Parameters

@description('Azure region to create the app configuration in.  Default is the same location as the resource group.')
param location string = resourceGroup().location

@description('Unique name for this app configuration.')
@minLength(5)
@maxLength(50)
param name string

@description('Azure offering to create the app configuration as.')
@allowed([
  'Free'
  'Standard'
])
param skuName string

@description('Name/value pairs of tags for this app configuration')
param tags object = {}

@description('Unique id of the log analytics workspace for the app insights instance.')
param workspaceId string

//#endregion

//#region Resources

resource appConfigurationInstance 'Microsoft.AppConfiguration/configurationStores@2023-03-01' = {
  name: name
  location: location
  tags: tags
  sku: {
    name: skuName
  }
}

resource appConfigurationDiagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: '${name}-diagnostics'
  scope: appConfigurationInstance
  properties: {
    workspaceId: workspaceId
    logs: [
      {
        category: 'HttpRequest'
        enabled: true
      }
      {
        category: 'Audit'
        enabled: true
      }
    ]
    metrics: [
      {
        category: 'AllMetrics'
        enabled: true
      }
    ]
  }
}

//#endregion

//#region Outputs

output id string = appConfigurationInstance.id
output name string = appConfigurationInstance.name

//#endregion
