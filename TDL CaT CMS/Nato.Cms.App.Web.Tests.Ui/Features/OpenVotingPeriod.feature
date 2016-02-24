Feature: OpenVotingPeriod
		as a group manager
		I want to be able to open voting periods

@OpenVotingPeriod
Scenario Outline: OpenVotingPeriod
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