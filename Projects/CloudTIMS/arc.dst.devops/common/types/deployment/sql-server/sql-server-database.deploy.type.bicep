metadata name = 'Sql Server Database Deployment Type'
metadata description = 'Type that defins the properties needed to deploy a database to a sql server in Azure.'

import { sku } from '../../sku.type.bicep'

@export()
type sqlServerDatabaseDeployment = {
  create: bool
  name: string
  sku: sku?
  useFreeLimit: bool
}
