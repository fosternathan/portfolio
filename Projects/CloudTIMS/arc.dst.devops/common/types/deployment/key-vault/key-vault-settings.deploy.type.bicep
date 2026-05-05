metadata name = 'Key Vault Setting Deployment Type'
metadata description = 'Type that defines the properties for adding key vault features to an Azure resource.'

@export()
type keyVaultSettingsDeployment = {
  canAccess: bool
  store: bool
}
