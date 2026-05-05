metadata name = 'Log Analytics Module'
metadata description = 'Module to create a log analytics resource in Azure.'

//#region Parameters

@description('Name of the offering to use for this log analytics workspace.')
@allowed([
  'Free'
  'LACluster'
  'PerGB2018'
  'PerNode'
  'Premium'
  'Standalone'
  'Standard'
])
param skuName string

@description('Azure region to create the log analytics workspace in, defaults to same as resource group.')
param location string = resourceGroup().location

@description('Unique name for the new log analytics workspace.')
@minLength(4)
@maxLength(63)
param name string

@description('Name/Value pairs of data to be added to the log analytics.')
param tags object = {}

//#endregion

//#region Resources

resource logAnalyticsInstance 'Microsoft.OperationalInsights/workspaces@2022-10-01' = {
  name: name
  location: location
  tags: tags
  properties: {
    sku: {
      name: skuName
    }
  }
}

//#endregion

//#region Outputs

output id string = logAnalyticsInstance.id
output name string = logAnalyticsInstance.name

//#endregion
