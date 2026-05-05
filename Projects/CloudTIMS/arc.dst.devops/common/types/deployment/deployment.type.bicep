metadata name = 'Deployment Type'
metadata description = 'Type that defines the properties for deployment settings of a project.'

import { environmentDeploymentDetail } from 'environmentDetail.deployment.type.bicep'

@export()
type deployment = {
  appName: string
  environments: environmentDeploymentDetail[]
}
