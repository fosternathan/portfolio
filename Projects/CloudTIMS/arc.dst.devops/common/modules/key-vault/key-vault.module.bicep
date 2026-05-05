metadata name = 'Key Vault Module'
metadata description = 'Module that creates a new Key Vault in Azure.'

//#region Parameters

@description('Status of using role based authorization for the key vault or not.')
param enableRbacAuthorization bool = true

@description('Azure region to create the key vault in.  Default value is the same as the resource group.')
param location string = resourceGroup().location

@description('Unique name for this key vault.')
@minLength(3)
@maxLength(24)
param name string

@description('Family of the offering to create the key vault with.')
@allowed(['A'])
param skuFamily string = 'A'

@description('Name of the offering to create the key vault with.')
@allowed([
  'premium'
  'standard'
])
param skuName string = 'standard'

@description('Name/Value pairs of tags to be added to the key vault.')
param tags object = {}

@description('Unique id of the tenant for to use for azure active directory authentication.')
param tenantId string = tenant().tenantId

@description('Unique id of the log analytics workspace for the app insights instance.')
param workspaceId string

//#endregion

//#region Resources

resource keyVaultInstance 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: name
  location: location
  tags: tags
  properties: {
    enableRbacAuthorization: enableRbacAuthorization
    sku: {
      family: skuFamily
      name: skuName
    }
    tenantId: tenantId
  }
}

resource keyVaultDiagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: '${name}-diagnostics'
  scope: keyVaultInstance
  properties: {
    workspaceId: workspaceId
    logs: [
      {
        category: 'AuditEvent'
        enabled: true
      }
      {
        category: 'AzurePolicyEvaluationDetails'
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

// Add App Insights

//#endregion

//#region Outputs

output id string = keyVaultInstance.id
output name string = keyVaultInstance.name

//#endregion
