metadata name = 'App Configuration Role Assignment Module'
metadata description = 'Module that adds a role assignement for the app configuration'

import { appConfigurationRoles } from '../../variables/appConfigurationRoles.variable.bicep'

//#region Parameters

@description('Unique name of the app configuration to assign the role to.')
param appConfigurationName string

@description('Unique id of the principle to be assigned the role.')
param principalId string

@description('Type of principal the principle id is.')
param principalType string = 'ServicePrincipal'

@allowed([
  'App Configuration Data Reader'
])
param role string = 'App Configuration Data Reader'

//#endregion

//#region Variables

var roleAssignmentName= guid(principalId, role, resourceGroup().id)

//#endregion

//#region Resources

resource appConfigurationInstance 'Microsoft.AppConfiguration/configurationStores@2023-03-01' existing = {
  name: appConfigurationName
}

resource roleAssignmentInstance 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: roleAssignmentName
  scope: appConfigurationInstance
  properties: {
    principalId: principalId
    principalType: principalType
    roleDefinitionId: first(filter(appConfigurationRoles, x => x.role == role))!.roleId ?? ''
  }
}

//#endregion

