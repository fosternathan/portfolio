metadata name = 'Key Vault Secret Module'
metadata description = 'Module that creates a new key vault secret.'

//#region Parameters

@description('Name of an existing key vault to add the secret to.')
param keyVaultName string

@description('Unique name for the secret being added to key vault.')
@minLength(1)
@maxLength(127)
param name string

@description('Value of the secret being added.')
param value string

//#endregion

//#region Resources

resource keyVaultInstance 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: keyVaultName
}

resource keyVaultSecretInstance 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  name: name
  parent: keyVaultInstance
  properties: {
    value: value
  }
}

//#endregion
