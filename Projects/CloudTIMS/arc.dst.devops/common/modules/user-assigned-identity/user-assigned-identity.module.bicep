metadata name = 'User Assigned Identity Module'
metadata description = 'Module that creates a new user assigned identity.'

//#region Parameters

@description('Azure region to create the user assigned identity in.  Default is the same region as the resource group.')
param location string = resourceGroup().location

@description('Unique name for this user assigned identity.')
@minLength(3)
@maxLength(128)
param name string

@description('Name/Value pairs for tags for this user assigned identity.')
param tags object = {}

//#endregion

//#region Resources

resource userAssignedIdentityInstance 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' = {
  name: name
  location: location
  tags: tags
}

//#endregion

//#region Outputs

output id string = userAssignedIdentityInstance.id
output name string = userAssignedIdentityInstance.name
output principalId string = userAssignedIdentityInstance.properties.principalId

//#endregion
