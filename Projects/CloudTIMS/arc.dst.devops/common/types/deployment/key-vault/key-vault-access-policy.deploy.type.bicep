metadata name = 'Key Vault Access Policy Type'
metadata description = 'Type definition for key vault access policy used in deployment.'

import { keyVaultPermission } from './key-vault-permission.deploy.type.bicep'

@export()
type keyVaultAccessPolicy = {
  applicationId: string?
  name: string
  objectId: string
  permissions: keyVaultPermission?
  tenantId: string
}
