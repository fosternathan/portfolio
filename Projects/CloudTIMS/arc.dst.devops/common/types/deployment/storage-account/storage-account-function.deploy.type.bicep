metadata name = 'Storage Account Function Deployment Type'
metadata description = 'Type that defines the properties to deploy a specific function of a storage account.'

import { appConfigurationDeploymentSettings } from '../app-configuration/app-configuration-settings.deploy.type.bicep'
import { keyVaultSettingsDeployment } from '../key-vault/key-vault-settings.deploy.type.bicep'
import { sku } from '../../sku.type.bicep'
import { storageAccountBlobServicesDeployment } from './storage-account-blob-services.deploy.type.bicep'

@export()
type storageAccountFunctionDeployment = {
  accessTier: string?
  appConfiguration: appConfigurationDeploymentSettings
  blobServices: storageAccountBlobServicesDeployment
  create: bool
  keyVault: keyVaultSettingsDeployment
  name: string
  sku: sku?  
}
