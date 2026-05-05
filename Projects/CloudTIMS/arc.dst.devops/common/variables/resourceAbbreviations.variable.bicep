metadata name = 'Resource Abbreviations Variable'
metadata description = 'Variable that holds the default abbreviations for Azure resources.'

@export()
var resourceAbbreviations = {
  appConfiguration: 'ac'
  appService: 'app'
  appServicePlan: 'plan'
  database: 'db'
  keyVault: 'kv'
  logAnalytics: 'la'  
  sqlServer: 'sql'
  staticWebsite: 'site'
  storageAccount: 'sa'
  userAssignedIdentity: 'uai'
}
