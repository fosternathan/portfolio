metadata name = 'Storage Account Deployment Type'
metadata description = 'Type that defines the properties for deploying a storage account.'

import { storageAccountFunctionDeployment } from './storage-account-function.deploy.type.bicep'

@export()
type storageAccountDeployment = {
  functions: storageAccountFunctionDeployment[]
}
