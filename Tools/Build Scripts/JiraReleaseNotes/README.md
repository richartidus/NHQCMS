JIRA Release Notes Script
=========================
Script that builds a Markdown file containing release notes from generated from JIRA.

## Requirements
* JIRA project which uses releases / versions.
* Python 2.7
* JIRA Python package https://pypi.python.org/pypi/jira
  * Install from terminal with `pip install jira`
* _Optional:_ To load project in Visual Studio the Python Tools
  for Visual Studio extension must be installed.

## Usage
To use the script run `python JiraReleaseNotes.py` from a terminal.

For help on arguments that can be passed to the script run `python JiraReleaseNotes.py -h`.
