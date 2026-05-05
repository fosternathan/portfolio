metadata name = 'App Service Plan Deployment Type'
metadata description = 'Type that defines the properties for deploying an app service plan in Azure.'

import { appServicePlanFunctionDeployment } from './app-service-plan-function.deploy.type.bicep'

@export()
type appServicePlanDeployment = {
  functions: appServicePlanFunctionDeployment[]
}
