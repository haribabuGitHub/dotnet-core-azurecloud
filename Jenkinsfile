@Library(['pdxc-pipeline-lib@assure', 'assure-jenkins-library@master']) _

import org.pdxc.util.ValuesUtils
import org.pdxc.rest.ArtifactoryApi

configData = null


def addStageBuildDockerCodes() {

	def artifact_url = "https://artifactory.platformdxc-mg.com/artifactory"

	stage ('Reading configuration') {
        configData = readYaml file: 'conf.yml'
    }
	stage("Build Docker Utilities.API Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/utilities:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/utilities:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=utilities --build-arg version=${tag} -f ./assureapi/src/Services/Utilities/Utilities.API/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/utilities:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "utilities/${tag}", props)
		}

	}
	stage("Build Docker Codes Image") {
		//Write new Stage code here		
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/codes:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/codes:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=codes --build-arg version=${tag} -f ./assureapi/src/Services/Codes/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/codes:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "codes/${tag}", props)
		}
	}
	
	stage("Build Docker ClaimsServices Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/claims:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/claims:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=claims --build-arg version=${tag} -f ./assureapi/src/Services/Claims/ClaimsAPI/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/claims:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "claims/${tag}", props)
		}
	}
	
		
	stage("Build Docker RiskmasterElasticCoreAPI Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/coreapi:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/coreapi:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=claims --build-arg version=${tag} -f ./assureapi/src/Services/RiskmasterCoreAPI/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/coreapi:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "coreapi/${tag}", props)
		}
	}
	
	stage("Build Docker DataAnalytics Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/dataAnalytics:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/dataAnalytics:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=dataAnalytics --build-arg version=${tag} -f ./assureapi/src/Services/DataAnalytics/DataAnalytics.API/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/dataAnalytics:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "dataAnalytics/${tag}", props)
		}
	}
	stage("Build Docker FileUpload Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/fileupload:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/fileupload:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=claims --build-arg version=${tag} -f ./assureapi/src/Services/FileUpload/FileUpload.API/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/fileupload:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "fileupload/${tag}", props)
		}
	}
	stage("Build Docker ImportTool Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/importtool:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/importtool:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=importtool --build-arg version=${tag} -f ./assureapi/src/Services/ImportTool/ImportTool.API/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/importtool:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "importtool/${tag}", props)
		}
	}
	
	stage("Build Docker Search Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/search:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/search:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=search --build-arg version=${tag} -f ./assureapi/src/Services/Search/Search.API/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/search:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "search/${tag}", props)
		}
		
	}
	
	stage("Build Docker Settings Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/settings:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/settings:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=settings --build-arg version=${tag} -f ./assureapi/src/Services/Settings/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/settings:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "settings/${tag}", props)
		}
	}
	
	stage("Build Docker Resource Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/resource:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/resource:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=resource --build-arg version=${tag} -f ./assureapi/src/Services/Resource/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/resource:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "resource/${tag}", props)
		}
	}
	
	stage("Build Docker OrganisationHierarchy Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/organisationHierarchy:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/organisationHierarchy:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=organisationHierarchy --build-arg version=${tag} -f ./assureapi/src/Services/OrganisationHierarchy/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/organisationHierarchy:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "organisationHierarchy/${tag}", props)
		}
	}
	
	
	
	stage("Build Docker ClaimsScheduler Image") {
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ro', usernameVariable: 'NPM_USER', passwordVariable: 'NPM_PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/scheduler:${tag}".toLowerCase()
			def dockerBuildCmd = "${repo}/${path}/scheduler:${tag}".toLowerCase()
			sh """
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=scheduler --build-arg version=${tag} -f ./scheduler/src/claims.jobs/Dockerfile ./
				docker tag ${dockerBuildCmd} ${dockerPushCmd}
			"""
		}
		withCredentials([usernamePassword(credentialsId: 'riskmaster-jenkins-ci', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
			def url = ValuesUtils.getVariable(configData, 'artifactoryUrl', 'upload')
			def repo = ValuesUtils.getVariable(configData, 'artifactRepository', 'upload')
			def path = ValuesUtils.getVariable(configData, 'artifactPath', 'upload')
			def tag = ValuesUtils.getVariable(configData, 'artifactoryTag', 'upload')
			def dockerPushCmd = "${url}/${repo}/${path}/scheduler:${tag}".toLowerCase()
			sh """
				docker login ${url} --username ${env.USERNAME} --password \"${env.PASSWORD}\"
				docker push ${dockerPushCmd}
			"""
			ArtifactoryApi artfApi = new ArtifactoryApi(artifact_url, 'riskmaster-jenkins-ci')
            def props = ValuesUtils.getVariableArrayList(configData, 'artifactProperties', 'update')
            artfApi.updateArtifactProperties(repo, path, "scheduler/${tag}", props)
		}
	}
}

functions = [:]
functions['Prisma scan assureclaims'] = ['skip': true]
functions['upload'] = ['skip': false, 'func': this.&addStageBuildDockerCodes]
pipelineDocker(functions)
