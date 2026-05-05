using '../common/modules/main.module.bicep'

param environment = 'dev'
param deploymentDetails = {
  appName: 'cloudTIMs'
  environments: [
    {
      name: 'dev'
      appConfiguration: {
        create: true
      }
      appServicePlan: {
        functions: [
          {
            create: true
            name: 'api'
          }
        ]
      }
      appService: {
        functions: [
          {
            create: true
            name: 'api'
            appConfiguration: {
              canAccess: true
              store: false
            }
            appServicePlanFunctionIndex: 0
            keyVault: {
              canAccess: true
              store: false
            }
            kind: 'Api'
            httpsOnly: true
            netFrameworkVersion: '.NET6.0'
            sqlServer: {
              canAccess: true
              databaseFunctionIndex: 0
            }
            storageAccount: {
              canAccess: true
              storageAccountFunctionIndex: 0
            }
          }
        ]
      }
      keyVault: {
        create: true
        enableRbacAuthorization: true
      }
      logAnalytics: {
        create: true
      }
      sqlServer: {
        create: true
        administratorGroupIds: []
        databases: [
          {
            create: true
            name: 'api'
            sku: {
              name: 'GP_S_Gen5'
              tier: 'GeneralPurpose'
              family: 'Gen5'
              capacity: 2
            }
            useFreeLimit: true
          }
        ]
      }
      storageAccount: {
        functions: [
          {
            appConfiguration: {
              canAccess: false
              store: false
            }
            create: true
            keyVault: {
              canAccess: false
              store: true
            }
            name: 'main'
            blobServices: {
              create: true
              enableStaticWebsite: true
              containers: ['dtps', 'manuals', 'images']
            }
          }
        ]
      }
    }
  ]
}
