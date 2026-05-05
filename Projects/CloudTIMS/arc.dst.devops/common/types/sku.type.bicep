metadata name = 'Sku Type'
metadata description = 'Type defining the properties for an offering in Azure.'

@export()
type sku = {
  capacity: int?
  family: string?
  name: string
  tier: string?
}
