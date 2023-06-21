@Library(['pdxc-pipeline-lib@assure', 'assure-jenkins-library@master']) _

import org.pdxc.util.ValuesUtils
import org.pdxc.rest.ArtifactoryApi

configData = null


def addStageBuildDockerCodes() {
	stage ('Reading configuration') {
        configData = readYaml file: 'conf.yml'
    }
	stage("Build Docker Codes Image") {
		//Write new Stage code here		
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/codes:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/${env.BRANCH_NAME}/codes:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=codes --build-arg version=${tag}-${env.BUILD_NUMBER} -f ./assureapi/src/Services/Codes/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/codes:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path+"/${env.BRANCH_NAME}", "codes/${tag}-${env.BUILD_NUMBER}", props)
		}
	}
	
	stage("Build Docker DataAnalytics Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/dataAnalytics:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/${env.BRANCH_NAME}/dataAnalytics:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=dataAnalytics --build-arg version=${tag}-${env.BUILD_NUMBER} -f ./assureapi/src/Services/DataAnalytics/DataAnalytics.API/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/dataAnalytics:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path+"/${env.BRANCH_NAME}", "dataAnalytics/${tag}-${env.BUILD_NUMBER}", props)
		}
	}
	
	stage("Build Docker Search Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/search:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/${env.BRANCH_NAME}/search:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=search --build-arg version=${tag}-${env.BUILD_NUMBER} -f ./assureapi/src/Services/Search/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/search:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path+"/${env.BRANCH_NAME}", "search/${tag}-${env.BUILD_NUMBER}", props)
		}
		
	}
	
	stage("Build Docker Settings Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/settings:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/${env.BRANCH_NAME}/settings:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=settings --build-arg version=${tag}-${env.BUILD_NUMBER} -f ./assureapi/src/Services/Settings/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/settings:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path+"/${env.BRANCH_NAME}", "settings/${tag}-${env.BUILD_NUMBER}", props)
		}
	}
	
	stage("Build Docker Resource Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/resource:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/${env.BRANCH_NAME}/resource:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=resource --build-arg version=${tag}-${env.BUILD_NUMBER} -f ./assureapi/src/Services/Resource/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/resource:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path+"/${env.BRANCH_NAME}", "resource/${tag}-${env.BUILD_NUMBER}", props)
		}
	}
	
	stage("Build Docker OrganisationHierarchy Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/organisationHierarchy:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/${env.BRANCH_NAME}/organisationHierarchy:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=organisationHierarchy --build-arg version=${tag}-${env.BUILD_NUMBER} -f ./assureapi/src/Services/OrganisationHierarchy/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/organisationHierarchy:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path+"/${env.BRANCH_NAME}", "organisationHierarchy/${tag}-${env.BUILD_NUMBER}", props)
		}
	}
	
	stage("Build Docker Utilities.API Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/utilities:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/${env.BRANCH_NAME}/utilities:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=utilities --build-arg version=${tag}-${env.BUILD_NUMBER} -f ./assureapi/src/Services/Utilities/Utilities.API/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/${env.BRANCH_NAME}/utilities:${tag}-${env.BUILD_NUMBER}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path+"/${env.BRANCH_NAME}", "utilities/${tag}-${env.BUILD_NUMBER}", props)
		}

	}
}

functions = [:]
functions['Prisma scan assureclaims'] = ['skip': true]
functions['upload'] = ['skip': false, 'func': this.&addStageBuildDockerCodes]
pipelineDocker(functions)
