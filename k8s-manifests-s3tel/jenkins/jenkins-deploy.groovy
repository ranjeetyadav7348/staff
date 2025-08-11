pipeline {

    options {
        buildDiscarder(logRotator(numToKeepStr: '3'))
    }

    environment {
        dockerImage = ''
    }

    parameters {
        choice(name: 'MODULE', choices: ['accounting-module', 'administration-module', 'apigateway-module', 'authentication-module','chat-module','dispatch-module','location-tracking-module'], description: 'module name')
        string(name: 'NAME_SPACE', defaultValue: 'default', description: 'namespace')
    }

    agent any
    stages {
        stage('Deploy') {
            steps{
                script{
                    echo params.MODULE
                    def buildNumber = Jenkins.instance.getItem(params.MODULE).lastSuccessfulBuild.number  
                    TAG=buildNumber.toString()
                    sh "echo $TAG"
                    sh("""
                        IMAGE="reg.omno.ai/library/"$MODULE:$TAG

                        /var/jenkins_home/bin/kubectl \
                        set image deployment/$MODULE $MODULE=\$IMAGE \
                        --record -n default
                    """)
                }
            }
        }
    }
}