metadata name = 'Storage Account Module'
metadata description = 'Module that creates a new storage account'

import { appConfigurationDeploymentSettings } from '../../types/deployment/app-configuration/app-configuration-settings.deploy.type.bicep'
import { keyVaultSettingsDeployment } from '../../types/deployment/key-vault/key-vault-settings.deploy.type.bicep'
import { storageAccountBlobServicesDeployment } from '../../types/deployment/storage-account/storage-account-blob-services.deploy.type.bicep'

//#region Parameters

@description('Tier of access for Blob services.')
@allowed([
  'Cool'
  'Hot'
  'Premium'
])
param accessTier string = 'Hot'

@description('Unique name of the app configuration to add values to.')
param appConfigurationName string = ''

@description('Settings for app configuration interaction from this storage account.')
param appConfigurationSettings appConfigurationDeploymentSettings

@description('Settings for blob services creation.')
param blobServiceSettings storageAccountBlobServicesDeployment

@description('Unique name of the key vault to add values to.')
param keyVaultName string = ''

param keyVaultSettings keyVaultSettingsDeployment

@description('Kind of storage account to be created.')
param kind string = 'StorageV2'

@description('Azure reqion to create the storage account in.  Defaults to the same region as the resource group.')
param location string = resourceGroup().location

@description('Unique name of this storage account.')
@minLength(3)
@maxLength(24)
param name string

@description('Name of the offering for this storage account.')
param skuName string

@description('Name/Value pair of tags to add to the storage account')
param tags object = {}

@description('Name of the user assigned identity to run the deployment script as.')
param userAssignedIdentityName string

@description('Unique identifer of the log analytics workspace for application insights for the static website.')
param workspaceId string = ''

//#endregion

//#region Resources

resource storageAccountInstance 'Microsoft.Storage/storageAccounts@2023-01-01' = {
  name: name
  location: location
  tags: tags
  kind: kind
  sku: {
    name: skuName
  }
  properties: {
    accessTier: accessTier
  }
}

module appConfigurationStorageUrlInstance '../app-configuration/app-configuration-key-value.module.bicep' = if(appConfigurationSettings.store) {
  name: '${name}-appConfigurationKeyValue-Module'
  params: {
    appConfigurationName: appConfigurationName
    name: 'StorageAcount-Url'
    value: storageAccountInstance.properties.primaryEndpoints.blob
  }
}

module keyVauleStorageurlInstance '../key-vault/key-vault-secret.module.bicep' = if(keyVaultSettings.store) {
  name: '${name}-keyVaultSecret-module'
  params:{
    name: 'StorageAccount-Url'
    keyVaultName: keyVaultName
    value: storageAccountInstance.properties.primaryEndpoints.blob
  }
}

resource storageAccountBlobServicesInstance 'Microsoft.Storage/storageAccounts/blobServices@2023-01-01' = if(blobServiceSettings.create) {
  name: 'default'
  parent: storageAccountInstance  
}

resource storageAccountBlobServicesContainerInstance 'Microsoft.Storage/storageAccounts/blobServices/containers@2023-01-01' = [for container in blobServiceSettings.containers ?? [] : if(blobServiceSettings.create) {
  name: container
  parent: storageAccountBlobServicesInstance
}]

module storageStaticWebsiteInstance 'x.setStorageStaticWebsite.ps1.bicep' = if(blobServiceSettings.enableStaticWebsite) {
  name: '${name}-staticWebsite-module'
  params: {
    location: location
    storageAccountName: storageAccountInstance.name
    staticWebsiteState: 'Enabled'
    userAssignedIdentityName: userAssignedIdentityName
  }
}

module storageStaticWebsiteAppInsightsInstance '../app-insights/app-insights.module.bicep' = if(blobServiceSettings.enableStaticWebsite) {
  name: 'ai-${name}-staticWebsite-module'
  params: {
    name: 'ai-${name}-staticWebsite'
    location: location
    workspaceId: workspaceId
    tags: tags
  }
}

//#endregion

//#region Outputs

output id string = storageAccountInstance.id
output name string = storageAccountInstance.name

//#endregion
