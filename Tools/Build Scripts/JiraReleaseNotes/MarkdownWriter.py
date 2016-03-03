"""@package JiraReleaseNotes
Module for writing a text file using Markdown formatting.
"""


class MarkdownWriter:
    """Class for writing a text file using Markdown formatting.
    """

    def __init__(self, text_file):
        """Creates a new instance of MarkdownWriter, writing to the provided text file.

        @param  text_file   The text file to write Markdown formatted lines to.
        """
        self.text_file = text_file

    def write_title(self, title):
        """Writes a line of text underlined with =.

        @param  title   The text to use as the title.
        """
        self.text_file.write(title + "\n")
        self.text_file.write("=" * len(title) + "\n")

    def write_list_item(self, list_item):
        """Writes a single unordered list item.

        @param  list_item   The text to display for the list item.
        """
        self.text_file.write("+ " + list_item)

    def close(self):
        """Closes the text file associated with this instance of MarkdownWriter.
        """
        self.text_file.close()
