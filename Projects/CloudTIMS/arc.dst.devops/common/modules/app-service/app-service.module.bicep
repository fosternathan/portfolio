metadata name = 'App Service Module'
metadata description = 'Module that creates a new app service.'

//#region Parameters

@description('Settings for app configruation interaction from this app service.')
param appConfigurationSettings object

@description('Environment to set the AspNetCore_Environment to.')
param aspCoreNetEnvironment string

@description('Status of creating a system assigend identity for this app service or not.')
param createSystemIdentity bool = false

@description('Status of accepting only https requests for the app service or not.')
param httpsOnly bool = true

@description('Settings for key vault interaction from this app service.')
param keyVaultSettings object

@description('Type of app service the site is for this resource.')
@allowed([
  'Web'
  'Api'
])
param kind string

@description('Azure region to create the app service site in.  Defaults to the same region as the resource group.')
param location string = resourceGroup().location

@description('Unique name of this app service.')
@minLength(2)
@maxLength(60)
param name string

@description('Version of the .NET framework the app service is.')
param netFrameworkVersion string = ''

@description('Unique identifier of the server farm to create this app service in.')
param serverFarmId string

@description('Settings for sql server database interaction for this app service.')
param sqlServerSettings object

@description('Settings for storage account interaction for this app service.')
param storageAccountSettings object

@description('Name/Value pair of tags for the app service.')
param tags object = {}

@description('Unique id of the user assigned identity to use for access to Azure Resources for this app service.')
param userAssignedId string = ''

@description('Principal id of the user assigned identity to use for access to Azure Resources for this app service.')
param userAssignedPrincipalId string = ''

@description('Unique id of the log analytics workspace for the app insights instance.')
param workspaceId string

//#endregion

//#region Resources

module appServiceAppInsightsInstance '../app-insights/app-insights.module.bicep' = {
  name: 'ai-${name}-appService-module'
  params: {
    name: 'ai-${name}'
    location: location
    workspaceId: workspaceId
  }
}

resource appServiceInstance 'Microsoft.Web/sites@2022-09-01' = {
  name: name
  location: location
  tags: tags
  kind: kind
  identity: {
    type: createSystemIdentity ? 'SystemAssigned' : 'UserAssigned'
    userAssignedIdentities: {
      '${userAssignedId}': {}
    }
  }
  properties: {
    httpsOnly: httpsOnly    
    serverFarmId: serverFarmId
    siteConfig: {
      netFrameworkVersion: netFrameworkVersion
      appSettings: [
        { 
          name: 'ASPNETCORE_ENVIRONMENT'
          value: aspCoreNetEnvironment 
        }
        { 
          name: 'AppInsights_InstrumentationKey'
          value: appServiceAppInsightsInstance.outputs.instrumentationKey 
        }
      ]
    }
  }
}

resource appServiceDiagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: '${name}-diagnostics'
  scope: appServiceInstance
  properties: {
    workspaceId: workspaceId
    logs: [
      {
        category: 'AppServiceHTTPLogs'
        enabled: true
      }
      {
        category: 'AppServiceAppLogs'
        enabled: true
      }
      {
        category: 'AppServiceAuditLogs'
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

module keyVaultRoleAssignmentModule '../key-vault/key-vault-role-assignment.module.bicep' = if(keyVaultSettings.canAccess) {
  name: 'kv_${name}-roleAssignment-module'
  params: {
    keyVaultName: keyVaultSettings.name
    principalId: createSystemIdentity ? appServiceInstance.identity.principalId : userAssignedPrincipalId
    principalType: 'ServicePrincipal'
    role: 'Key Vault Secret User'
  }
}

module appConfigurationRoleAssignmentModule '../app-configuration/app-configuration-role-assignment.module.bicep' = if(appConfigurationSettings.canAccess) {
  name: 'ac_${name}-roleAssignment-module'
  params: {
    appConfigurationName: appConfigurationSettings.name
    principalId: createSystemIdentity ? appServiceInstance.identity.principalId : userAssignedPrincipalId
    principalType: 'ServicePrincipal'
    role: 'App Configuration Data Reader'
  }
}

module storageAccountRoleAssignmentModule '../storage-account/storage-account-role-assigment.module.bicep' = if(storageAccountSettings.canAccess) {
  name: 'sa_${name}-roleAssignment-module'
  params: {
    storageAccountName: storageAccountSettings.name
    principalId: createSystemIdentity ? appServiceInstance.identity.principalId : userAssignedPrincipalId
    principalType: 'ServicePrincipal'
    role: 'Storage Blob Data Contributor'
  }
}

//#endregion
