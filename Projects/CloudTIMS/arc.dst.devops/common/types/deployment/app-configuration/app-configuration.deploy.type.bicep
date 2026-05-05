metadata name = 'App Configuration Deployment Type'
metadata description = 'Type that defines the properties for deployment of an app configuration Azure resource.'

import { sku } from '../../sku.type.bicep'

@export()
type appConfigurationDeployment = {
  create: bool
  sku: sku?
}
