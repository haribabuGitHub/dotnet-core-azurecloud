@Library('pdxc-pipeline-lib@assure') _

import org.pdxc.util.ValuesUtils
import org.pdxc.jenkins.JenkinsContext

pipelineRunner = null
pipelineUtils = null
configData = null

/**
 * Get the Assure Library source files: configure git and clone the repository. This is always needed to be able to
 * load and use any of the library methods. Please notice that this is not a Jenkins Shared Library, but a repository
 * where the Assure generic functions are stored to be used in combination with the Jenkins Shared Library.
 */
def cloneAndLoadAssurePipeline() {
    configData = readYaml file: 'conf.yml'
    // Set up git
    def cred = ValuesUtils.getVariable(configData, 'gitHubCredential')
    def mail = ValuesUtils.getVariable(configData, 'gitEmail')
    def user = ValuesUtils.getVariable(configData, 'gitUsername')
    def url = ValuesUtils.getVariable(configData, 'gitHubUrl')
    functiongroup_git.setup(cred, mail, user, url)

    // Clone Assure library repo
    def org = ValuesUtils.getVariable(configData, 'libraryOrg')
    def repo = ValuesUtils.getVariable(configData, 'libraryRepo')
    def branch = ValuesUtils.getVariable(configData, 'libraryBranch')
    functiongroup_git.clone(org, repo, branch)

    // Load pipeline for this type of component
    def path = ValuesUtils.getVariable(configData, 'libraryRunnerPath')
    def key = ValuesUtils.getVariable(configData, 'pipelineType')
    def pipelineLoader = load "${repo}${path}"
    pipelineLoader.setContext(this)

    // Get the shared Assure pipeline utils
    pipelineUtils = pipelineLoader.getUtils()

    // Get the pipeline to be run
    pipelineRunner = pipelineLoader.getPipeline(pipelineLoader."${key}")
}

// Initial node to clone the library repo and determine the pipeline to be run.
node {
    sh 'cd /'
    deleteDir()
    checkout scm
    JenkinsContext.setContext(this)
    cloneAndLoadAssurePipeline()
}

def addStageBuildDockerCodes() {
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
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=codes --build-arg version=${tag}-${env.BUILD_NUMBER} --secret id=assure-docker -f ./assureapi/src/Services/Codes/Dockerfile ./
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
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=dataAnalytics --build-arg version=${tag}-${env.BUILD_NUMBER} --secret id=assure-docker -f ./assureapi/src/Services/DataAnalytics/DataAnalytics.API/Dockerfile ./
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
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=search --build-arg version=${tag}-${env.BUILD_NUMBER} --secret id=assure-docker -f ./assureapi/src/Services/Search/Dockerfile ./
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
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=settings --build-arg version=${tag}-${env.BUILD_NUMBER} --secret id=assure-docker -f ./assureapi/src/Services/Settings/Dockerfile ./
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
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=resource --build-arg version=${tag}-${env.BUILD_NUMBER} --secret id=assure-docker -f ./assureapi/src/Services/Resource/Dockerfile ./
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
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=organisationHierarchy --build-arg version=${tag}-${env.BUILD_NUMBER} --secret id=assure-docker -f ./assureapi/src/Services/OrganisationHierarchy/Dockerfile ./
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
				docker build -t ${dockerBuildCmd} --build-arg NPM_USER=${env.NPM_USER} --build-arg NPM_PASSWORD=\"${env.NPM_PASSWORD}\" --build-arg NPM_TOKEN=tokentmp --build-arg NPM_AUTH=authtmp --build-arg application=utilities --build-arg version=${tag}-${env.BUILD_NUMBER} --secret id=assure-docker -f ./assureapi/src/Services/Utilities/Utilities.API/Dockerfile ./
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
		}

	}
}

functions = [:]
functions['Prisma scan assureclaims'] = ['skip': true]
functions['upload'] = ['skip': false, 'func': this.&addStageBuildDockerCodes]
pipelineRunner(functions, pipelineUtils)
