pipeline {
    agent none
    stages {

        stage('Build - SharePoint Solution') {
            agent { label 'sharepoint2013 && vs2015 && net46' }
            steps {
                deleteDir()
                checkout scm

                dir('CmsSharePointIntegration') {
                    withEnv(["msbuild14=${tool 'Visual Studio 2015'}"]) {
                        bat "nuget.exe restore"
                        bat "\"${msbuild14}\"" +
                            " \"NATO CMS SharePoint Integration.sln\"" +
                            " /p:BuildNumber=${env.BUILD_NUMBER};IsPackaging=True;Configuration=Release"
                    }

                    dir('Nato.Cms.SharePointIntegration/bin/Release') {
                        stash name: 'SharePointSolution-Files', includes: 'NATO CMS SharePoint Integration.wsp'
                    }

                    dir('SolutionUpdater') {
                        stash name: 'SharePointSolution-TaskRunner', includes: 'TaskRunner.ps1'
                        stash name: 'SharePointSolution-Updater', includes: 'UpdateSolution.ps1'
                    }
                }            
            }
        }

        stage('Build - Documentation') {
            agent { label 'mdp2pdf' }
            steps {
                deleteDir()
                checkout scm 

                sh 'node /home/borwell/workspace/mdp2pdf/convert.js doc'

                dir('doc') {
                    stash name: 'Documentation-Files', includes: '*.pdf'
                }
            }
        }

    }
}
