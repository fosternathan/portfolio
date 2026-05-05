metadata name = 'App Service Function Deployment Type'
metadata description = 'Type that defines the properties for deploying an app service function.'

import { appConfigurationDeploymentSettings } from '../app-configuration/app-configuration-settings.deploy.type.bicep'
import { keyVaultSettingsDeployment } from '../key-vault/key-vault-settings.deploy.type.bicep'
import { nameValuePair } from '../name-value-pair.deploy.type.bicep'
import { sqlServerDeploymentSettings } from '../sql-server/sql-server-settings.deploy.type.bicep'
import { storageAccountDeploymentSettings } from '../storage-account/storage-account-settings.deploy.type.bicep'

@export()
type appServiceFunctionDeployment = {
  create: bool
  name: string
  appConfiguration: appConfigurationDeploymentSettings
  appServicePlanFunctionIndex: int  
  httpsOnly: bool
  keyVault: keyVaultSettingsDeployment
  kind: string
  netFrameworkVersion: string
  sqlServer: sqlServerDeploymentSettings
  storageAccount: storageAccountDeploymentSettings
  appSettings: nameValuePair[]?
}
