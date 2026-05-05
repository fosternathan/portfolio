metadata name = 'Main Module'
metadata description = 'Module that provides the default features for Azure resources.'

import { deployment } from '../types/deployment/deployment.type.bicep'

import { replaceAbbreviation } from '../functions/replaceAbbreviation.function.bicep'
import { replaceFunction } from '../functions/replaceFunction.function.bicep'

import { environmentDefaults } from '../variables/environmentDefaults.variable.bicep'
import { resourceAbbreviations } from '../variables/resourceAbbreviations.variable.bicep'

//#region Parameters

@description('Details of the Azure resources to be deployed for each environment.')
param deploymentDetails deployment

@description('Environment being deployed.')
@allowed([
  'dev'
  'uat'
  'prod'
])
param environment string

@description('Azure region to create the resources in, defaults to same as resource group.')
param location string = resourceGroup().location

//#endregion

//#region Variables

var baseResourceName = '{abbreviation}-${environment}-${deploymentDetails.appName}'

var environmentDefaultSettings = environmentDefaults
var resourceAbbreviationDetails = resourceAbbreviations

var resourceNames = {
  appConfiguration: replaceAbbreviation(baseResourceName, resourceAbbreviationDetails.appConfiguration)
  appService: '${replaceAbbreviation(baseResourceName, resourceAbbreviationDetails.appService)}-{function}'
  appServicePlan: '${replaceAbbreviation(baseResourceName, resourceAbbreviationDetails.appServicePlan)}-{function}'
  database: '${replaceAbbreviation(baseResourceName, resourceAbbreviationDetails.database)}-{function}'
  keyVault: replaceAbbreviation(baseResourceName, resourceAbbreviationDetails.keyVault)
  logAnalytics: replaceAbbreviation(baseResourceName, resourceAbbreviationDetails.logAnalytics)
  sqlServer: replaceAbbreviation(baseResourceName, resourceAbbreviationDetails.sqlServer)
  storageAccount: '${resourceAbbreviationDetails.storageAccount}${environment}${toLower(deploymentDetails.appName)}{function}'
}

@description('Details of the Azure resources to be deployed.')
var deploymentDetail = first(filter(deploymentDetails.environments, x => x.name == environment))

@description('Details of the default values for this environment.')
var environmentDefaultDetail = first(filter(environmentDefaultSettings!, x => x.name == environment))

//#endregion

//#region Resources/Modules

module deploymentUserAssignedIdentityModule './user-assigned-identity/user-assigned-identity.module.bicep' = {
  name: 'uai-deployment-${deploymentDetails.appName}-module'
  params: {
    name: 'uai-deployment-${deploymentDetails.appName}'
    location: location
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
  }
}

module appUserAssignedIdentityModule './user-assigned-identity/user-assigned-identity.module.bicep' = {
  name: 'uai-${deploymentDetails.appName}-module'
  params: {
    name: 'uai-${deploymentDetails.appName}'
    location: location
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
  }
}

module deploymentRoleAssignmentModule './role/role-assignment.module.bicep' = {
  name: 'ra-deployment-${deploymentDetails.appName}-module'
  dependsOn: [
    deploymentUserAssignedIdentityModule
  ]
  params: {
    name: '8522b296-5803-434f-a1c5-8264acd576bb'
    principalId: deploymentUserAssignedIdentityModule.outputs.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: resourceId('Microsoft.Authorization/roleDefinitions', 'b24988ac-6180-42a0-ab88-20f7382dd24c')
  }
}

module logAnalyticsModule './log-analytics/log-analytics.module.bicep' = if(deploymentDetail!.logAnalytics.create) {
  name: '${resourceNames.logAnalytics}-module'
  params: {
    name: resourceNames.logAnalytics
    location: location
    skuName: any(contains(deploymentDetail!.logAnalytics, 'sku') ? deploymentDetail!.logAnalytics!.sku!.name : environmentDefaultDetail!.logAnalytics!.sku.name)
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
  }
}

module appConfigurationModule './app-configuration//app-configuration.module.bicep' = if(deploymentDetail!.appConfiguration.create) {
  name: '${resourceNames.appConfiguration}-module'
  params: {
    name: resourceNames.appConfiguration
    location: location
    skuName: any(contains(deploymentDetail!.appConfiguration, 'sku') ? deploymentDetail!.appConfiguration!.sku!.name : environmentDefaultDetail!.appConfiguration!.sku.name)
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
    workspaceId: logAnalyticsModule.outputs.id
  }
}

