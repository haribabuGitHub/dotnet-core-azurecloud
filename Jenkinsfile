@Library(['pdxc-pipeline-lib@assure', 'assure-jenkins-library@master']) _

functions = [:]
functions['warfiles'] = ['skip': true]
/* set 'checkov' to 'false' during release end, otherwise build takes time */
functions['checkov'] = ['skip': true] 
pipelineMultiDockerParallel(functions)
