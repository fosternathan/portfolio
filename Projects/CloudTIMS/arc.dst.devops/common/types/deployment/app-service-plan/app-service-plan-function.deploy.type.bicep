metadata name = 'App Service Plan Function Deployment Type'
metadata description = 'Type that defines the properties for deploying an app service plan function.'

import { sku } from '../../sku.type.bicep'

@export()
type appServicePlanFunctionDeployment = {
  create: bool
  name: string
  sku: sku?
}