module keyVaultModule './key-vault/key-vault.module.bicep' = if(deploymentDetail!.keyVault.create) {
  name: '${resourceNames.keyVault}-module'
  params: {
    name: resourceNames.keyVault
    location: location
    enableRbacAuthorization: deploymentDetail!.keyVault.?enableRbacAuthorization ?? false
    skuFamily: any(contains(deploymentDetail!.keyVault, 'sku') ? deploymentDetail!.keyVault!.sku!.family : environmentDefaultDetail!.keyVault!.sku.family)
    skuName: any(contains(deploymentDetail!.keyVault, 'sku') ? deploymentDetail!.keyVault!.sku!.name : environmentDefaultDetail!.keyVault!.sku.name)
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
    workspaceId: logAnalyticsModule.outputs.id
  }
}

module storageAccountModule './storage-account/storage-account.module.bicep' = [for function in deploymentDetail!.storageAccount.functions ?? [] : if(function.create) {
  name: '${replaceFunction(resourceNames.storageAccount, toLower(function.name))}-module'
  dependsOn: [
    deploymentRoleAssignmentModule
  ]
  params: {
    name: replaceFunction(resourceNames.storageAccount, toLower(function.name))
    location: location
    accessTier: any(contains(function, 'accessTier') ? function.accessTier : environmentDefaultDetail!.storageAccount!.blobServices!.accessTier)
    appConfigurationSettings: function.appConfiguration
    keyVaultName: keyVaultModule.outputs.name
    keyVaultSettings: function.keyVault
    blobServiceSettings: function.blobServices
    skuName: any(contains(function, 'sku') ? function.sku!.name : environmentDefaultDetail!.storageAccount.sku.name)
    userAssignedIdentityName: deploymentUserAssignedIdentityModule.outputs.name
    workspaceId: logAnalyticsModule.outputs.id
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
  }
}]

module sqlServerModule './sql-server/sql-server.module.bicep' = if(deploymentDetail!.sqlServer.create) {
  name: '${resourceNames.sqlServer}-module'
  params: {
    name: resourceNames.sqlServer
    location: location
    administratorGroupId: '9d18fb12-74a8-4105-9b6d-409d315c0750'
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
  }
}

module sqlServerDatabaseModule './sql-server/sql-server-database.module.bicep' = [for database in deploymentDetail!.sqlServer.databases ?? [] : if(database.create) {
  name: '${replaceFunction(resourceNames.database, database.name)}-module'
  params: {
    name: replaceFunction(resourceNames.database, database.name)
    location: location
    sqlServerName: sqlServerModule.outputs.name
    desiredSku: any(contains(database, 'sku') ? database.sku : environmentDefaultDetail!.sqlServerDatabase.sku)
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
  }
}]

module appServicePlanModule './app-service-plan/app-service-plan.module.bicep' = [for function in deploymentDetail!.appServicePlan.functions ?? [] : if(function.create) {
  name: '${replaceFunction(resourceNames.appServicePlan, toLower(function.name))}-module'
  params: {
    name: replaceFunction(resourceNames.appServicePlan, toLower(function.name))
    location: location    
    desiredSku: any(contains(function, 'sku') ? function.sku : environmentDefaultDetail!.appServicePlan.sku)
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
  }
}]

module appServiceModule './app-service/app-service.module.bicep' = [for function in deploymentDetail!.appService.functions ?? [] : if(function.create) {
  name: '${replaceFunction(resourceNames.appService, toLower(function.name))}-module'
  params: {
    name: replaceFunction(resourceNames.appService, toLower(function.name))
    location: location 
    appConfigurationSettings: {
      name: appConfigurationModule.outputs.name
      canAccess: function.appConfiguration.canAccess
      store: function.appConfiguration.store
    }
    aspCoreNetEnvironment: environmentDefaultDetail!.aspNetEnvironmentName
    keyVaultSettings: {
      name: keyVaultModule.outputs.name
      canAccess: function.keyVault.canAccess
      store: function.keyVault.store
    }
    kind: any(function.kind)
    tags: {
      Environment: environment
      Application: deploymentDetails.appName
    }
    serverFarmId: appServicePlanModule[function.appServicePlanFunctionIndex].outputs.id
    sqlServerSettings: {
      name: sqlServerDatabaseModule[function.sqlServer.databaseFunctionIndex].outputs.name
      canAccess: function.sqlServer.canAccess
    }
    storageAccountSettings: {
      name: storageAccountModule[function.storageAccount.storageAccountFunctionIndex].outputs.name
      canAccess: function.storageAccount.canAccess
      storageAccountFunctionIndex: function.storageAccount.storageAccountFunctionIndex
    }
    userAssignedId: appUserAssignedIdentityModule.outputs.id
    userAssignedPrincipalId: appUserAssignedIdentityModule.outputs.principalId
    workspaceId: logAnalyticsModule.outputs.id
  }
}]

//#endregion
