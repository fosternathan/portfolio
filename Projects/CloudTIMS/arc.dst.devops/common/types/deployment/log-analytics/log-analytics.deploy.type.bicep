metadata name = 'Log Analytics Deployment Type'
metadata description = 'Type that defines the properties needed for defining log analtyics for deployment.'

import { sku } from '../../sku.type.bicep'

@export()
type logAnalyticsDeployment = {
  create: bool
  sku: sku?
}
