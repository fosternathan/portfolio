metadata name = 'App Service Deployment Type'
metadata description = 'Type that defines the properties for deployment of an app service.'

import { appServiceFunctionDeployment } from './app-service-function.deploy.type.bicep'

@export()
type appServiceDeployment = {
  functions: appServiceFunctionDeployment[]
}
