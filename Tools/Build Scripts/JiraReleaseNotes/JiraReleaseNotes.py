from jira import JIRA
import hglib
import argparse


def get_arguments():
    argParser = argparse.ArgumentParser()
    argParser.add_argument("jira_url")
    argParser.add_argument("jira_project")
    argParser.add_argument("--no_verify_ssl", action="store_false")
    argParser.set_defaults(feature=True)
    return argParser.parse_args()


def write_issues(textFile, issues):
    for issue in issues:
        formattedLine = str.format(
            "+ **{}** {}\n",
            issue.key, issue.fields.summary)

        textFile.write(formattedLine)

arguments = get_arguments()

options = {
    'server': arguments.jira_url,
    'verify': arguments.no_verify_ssl
}

jira = JIRA(options)

jiraProject = jira.project(arguments.jira_project)
releasedVersions = [version for version in jira.project_versions(jiraProject) if version.released is True]
latestReleasedVersion = max(releasedVersions, key=lambda version: version.releaseDate)

issuesForRelease = jira.search_issues('project = ' + jiraProject.id + ' AND fixVersion = ' + latestReleasedVersion.id + ' ORDER BY key ASC', fields='key,summary')
textFile = open("Release Notes.md", "w")
textFile.write("Release Notes\n")
textFile.write("=============\n\n")
write_issues(textFile, issuesForRelease)

hgClient = hglib.open()
tags = hgClient.tags()
