metadata name = 'Environment Defaults'
metadata description = 'Default values for each environment in Azure'

@export()
var environmentDefaults = [
  {
    name: 'dev'
    displayName: 'development'
    aspNetEnvironmentName: 'development'
    appConfiguration: {
      sku: {
        name: 'Free'
      }
    }
    appServicePlan: {
      sku: {
        name: 'F1'
        tier: 'Free'
        size: 'F1'
        family: 'F'
        capacity: 1
      }
    }
    keyVault: {
      sku: {
        family: 'A'
        name: 'standard'
      }
    }
    logAnalytics: {
      sku: {        
        name: 'PerGB2018'
      }
    }
    sqlServerDatabase: {
      sku: {
        name: 'GP_Gen5'
        tier: 'GeneralPurpose'
        family: 'Gen5'
        capacity: 2
      }
    }
    storageAccount: {
      sku: {
        name: 'Standard_LRS'
      }
      kind: 'StorageV2'
      blobServices: {
        accessTier: 'Hot'
      }
    }
  }
]
