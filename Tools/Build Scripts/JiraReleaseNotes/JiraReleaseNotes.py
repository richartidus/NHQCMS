from jira import JIRA

options = {
    'server': 'https://old-jira',
    'verify': False
}
jira = JIRA(options)

issuesForRelease = jira.search_issues('project = 10301 AND fixVersion = 11003 ORDER BY key ASC', fields = 'key,summary')
textFile = open("Release Notes.md", "w")
textFile.write("Release Notes\n")
textFile.write("=============\n\n")
for issue in issuesForRelease:
    textFile.write("+ **" + issue.key + "** " + issue.fields.summary + "\n")
