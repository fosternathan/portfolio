metadata name = 'App Service Plan Module'
metadata descrption = 'Module that deploys an app service in Azure.'

import { sku } from '../../types/sku.type.bicep'

//#region Parameters

@description('Offering to create the app service plan as.')
param desiredSku sku

@description('Azure region to create the app service plan in.  Defaults to the same region as the resource group.')
param location string = resourceGroup().location

@description('Unique name of the app service plan.')
@minLength(1)
@maxLength(60)
param name string

@description('Name/Value pair of tags for the app service plan.')
param tags object = {}

//#endregion

//#region Resources

resource appServicePlanInstance 'Microsoft.Web/serverfarms@2022-09-01' = {
  name: name
  location: location
  sku: desiredSku
  tags: tags
}

//#endregion

//#region Outputs

output id string = appServicePlanInstance.id

//#endregion
