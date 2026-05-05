metadata name = 'Storage Account Blob Services Deployment Type'
metadata description = 'Type that defines the properties for a blob services deployment in a storage account.'

@export()
type storageAccountBlobServicesDeployment = {
  enableStaticWebsite: bool
  accessTier: string?
  containers: string[]?
  create: bool
}
