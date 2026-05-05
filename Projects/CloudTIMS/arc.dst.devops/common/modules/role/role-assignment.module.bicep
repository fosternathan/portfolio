metadata name = 'Role Assignment Module'
metadata description = 'Module that makes an assignment to a role.'

//#region Parameters

@description('Unique name of the role assignment.')
@minLength(1)
@maxLength(36)
param name string

@description('Unique id of the user, group, or identity to be assigned.')
param principalId string

@description('Type of principal the id is for.')
@allowed([
  'Device'
  'Group'
  'ServicePrincipal'
  'User'
])
param principalType string

@description('Unique id of the role definition to assign to.')
param roleDefinitionId string

//#endregion

//#region Resources

resource roleAssignmentInstance 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: name
  properties: {
    principalId: principalId
    principalType: principalType
    roleDefinitionId: roleDefinitionId
  }
}

//#endregion
