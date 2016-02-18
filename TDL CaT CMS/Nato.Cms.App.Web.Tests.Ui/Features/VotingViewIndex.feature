Feature: VotingViewIndex
	I want to navigate to the Voting Index page
	from the homepage

@Index
Scenario Outline: Navigate to Voting Index
	Given I am at the Login Screen
	Then I Should see the <button> Button
	When I Enter my <username> and <password>
	Then I should see the Homepage <username>
	When I click on the TDL CaT Link
	Then I should see the Management Options
	When I click on the Voting Periods Link
	Then I should see the Voting index page

	Examples: 
	| button | username     | password |
	| Log In | MaddersonJ01 | B0rw3ll! |