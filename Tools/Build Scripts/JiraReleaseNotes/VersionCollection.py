class VersionCollection:
    def __init__(self, unsortedVersions):
        self.releasedVersions = [version for version in unsortedVersions if version.released is True]
        self.unreleasedVersions = [version for version in unsortedVersions if version.released is False]

    def has_any_versions(self):
        return not (self.unreleasedVersions == 0 and self.releasedVersions == 0)
