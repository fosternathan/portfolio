metadata name = 'Sql Server Deployment Settings Type'
metadata description = 'Type that defines the properties for deployment of sql server in another azure resource.'

@export()
type sqlServerDeploymentSettings = {
  canAccess: bool
  databaseFunctionIndex: int
}
