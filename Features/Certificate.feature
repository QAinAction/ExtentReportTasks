Feature: Certificate

@certificatefeature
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

Scenario Outline:03 Verify whether the user on clicking Certificate tab is redirected to Certificate page
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the user clicks on Certificate tab
	And verify it is redirected to correct page
	
	Examples:
		| Email_address   | Password   |
		| "Email_address" | "Password" |

Scenario Outline:04 Verify whether user can add education details
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the user clicks on Certificate tab
	And the user clicks on Add New button in certificate section
	When the user enters certificate details <Certificate> certificate <CertificedFrom> certified from  <Year> year and clicks on Add button
	Then the added certification <Certificate> should be displayed in the table

	Examples:
		| Email_address   | Password   | Certificate   | CertificedFrom   | Year   |
		| "Email_address" | "Password" | "Certificate" | "CertificedFrom" | "Year" |
Scenario Outline:05 Verify whether user can edit certificate details
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the user clicks on Certificate tab
	And the user clicks on Add New button in certificate section
	When the user enters certificate details <Certificate> certificate <CertificedFrom> certified from  <Year> year and clicks on Add button
    And the user clicks on Edit button and updates the ceritificate <Updated_Certificate> and clicks on Update button
	And the updated certificate <Updated_Certificate> should be updated successfully and displayed in the table

	Examples:
		| Email_address   | Password   | Certificate   | CertificedFrom   | Year   | Updated_Certificate   |
		| "Email_address" | "Password" | "Certificate" | "CertificedFrom" | "Year" | "Updated_Certificate" |

Scenario Outline:06 Verify whether user can add and delete certificate details
	Given the Mars Project url is opened
	When the user logs in with valid credentials <Email_address> and <Password>
	Then the user should be redirected to the Profile page
	And the user clicks on Certificate tab
	And the user clicks on Add New button in certificate section
	When the user enters certificate details <Certificate> certificate <CertificedFrom> certified from  <Year> year and clicks on Add button
	Then the added certification <Certificate> should be displayed in the table
	And the user clicks on Delete button against the added certificate 
	And the deleted certificate <Certificate> should no longer be displayed in the table

	Examples:
		| Email_address   | Password   | Certificate   | CertificedFrom   | Year   |
		| "Email_address" | "Password" | "Certificate" | "CertificedFrom" | "Year" |
		| "Email_address" | "Password" | "Certificate" | "CertificedFrom" | "Year" |