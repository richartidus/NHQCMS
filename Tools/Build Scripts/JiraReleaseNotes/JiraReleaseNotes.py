"""@package JiraReleaseNotes
Gets release notes for a project from JIRA and stores in a text file.
"""

import argparse
from jira import JIRA
from ReleaseNotesBuilder import ReleaseNotesBuilder


def get_arguments():
    """Configures and parses command line arguments that are passed to the script.

    @returns    Parsed arguments passed to the script from the CLI.
    """
    argParser = argparse.ArgumentParser()

    argParser.add_argument("jira_url")
    argParser.add_argument("jira_project")
    argParser.add_argument("--no_verify_ssl", action="store_false")
    argParser.add_argument("--verify_path")
    argParser.set_defaults(feature=True)

    return argParser.parse_args()


def get_jira_client(arguments):
    sslVerifySetting = arguments.no_verify_ssl

    if arguments.verify_path is not None:
        sslVerifySetting = arguments.verify_path

    options = {
        'server': arguments.jira_url,
        'verify': sslVerifySetting
    }

    return JIRA(options)


arguments = get_arguments()

jira = get_jira_client(arguments)
jiraProject = jira.project(arguments.jira_project)

textFile = open("Release Notes.md", "w")
releaseNotesBuilder = ReleaseNotesBuilder(jira, jiraProject, textFile)
releaseNotesBuilder.process_release_notes()
