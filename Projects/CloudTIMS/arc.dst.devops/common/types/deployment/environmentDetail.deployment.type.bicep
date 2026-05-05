metadata name = 'Environment Detail Type'
metadata description = 'Type that descriptions the properties for a deployment environment.'

import { appConfigurationDeployment } from './app-configuration/app-configuration.deploy.type.bicep'
import { appServiceDeployment } from './app-service/app-service.deploy.type.bicep'
import { appServicePlanDeployment } from './app-service-plan/app-service-plan.deploy.type.bicep'
import { keyVaultDeployment } from './key-vault/key-vault.deploy.type.bicep'
import { logAnalyticsDeployment } from './log-analytics/log-analytics.deploy.type.bicep'
import { sqlServerDeployment} from './sql-server/sql-server.deploy.type.bicep'
import { storageAccountDeployment } from './storage-account/storage-account.deploy.type.bicep'

@export()
type environmentDeploymentDetail = {
  name: string
  appConfiguration: appConfigurationDeployment
  appServicePlan: appServicePlanDeployment
  appService: appServiceDeployment
  keyVault: keyVaultDeployment
  logAnalytics: logAnalyticsDeployment
  sqlServer: sqlServerDeployment
  storageAccount: storageAccountDeployment
}
