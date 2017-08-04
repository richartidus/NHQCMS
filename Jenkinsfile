pipeline {
    agent none
    stages {

        stage('Build - Web Solution') {
            agent { label 'vs2017 && net46' }
            steps {
                deleteDir()
                checkout scm

                dir('TDL CaT CMS') {
                    withEnv([
                        "git_commit=${bat(returnStdout: true, script: '@git rev-parse --short HEAD').trim()}",
                        "msbuild15=${tool name: 'Visual Studio 2017', type: 'msbuild'}",
                        "vstest15=${tool name: 'VSTest 2017', type: 'org.jenkinsci.plugins.vstest_runner.VsTestInstallation'}",
                        "sonarQubeMsbuildHome=${tool 'SonarQube MSBuild'}"
                    ]) {
                        withSonarQubeEnv('sonarqube') {
                            bat "$sonarQubeMsbuildHome\\SonarQube.Scanner.MSBuild.exe begin /n:NAT001 /k:NAT001 /d:sonar.branch=$env.BRANCH_NAME /s:\"%cd%/SonarQube.Analysis.xml\""

                            bat "nuget.exe restore"
                            bat "\"$msbuild15\"" +
                                " \"NATO CMS.sln\"" +
                                " /p:VersionSuffix=B$env.BUILD_NUMBER+$git_commit;DeployOnBuild=true;PublishProfile=DeployPackage;Configuration=Release /m /nr:false"

                            fileOperations('TDL Cat CMS') {
                                fileCopyOperation('AlwaysRunAppPool.ps1', '', "Nato.Cms.App.Web/Release/NCMS App Web", false)
                            }

                            bat(returnStatus: true,
                                script: "\"$vstest15\"" +
                                    " Nato.Cms.App.Web.Tests/bin/Release/net45/Nato.Cms.App.Web.Tests.dll" +
                                    " Nato.Cms.Common.Tests/bin/Release/net45/Nato.Cms.Common.Tests.dll" +
                                    " Nato.Cms.Domain.Models.Tests/bin/Release/net45/Nato.Cms.Domain.Models.Tests.dll" +
                                    " Nato.Cms.Domain.Repositories.Tests/bin/Release/net45/Nato.Cms.Domain.Repositories.Tests.dll" +
                                    " Nato.Cms.Domain.Services.Tests/bin/Release/net45/Nato.Cms.Domain.Services.Tests.dll" +
                                    " Nato.Cms.Domain.Workflows.Tests/bin/Release/net45/Nato.Cms.Domain.Workflows.Tests.dll" +
                                    " Nato.Cms.Logging.Tests/bin/Release/net45/Nato.Cms.Logging.Tests.dll" +
                                    " Nato.Cms.SharePoint.Tests/bin/Release/net45/Nato.Cms.SharePoint.Tests.dll" +
                                    " /UseVsixExtensions:false /Logger:trx /Parallel"
                            );

                            bat "$sonarQubeMsbuildHome\\SonarQube.Scanner.MSBuild.exe end"
                        }
                    }

                    dir('TestResults') {
                        bat "powershell -NonInteractive -ExecutionPolicy ByPass C:/vstest/mstest-to-junit.ps1"
                        junit 'junit.xml'
                    }

                    dir('Nato.Cms.App.Web/Release/NCMS App Web') {
                        stash name: 'WebSolution-Files', includes: '**'
                    }

                    dir('Nato.Cms.App.Web/bin') {
                        stash name: 'WebSolution-Dlls', includes: 'Nato**'
                    }
                }
            }
        }

        stage('Build - SharePoint Solution') {
            agent { label 'sharepoint2013 && net46' }
            steps {
                deleteDir()
                checkout scm

                dir('CmsSharePointIntegration') {
                    withEnv([
                        "git_commit=${bat(returnStdout: true, script: '@git rev-parse --short HEAD').trim()}",
                        "msbuild15=${tool name: 'Visual Studio 2017', type: 'msbuild'}"
                    ]) {
                        bat "nuget.exe restore"
                        bat "\"$msbuild15\"" +
                            " \"NATO CMS SharePoint Integration.sln\"" +
                            " /p:VersionSuffix=B$env.BUILD_NUMBER+$git_commit;IsPackaging=True;Configuration=Release"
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

        stage('Build - DMT') {
            agent { label 'vs2017 && net46' }
            steps {
                deleteDir()
                checkout scm

                dir('Tools/DocumentMigrationTool/DocumentMigrationTool') {
                    dir('DocumentMigrationTool/references') {
                        unstash 'WebSolution-Dlls'
                    }

                    withEnv([
                        "msbuild15=${tool name: 'Visual Studio 2017', type: 'msbuild'}"
                    ]) {
                        bat "nuget.exe restore"
                        bat "\"$msbuild15\"" +
                            " DocumentMigrationTool.sln" +
                            " /p:Configuration=Release"
                    }

                    dir('DocumentMigrationTool/bin/Release/') {
                        stash name: 'DMT-Files', includes: '**'
                    }
                }

                dir('SQL') {
                    stash name: 'DMT-Sql', includes: '1 InstallationAndMigrationScript.sql, 2 NTDLIPMigrationScript.sql, 3 DGWMUpdateScript.sql'
                }
            }
        }

        stage('Analysis') {
            agent any
            steps {
                warnings consoleParsers: [[parserName: 'MSBuild']]

                timeout(time: 1, unit: 'HOURS') {
                    script {
                        def qg = waitForQualityGate()
                        if (qg.status != 'OK') {
                            error "Pipeline aborted due to quality gate failure: ${qg.status}"
                        }
                    }
                }
            }
        }

        stage('Packaging') {
            agent any
            steps {
                deleteDir()

                dir('CMS Installer for SharePoint') {
                    unstash 'SharePointSolution-Files'
                    unstash 'SharePointSolution-Updater'
                }

                dir('CMS Installer for IIS') {
                    unstash 'WebSolution-Files'
                }

                dir('CMS Migration Tooling') {
                    dir('Document Migration Tool') {
                        unstash 'DMT-Files'
                    }

                    dir('SQL Scripts') {
                        unstash 'DMT-Sql'
                    }
                }

                dir('Documentation') {
                    unstash 'Documentation-Files'
                }

                writeFile file: 'build.log', text: currentBuild.rawBuild.log

                archive '**'

                sh 'zip -r CMS_Package.zip *'
                stash name: 'CMS Package', includes: 'CMS_Package.zip'
            }
        }

        stage('Deploy - Master') {
            agent { label 'vs2017 && net46' }
            when {
                branch 'master'
            }
            steps {
                deleteDir()

                dir('CMS Installer for SharePoint') {
                    unstash 'SharePointSolution-Files'
                    unstash 'SharePointSolution-TaskRunner'
                    unstash 'SharePointSolution-Updater'

                    writeFile file: 'DeployToComputer.ps1', text: """
                        param([string]\$Computer, [string]\$Username, [string]\$Password)

                        # Setup remote credentials.
                        \$administratorUsername = \$Username
                        \$administratorPassword = ConvertTo-SecureString \$Password -AsPlainText -Force
                        \$administratorCredentials = New-Object -TypeName System.Management.Automation.PSCredential -ArgumentList \$administratorUsername, \$administratorPassword

                        # Upgrade the site.
                        Write-Host "Deploying to \$Computer..."

                        \$contentWsp = [system.io.file]::ReadAllBytes("NATO CMS SharePoint Integration.wsp")
                        \$contentPs1 = [system.io.file]::ReadAllBytes("UpdateSolution.ps1")
                        Invoke-command -scriptblock {
                            [system.IO.file]::WriteAllBytes("\$pwd/NATO CMS SharePoint Integration.wsp", \$using:contentWsp)
                            [system.IO.file]::WriteAllBytes("\$pwd/UpdateSolution.ps1", \$using:contentPs1)
                        } -ComputerName \$Computer -Credential \$administratorCredentials

                        Invoke-Command -ComputerName \$Computer -Credential \$administratorCredentials -FilePath "TaskRunner.ps1" -ArgumentList (\$Username, \$Password)
                        Write-Host "Deployed to \$Computer."
                    """

                    bat "powershell -NonInteractive -ExecutionPolicy ByPass ./DeployToComputer.ps1 \"NAT001-MASTER\" \"$env.MSDEPLOY_USERNAME\" \"$env.MSDEPLOY_PASSWORD\""
                    bat "powershell -NonInteractive -ExecutionPolicy ByPass ./DeployToComputer.ps1 \"NAT001-DEV-SP\" \"$env.MSDEPLOY_USERNAME\" \"$env.MSDEPLOY_PASSWORD\""
                }

                dir('CMS Installer for IIS') {
                    unstash 'WebSolution-Files'

                    bat "powershell -Command \"(gc 'Nato.Cms.App.Web.SetParameters.xml') -replace 'CMS App Web', 'Default Web Site/NATO/CMS' | Out-File -Encoding 'UTF8' 'Nato.Cms.App.Web.SetParameters.xml'\""
                    bat "Nato.Cms.App.Web.deploy.cmd /Y /M:NAT001-MASTER /U:$env.MSDEPLOY_USERNAME /P:$env.MSDEPLOY_PASSWORD"
                }
            }
        }


        stage('Deploy - Staging') {
            agent { label 'vs2017 && net46' }
            when {
                branch 'release/*'
            }
            steps {
                input message: 'Deploy to Staging?'

                deleteDir()

                unstash 'CMS Package'
                nexusArtifactUploader nexusVersion: 'nexus3', protocol: 'https', nexusUrl: 'nexus.borwell.com', credentialsId: 'f8373769-f521-43e2-a8f9-b9720b5a44a7',
                    repository: 'raw.nat001',
                    groupId: '',
                    version: "${env.BRANCH_NAME.substring(8)}",
                    artifacts: [
                        [ artifactId: 'nato-cms-package', type: 'zip', file: 'CMS_Package.zip' ]
                    ]

                dir('CMS Installer for SharePoint') {
                    unstash 'SharePointSolution-Files'
                    unstash 'SharePointSolution-TaskRunner'
                    unstash 'SharePointSolution-Updater'

                    writeFile file: 'DeployToComputer.ps1', text: """
                        param([string]\$Computer, [string]\$Username, [string]\$Password)

                        # Setup remote credentials.
                        \$administratorUsername = \$Username
                        \$administratorPassword = ConvertTo-SecureString \$Password -AsPlainText -Force
                        \$administratorCredentials = New-Object -TypeName System.Management.Automation.PSCredential -ArgumentList \$administratorUsername, \$administratorPassword

                        # Upgrade the site.
                        Write-Host "Deploying to \$Computer..."

                        \$contentWsp = [system.io.file]::ReadAllBytes("NATO CMS SharePoint Integration.wsp")
                        \$contentPs1 = [system.io.file]::ReadAllBytes("UpdateSolution.ps1")
                        Invoke-command -scriptblock {
                            [system.IO.file]::WriteAllBytes("\$pwd/NATO CMS SharePoint Integration.wsp", \$using:contentWsp)
                            [system.IO.file]::WriteAllBytes("\$pwd/UpdateSolution.ps1", \$using:contentPs1)
                        } -ComputerName \$Computer -Credential \$administratorCredentials

                        Invoke-Command -ComputerName \$Computer -Credential \$administratorCredentials -FilePath "TaskRunner.ps1" -ArgumentList (\$Username, \$Password)
                        Write-Host "Deployed to \$Computer."
                    """

                    bat "powershell -NonInteractive -ExecutionPolicy ByPass ./DeployToComputer.ps1 \"NAT001-STAGE\" \"$env.MSDEPLOY_USERNAME\" \"$env.MSDEPLOY_PASSWORD\""
                }

                dir('CMS Installer for IIS') {
                    unstash 'WebSolution-Files'

                    bat "powershell -Command \"(gc 'Nato.Cms.App.Web.SetParameters.xml') -replace 'CMS App Web', 'Default Web Site/NATO/CMS' | Out-File -Encoding 'UTF8' 'Nato.Cms.App.Web.SetParameters.xml'\""
                    bat "Nato.Cms.App.Web.deploy.cmd /Y /M:NAT001-STAGE /U:$env.MSDEPLOY_USERNAME /P:$env.MSDEPLOY_PASSWORD"
                }
            }
        }

    }
}
