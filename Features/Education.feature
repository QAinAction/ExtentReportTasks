Feature: Education

@educationTests
Scenario Outline:01 Verify whether user with valid credentials is redirected to Profile page
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the text <Profile_Name> should be displayed.
	
	Examples:
		| Email_address   | Password   | Profile_Name   |
		| "Email_address" | "Password" | "Profile_Name" |

Scenario Outline:02 Verify whether user with invalid credentials is able to login and access the profile page
	Given the Mars Project url is opened
	When the user logs in with invalid credentials <Email_address> and <Password>
	Then the user should not be redirected to the Profile Page

	Examples:
		| Email_address           | Password           |
		| "invalid_Email_address" | "invalid_Password" |

Scenario Outline:03 Verify whether the user on clicking Education tab is redirected to Education page
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the user clicks on Education tab and verify it is redirected to correct page
	
	Examples:
		| Email_address        | Password | 
		| "Email_address" | "Password" |

Scenario Outline:04 Verify whether user can add education details
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the user clicks on Education tab
	And the user clicks on Add New button
	When the user enters education details <UniversityName> <Country> <Title> <Degree> <GraduationYear> and clicks on Add button
	Then the added education <Country> should be displayed in the table

	Examples:
		| Email_address   | Password   | UniversityName    | Country    | Title    | Degree    | GraduationYear    |
		| "Email_address" | "Password" | "UniversityName1" | "Country1" | "Title1" | "Degree1" | "GraduationYear1" |

Scenario Outline:05 Verify whether user can edit education details
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the user clicks on Education tab
	And the user clicks on Add New button
	When the user enters education details <UniversityName> <Country> <Title> <Degree> <GraduationYear> and clicks on Add button
    And the user clicks on Edit button and updates the University Name <Updated_UniversityName> and clicks on Update button
	And the updated University name <Updated_UniversityName> should be updated successfully and displayed in the table

	Examples:
		| Email_address   | Password   | UniversityName    | Country    | Title    | Degree    | GraduationYear    | Updated_UniversityName    |
		| "Email_address" | "Password" | "UniversityName1" | "Country1" | "Title1" | "Degree1" | "GraduationYear1" | "Updated_UniversityName1" |
		| "Email_address" | "Password" | "UniversityName2" | "Country1" | "Title1" | "Degree1" | "GraduationYear1" | "Updated_UniversityName2" |
		
	

Scenario Outline:06 Verify whether user can add and delete education details
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the user clicks on Education tab
	And the user clicks on Add New button
	When the user enters education details <UniversityName> <Country> <Title> <Degree> <GraduationYear> and clicks on Add button
	Then the user clicks on Delete button for education entry
	And the deleted education <UniversityName> should no longer be displayed in the table

	Examples:
		| Email_address   | Password   | UniversityName    | Country    | Title    | Degree    | GraduationYear    |
		| "Email_address" | "Password" | "UniversityName1" | "Country1" | "Title1" | "Degree1" | "GraduationYear1" |
		| "Email_address" | "Password" | "UniversityName3" | "Country1" | "Title1" | "Degree1" | "GraduationYear1" |

