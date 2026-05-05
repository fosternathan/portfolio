metadata name = 'Sql Server Database Module'
metadata description = 'Module that creates a sql server database'

import { sku } from '../../types/sku.type.bicep'

//#region Parameters

@description('Offering to create the sql database as.')
param desiredSku sku

@description('Azure region to create the database in.')
param location string = resourceGroup().location

@description('Unique name of this database.')
@minLength(1)
@maxLength(128)
param name string

@description('Unique name of the sql server to create this database in.')
param sqlServerName string

@description('Name/Value pair of tags for the database.')
param tags object = {}

@description('Status of using the free limit for this database.  Note only 1 database can use this in the subscription.')
param useFreeLimit bool = false

//#endregion

//#region Resources

resource sqlServerInstance 'Microsoft.Sql/servers@2023-05-01-preview' existing = {
  name: sqlServerName
}

resource sqlServerDatabaseInstance 'Microsoft.Sql/servers/databases@2023-05-01-preview' = {
  name: name
  parent: sqlServerInstance
  location: location
  sku: desiredSku
  tags: tags
  properties: {
    useFreeLimit: useFreeLimit
  }
}

//#endregion

//#region Outputs

output name string = sqlServerDatabaseInstance.name
output connectionString string = 'Server=tcp:${sqlServerName}${environment().suffixes.sqlServerHostname},1433;Initial Catalog=${name};Encript=True;TrustServerCertificate=False;Connection Timeout=30;Authentication="Active Directory Default";'

//#endregion
