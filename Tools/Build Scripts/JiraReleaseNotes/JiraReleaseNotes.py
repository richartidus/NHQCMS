"""@package JiraReleaseNotes
Gets release notes for a project from JIRA and stores in a text file.
"""

import argparse
import sys
from jira import JIRA
from NotesBuilder import NotesBuilder


if (sys.version_info < (3, 0)):
    raise Exception("Script requires Python 3 or greater.")


def parse_arguments():
    """Configures and parses command line arguments that are passed to the script.

    @returns    Parsed arguments passed to the script from the CLI.
    """
    argParser = argparse.ArgumentParser()

    argParser.add_argument(
        "jira_url",
        help="the base URL of the JIRA server hosting the project")

    argParser.add_argument(
        "jira_username",
        help="The username to use when logging in to JIRA")

    argParser.add_argument(
        "jira_password",
        help="The password to use when logging in to JIRA")

    argParser.add_argument(
        "jira_project",
        help="the key of the project on the JIRA server")

    argParser.add_argument(
        "--no_verify_ssl",
        action="store_false",
        help="skips verification of the SSL connection to the JIRA server")

    argParser.add_argument(
        "--verify_path",
        help="path to a Base64 certificate to use when verifying the SSL " +
             "connection to the JIRA server. Overrides the " +
             "--no_verify_ssl option")

    argParser.add_argument(
        "--text_file_name",
        default="Release Notes.md",
        help="filename of the Markdown (.md) file to store the release " +
             "notes in. The file will be created if it does not exist. " +
             "Defaults to 'Release Notes.md'.")

    argParser.set_defaults(feature=True)

    return argParser.parse_args()


def get_verify_option_value(verify_ssl, certificate_path):
    """Gets the value to use for the Verify param of the JIRA options object.

    @param  verify_ssl          Whether to verify the SSL certificate of the
                                JIRA server.
    @param  certificate_path    Path to the certificate to use to verify the
                                SSL connection to the JIRA server. If set
                                overrides the verify_ssl param.
    """

    verify_option = verify_ssl
    if certificate_path is not None:
        verify_option = certificate_path

    return verify_option


def get_jira_client(host_url, username, password, verify_ssl=True, certificate_path=None):
    """Configures a JIRA client for communicating with the JIRA REST API.

    @param  host_url            The base URL of the JIRA server to connect to.
    @param  verify_ssl          Whether to verify the SSL certificate of the
                                JIRA server. Defaults to True.
    @param  certificate_path    Path to the certificate to use to verify the
                                SSL connection to the JIRA server. If set
                                overrides the verify_ssl param.

    @returns    JIRA client created using passed arguments.
    """

    verify_option = get_verify_option_value(verify_ssl, certificate_path)

    jira_options = {
        'server': host_url,
        'verify': verify_option
    }

    return JIRA(jira_options, basic_auth=(username, password))


"""Script entry point is below this line.
"""
if __name__ != "__main__":
    raise EnvironmentError(
        "JiraReleaseNotes must be called from a CLI. " +
        "To use code in another script use the NotesBuilder module."
    )

arguments = parse_arguments()

jira_client = get_jira_client(
    arguments.jira_url, arguments.jira_username, arguments.jira_password, arguments.no_verify_ssl, arguments.verify_path)
jira_project = jira_client.project(arguments.jira_project)

release_notes_file = open(arguments.text_file_name, "w", encoding="UTF-8")

releaseNotesBuilder = NotesBuilder(
    jira_client, jira_project, release_notes_file)
releaseNotesBuilder.process_release_notes()
