pipeline {
    agent none
    stages {
        stage('Build') {
            parallel {
                stage('Build - Web Solution') {
                    agent { label 'npm && dotnet-sonarscanner && msbuild16 && vstest16 && codeCoverage16 && net48' }
                    steps {
                        dir('TDL CaT CMS') {
                            withEnv([
                                "msbuild16=${tool name: 'Visual Studio 2019 Build Tools', type: 'msbuild'}",
                                "vstest16=${tool name: 'VSTest Visual Studio 2019 Test Agent', type: 'org.jenkinsci.plugins.vstest_runner.VsTestInstallation'}",
                                "codeCoverage16=${tool name: 'Code Coverage Visual Studio 2019 Test Agent', type: 'org.jenkinsci.plugins.vstest_runner.VsTestInstallation'}"
                            ]) {
                                // withSonarQubeEnv('sonarqube') {
                                    // sonarqubeMsbuildStart("NAT001",
                                    //     "/d:sonar.cs.vstest.reportsPaths=\"%CD%/TestResults/*.trx\" /d:sonar.cs.vscoveragexml.reportsPaths=\"%CD%/VisualStudio.coveragexml\"")

                                    // Install client dependencies.
                                    dir('Nato.Cms.App.Web') {
                                        bat "npm install"
                                    }

                                    // Build web solution.
                                    bat "nuget.exe restore"
                                    bat "\"$msbuild16\"" +
                                        " \"NATO CMS.sln\"" +
                                        " /p:VersionSuffix=${versionSuffix()};DeployOnBuild=true;PublishProfile=DeployPackage;Configuration=Release /m /nr:false"

                                    // // Run tests.
                                    // bat(returnStatus: true,
                                    //     script: "\"$codeCoverage16\" collect /output:\"%CD%/VisualStudio.coverage\"" +
                                    //         " \"$vstest16\"" +
                                    //             " Nato.Cms.App.Web.Tests/bin/Release/net48/Nato.Cms.App.Web.Tests.dll" +
                                    //             " Nato.Cms.Common.Tests/bin/Release/net48/Nato.Cms.Common.Tests.dll" +
                                    //             " Nato.Cms.Domain.Models.Tests/bin/Release/net48/Nato.Cms.Domain.Models.Tests.dll" +
                                    //             " Nato.Cms.Domain.Repositories.Tests/bin/Release/net48/Nato.Cms.Domain.Repositories.Tests.dll" +
                                    //             " Nato.Cms.Domain.Services.Tests/bin/Release/net48/Nato.Cms.Domain.Services.Tests.dll" +
                                    //             " Nato.Cms.Domain.Workflows.Tests/bin/Release/net48/Nato.Cms.Domain.Workflows.Tests.dll" +
                                    //             " Nato.Cms.Logging.Tests/bin/Release/net48/Nato.Cms.Logging.Tests.dll" +
                                    //             " Nato.Cms.SharePoint.Tests/bin/Release/net48/Nato.Cms.SharePoint.Tests.dll" +
                                    //             " /UseVsixExtensions:false /Logger:trx /Parallel"
                                    // );
                                    // bat "\"$codeCoverage16\" analyze /output:\"%CD%/VisualStudio.coveragexml\" \"%CD%/VisualStudio.coverage\""

                                    // sonarqubeMsbuildEnd()
                                // }
                            }

                            // // Record test results.
                            // dir('TestResults') {
                            //     mstestResults()
                            // }

                            // Stash web solution PowerShell scripts.
                            dir('Nato.Cms.App.Web') {
                                stash name: 'WebSolution-Scripts', includes: 'AlwaysRunAppPool.ps1'
                            }

                            // Stash web solution artifacts.
                            dir('Nato.Cms.App.Web/Release/NCMS App Web') {
                                stash name: 'WebSolution-Files', includes: '**'
                            }

                            // Stash web solution dlls for DMT build.
                            dir('Nato.Cms.App.Web/bin') {
                                stash name: 'WebSolution-Dlls', includes: 'Nato**'
                            }
                        }
                    }
                }

                stage('Build - SharePoint Solution') {
                    agent { label 'sharepoint2016 && msbuild16 && net48' }
                    steps {
                        dir('CmsSharePointIntegration') {
                            withEnv([
                                "msbuild16=${tool name: 'Visual Studio 2019 Build Tools', type: 'msbuild'}"
                            ]) {
                                // Build SharePoint solution.
                                bat "nuget.exe restore"
                                bat "\"$msbuild16\"" +
                                    " \"NATO CMS SharePoint Integration.sln\"" +
                                    " /p:VersionSuffix=${versionSuffix()};VersionBuild=${mathUtils.random(1, 65535)};IsPackaging=True;Configuration=Release"
                            }

                            // Stash SharePoint solution artifacts.
                            dir('Nato.Cms.SharePointIntegration/bin/Release') {
                                stash name: 'SharePointSolution-Files', includes: 'NATO CMS SharePoint Integration.wsp'
                            }

                            // Stash SharePoint deployment scripts.
                            dir('SolutionUpdater') {
                                stash name: 'SharePointSolution-TaskRunner', includes: 'TaskRunner.ps1'
                                stash name: 'SharePointSolution-Updater', includes: 'UpdateSolution.ps1'
                            }
                        }
                    }
                }

                stage('Build - Documentation') {
                    agent { docker 'borwell/mdp2pdf' }
                    steps {
                        // Build documentation.
                        mdp2pdf 'doc'

                        // Stash documentation artifacts.
                        dir('doc') {
                            stash name: 'Documentation-Files', includes: '*.pdf'
                        }
                    }
                }
            }
        }

        stage('Build - DMT') {
            agent { label 'msbuild16 && net48' }
            steps {
                dir('Tools/DocumentMigrationTool/DocumentMigrationTool') {
                    // Unstash web solution dlls for DMT build.
                    dir('DocumentMigrationTool/references') {
                        unstash 'WebSolution-Dlls'
                    }

                    withEnv([
                        "msbuild16=${tool name: 'Visual Studio 2019 Build Tools', type: 'msbuild'}"
                    ]) {
                        // Build DMT solution.
                        bat "nuget.exe restore"
                        bat "\"$msbuild16\"" +
                            " DocumentMigrationTool.sln" +
                            " /p:Configuration=Release"
                    }

                    // Stash DMT solution artifacts.
                    dir('DocumentMigrationTool/bin/Release/') {
                        stash name: 'DMT-Files', includes: '**'
                    }
                }

                // Stash SQL deployment scripts.
                dir('SQL') {
                    stash name: 'DMT-Sql', includes: '1 InstallationAndMigrationScript.sql, 2 NTDLIPMigrationScript.sql, 3 DGWMUpdateScript.sql'
                }
            }
        }

        // stage('Analysis') {
        //     agent any
        //     steps {
        //         // Record build warnings.
        //         warnings consoleParsers: [[parserName: 'MSBuild']]

        //         // Check sonarqube quality gate.
        //         sonarqubeQualityGate()
        //     }
        // }

        stage('Packaging') {
            agent any
            steps {
                dir('packaging') {
                    // Generate package for deployment.
                    dir('CMS Installer for SharePoint') {
                        unstash 'SharePointSolution-Files'
                        unstash 'SharePointSolution-Updater'
                    }

                    dir('CMS Installer for IIS') {
                        unstash 'WebSolution-Files'
                        unstash 'WebSolution-Scripts'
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

                    // Add current build log to package.
                    buildLog()

                    // Generate/stash package zip.
                    sh 'zip -r CMS_Package.zip *'
                    stash name: 'CMS Package', includes: 'CMS_Package.zip'

                    // Archive package artifacts.
                    archiveArtifacts artifacts: '**', fingerprint: true
                }
            }
        }

        stage('Deploy - Master') {
            agent { label 'msdeploy' }
            // when {
            //     branch 'master'
            // }
            steps {
                dir('deploy-master') {
                    // Deploy SharePoint solution to SP16-NAT001-DEV (hosts master and development SharePoint sites).
                    dir('CMS Installer for SharePoint') {
                        unstash 'SharePointSolution-Files'
                        unstash 'SharePointSolution-TaskRunner'
                        unstash 'SharePointSolution-Updater'

                        writeFile file: 'DeployToComputer.ps1', text: """
                            param([string]\$Computer, [string]\$Username, [string]\$Password)

                            \$ErrorActionPreference = "Stop"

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

                        bat "powershell -NonInteractive -ExecutionPolicy ByPass ./DeployToComputer.ps1 \"SP16-NAT001-DEV\" \"$env.MSDEPLOY_USERNAME\" \"$env.MSDEPLOY_PASSWORD\""
                    }

                    // Deploy web solution to SP16-NAT001-DEV (hosts master site).
                    dir('CMS Installer for IIS') {
                        unstash 'WebSolution-Files'

                        bat "powershell -Command \"(gc 'Nato.Cms.App.Web.SetParameters.xml') -replace 'CMS App Web', 'Default Web Site/NATO/CMS' | Out-File -Encoding 'UTF8' 'Nato.Cms.App.Web.SetParameters.xml'\""
                        bat "Nato.Cms.App.Web.deploy.cmd /Y /M:SP16-NAT001-DEV /U:$env.MSDEPLOY_USERNAME /P:$env.MSDEPLOY_PASSWORD"
                    }
                }
            }
        }

        stage('Deploy - Staging') {
            agent { label 'msdeploy' }
            when {
                // branch 'release/*'
                expression {
                    return timeoutInput(timeoutTime: 30, timeoutUnit: 'MINUTES', inputMessage: 'Deploy to Staging (and push deployment package to Nexus)?')
                }
            }
            steps {
                dir('deploy-staging') {
                    // Push deployment packages to Nexus.
                    unstash 'CMS Package'
                    nexusArtifactUploader nexusVersion: 'nexus3', protocol: 'https', nexusUrl: 'nexus.borwell.com', credentialsId: 'f8373769-f521-43e2-a8f9-b9720b5a44a7',
                        repository: 'raws',
                        groupId: '',
                        version: "${gitUtils.branchNameReleaseVersion()}",
                        artifacts: [
                            [ artifactId: 'nato-cms-package', type: 'zip', file: 'CMS_Package.zip' ]
                        ]

                    // Deploy SharePoint solution to SP16-NAT001-STG.
                    dir('CMS Installer for SharePoint') {
                        unstash 'SharePointSolution-Files'
                        unstash 'SharePointSolution-TaskRunner'
                        unstash 'SharePointSolution-Updater'

                        writeFile file: 'DeployToComputer.ps1', text: """
                            param([string]\$Computer, [string]\$Username, [string]\$Password)

                            \$ErrorActionPreference = "Stop"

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

                        bat "powershell -NonInteractive -ExecutionPolicy ByPass ./DeployToComputer.ps1 \"SP16-NAT001-STG\" \"$env.MSDEPLOY_USERNAME\" \"$env.MSDEPLOY_PASSWORD\""
                    }

                    // Deploy web solution to SP16-NAT001-STG.
                    dir('CMS Installer for IIS') {
                        unstash 'WebSolution-Files'

                        bat "powershell -Command \"(gc 'Nato.Cms.App.Web.SetParameters.xml') -replace 'CMS App Web', 'Default Web Site/NATO/CMS' | Out-File -Encoding 'UTF8' 'Nato.Cms.App.Web.SetParameters.xml'\""
                        bat "Nato.Cms.App.Web.deploy.cmd /Y /M:SP16-NAT001-STG /U:$env.MSDEPLOY_USERNAME /P:$env.MSDEPLOY_PASSWORD"
                    }
                }
            }
        }
    }
    post {
        always {
            script{
                properties(
                    [
                        office365ConnectorWebhooks(
                            [
                                [
                                    name: 'Microsoft Teams - Project - NATO CMS',
                                    notifyBackToNormal: true,
                                    notifyFailure: true,
                                    notifyRepeatedFailure: true,
                                    notifyUnstable: true,
                                    url: 'https://outlook.office.com/webhook/211c16a4-9079-402c-84a2-51448bd2ff78@a252f874-2483-4444-8e17-3a6a30b0e7dc/JenkinsCI/71c26de232574c29af3182e6f2b3100e/71706067-6579-4d88-80b7-b194acf14f3b'
                                ]
                            ]
                        )
                    ]
                )
            }
        }
    }
}
