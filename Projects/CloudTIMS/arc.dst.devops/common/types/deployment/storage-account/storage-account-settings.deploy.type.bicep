metadata name = 'Storage Account Deployment Settings Type'
metadata description = 'Type that defines the properties for providing access to a storage account during deployment'

@export()
type storageAccountDeploymentSettings = {
  canAccess: bool
  storageAccountFunctionIndex: int
}
