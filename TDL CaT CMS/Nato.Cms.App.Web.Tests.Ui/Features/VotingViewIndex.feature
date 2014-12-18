Feature: VotingViewIndex
	I want to navigate to the Voting Index page
	from the homepage

@Index
Scenario: Navigate to Voting Index
	Given I am at the CMS Homepage
	When I click on the TDL CaT Link
	Then I should see the Management Options
	When I click on the Voting Periods Link
	Then I should see the Voting index page