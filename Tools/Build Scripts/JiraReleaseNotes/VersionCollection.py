"""@package JiraReleaseNotes
Module for handling and sorting versions of a JIRA project.
"""


class VersionCollection:
    """Class for holding various versions of a JIRA project.
    """

    def __init__(self, unsortedVersions):
        """Creates a VersionCollection with the passed versions.

        @param  unsortedVersions    A collection of JIRA project versions that
                                    have not been sorted.
        """
        self.releasedVersions = [version for version in unsortedVersions if version.released is True]
        self.unreleasedVersions = [version for version in unsortedVersions if version.released is False]

    def has_any_versions(self):
        """Checks if this VersionCollection contains any collections at all.

        @returns    True if the collection contains versions, false otherwise.
        """
        return not (
            self.unreleasedVersions == 0 and self.releasedVersions == 0)
