metadata name = 'App Configuration Settings Deployment Type'
metadata description = 'Settings for the use of an app configuration in another resource.'

@export()
type appConfigurationDeploymentSettings = {
  canAccess: bool
  store: bool
}
