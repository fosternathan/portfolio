metadata name = 'Set Storage Static Website Module'
metadata descrpition = 'Module that enables/disables the static website feature of a storage account in Azure.'

//#region Parameters

@description('Name of the file that should be used as the 404 document for the static website.')
param errorDocument404Path string = 'error.html'

@description('Name of the file that should be accessed to show the static website.')
param indexDocument string = 'index.html'

@description('Azure region that the deployment script should be run in.')
param location string = resourceGroup().location

@description('Current date used to help with the validity period of this script.')
param now string = utcNow('F')

@description('Status to set the static website status to.')
@allowed([
  'Enabled'
  'Disabled'
])
param staticWebsiteState string = 'Enabled'

@description('Unique name of the storage account to add the static website to.')
param storageAccountName string

@description('Unique name of the user identity to be used to run the deployment script so it has access to Azure.')
param userAssignedIdentityName string

//#endregion

//#region Resources

resource setStorageStaticWebsite 'Microsoft.Resources/deploymentScripts@2020-10-01' = {
  name: replace('setStaticWebsite-${storageAccountName}', '@', '_')
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${resourceId('Microsoft.ManagedIdentity/userAssignedIdentities', userAssignedIdentityName)}': {}
    }
  }
  location: location
  kind: 'AzurePowerShell'
  properties: {
    azPowerShellVersion: '7.5.0'
    arguments: ' -IndexDocument ${indexDocument} -ErrorDocument404Path ${errorDocument404Path} -storageAccountName ${storageAccountName} -StaticWebsiteState ${staticWebsiteState}'
    scriptContent: loadTextContent('../../powershell-scripts/setStorageStaticWebsite.ps1')
    forceUpdateTag: now
    cleanupPreference: 'OnSuccess'
    retentionInterval: 'P1D'
    timeout: 'PT5M'
  }
}

//#endregion

//#region Outputs

output skipSet bool = bool(int(setStorageStaticWebsite.properties.outputs.SkipSet))
output staticWebsiteState string = setStorageStaticWebsite.properties.outputs.StaticWebsiteState

//#endregion
