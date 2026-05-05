metadata name = 'Sql Server Module'
metadata description = 'Module that creates a new sql server'

//#region Parameters

@description('Id of the group that is to be administrator of this sql server.')
param administratorGroupId string

@description('Azure region to create this sql server in.  Defaults to the same region as the resource group.')
param location string = resourceGroup().location

@description('Unique name of this sql server.')
param name string

@description('Name/Value pair of tags for the sql server.')
param tags object = {}

@description('Unique id of the tenant that the administrator groups are in.')
param tenantId string = tenant().tenantId

//#endregion

//#region Resources

resource sqlServerInstance 'Microsoft.Sql/servers@2023-05-01-preview' = {
  name: name
  location: location
  tags: tags
  properties: {
    administrators: {
      administratorType: 'ActiveDirectory'
      azureADOnlyAuthentication: true
      principalType: 'Group'
      login: 'DBAs'
      sid: administratorGroupId
      tenantId: tenantId
    }
  }
}

//#endregion

//#region Outputs

output name string = sqlServerInstance.name

//#endregion
