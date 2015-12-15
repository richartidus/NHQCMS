from jira import JIRA
import hglib
import argparse

def get_arguments():
    argParser = argparse.ArgumentParser()
    argParser.add_argument("jira_url")
    argParser.add_argument("jira_project")
    return argParser.parse_args()

arguments = get_arguments()

options = {
    'server': arguments.jira_url,
    'verify': False
}

jira = JIRA(options)

jiraProject = jira.project(arguments.jira_project)
releasedVersions = [version for version in jira.project_versions(jiraProject) if version.released == True]
latestReleasedVersion = max(releasedVersions, key = lambda version: version.releaseDate)

issuesForRelease = jira.search_issues('project = ' + jiraProject.id + ' AND fixVersion = ' + latestReleasedVersion.id + ' ORDER BY key ASC', fields = 'key,summary')
textFile = open("Release Notes.md", "w")
textFile.write("Release Notes\n")
textFile.write("=============\n\n")
for issue in issuesForRelease:
    textFile.write("+ **" + issue.key + "** " + issue.fields.summary + "\n")

hgClient = hglib.open()
tags = hgClient.tags()
