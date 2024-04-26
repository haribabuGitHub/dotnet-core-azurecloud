@Library(['pdxc-pipeline-lib@assure', 'assure-jenkins-library@master']) _

import org.pdxc.notification.MailNotification

def addCustomStage() {
    stage('Email log files') {
        configData = readYaml file: 'conf.yml'
        echo "Sharing the checkOV logs via Email to abhinay.bogi@dxc.com;raj.kumar2@dxc.com;grengaswamy@dxc.com;djena3@dxc.com;psarin2@dxc.com"
        sendEmail()
    }
}

def sendEmail() {
    def emailTo = 'abhinay.bogi@dxc.com;raj.kumar2@dxc.com;grengaswamy@dxc.com;djena3@dxc.com;psarin2@dxc.com'
    def emailFrom = "Devcloud_support@dxc.com"
    def body = "Hello Team, Please find attached the CheckOv log files for your review. Kindly take necessary actions accordingly." // Add HTML content if needed
    def subject = "CheckOv Scan Logs of Configuration Manager API <dxc-assure-claims>"
    def reportFile = "*.log" // File or files to send
    MailNotification mail = new MailNotification()
    mail.configureMail(emailTo, emailFrom, subject, body, reportFile)
    mail.send()
}

functions = [:]
functions['warfiles'] = ['skip': true]
/* set 'checkov' to 'false' during release end, otherwise build takes time
The bellow line is responcable to send checkOV scan results via email
functions['checkov'] = ['skip': false]
functions['build'] = ['skip': false, 'func': this.&addCustomStage]*/
pipelineMultiDockerParallel(functions)
