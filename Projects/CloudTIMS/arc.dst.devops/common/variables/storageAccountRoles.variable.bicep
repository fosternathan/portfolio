metadata name = 'Storage Account Roles'
metadata description = 'Roles for storage account'

@export()
var storageAccountRoles = [
  {
    role: 'Storage Blob Data Contributor'
    roleId: '/providers/Microsoft.Authorization/roleDefinitions/ba92f5b4-2d11-453d-a403-e96b0029c9fe'
  }
  {
    role: 'Storage Blob Data Reader'
    roleId: '/providers/Microsoft.Authorization/roleDefinitions/2a2b9908-6ea1-4ae2-8e65-a410df84e7d1'
  }
]
