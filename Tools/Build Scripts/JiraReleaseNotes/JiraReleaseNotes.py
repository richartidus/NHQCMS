import argparse
import logging
from jira import JIRA
from VersionCollection import VersionCollection

def get_arguments():
    argParser = argparse.ArgumentParser()
    argParser.add_argument("jira_url")
    argParser.add_argument("jira_project")
    argParser.add_argument("--no_verify_ssl", action="store_false")
    argParser.add_argument("--verify_path")
    argParser.set_defaults(feature=True)
    return argParser.parse_args()


def write_issues(textFile, issues):
    if len(issues) == 0:
        logging.warning("Release contains no resolved issues.")
        textFile.write("- No changes for this version.\n")
    else:
        for issue in issues:
            formattedLine = str.format(
                "+ **{}** {}\n",
                issue.key, issue.fields.summary)

            textFile.write(formattedLine)


def get_jira_client(arguments):
    sslVerifySetting = arguments.no_verify_ssl

    if arguments.verify_path != None:
        sslVerifySetting = arguments.verify_path

    options = {
        'server': arguments.jira_url,
        'verify': sslVerifySetting
    }

    return JIRA(options)


def get_versions(project):
    allVersions = jira.project_versions(project)
    return VersionCollection(allVersions)


arguments = get_arguments()
jira = get_jira_client(arguments)

jiraProject = jira.project(arguments.jira_project)
versions = get_versions(jiraProject)

textFile = open("Release Notes.md", "w")
releaseNotesTitle = "Release Notes for " + jiraProject.name
textFile.write(releaseNotesTitle + "\n")
textFile.write("=" * len(releaseNotesTitle) + "\n")

if versions.has_any_versions() == False:
    textFile.write("\n## No versions available\n")
else:
    for release in sorted(versions.unreleasedVersions, key=lambda r: r.id):
        textFile.write("\n## Release " + release.name + " **[Unreleased]**\n")
        write_issues(textFile, jira.search_issues('project = ' + jiraProject.id + ' AND fixVersion = ' + release.id + ' ORDER BY key ASC', fields='key,summary'))
    for release in sorted(versions.releasedVersions, key=lambda r: r.releaseDate, reverse=True):
        textFile.write("\n## Release " + release.name + "\n")
        write_issues(textFile, jira.search_issues('project = ' + jiraProject.id + ' AND fixVersion = ' + release.id + ' ORDER BY key ASC', fields='key,summary'))
