Feature: VotingResults
	As a user
	I want to be able to view the Results of Voting Periods

@VotingResults
Scenario Outline: Voting Results
	Given I am at the CMS Homepage
	When I click on the TDL CaT Link
	Then I should see the Management Options
	When I click on the Voting Periods Link
	Then I should see the Voting index page
	When I click on the Voting Period Results Link
	Then I Should see the Results page with no results
	When I select <period> in the select box
	Then I should see the results for that period

	Examples: 
	| period |
	| 1      |
	| 2      |
	| 3      |
	| 4      |