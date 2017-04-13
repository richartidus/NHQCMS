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
                        "gitcommit=${bat(returnStdout: true, script: '@git rev-parse --short HEAD').trim()}",
                        "msbuild15=${tool 'Visual Studio 2017'}",
                        "vstest15=${tool 'VSTest 2017'}"
                    ]) {
                        bat "nuget.exe restore"
                        bat "\"$msbuild15\"" +
                            " \"NATO CMS.sln\"" +
                            " /p:VersionSuffix=B$env.BUILD_NUMBER+$gitcommit;DeployOnBuild=true;PublishProfile=DeployPackage;Configuration=Release /m /nr:false"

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
            agent { label 'sharepoint2013 && vs2015 && net46' }
            steps {
                deleteDir()
                checkout scm

                dir('CmsSharePointIntegration') {
                    withEnv([
                        "msbuild14=${tool 'Visual Studio 2015'}"
                    ]) {
                        bat "nuget.exe restore"
                        bat "\"$msbuild14\"" +
                            " \"NATO CMS SharePoint Integration.sln\"" +
                            " /p:BuildNumber=$env.BUILD_NUMBER;IsPackaging=True;Configuration=Release"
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
            agent { label 'vs2015 && net46' }
            steps {
                deleteDir()
                checkout scm

                dir('Tools/DocumentMigrationTool/DocumentMigrationTool') {
                    dir('DocumentMigrationTool/references') {
                        unstash 'WebSolution-Dlls'
                    }

                    withEnv([
                        "msbuild14=${tool 'Visual Studio 2015'}"
                    ]) {
                        bat "nuget.exe restore"
                        bat "\"$msbuild14\"" +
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

                archive '**'
            }
        }

    }
}
