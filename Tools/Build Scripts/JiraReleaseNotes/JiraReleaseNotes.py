from jira import JIRA
import argparse
import logging


def get_arguments():
    argParser = argparse.ArgumentParser()
    argParser.add_argument("jira_url")
    argParser.add_argument("jira_project")
    argParser.add_argument("--no_verify_ssl", action="store_false")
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

arguments = get_arguments()

options = {
    'server': arguments.jira_url,
    'verify': arguments.no_verify_ssl
}

jira = JIRA(options)

jiraProject = jira.project(arguments.jira_project)
releasedVersions = [version for version in jira.project_versions(jiraProject) if version.released is True]
unreleasedVersions = [version for version in jira.project_versions(jiraProject) if version.released is False]
if len(unreleasedVersions) <= 0:
    raise Exception("No unreleased versions exist for project in JIRA.")
if len(unreleasedVersions) == 1:
    logging.warning("More than one unreleased versions exist. Using version with lowest JIRA id.")
lowestUnreleasedVersion = min(unreleasedVersions, key=lambda version: version.id)

issuesForRelease = jira.search_issues('project = ' + jiraProject.id + ' AND fixVersion = ' + lowestUnreleasedVersion.id + ' ORDER BY key ASC', fields='key,summary')
textFile = open("Release Notes.md", "w")
textFile.write("Release Notes for " + jiraProject.name + "\n")
textFile.write("=============\n")
for release in sorted(unreleasedVersions, key=lambda r: r.id):
    textFile.write("\n## Release " + release.name + " **[Unreleased]**\n")
    write_issues(textFile, jira.search_issues('project = ' + jiraProject.id + ' AND fixVersion = ' + release.id + ' ORDER BY key ASC', fields='key,summary'))
for release in sorted(releasedVersions, key=lambda r: r.releaseDate, reverse=True):
    textFile.write("\n## Release " + release.name + "\n")
    write_issues(textFile, jira.search_issues('project = ' + jiraProject.id + ' AND fixVersion = ' + release.id + ' ORDER BY key ASC', fields='key,summary'))