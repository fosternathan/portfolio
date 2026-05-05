metadata name = 'Sql Server Database Role Assignment Module'
metadata description = 'Module that makes a key vault role assignment'

import { keyVaultRoles } from '../../variables/keyVaultRoles.variable.bicep'

//#region Parameters

@description('Unique name of the key vault to assign the role to.')
param keyVaultName string

@description('Unique id of the principle to be assigned the role.')
param principalId string

@description('Type of principal the principle id is.')
param principalType string = 'ServicePrincipal'

@allowed([
  'Key Vault Secret Officer'
  'Key Vault Secret User'
])
param role string = 'Key Vault Secret User'

//#endregion

//#region Variables

var roleAssignmentName= guid(principalId, role, resourceGroup().id)

//#endregion

//#region Resources

resource keyVaultInstance 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: keyVaultName
}

resource roleAssignmentInstance 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: roleAssignmentName
  scope: keyVaultInstance
  properties: {
    principalId: principalId
    principalType: principalType
    roleDefinitionId: first(filter(keyVaultRoles, x => x.role == role)).?roleId ?? ''
  }
}

//#endregion
