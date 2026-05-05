metadata name = 'Key Vault Type'
metadata description = 'Type that defines the properties for key vault used for deployment.'

import { appConfigurationDeploymentSettings } from '../app-configuration/app-configuration-settings.deploy.type.bicep'
import { keyVaultAccessPolicy } from './key-vault-access-policy.deploy.type.bicep'
import { sku } from '../../sku.type.bicep'

@export()
type keyVaultDeployment = {
  create: bool
  enableRbacAuthorization: bool?
  sku: sku?
  accessPolicies: keyVaultAccessPolicy[]?
}
