import logging
from VersionCollection import VersionCollection
from MarkdownWriter import MarkdownWriter

class NotesBuilder:
    """description of class"""

    def __init__(self, jira_instance, jira_project, release_notes_file):
        self.jira_instance = jira_instance
        self.jira_project = jira_project
        self.release_notes_file = release_notes_file

    def get_versions(self):
        allVersions = self.jira_instance.project_versions(self.jira_project)
        return VersionCollection(allVersions)

    def write_issues(self, issues):
        if len(issues) == 0:
            logging.warning("Release contains no resolved issues.")
            self.release_notes_file.write("- No changes for this version.\n")
        else:
            for issue in issues:
                formattedLine = str.format(
                    "+ **{}** {}\n",
                    issue.key, issue.fields.summary)

                self.release_notes_file.write(formattedLine)

    def process_release_notes(self):
        versions = self.get_versions()

        markdownWriter = MarkdownWriter(self.release_notes_file)
        releaseNotesTitle = "Release Notes for " + self.jira_project.name
        markdownWriter.write_title(releaseNotesTitle)

        if versions.has_any_versions() == False:
            textFile.write("\n## No versions available\n")
        else:
            for release in sorted(versions.unreleasedVersions, key=lambda r: r.id):
                self.release_notes_file.write("\n## Release " + release.name + " **[Unreleased]**\n")
                self.write_issues(self.jira_instance.search_issues('project = ' + self.jira_project.id + ' AND fixVersion = ' + release.id + ' ORDER BY key ASC', fields='key,summary'))
            for release in sorted(versions.releasedVersions, key=lambda r: r.releaseDate, reverse=True):
                self.release_notes_file.write("\n## Release " + release.name + "\n")
                self.write_issues(self.jira_instance.search_issues('project = ' + self.jira_project.id + ' AND fixVersion = ' + release.id + ' ORDER BY key ASC', fields='key,summary'))

        markdownWriter.close()
