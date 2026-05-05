metadata name = 'Storage Account Role Assignment Module'
metadata description = 'Module that makes a storage account role assignment'

import { storageAccountRoles } from '../../variables/storageAccountRoles.variable.bicep'

//#region Parameters

@description('Unique id of the principle to be assigned the role.')
param principalId string

@description('Type of principal the principle id is.')
param principalType string = 'ServicePrincipal'

@allowed([
  'Storage Blob Data Contributor'
  'Storage Blob Data Reader'
])
param role string = 'Storage Blob Data Reader'

@description('Name of the storage account to assign the role access to.')
param storageAccountName string

//#endregion

//#region Variables

var roleAssignmentName= guid(principalId, role, resourceGroup().id)

//#endregion

//#region Resources

resource storageAccountInstance 'Microsoft.Storage/storageAccounts@2023-01-01' existing = {
  name: storageAccountName
}

resource roleAssignmentInstance 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: roleAssignmentName
  scope: storageAccountInstance
  properties: {
    principalId: principalId
    principalType: principalType
    roleDefinitionId: first(filter(storageAccountRoles, x => x.role == role))!.roleId ?? ''
  }
}

//#endregion
