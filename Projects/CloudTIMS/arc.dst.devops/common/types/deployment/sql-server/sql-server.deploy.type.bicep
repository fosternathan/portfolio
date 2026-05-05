metadata name = 'Sql Server Deployment Type'
metadata description = 'Type that defines the properties for deploying a sql server.'

import { sqlServerDatabaseDeployment } from './sql-server-database.deploy.type.bicep'

@export()
type sqlServerDeployment = {
  create: bool
  databases: sqlServerDatabaseDeployment[]
  administratorGroupIds: string[]
}
