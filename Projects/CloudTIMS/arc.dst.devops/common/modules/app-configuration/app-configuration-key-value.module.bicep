metadata name = 'App Configuration Key Value Module'
metadata description = 'Module to create a new app configuration key value.'

//#region Parameters

@description('Name of the app configuration to add the key value to.')
param appConfigurationName string

@description('Unique name of the key value being added.')
param name string

@description('Value of the key value.')
param value string

//#endregion

//#region Resources

resource appConfigurationInstance 'Microsoft.AppConfiguration/configurationStores@2023-03-01' existing = {
  name: appConfigurationName
}

resource appConfigurationKeyVaultInstance 'Microsoft.AppConfiguration/configurationStores/keyValues@2023-03-01' = {
  name: name
  parent: appConfigurationInstance
  properties: {
    value: value
  }
}

//#endregion
