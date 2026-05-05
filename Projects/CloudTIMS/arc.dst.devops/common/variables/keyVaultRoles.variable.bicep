metadata name = 'Key Vault Roles'
metadata description = 'Roles for key vault access.'

@export()
var keyVaultRoles = [
  {
    role: 'Key Vault Secret User'
    roleId: '/providers/Microsoft.Authorization/roleDefinitions/4633458b-17de-408a-b874-0445c86b69e6'
  }
  {
    role: 'Key Vault Secret Officer'
    roleId: '/providers/Microsoft.Authorization/roleDefinitions/b86a8fe4-44ce-4948-aee5-eccb2c155cd7'
  }
]
