Feature: Login
	As a user
	I want to be able to Log into the system

@Login
Scenario Outline: Login
	Given I am at the Login Screen
	Then I Should see the <button> Button
	When I Enter my <username> and <password>
	Then I should see the Homepage <username>

	Examples: 
	| button | username     | password |
	| Log In | MaddersonJ01 | B0rw3ll! |