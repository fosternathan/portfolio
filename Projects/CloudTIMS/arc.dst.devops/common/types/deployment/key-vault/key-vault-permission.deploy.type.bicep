metadata name = 'Key Vault Permission Type'
metadata description = 'Type that defines the properties for a key vault permission used in deployment'

@export()
type keyVaultPermission = {
  certificates: string[]
  keys: string[]
  secrets: string[]
  storage: string[]
}
