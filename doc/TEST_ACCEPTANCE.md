# NATO - CMS: Acceptance Tests

[TOC]

## Introduction

This document contains the instructions required to perform formal testing of the overall system with respect to user needs, requirements, and business processes. These acceptance tests form part of the overall User Acceptance Test (UAT) and are used to perform:

* Factory Acceptance Test (FAT) using borwell's staging infrastructure.
* Site Acceptance Test (SAT) using the customer's staging and/or production infrastructure.

The results of these tests will determine whether a system satisfies the acceptance criteria and will enable the customer to determine whether or not to accept the system at sign off.

## Test Information

### System Details

Detail | Value
:---|:---
System Version | **~~X.Y.Z~~**
Installer Name | **~~Jane Doe~~**
Installed Date | **~~DD/MM/YYYY~~**
Host Name | **~~BW-TEST-SERVER~~**
Seed Data | **~~Database Backup DD/MM/YYYY~~**

### Tester Details

Detail | Value
:---|:---
Tester Name | **~~Joe Bloggs~~**
Tester Organisation | **~~borwell Ltd~~**
Host Name | **~~BW-TEST-1~~**
Host Hardware Specification | **~~Core i7, 16GB RAM, 500GB SSD~~**
Host Operating System | **~~Windows 10~~**
Host Web Browser | **~~Chrome v50.0.2661.75m~~**

### Witness Details

Detail | Value
:---|:---
Witness Name | **~~John Doe~~**
Witness Organisation | **~~borwell Ltd~~**

### Test Details

Detail | Value
:---|:---
Location | **~~borwell Ltd, Malvern Office~~**
Started Date | **~~DD/MM/YYYY~~**
Finished Date | **~~DD/MM/YYYY~~**

## Acceptance Tests

Below are the acceptance tests that the tester should carry out during the FAT/SAT.

When a test step `Action` meets the `Expected Results`, mark the `Success` column with **`Y`**.

When a test step `Action` fails to meet the `Expected Results`, mark the `Success` column with **`N`** and record the details on the failure in the [Test Failures](#test-failures) table in the [Results](#results) section.

Whilst performing the acceptance tests, the tester might discover an area of the system that could benefit from a user interface change, additional feature, etc... These observations should be recorded in the [Observations](#observations) table in the [Results](#results) section.

## 1 List Management

### 1.1 Logging In/Out

> Prerequisite: Clean installation with seed data.

**Note:** Please ensure the following scripts have been run on the database, in the order specified:

1. InstallationAndMigrationScript.sql
1. NTDLIPMigrationScript.sql
1. DGWMUpdatedScript.sql
1. StagingUsers.sql

#### 1.1.1 Login

Ensure a user can log in to the system.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | While logged out navigate to the CMS home page. | The login form should load. |
2 | With the login form blank, click the `Log In` button. | Error messages should be displayed on the Username and Password fields showing that they are required. |
3 | Attempt to log in using a random username and password combination. | An error should be displayed saying the username or password is incorrect. |
4 | Attempt to log in using the username provided at the start of the test, but use an incorrect password. | An error should be displayed saying the username or password is incorrect. |
5 | Attempt to log in using the username and password provided at the start of the test. | The system should log in and redirect to the CMS home page. The username of the account should be shown on the top-right corner of the screen. |

#### 1.1.2 Logout

Ensure a user can log in to the system.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Ensure you have logged in to the system (If logged out, complete test 1.1).  Navigate to the CMS home page, using the URL provided. | The CMS home page should load. |
2 | Click on the username in the top-right corner of the screen and select `Log Out`. | The system will log out and redirect to the Log In page. |
3 | Attempt to navigate to the CMS home page. | The system should still be logged out and redirect back to the Log In page. |

#### 1.1.3 Login via URL

Ensure a user is redirected to the correct page when logging in via a URL.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | While logged out navigate to the Notifications URL (URL provided at start of test/Notification). | The system should redirect to the login page. |
2 | Enter the username and password provided at the start of the test and click Log In. | The system should redirect the user to the Notifications page. |

### 1.2 Users

Super Users can view all of the Users that are registered on the CMS, via an interface.

> Prerequisite: User must have the Super User role.

### 1.2.1 Users - View

Ensure a Super User can view all of the active users on the CMS.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a super user, navigate to the User Management screen, by clicking on `Administration` > `Users` in the menu bar. | The `User Management` screen is shown with all of the users that are registered on the CMS. |

### 1.3 IMS Header Logos

IMS Document Header Logos can be managed via an interface accessible by Super Users.

> Prerequisite: User must have the Super User role.

#### 1.3.1 IMS Header Logo Management View

Ensure a super user can navigate to the IMS Header Logo Management screen.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a super user, navigate to the IMS Header Logo Management page, by clicking on `Administration` > `IMS Header Logos` in the menu bar. | The IMS Header Logo Management page should load. The view will contain a list of IMS Header Logos already populated in the system. |

#### 1.3.2 New IMS Header Logo

Ensure a super user can add a IMS header logo to the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the IMS Header Logo Management screen click on `New...` | The New IMS Header Logo page will load. |
2 | With the form blank click `Create`. | The following error messages will be shown: "The Display Name field is required.", "The IMS Document Type field is required." |
3 | Enter the Display Name `AC/322 NAC`. Set IMS Document Type to `AC/322`. Set the Header Logo File to any image file. Click `Create`. | A message is shown, preventing the saving of the IMS header logo: "The display name is not unique." |
4 | Enter a unique Display Name. Set IMS Document Type to any value other than the blank option. Leave Header Logo File with no file chosen. Click `Create`. | A message is shown, preventing the saving of the IMS header logo: "The Header Logo File field is required." |
5 | Enter a unique Display Name. Set IMS Document Type to any value other than the blank option. Set Header Logo File to a non-image file (e.g. a Word document). Click `Create`. | A message is shown, preventing the saving of the IMS header logo: "The provided file is not a supported image file." |
6 | Enter a unique Display Name. Set IMS Document Type to any value other than the blank option. Set Header Logo File to an image file which is greater than 5MB in size. Click `Create`. | A message is shown, preventing the saving of the IMS header logo: "The provided image cannot exceed 5MB." |
7 | The following is valid input: - Display Name is required. - Display Name must be 50 characters or less. - Display Name must be unique within the list. - IMS Document Type is required. - Header Logo File is required. Understanding these rules attempt to enter incorrect values and click `Create`. | With each attempt to insert wrong inputs into the system, the system should prevent the creation of the IMS Header Logo. |
8 | Enter the Display Name `Test IMS Header`. Set IMS Document Type to `IMSTAM`. Set Header Logo File to any image file less than 5MB in size. Click `Create`. | Application should accept the input and redirect to the IMS Header Logo Management page. The new IMS Header Logo should be visible. |
9 | Repeat step 1. Click `Back to List`. | Application should return to the IMS Header Logo Management page without adding a new logo. |

#### 1.3.3 Delete IMS Header Logo

Ensure a super user can delete a IMS header logo from the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a super user, navigate to the IMS Header Logo Management page, by clicking on `Administration` > `IMS Header Logos` in the menu bar. | The IMS Header Logo Management page should load. |
2 | Click on the delete button (red X) to the right of the `Test IMS Header` logo created in test 4.2. | A confirmation dialog is displayed. |
3 | Click `Cancel`. | The confirmation dialog closes, and the `Test IMS Header` logo remains in the list. |
4 | Repeat step 2. Click `Delete`. | The IMS Header Logo Management page reloads, and the `Test IMS Header` logo no longer appears in the list. |

### 1.4 Web Content Management

The Landing Page for the CMS can be managed via an interface accessible to Super User users.

> Prerequisite: User must have the Super User role.

#### 1.4.1 Web Content Management - View

Ensure a Super User can view the Web Content Management page, and that the default values are shown.

> Make a note of the values included on the NHQC3S landing page, when first logging in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `Web Content` link within the Administration navigation menu. | The Web Content Management page is shown. |
2 | Examine the `Message Header` field. | The value is the same as the `Welcome` panel header on the landing page.  |
3 | Examine the `Message Body` field. | The value is the same as the content of the `Welcome` panel on the landing page. |

#### 1.4.2 Web Content Management - Edit

Ensure a Super User can edit the landing page for the CMS, using the Home Content Management page.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Clear the `Message Header` value, and click the `Save` button. | The landing page is shown, with the place-holder `Header` shown for the `Welcome` panel header. |
2 | Return to the Web Content Management page, clear the `Message Body` value, and click the `Save` button. | The landing page is shown, with no content shown within the `Welcome` panel body. |
3 | Return to the Web Content Management page, and enter values for both the `Message Header` and `Message Body` fields. Click the `Save` Button. | The landing page is shown, with the values shown for the `Welcome` panel body and header. |
4 | Return to the Web Content Management page, and enter a value into the `Link Text` and `URL` fields. Example: `Google Search` and `http://google.com`. Click the `Save` Link button. | Values are added as separate text fields above the form entry. |
5 | Click the `Save` button. | The landing page is shown, with the new link added in the `Quick Links` panel. |
6 | Click on the link within the `Quick Links` panel. | User is taken to the URL specified in step 5. |
7 | Return to the Web Content Management page, change the `Link Text` for the value added and click the `Save` button. | The landing page is shown, with the updated link text shown within the `Quick Links` panel. |
8 | Return to the Web Content Management page, and click the `Delete` button next to the link previously added. | Link is removed from the list of added links. |
9 | Click the `Save` button. | Link is no longer shown within the `Quick Links` panel. The text `There are no links to display` is shown in its place. |

### 1.5 Classifications

These tests ensure Classifications can be managed by a super user.

> Prerequisite: User must have the Super User role.

#### 1.5.1 Manage Classifications View

Ensure a super user can navigate to the Classifications management screen.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Classification Management page. | The Classification Management page will load. The view contains a list of Classifications already in the system. |

#### 1.5.2 New Classification

Ensure a super user can add a Classification to the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the Classification Management screen click on `New...` | New Classification page will load. |
2 | With the form blank click `Create`. | A message is shown, preventing the saving of the Classification: "The Name field is required." |
3 | The following is valid input: - Name can contain letters and spaces. - Name is required. - Numbers and special characters should be prohibited. - Names must be unique (i.e. NATO Unclassified can only appear once in the list). - Internet Transmissible can be either checked or unchecked. Understanding these rules attempt to enter incorrect values and click `Create`. | With each attempt the system should prevent the creation of the Classification. |
4 | Enter the Name "Test Classification". Leave Internet Transmissible unchecked. Click `Create`. | Application should accept the input and redirect to the Classification Management page. On the management page the new Classification should be visible. |
5 | Repeat step 1. Click `Back to List`. | Application should return to the Classification Management page without adding a new Classification. |

#### 1.5.3 Update Classification

Ensure a super user can update an existing Classification.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Classification Management screen. | List of Classifications already stored will be displayed. |
2 | Click on the name of Test Classification created in test 5.2. | Application should navigate to the Update Classification details page. |
3 | Add an additional s to the end of the Name and click `Back to List`. | Application will navigate back to the Classification Management screen. The s appended to the Test Classification community is not saved. |
4 | Repeat steps 1 and 2. The following is valid input: - Name can contain letters and spaces. - Name is required. - Names must be unique (i.e. NATO Unclassified can only appear once in the list). - Internet Transmissible can be either checked or unchecked. Attempt to enter invalid data and update the Community. | The application should prevent the saving of the updated Classification. |
5 | Change the Name of the Test Classification to Test Classifications and click `Update`. | Application should navigate back to the Classification Management screen. The details for the Test Classification will now have changed. |
6 | Navigate back to the Test Classifications update screen and revert the changes made in step 5. Click `Update`. | Application should navigate back to the Classification Management screen. The details should have changed back. |

#### 1.5.4 Delete Classification

Ensure a super user can delete a Classification from the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a super user, navigate to the Classification Management page, by clicking on `Administration` > `Classifications` in the menu bar. | The Classification Management page should load. |
2 | Click on the `Delete` button to the right of the `Test Classification` classification created in test 5.3. | A confirmation page is displayed. |
3 | Click `Cancel`. | The application redirects to the Classification Management page, and the `Test Classification` classification remains in the list. |
4 | Repeat step 2. Click `Delete`. | The Classification Management page reloads, and the `Test Classification` classification no longer appears in the list. |

### 1.6 NATO Bodies

NATO Body entities can be managed via an interface accessible to Super User users.

> Prerequisite: User must have the Super User role.

#### 1.6.1 NATO Body Management - View

Ensure that a Super User can access the `NATO Body Management` screen, and that the existing NATO Bodies are listed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `NATO Bodies` link within the `Administration` navigation menu. | The existing NATO Body entities are shown. |

#### 1.6.2 NATO Body Management - New

Ensure that a Super User can create a new NATO Body entity.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `New` link. | A form is shown for creating a new NATO body entity. |
2 | Click on the `Create` button. | Error messages are shown stating that the `Name` and `Abbreviation` fields are required. |
3 | Enter a value into the `Name` field and the value `2AA` into the `Abbreviation` field. Click the `Create` button. | An error message is shown stating that the `Abbreviation` field can only contain upper characters. |
4 | Enter valid values into the `Name` and `Abbreviation` fields. Example: `Test NATO Body` and `TNB`. Click the `Create` button. | The `NATO Body Management` screen is shown, with the newly created NATO Body included within the list. |

#### 1.6.3 NATO Body Management - Edit

Ensure that a Super User can edit an existing NATO Body entity.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `Name` of an existing NATO Body. | The details of the NATO Body are shown. |
2 | Change the `Name` of the NATO Body and click the `Update` button. | `NATO Body Management` page is shown, with the NATO Body's `Name` updated. |
3 | Change the `Abbreviation` of the NATO Body used in Step 2 and click the `Update` button. | `NATO Body Management` page is shown, with the NATO Body's `Name` updated. |

### 1.7 NATO Agencies

NATO Agency entities can be managed via an interface accessible to Super User users.

> Prerequisite: Previous module must be completed.

#### 1.7.1 NATO Agency Management - View

Ensure that a Super User can view the existing NATO Agency entities.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `NATO Agencies` link within the `Administration` navigation menu. | The `NATO Agency Management` page is shown, with a list of the existing NATO Agencies. |

#### 1.7.2 NATO Agency Management - New

Ensure that a Super User can add a new NATO Agency entity.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `New` link. | The `New NATO Agency` page is shown for the entry of new NATO Agency entities. |
2 | Click the `Create` button. | An error message is shown stating that the `Name` and `Senior Body` fields are required. |
3 | Click on the `Senior Body` drop down list. | The NATO Body created in `Module 6` is included within the list. |
4 | Enter a `Name` and select the `Senior Body` to be the same as the NATO Body created in `Module 6`. Click the `Create` button. | The `NATO Agency Management` page is shown. The created NATO Agency is shown within the list. |

#### 1.7.3 NATO Agency Management - Edit

Ensure that a Super User can edit an existing NATO Agency entity.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `Name` of an existing NATO Agency entity. | The details of the NATO Agency are shown. |
2 | Change the `Name` of the NATO Agency, and click the `Update` button. | The `NATO Agency Management` page is shown. The NATO Agency's `Name` value has changed. |
3 | Select the NATO Agency used in step 2. Change the `Senior Body` to be another value. Click the `Update` button. | The `NATO Agency Management` page is shown. The NATO Agency's `Senior NATO Body` value has changed. |

#### 1.7.4 NATO Agency Management - Archive

Ensure that a Super User can archive an existing NATO Agency entity.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `Archive` button next to an existing entity on the `NATO Agency Management` page. | An archive confirmation page is shown. |
2 | Click `Cancel`. | The `NATO Agency Management` page is shown. The NATO Agency has not been archived. |
3 | Attempt to archive the NATO Agency again, and click the `Archive` button on the confirmation page. | The `NATO Agency Management` page is shown, with the NATO Agency removed from the list. |

### 1.8 Communities

This section tests the functionality for managing Communities.

#### 1.8.1 Manage Communities View

Ensure a super user can navigate to the Community Management screen.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a super user, navigate to the Communities management page, by clicking on the `Administration` > `Communities` in the menu bar. | The Community Management page should load. The view will contain a list of Communities already populated in the system. |

#### 1.8.2 New Community

Ensure a super user can add a Community to the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the Community Management screen click on `New...` | The New Community page will load. |
2 | With the form blank click `Create`. | The following error messages will be shown: "The Name field is required", "The Abbreviation field is required." |
3 | Enter the Name of a Community that already exists. Click `Create`. | A message is shown, preventing the saving of the community: "Community with the same name already exists. Please enter an alternative name.". |
4 | Enter the Name of a Community that does not yet exist and enter an abbreviation that already exists. Click `Create`. | A message is shown, preventing the saving of the community: "Community with the same abbreviation already exists. Please enter an alternative name." |
5 | The following is valid input: - Name can contain letters and spaces. - Name is required. - Names must be unique (i.e.) EAPC can only appear once in the database. Understanding these rules attempt to enter incorrect values and click `Create`. | With each attempt to insert wrong inputs into the system, the system should prevent the creation of the Community. |
6 | Repeat step 1. Attempt to create the "Test Community" community. Use TC as the abbreviation. | Application should accept the input and redirect to the Community Management page. On the Communities page the new Community should be visible. |
7 | Repeat step 1. Click on `Back to List`. | Application should return to the Communities page without adding a new Community. |

#### 1.8.3 Update Community

Ensure a super user can update an existing Community.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Community Management screen. | List of Communities already stored will be displayed. |
2 | Click on the name of the Community created in test 8.2. | Application should navigate to the Update Community details page. |
3 | Modify the name of the Community and click `Back to List`. | Application will navigate back to the Community Management screen. The appended value to the community name should not have been saved. |
4 | Repeat steps 1 and 2. Enter the Name of an existing Community and click `Save`. | An error message is shown, preventing the saving of the Community: "Community with the same name already exists. Please enter an alternative name." |
5 | Repeat steps 1 and 2. Enter the Abbreviation of an existing Community and click `Save`. | An error message is shown, preventing the saving of the Community: "Community with the same abbreviation already exists. Please enter an alternative name." |
6 | Modify the name of the Community to a name that does not already exist, and click `Save`. | Application should navigate back to the Community Management screen. The details for the Community will now have changed. |
7 | Navigate back to the update screen and revert the changes made in step 6. Click `Save`. | Application should navigate back to the Community Management screen. The details should have changed again. |
8 | Navigate back to the update screen and change the Abbreviation of the community to an abbreviation that does not already exist. | Application should navigate back to the Community Management screen. The Abbreviation of the Community has changed. |
9 | Navigate back to the update screen and revert the changes made in step 8. Click `Save`. | Application should navigate back to the Community Management screen. The details should have changed again. |

#### 1.8.4 Delete Community

Ensure a super user can delete a Community from the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Communities screen. | List of Communities already stored will be displayed. |
2 | Click on the `Delete` button for the community create in test 8.2. | A confirmation page is shown requesting confirmation that the community is to be deleted. |
3 | Click on the `Cancel` button within the confirmation page. | The user is taken back to the Community Management page. |
4 | Repeat step 2. Click the `Delete` button on the confirmation page. | The user is returned to the Community Management page. The community deleted no longer appears in the list of communities provided. |

### 1.9 Nations

This section tests the functionality for managing Nations.

#### 1.9.1 Nation Management View

Ensure a super user can navigate to the Nation Management screen.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a super user, navigate to the Nation Management page. This can be achieved by clicking on `Administration` > `Nations` within the main menu. | The Nation Management page will load. The view will contain a list of Nations already populated in the system. |

#### 1.9.2 Add Nation

Ensure a Nation can be added to the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the Nation Management screen click on `New...`. | New Nation screen will be shown. |
2 | With the form blank click `Create`. | Error message will be shown: "Unable to Create Nation.". Corresponding error messages will be attributed to each field name that is blank. This is due to the Name, Abbreviation and Short Abbreviation fields requiring entry. |
3 | Enter non-Latin alphabet characters into the `Name` field (e.g. 'Nation#') and click `Create`. | A message is shown stating: "Nation name can only contain characters from the Latin alphabet and spaces". |
4 | Enter three lower case letters into the `Abbreviation` field and click `Create`. | A message is shown stating: "Abbreviation can only contain upper characters from the Latin alphabet". |
5 | The following is valid input: - Name can contain letters and spaces. - Name cannot contain numbers. - Name, both Abbreviations and Community are required. - Both Abbreviations can only contain capital letters. - Abbreviation should only be 3 characters long. - Short Abbreviation should only be 2 characters long. - Names and Abbreviations must all be unique (i.e. United States, USA and US can only appear once in the list). - A Community must be selected. Understanding these rules attempt to enter incorrect values and click `Create`. | With each attempt to insert wrong inputs into the system, the system should prevent the creation of the Nation. |
6 | Attempt to create a nation with the name "Test Nation". Use TES and TE as the abbreviations and Contact Countries as the Community. | Application should accept the input and redirect to the Nation Management Screen. On the Nation Management screen, the new Nation should be visible. |

#### 1.9.3 Update Nation

Ensure a super user can edit a Nation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Nation Management screen. | List of nations already stored will be displayed. |
2 | Click on the name of the Nation created in test 9.2. | Application should navigate to the Update Nation page. |
3 | Add an additional letter s to the end of the name and click `Cancel`. | Application will navigate back to the Nation Management screen. The s appended to the name should not have been saved. |
4 | Repeat steps 1 and 2. The following is valid input: - Name can contain letters and spaces. - Name cannot contain numbers. - Name, both abbreviations and Community are required. - Both abbreviations can only contain capital letters. - Abbreviation should only be 3 characters long. - Short Abbreviation should only be 2 characters long. - Names and abbreviations must all be unique (i.e. United States, USA and US can only appear once in the list). - A Community must be selected. Attempt to save combinations of invalid data and update the Nation. | The application should prevent the saving of the updated details. |
5 | Change the details of the test nation to: Test Nations, TST, TS, PfP and click `Update`. | Application should navigate back to the Nation Management screen. The details for the Test Nation will now have changed. |
6 | Navigate back to the Test Nation update screen and revert the changes made in step 5. Click `Update`. | Application should navigate back to the Nation Management screen. The details should have changed again. |

#### 1.9.4 Delete Nation

Ensure a super user can delete a Nation from the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Nation Management screen. | List of nations already stored will be displayed. |
2 | Click the `Delete` button to the right of the Test Nation. | The Delete Nation view is shown with details of the Nation to be deleted. |
3 | Click the `Cancel` button. | The user is taken back to the 'Nation Management' screen. |
4 | Repeat step 2. Click `Delete`. | The user is returned to the 'Nation Management' screen. The Nation deleted is removed from the list of nations. |

### 1.10 Releasability

These tests ensure Releasabilities can be managed by a super user.

#### 1.10.1 Releasability Management View

Ensure a super user can navigate to the Releasability Management screen.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Releasability Management page. | The Releasability management page should load. The view will contain a list of Releasabilities already in the system. |

#### 1.10.2 Add Releasability

Ensure a super user can add a Releasability to the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the Releasability management screen click on `New...` | New Releasability page will load. |
2 | With the form blank click `Create`. | Error message will be shown. |
3 | The following is valid input: - Name can contain letters and spaces. - Name is required. - Numbers are allowed. - Names must be unique (i.e. EAPC and Australia can only appear once in the database). - Any number of Communities or Nations can be selected. Understanding these rules attempt to enter incorrect values and click Create. | With each attempt the system should prevent the creation of the Releasability. |
4 | Select the North Atlantic Treaty Organisation community for inclusion. | Members of the NATO community should be hidden from the Nations list. |
5 | In the name box enter "Test Releasability". Keep the North Atlantic Treaty Organisation community checked. From the Nations list check Afghanistan and then click the `Create` button. | Application should accept the input and redirect to the Releasability page. On the Releasability page the new Releasability should be visible. |
6 | Repeat step 1. Click on Back to List. | Application should return to the Releasability page without adding a new Releasability. |

#### 1.10.3 Update Releasability

Ensure a super user can update an existing Releasability.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Releasability screen. | List of Releasabilities already stored will be displayed. |
2 | Click on the name of the Releasability created in test 10.2. | Application should navigate to the Update Releasability details page. |
3 | Add an additional s to the end of the Name and click Back to List. | Application will navigate back to the Releasability screen.  The s appended to the name of the community should not have been saved. |
4 | The following is valid input: - Name can contain letters and spaces. - Name is required. - Numbers are allowed. - Names must be unique. (i.e. EAPC and Australia can only appear once in the database). - Any number of Communities or Nations can be selected. Attempt to save invalid data and update the Releasability. | The application should prevent the saving of the updated Releasability. |
5 | Navigate back to the Test Releasability update screen and change the nations to also include another nation. Click `Save`. | Application should navigate back to the Releasability screen. |
6 | Navigate back to the Test Releasability update screen and revert the changes made in step 5. Click `Save`. | Application should navigate back to the Releasability screen. The details should have changed again. |

#### 1.10.4 Delete Releasability

Ensure a super user can delete a Releasability from the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Releasability Management screen. | List of Releasabilities already stored will be displayed. |
2 | Click the `Delete` button to the right of the Test Releasability. | The Delete Releasability view is shown with details of the Nation to be deleted. |
3 | Click the `Cancel` button. | The user is taken back to the 'Releasability Management' screen. |
4 | Repeat step 2. Click `Delete`. | The user is returned to the 'Releasability Management' screen. The Releasability deleted is removed from the list of Releasabilities. |

### 1.11 Support Staff

Support Staff entities can be managed via an interface accessible to Super User users.

> Prerequisite: User must have the Super User role.

#### 1.11.1 Support Staff Management - View

Ensure that a Super User can access the Support Staff Management screen, and that the existing Support Staff entities are shown.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `Support Staff` link within the `Administration` navigation menu. | The existing Support Staff entities are shown in a list. |

#### 1.11.2 Support Staff Management - New

Ensure that a Super User can create new Support Staff entities.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `New` link. | The `New Support Staff` page is shown for the entry of new Support Staff entities. |
2 | Click the `Create` button. | Error messages are shown stating that the `Name` and `Abbreviation` fields are required. |
3 | Enter the abbreviation `aab`. | An error message is shown stating that `Abbreviation can only contain upper case characters and numbers`. |
4 | Enter a correct value in to the `Name` and `Abbreviation` text fields. Example: `Test Support Staff` and `TEST`. Click the `Save` button. | Support Staff Management page is shown; new entry is shown within the list. |
5 | Attempt to create a new Support Staff entity with the same `Abbreviation` value as the Support Staff created in step 4. | Error message is shown stating that the value is already in use. |
6 | Attempt to create a new Support Staff entity with the same `Name` value as the Support Staff created in step 4. | Error message is shown stating that the value is already in use. |

#### 1.11.3 Support Staff Management - Edit

Ensure that a Super User can edit existing Support Staff entities.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the Support Staff Management page, click on the name of an existing Support Staff. | The details of the Support Staff are shown. |
2 | Change the `Name` value of the Support Staff. Click the `Save` button. | The Support Staff Management page is shown. The Support Staff has been updated with the `Name` value provided. |
3 | Change the `Abbreviation` value of the Support Staff used in step 2. Click the `Save` button. | The Support Staff Management page is shown. The Support Staff has been updated with the `Abbreviation` value provided. |

### 1.12 Groups

Group entities can be managed via an interface accessible to Super User users.

> Prerequisite: User must have the Super User role.

#### 1.12.1 Group Management - View

Ensure that a Super User can view the groups that are active within the CMS.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1| Click on the `Groups` link within the `Administration` navigation menu. | The existing groups are shown within a list on the `Group Management`. |

#### 1.12.2 Group Management - New

Ensure that a Super User can create a new group.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1| Click on the `New` link. | The `New Group` page is shown, with a form for creating new groups. |
2| Click on the `Create` button. | Error messages are shown stating that the `Name` and `Support Staff Group` fields are required. |

### 1.13 Log Management

Log viewing is supported in the CMS, via a panel accessible to Super User users.

These tests will ensure that a Super User can view the logs and filter the results.

> Prerequisites: User must have the Super User role.

**Notes:**

1. The amount of logs returned from a query may be too large. If this is the case, reduce the date range of the query.
1. To produce an optimal amount of logs, complete the previous tests to add `Information` and `Trace` log data.

#### 1.13.1 Viewing Logs

Ensures that a Super User can access the Log Management screen, and that data is loaded.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the `Logs` link within the `Administration` navigation menu.  | The `Log Management` page is shown. |
2 | Examine the `Date From` field. | The value is exactly a day previous to the current date and time. |
3 | Examine the `Date To` field. | The value is the current date and time. |
4 | Examine the `Error Type` check-boxes. | The values selected are `Fatal`, `Error`, `Warn` and `Info`. |
5 | Examine the `Error Reference` text box. | The text box is empty. |

#### 1.13.2 Filtering Logs

Ensures that a Super User can filter logs based on a query or via a direct Error Reference.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Deselect all `Error Type` check-boxes, and select the `Trace` error type. Click the `Filter` button for the `Log Filter` panel. | Results are displayed within the `Log Entries` table. |
2 | Examine the entries within the `Log Entries` table. | All entries are of the `Trace` Level type. |
3 | Click on the `Time` header within the `Log Entries` table. | The entries are ordered by time ascending. |
4 | Click on the `Message` header within the `Log Entries` table. | The entries are ordered by alphabetical ascending. |
5 | Change the `Date From` value to be larger than the `Date To` value. Click the `Filter` button. | An error message is shown stating that the `Date From` value cannot be equal or greater than the `Date To` value.
6 | Change the date range to valid values, and click the `Filter` button. | Entries are filtered by the date range provided. |

### 1.14 NATO Rank, Title and Grade Management

These tests ensure that ranks, titles and NATO grades can be managed by a Super User.

> Prerequisite: Must be logged in as a Super User for this section.

#### 1.14.1 NATO Rank, Title and Grade Management View

Ensure that a super user can view the list of ranks, title and grades.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `Administration` > `NATO Ranks, Titles & Grades`. | `NATO Rank, Title and Grade Management` view is displayed. A list of ranks, titles and grades already in the system is shown. |
2 | Click the `Name` header of the table. | The table is sorted by the `Name` column. |
3 | Click the `Name` header of the table again. | The table is sorted by the `Name` column in the opposite direction. |
4 | Click the `Type` header of the table. | The table is sorted by the `Type` column. |
3 | Click the `Type` header of the table again. | The table is sorted by the `Type` column in the opposite direction. |

#### 1.14.2 New NATO Rank, Title or Grade

Ensure that a super user can create a new rank, title or grade.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `NATO Rank, Title and Grade Management` view (see [test 1.14.1](#1141-nato-rank-title-and-grade-management-view)). Click `New`. | `New NATO Rank, Title or Grade` view is displayed. |
2 | Enter random data into all fields of the form. Click `Back to List`. | `NATO Rank, Title and Grade Management` view is shown. The data entered on the form was not saved and is not shown in the list. |
3 | Repeat step 1. Click `Create`. | Error messages are shown stating that every field is required. |
4 | The `Name` field can only contain letters, numbers, spaces and hyphens, and cannot exceed 12 characters in length. Enter an invalid name. Click `Create`. | Error message is shown stating `Name can only contain letters, numbers, spaces and hyphens.` |
5 | Enter a valid value in `Name`. Select any value for `Type`. Click `Create`. | `NATO Rank, Title and Grade Management` view is shown. The new rank, title or grade is shown in the list, with the values entered shown. |
6 | Repeat step 1. Repeat step 5 using new values in `Name` and using each of the different `Type` values. | All `Type` values are used successfully. |
7 | Repeat step 1. Enter the same value in `Name` as used in step 5. Select any value for `Type`. Click `Create`. | Error message is shown stating `The name "[Name]" already exists.` |
8 | Repeat step 1. Enter a valid value in `Name`, then add some spaces to the start and end of the value. Select any value for `Type`. Click `Create`. | The new rank, title or grade is shown in the list, with the spaces at the start and end of the name removed. |

#### 1.14.3 Update NATO Rank, Title or Grade

Ensure that a super user can update an existing rank, title or grade.

> Prerequisite: At least 1 rank, title or grade exists in the system (see [test 1.14.2](#1142-new-nato-rank-title-or-grade)).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `NATO Rank, Title and Grade Management` view (see [test 1.14.1](#1141-nato-rank-title-and-grade-management-view)). Click the name of an existing rank, title or grade. | `Update NATO Rank, Title or Grade` view is displayed. Inputs contain the details of the selected item. |
2 | Change data in all fields of the form. Click `Back to List`. | `NATO Rank, Title and Grade Management` view is shown. The data entered on the form was not saved and the selected item has not changed. |
3 | Repeat step 1. Click `Update`. | `NATO Rank, Title and Grade Management` view is shown. The selected item has not changed. |
3 | Repeat step 1. Set all fields to a blank value. Click `Update`. | Error messages are shown stating that every field is required. |
4 | The `Name` field can only contain letters, numbers, spaces and hyphens, and cannot exceed 12 characters in length. Enter an invalid name. Click `Update`. | Error message is shown stating `Name can only contain letters, numbers, spaces and hyphens.` |
5 | Enter a valid value in `Name`. Select any value for `Type`. Click `Update`. | `NATO Rank, Title and Grade Management` view is shown. The existing item has changed in the list, with the new values shown. |
6 | Repeat step 1. Enter a different value in `Name`, but use a name that is already in the system. Select any value for `Type`. Click `Update`. | Error message is shown stating `The name "[Name]" already exists.` |
7 | Repeat step 1. Enter a valid value in `Name`, then add some spaces to the start and end of the value. Select any value for `Type`. Click `Update`. | The item is updated in the list, with the spaces at the start and end of the name removed. |
8 | Repeat step 1. Change the `Type` to another value. Clcik `Update`. | The item is updated in the list with the new type. |

#### 1.14.4 Delete NATO Rank, Title or Grade

Ensure that a super user can delete an existing rank, title or grade.

> Prerequisite: At least 1 rank, title or grade exists in the system (see [test 1.14.2](#1142-new-nato-rank-title-or-grade)).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `NATO Rank, Title and Grade Management` view (see [test 1.14.1](#1141-nato-rank-title-and-grade-management-view)). Click the `Delete` button to the right of an existing rank, title or grade. | `Delete NATO Rank, Title or Grade` view is displayed. Details of the selected item are shown. |
2 | Click `Cancel`. | `NATO Rank, Title and Grade Management` view is shown. The rank, title or grade is not deleted and is still shown. |
3 | Repeat step 1. Click `Delete`. | `NATO Rank, Title and Grade Management` view is shown. The rank, title or grade is deleted and is no longer shown. |

## 2 User Management

These tests ensure that the user management modules of the CMS work correctly.

### 2.1 Request Access

These tests ensure the request access functionality works correctly.

#### Groups Created

Use the following table to keep track of the groups that are created while performing the Request Access tests. The tests will inform you when to fill in this table.

&nbsp; | Group Name | Support Staff
:--|:--|:--
Group 1 |  |
Group 2 |  |
Group 3 |  |
Group 4 |  |

#### Users Created

Use the following table to keep track of the users that are created while performing the Request Access tests. The tests will inform you when to fill in this table.

&nbsp; | Username | Password | Working Entity | Group 1 Role | Group 2 Role | Group 3 Role | Group 4 Role |
:--|:--|:--|:--|:--|:--|:--|:--
Super User |  |  | N/A | N/A | N/A | N/A | N/A
User 1 |  |  | NHQC3S (NATO) | Group Manager | Group Manager | N/A | N/A
User 2 |  |  | NHQC3S (NATO) | User | Group Manager | User | N/A
User 3 |  |  | NATO | User | User | N/A | N/A
User 4 |  |  | National | Head of Delegation | Head of Delegation | User | Head of Delegation
User 5 |  |  | National | User | User | Head of Delegation | Head of Delegation
User 6 |  |  | NHQC3S (NATO) | N/A | Group Manager | User | N/A
User 7 |  |  | NHQC3S (NATO) | N/A | N/A | Group Manager | N/A
User 8 |  |  | Industry | User | N/A | User | N/A
User 9 |  |  | NHQC3S (NATO) | N/A | N/A | N/A | Group Manager

#### 2.1.1 Request Access as a Support Staff Group Manager with no existing Group Manager

Ensure a new user can request access to the system as a Group Manager of a Support Staff, when joining a group with no existing Group Managers to activate the request.

> Prerequisites:
> - A new Support Staff must be created (see test 1.11.2) (note the created `Support Staff` for `Group 1`).
> - A new group must be created using the support staff created above (see test 1.12.2) (note the created `Group Name` for `Group 1`).
> - User must be logged out of the system.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: NATO<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- NATO Organisation: NHQC3S<br>- Support Staff Group: (Support Staff for `Group 1`)<br>- User Type: Group Manager<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.1<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user1.example) (Note this address as the `Username` for `User 1`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by all super user's. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the super user accounts at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the super user credentials provided at the start of the test. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Error is displayed stating `Actual User Type` is required. |
7 | Set `Actual User Type` to `Group Manager`. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
8 | Log out of the system (see test 1.1.2). | Log in page is shown. |
9 | Open the email sent to the email addresses at the end of step 7. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 1`. |
10 | Click `Create Account`. | Password fields show an error stating they are required. |
11 | Enter a valid password in the `New Password` field. Enter a different password in the `Confirm Password` field. Click `Create Account`. | Error message is shown on `Confirm Password` stating that the passwords do not match. |
12 | Enter an invalid password in the `New Password` field (less than 8 characters). Enter the same password in `Confirm Password`. Click `Create Account`. | Error messages are shown stating the passwords must be at least 8 characters. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 1`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 1`. Click `Log In`. | System logs in. The `Username` for `User 1` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.2 Request Access as a Support Staff Group Manager with existing Group Managers

Ensure a new user can request access to the system as a Group Manager of a Support Staff, when joining a group with existing Group Managers to activate the request.

> Prerequisites:
> - Test 2.1.1 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: NATO<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- NATO Organisation: NHQC3S<br>- Support Staff Group: (Support Staff for `Group 1`)<br>- User Type: Group Manager<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.2<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user2.example) (Note this address as the `Username` for `User 2`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Group Managers of `Group 1`. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users of `Group 1` at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the credentials for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Error is displayed stating `Actual User Type` is required. |
7 | Set `Actual User Type` to `Group Manager`. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
8 | Log out of the system (see test 1.1.2). | Log in page is shown. |
9 | Open the email sent to the email addresses at the end of step 7. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 2`. |
10 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 2`). Click `Create Account`. | Log in page is shown with an account created message. |
11 | Enter the `Username` and `Password` for `User 2`. Click `Log In`. | System logs in. The `Username` for `User 2` is shown in the top-right corner. |
12 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.3 Request Access as a Support Staff User

Ensure a new user can request access to the system as a User of a Support Staff.

> Prerequisites:
> - Test 2.1.1 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: NATO<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- NATO Organisation: NHQC3S<br>- Support Staff Group: (Support Staff for `Group 1`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.3<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user3.example) (Note this address as the `Username` for `User 3`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Group Managers of `Group 1`. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users of `Group 1` at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for activating the request. Set `Actual User Type` to `User`. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the email addresses at the end of step 6. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 3`. |
9 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 3`). Click `Create Account`. | Log in page is shown with an account created message. |
10 | Enter the `Username` and `Password` for `User 3`. Click `Log In`. | System logs in. The `Username` for `User 3` is shown in the top-right corner. |
11 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
12 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.4 Request Access as a NATO Body Head of Delegation with no existing Head of Delegation

Ensure a new user can request access to the system as a Head of Delegation of a NATO Body, when joining a group / body with no existing Head of Delegation to approve the request.

> Prerequisites:
> - A new NATO Body must be created (see test 1.6.2) (note the created `NATO Body`).
> - Test 2.1.1 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: NATO<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- NATO Organisation: (Name for `NATO Body`)<br>- Group: (Name for `Group 1`)<br>- User Type: Head of Delegation<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.4<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user4.example) (Note this address as the `Username` for `User 4`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Group Managers of `Group 1`. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users of `Group 1` at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for activating the request. Set `Actual User Type` to `Head of Delegation`. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the email addresses at the end of step 6. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 4`. |
9 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 4`). Click `Create Account`. | Log in page is shown with an account created message. |
10 | Enter the `Username` and `Password` for `User 4`. Click `Log In`. | System logs in. The `Username` for `User 4` is shown in the top-right corner. |
11 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
12 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.5 Request Access as a NATO Body Head of Delegation with existing Head of Delegations

Ensure a new user can request access to the system as a Head of Delegation of a NATO Body, when joining a group / body with existing Head of Delegations to approve the request.

> Prerequisites:
> - Test 2.1.4 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: NATO<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- NATO Organisation: (Name for `NATO Body`)<br>- Group: (Name for `Group 1`)<br>- User Type: Head of Delegation<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.5<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user5.example) (Note this address as the `Username` for `User 5`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Head of Delegations of `Group 1` with their NATO Body set to the created `NATO Body`. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for approving the request. Set `Actual User Type` to `Head of Delegation`. Click `Approve`. | Success message is shown. An email is received at the addresses of Group Managers for `Group 1`. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the users at the end of step 6. Open the notification link in the email. | System shows the log in page. |
9 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
10 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
11 | Log out of the system (see test 1.1.2). | Log in page is shown. |
12 | Open the email sent to the email addresses at the end of step 10. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 5`. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 5`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 5`. Click `Log In`. | System logs in. The `Username` for `User 5` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.6 Request Access as a NATO Body User

Ensure a new user can request access to the system as a User of a NATO Body.

> Prerequisites:
> - Test 2.1.4 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: NATO<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- NATO Organisation: (Name for `NATO Body`)<br>- Group: (Name for `Group 1`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.6<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user6.example) (Note this address as the `Username` for `User 6`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Head of Delegations of `Group 1` with their NATO Body set to the created `NATO Body`. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for approving the request. Set `Actual User Type` to `User`. Click `Approve`. | Success message is shown. An email is received at the addresses of Group Managers for `Group 1`. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the users at the end of step 6. Open the notification link in the email. | System shows the log in page. |
9 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
10 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
11 | Log out of the system (see test 1.1.2). | Log in page is shown. |
12 | Open the email sent to the email addresses at the end of step 10. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 6`. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 6`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 6`. Click `Log In`. | System logs in. The `Username` for `User 6` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.7 Request Access as a NATO Agency User with existing Head of Delegation for the Senior Body

Ensure a new user can request access to the system as a User of a NATO Agency, when there is a Head of Delegation assigned to Senior Body of the agency.

> Prerequisites:
> - A new NATO Agency must be created (see test 1.7.2) with a Senior Body set to the created `NATO Body` from test 2.1.4 (note the created `NATO Agency`).
> - Test 2.1.4 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: NATO<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- NATO Organisation: (Name for `NATO Agency`)<br>- Group: (Name for `Group 1`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.7<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user7.example) (Note this address as the `Username` for `User 7`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Head of Delegations of `Group 1` with their NATO Body set to the created `NATO Body` from test 2.1.4. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for approving the request. Set `Actual User Type` to `User`. Click `Approve`. | Success message is shown. An email is received at the addresses of Group Managers for `Group 1`. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the users at the end of step 6. Open the notification link in the email. | System shows the log in page. |
9 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
10 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
11 | Log out of the system (see test 1.1.2). | Log in page is shown. |
12 | Open the email sent to the email addresses at the end of step 10. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 7`. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 7`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 7`. Click `Log In`. | System logs in. The `Username` for `User 7` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.8 Request Access as a NATO Agency User with no existing Head of Delegation for the Senior Body

Ensure a new user can request access to the system as a User of a NATO Agency, when there is no Head of Delegation assigned to Senior Body of the agency.

> Prerequisites:
> - A new NATO Body must be created (see test 1.6.2) (note the created `NATO Body 2`).
> - A new NATO Agency must be created (see test 1.7.2) with a Senior Body set to the created `NATO Body 2` (note the created `NATO Agency 2`).
> - Test 2.1.1 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: NATO<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- NATO Organisation: (Name for `NATO Agency 2`)<br>- Group: (Name for `Group 1`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.8<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user8.example) (Note this address as the `Username` for `User 8`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Group Managers of `Group 1` stating that there is no Head of Delegation for the Senior Body of the NATO Agency. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Request access to the system as a Head of Delegation of `NATO Body 2` (see test 2.1.4) (note the created user as `User 9`). | A Head of Delegation is activated for `NATO Body 2`. The activated Head of Delegation recieves an email to approve the access request from step 2. |
5 | Open the email sent to the user at the end of step 4. Open the notification link in the email. | System shows the log in page. |
6 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
7 | At the bottom of the request made in step 2 are controls for approving the request. Set `Actual User Type` to `User`. Click `Approve`. | Success message is shown. An email is received at the addresses of Group Managers for `Group 1`. |
8 | Log out of the system (see test 1.1.2). | Log in page is shown. |
9 | Open the email sent to the users at the end of step 7. Open the notification link in the email. | System shows the log in page. |
10 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
11 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
12 | Log out of the system (see test 1.1.2). | Log in page is shown. |
13 | Open the email sent to the email addresses at the end of step 11. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 8`. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 8`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 8`. Click `Log In`. | System logs in. The `Username` for `User 8` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.9 Request Access as a National Head of Delegation with no existing Head of Delegation

Ensure a new user can request access to the system as a Head of Delegation of a nation, when joining a group / nation with no existing Head of Delegation to approve the request.

> Prerequisites:
> - Test 2.1.1 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: National<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- Organisation / Company: (Your organisation or company)<br>- Group: (Name for `Group 1`)<br>- User Type: Head of Delegation<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.9<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user10.example) (Note this address as the `Username` for `User 10`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Group Managers of `Group 1`. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users of `Group 1` at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for activating the request. Set `Actual User Type` to `Head of Delegation`. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the email addresses at the end of step 6. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 10`. |
9 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 10`). Click `Create Account`. | Log in page is shown with an account created message. |
10 | Enter the `Username` and `Password` for `User 10`. Click `Log In`. | System logs in. The `Username` for `User 10` is shown in the top-right corner. |
11 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
12 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.10 Request Access as a National Head of Delegation with existing Head of Delegations

Ensure a new user can request access to the system as a Head of Delegation of a nation, when joining a group / nation with existing Head of Delegations to approve the request.

> Prerequisites:
> - Test 2.1.9 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: National<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- Organisation / Company: (Your organisation or company)<br>- Group: (Name for `Group 1`)<br>- User Type: Head of Delegation<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.10<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user11.example) (Note this address as the `Username` for `User 11`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Head of Delegations of `Group 1` with the same nationality as your nationality. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for approving the request. Set `Actual User Type` to `Head of Delegation`. Click `Approve`. | Success message is shown. An email is received at the addresses of Group Managers for `Group 1`. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the users at the end of step 6. Open the notification link in the email. | System shows the log in page. |
9 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
10 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
11 | Log out of the system (see test 1.1.2). | Log in page is shown. |
12 | Open the email sent to the email addresses at the end of step 10. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 11`. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 11`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 11`. Click `Log In`. | System logs in. The `Username` for `User 11` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.11 Request Access as a National User

Ensure a new user can request access to the system as a User of a nation.

> Prerequisites:
> - Test 2.1.9 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: National<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- NATO Grade: (Your NATO Grade (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- Organisation / Company: (Your organisation or company)<br>- Group: (Name for `Group 1`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.11<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user12.example) (Note this address as the `Username` for `User 12`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Head of Delegations of `Group 1` with the same nationality as your nationality. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for approving the request. Set `Actual User Type` to `Head of Delegation`. Click `Approve`. | Success message is shown. An email is received at the addresses of Group Managers for `Group 1`. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the users at the end of step 6. Open the notification link in the email. | System shows the log in page. |
9 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
10 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
11 | Log out of the system (see test 1.1.2). | Log in page is shown. |
12 | Open the email sent to the email addresses at the end of step 10. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 12`. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 12`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 12`. Click `Log In`. | System logs in. The `Username` for `User 12` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.12 Request Access as an Industry User with existing Head of Delegation for the Nationality

Ensure a new user can request access to the system as a User from Industry, when there is a Head of Delegation assigned to the nation.

> Prerequisites:
> - Test 2.1.9 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: Industry<br>- Title: (Your title)<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- Organisation / Company: (Your organisation or company)<br>- Group: (Name for `Group 1`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.12<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user13.example) (Note this address as the `Username` for `User 13`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Head of Delegations of `Group 1` with the same nationality as your nationality. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the users at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for approving the request. Set `Actual User Type` to `User`. Click `Approve`. | Success message is shown. An email is received at the addresses of Group Managers for `Group 1`. |
7 | Log out of the system (see test 1.1.2). | Log in page is shown. |
8 | Open the email sent to the users at the end of step 6. Open the notification link in the email. | System shows the log in page. |
9 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
10 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
11 | Log out of the system (see test 1.1.2). | Log in page is shown. |
12 | Open the email sent to the email addresses at the end of step 10. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 13`. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 13`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 13`. Click `Log In`. | System logs in. The `Username` for `User 13` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.13 Request Access as an Industry User with no existing Head of Delegation for the Nationality

Ensure a new user can request access to the system as a User from Industry, when there is no Head of Delegation assigned to the nation.

> Prerequisites:
> - A new nation must be created (see test 1.9.2) (note the created `Nation`).
> - Test 2.1.1 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | Enter the following values:<br>- Working Entity: Industry<br>- Title: (Your title)<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Name for created `Nation`)<br>- Organisation / Company: (Your organisation or company)<br>- Group: (Name for `Group 1`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.13<br>- Email: (A unique address for this test run, e.g. [surname].[date]@user14.example) (Note this address as the `Username` for `User 14`)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by Group Managers of `Group 1` stating that there is no Head of Delegation to approve the request. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Request access to the system as a Head of Delegation of the created `Nation` (see test 2.1.9) (note the created user as `User 15`). | A Head of Delegation is activated for the created `Nation`. The activated Head of Delegation recieves an email to approve the access request from step 2. |
5 | Open the email sent to the user at the end of step 4. Open the notification link in the email. | System shows the log in page. |
6 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
7 | At the bottom of the request made in step 2 are controls for approving the request. Set `Actual User Type` to `User`. Click `Approve`. | Success message is shown. An email is received at the addresses of Group Managers for `Group 1`. |
8 | Log out of the system (see test 1.1.2). | Log in page is shown. |
9 | Open the email sent to the users at the end of step 7. Open the notification link in the email. | System shows the log in page. |
10 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request made in step 2 is shown. |
11 | At the bottom of the request made in step 2 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses specified in step 2. |
12 | Log out of the system (see test 1.1.2). | Log in page is shown. |
13 | Open the email sent to the email addresses at the end of step 11. Open the account creation link in the email. | Create Account page is shown. `Username` contains the `Username` for `User 14`. |
13 | Enter a valid password in `New Password`. Enter the same password in `Confirm Password` (Note this password as the `Password` for `User 14`). Click `Create Account`. | Log in page is shown with an account created message. |
14 | Enter the `Username` and `Password` for `User 14`. Click `Log In`. | System logs in. The `Username` for `User 14` is shown in the top-right corner. |
15 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 1` appears in the list of `Authorised Groups`. |
16 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.1.14 Request Access Form Validation

This test ensures that validation of input fields on the Request Access form behave correctly.

> Prerequisites: User is logged out of the CMS.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Log In screen. Click the `Request Access` button. | The Request Access form is displayed. |
2 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |
3 | Click `Cancel`. | The system returns to the Log In page. |

##### Request Access Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Working Entity | Required |
Mil / Civ | Required if `Working Entity` is not set to `Industry` |
Rank | Required if `Mil / Civ` is set to `Military` |
Military Service | Required if `Mil / Civ` is set to `Military` |
Title | Required if `Working Entity` is set to `Industry` or if `Mil / Civ` is set to `Civilian` |
Last Name | Required |
&nbsp; | Maximum length: 50 characters |
First Name | Required |
&nbsp; | Maximum length: 50 characters |
Nationality | Required |
Organisation / Company | Required if `Working Entity` is not set to `NATO` |
&nbsp; | Maximum length: 50 characters |
NATO Organisation | Required if `Working Entity` is set to `NATO` |
Support Staff Group | Required if `NATO Organisation` is set to `NHQC3S` |
Group | Required if `Working Entity` is not set to `NATO` or if `NATO Organisation` is not set to `NHQC3S` |
User Type | Required |
User Type | Only allowed options must be shown. A diagram after this table shows which options should be displayed depending on the values of other fields. |
Position / Job Title | Required |
&nbsp; | Maximum length: 50 characters |
Reason for Request | Required |
Email | Required |
&nbsp; | Must be a valid email address |
&nbsp; | Maximum length: 255 characters |
Additional Email | Optional |
&nbsp; | Must be a valid email address |
&nbsp; | Maximum length: 255 characters |
NATO / National Communications Network | Optional |
&nbsp; | Can only contain letters, numbers, hyphens and spaces |
&nbsp; | Maximum length: 20 characters |
Phone | Required |
&nbsp; | Can only contain numbers |
&nbsp; | Maximum length: 20 characters |
Fax | Optional |
&nbsp; | Can only contain numbers |
&nbsp; | Maximum length: 20 characters |
Address Line 1<br>Address Line 2<br>Address Line 3 | At least one is required (Only validates if the rest of form is valid and the `Send Request` button is clicked) |
&nbsp; | Maximum length: 200 characters |
City | Required |
&nbsp; | Maximum length: 200 characters |
State | Optional |
&nbsp; | Maximum length: 200 characters |
ZIP Code | Required |
&nbsp; | Maximum length: 200 characters |
Country | Required |

##### User Type Options Diagram

```
graph TB

A(Start)

AA[NATO]
A-->|Choose Working Entity|AA

AAA[NHQC3S]
AAAA{Support Staff's Group<br>Manager Exists?}
AAAB[<u>Available User Types</u><br>Group Manager<br>User]
AAAC[<u>Available User Types</u><br>Group Manager]
AA-->|Choose NATO Organisation|AAA
AAA-->|Choose Support Staff|AAAA
AAAA-->|Yes|AAAB
AAAA-->|No|AAAC


AAB[NATO Body]
AABA{Body HoD for<br>Group Exists?}
AABB[<u>Available User Types</u><br>Head of Delegation<br>User]
AABC[<u>Available User Types</u><br>Head of Delegation]
AA-->|Choose NATO Organisation|AAB
AAB-->|Choose Group|AABA
AABA-->|Yes|AABB
AABA-->|No|AABC


AAC[NATO Agency]
AACA[<u>Available User Types</u><br>User]
AA-->|Choose NATO Organisation|AAC
AAC-->|Choose Group|AACA


AB[National]
ABA{National HoD for<br>Group Exists?}
ABB[<u>Available User Types</u><br>Head of Delegation<br>User]
ABC[<u>Available User Types</u><br>Head of Delegation]
A-->|Choose Working Entity|AB
AB-->|Choose Group|ABA
ABA-->|Yes|ABB
ABA-->|No|ABC


AC[Industry]
ACA[<u>Available User Types</u><br>User]
A-->|Choose Working Entity|AC
AC-->|Choose Group|ACA
```

### 2.2 Existing User Add Group

These tests ensure that a logged in user can add additional groups to their credentials.

#### 2.2.1 Add Group as Support Staff Group Manager joining as Group Manager

This test ensures existing support staff managers of the system can add an additional group to their account with a user type of group manager.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.1 must be completed.
> - A new support staff must be created (see test 1.11.2) (note the created `Support Staff` for `Group 2`).
> - A new group must be created using the support staff created above (see test 1.12.2) (note the created `Group Name` for `Group 2`).
> - A new `Group Manager` access request must be made and activated to the support staff group created above (see test 2.1.1). Note the details of the created user as `User 6`.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 1`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 2` should be listed. |
3 | Click the `Request Access` button next to `Group 2`. | The Request Access screen is shown. |
4 | Click `Send Request`. | All fields show an error stating they are required. |
5 | Set `User Type` to `Group Manager`. Set `Reason for Request` to Test 2.1.8. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Manager Activation`. An email is received by `User 6`. |
6 | Log out of the system (see test 1.1.2). | Log in page is shown. |
7 | Open the email sent to `User 6` at the end of step 5. Open the notification link in the email. | System shows the log in page. |
8 | Log in using the username and password for `User 6`. | System shows the Pending user's page. The request made in step 5 is shown. |
9 | At the bottom of the request made in step 5 are controls for activating the request. Set `Actual User Type` to `Group Manager`. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 1`. |
10 | Log out of the system (see test 1.1.2). | Log in page is shown. |
11 | Click the link in the notification email sent to `User 1`. | The log in page is shown. |
12 | Log in using the credentials for `User 1`. | The home page for `Group 2` is shown. |
13 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 2` appears in the list of `Authorised Groups`. |
14 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.2 Add Group as Support Staff Group Manager joining as User

This test ensures existing support staff managers of the system can add an additional group to their account with a user type of user.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.8 must be completed.
> - A new support staff must be created (see test 1.11.2) (note the created `Support Staff` for `Group 3`).
> - A new group must be created using the support staff created above (see test 1.12.2) (note the created `Group Name` for `Group 3`).
> - A new `Group Manager` access request must be made and activated to the support staff group created above (see test 2.1.1). Note the details of the created user as `User 7`.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 6`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 3` should be listed. |
3 | Click the `Request Access` button next to `Group 3`. | The Request Access screen is shown. |
4 | Set `User Type` to `User`. Set `Reason for Request` to Test 2.1.9. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Manager Activation`. An email is received by `User 7`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 7` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 7`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for activating the request. Set `Actual User Type` to `User`. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 6`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Click the link in the notification email sent to `User 6`. | The log in page is shown. |
11 | Log in using the credentials for `User 6`. | The home page for `Group 3` is shown. |
12 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 3` appears in the list of `Authorised Groups`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.3 Add Group as Support Staff User joining as Group Manager

This test ensures existing support staff users of the system can add an additional group to their account with a user type of group manager.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.8 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 3`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 2` should be listed. |
3 | Click the `Request Access` button next to `Group 2`. | The Request Access screen is shown. |
4 | Set `User Type` to `Group Manager`. Set `Reason for Request` to Test 2.1.10. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Manager Activation`. An email is received by `User 1` and `User 6`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 1` or `User 6` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 1` or `User 6`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for activating the request. Set `Actual User Type` to `Group Manager`. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 3`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Click the link in the notification email sent to `User 3`. | The log in page is shown. |
11 | Log in using the credentials for `User 3`. | The home page for `Group 2` is shown. |
12 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 2` appears in the list of `Authorised Groups`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.4 Add Group as Support Staff User joining as User

This test ensures existing support staff users of the system can add an additional group to their account with a user type of User.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.9 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 2`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 3` should be listed. |
3 | Click the `Request Access` button next to `Group 3`. | The Request Access screen is shown. |
4 | Set `User Type` to `User`. Set `Reason for Request` to Test 2.1.11. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Manager Activation`. An email is received by `User 7`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 7` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 7`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for activating the request. Set `Actual User Type` to `User`. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 2`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Click the link in the notification email sent to `User 2`. | The log in page is shown. |
11 | Log in using the credentials for `User 2`. | The home page for `Group 3` is shown. |
12 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 3` appears in the list of `Authorised Groups`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.5 Add Group as a NATO (non-NHQC3S) User

This test ensures existing NATO users of the system can add an additional group to their account.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.8 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 3`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 2` should be listed. |
3 | Click the `Request Access` button next to `Group 2`. | The Request Access screen is shown. |
4 | Set `User Type` to `User`. Set `Reason for Request` to Test 2.1.12. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Manager Activation`. An email is received by `User 1`, `User 2` and `User 6`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 1`, `User 2` or `User 6` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 1`, `User 2` or `User 6`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for activating the request. Set `Actual User Type` to `User`. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 3`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Click the link in the notification email sent to `User 3`. | The log in page is shown. |
11 | Log in using the credentials for `User 3`. | The home page for `Group 2` is shown. |
12 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 2` appears in the list of `Authorised Groups`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.6 Add Group as Head of Delegation joining as a Head of Delegation

This test ensures existing Head of Delegation users of the system can add an additional group to their account with a user type of Head of Delegation.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.8 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 4`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 2` should be listed. |
3 | Click the `Request Access` button next to `Group 2`. | The Request Access screen is shown. |
4 | Set `User Type` to `Head of Delegation`. Set `Reason for Request` to Test 2.1.13. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Manager Activation`. An email is received by `User 1`, `User 2` and `User 6`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 1`, `User 2` or `User 6` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 1`, `User 2` or `User 6`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for activating the request. Set `Actual User Type` to `Head of Delegation`. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 4`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Click the link in the notification email sent to `User 4`. | The log in page is shown. |
11 | Log in using the credentials for `User 4`. | The home page for `Group 2` is shown. |
12 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 2` appears in the list of `Authorised Groups`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.7 Add Group as User joining as a Head of Delegation

This test ensures existing User of the system can add an additional group to their account with a user type of Head of Delegation.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.9 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 5`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 3` should be listed. |
3 | Click the `Request Access` button next to `Group 3`. | The Request Access screen is shown. |
4 | Set `User Type` to `Head of Delegation`. Set `Reason for Request` to Test 2.1.14. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Manager Activation`. An email is received by `User 7`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 7` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 7`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for activating the request. Set `Actual User Type` to `Head of Delegation`. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 5`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Click the link in the notification email sent to `User 5`. | The log in page is shown. |
11 | Log in using the credentials for `User 5`. | The home page for `Group 3` is shown. |
12 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 3` appears in the list of `Authorised Groups`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.8 Add Group as Head of Delegation joining as a User

This test ensures existing Head of Delegation users of the system can add an additional group to their account with a user type of User.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.14 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 4`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 3` should be listed. |
3 | Click the `Request Access` button next to `Group 3`. | The Request Access screen is shown. |
4 | Set `User Type` to `User`. Set `Reason for Request` to Test 2.1.15. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Head of Delegation Activation`. An email is received by `User 5`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 5` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 5`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for approving the request. Set `Actual User Type` to `User`. Click `Approve`. | Success message is shown. An email is received at the addresses for `User 7`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Open the email sent to `User 7` at the end of step 8. Open the notification link in the email. | System shows the log in page. |
11 | Log in using the username and password for `User 7`. | System shows the Pending user's page. The request approved in step 8 is shown. |
12 | At the bottom of the request approved in step 8 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 4`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |
14 | Click the link in the notification email sent to `User 4`. | The log in page is shown. |
15 | Log in using the credentials for `User 4`. | The home page for `Group 3` is shown. |
16 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 3` appears in the list of `Authorised Groups`. |
17 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.9 Add Group as User joining as a User

This test ensures existing User of the system can add an additional group to their account with a user type of User.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.15 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 5`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 2` should be listed. |
3 | Click the `Request Access` button next to `Group 2`. | The Request Access screen is shown. |
4 | Set `User Type` to `User`. Set `Reason for Request` to Test 2.1.16. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Head of Delegation Activation`. An email is received by `User 4`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 4` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 4`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for approving the request. Set `Actual User Type` to `User`. Click `Approve`. | Success message is shown. An email is received at the addresses for `User 1`, `User 2` and `User 6`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Open the email sent to `User 1`, `User 2` or `User 6` at the end of step 8. Open the notification link in the email. | System shows the log in page. |
11 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request approved in step 8 is shown. |
12 | At the bottom of the request approved in step 8 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 5`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |
14 | Click the link in the notification email sent to `User 5`. | The log in page is shown. |
15 | Log in using the credentials for `User 5`. | The home page for `Group 2` is shown. |
16 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 2` appears in the list of `Authorised Groups`. |
17 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.10 Add Group as Industry User

This test ensures that an Industry user can join other groups.

> Prerequisites:
> - User must be logged out of the system.
> - Test 2.1.14 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system using the credentials for `User 8`. | The home page is shown. |
2 | In the nav bar at the top of the screen click `My Groups` > `Add Group`. | The Add Group page is displayed. A list of groups with managers in them are shown. `Group 3` should be listed. |
3 | Click the `Request Access` button next to `Group 3`. | The Request Access screen is shown. |
4 | Set `User Type` to `User`. Set `Reason for Request` to Test 2.1.18. Click `Send Request`. | Add Group page is shown. The button next to the added group states `Awaiting Head of Delegation Activation`. An email is received by `User 5`. |
5 | Log out of the system (see test 1.1.2). | Log in page is shown. |
6 | Open the email sent to `User 5` at the end of step 4. Open the notification link in the email. | System shows the log in page. |
7 | Log in using the username and password for `User 5`. | System shows the Pending user's page. The request made in step 4 is shown. |
8 | At the bottom of the request made in step 4 are controls for approving the request. Set `Actual User Type` to `User`. Click `Approve`. | Success message is shown. An email is received at the addresses for `User 1`, `User 2` and `User 6`. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Open the email sent to `User 7` at the end of step 8. Open the notification link in the email. | System shows the log in page. |
11 | Log in using the username and password for the user the email was sent to. | System shows the Pending user's page. The request approved in step 8 is shown. |
12 | At the bottom of the request approved in step 8 are controls for activating the request. Click `Activate`. | Success message is shown. An email is received at the addresses for `User 8`. |
13 | Log out of the system (see test 1.1.2). | Log in page is shown. |
14 | Click the link in the notification email sent to `User 8`. | The log in page is shown. |
15 | Log in using the credentials for `User 8`. | The home page for `Group 3` is shown. |
16 | Click the username in the top-right corner of the screen. Click `My Account`. | The user's details are displayed. `Group 3` appears in the list of `Authorised Groups`. |
17 | Log out of the system (see test 1.1.2). | Log in page is shown. |

#### 2.2.11 Rejecting Request

This test ensures that an access request can be rejected.

> Prerequisites: User must be logged out of the system.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click the `Request Access` button. | The Request Access form should be displayed. |
2 | Enter the following values:<br>- Working Entity: National<br>- Mil / Civ: (Your military / civilian status)<br>- Title or Rank: (Your title / rank)<br>- Military Service: (Your military service (if required))<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- Organisation / Company: (Any value)<br>- Group: (Name for `Group 1`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.18<br>- Email: (A unique address for this test run, e.g. [surname].[date]@rejecting.example)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by `User 4`. |
3 | Click `Close`. | System redirects to the log in page. |
4 | Open the email sent to the head of delegation account at the end of step 2. Open the notification link in the email. | System shows the log in page. |
5 | Log in using the email and password for `User 4`. | System shows the Pending user's page. The request made in step 2 is shown. |
6 | At the bottom of the request made in step 2 are controls for approving the request. Click `Reject`. | Reject page is shown. |
7 | Click `Reject`. | Error message is shown stating a reason is required. |
8 | Enter any value into the rejection reason field. Click `Reject`. | Pending page is displayed. A message is shown stating the account has been rejected. An email is received by the rejected account. |

#### 2.2.12 Industry User request without Head of Delegation

This test ensures that group managers are notified if an industry user requests access and there are no head of delegations to approve the request.

> Prerequisites:
> - User must be logged out of the system.
> - A new support staff must be created (see test 1.11.2) (note the created `Support Staff` for `Group 4`).
> - A new group must be created using the support staff created above (see test 1.12.2) (note the created `Group Name` for `Group 4`).
> - A support staff manager has joined `Group 4` (see test 2.1.1, note the joined user as `User 9`).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click the `Request Access` button. | The Request Access form should be displayed. |
2 | Enter the following values:<br>- Working Entity: Industry<br>Title: (Your title)<br>- Last Name: (Your last name)<br>- First Name: (Your first name)<br>- Nationality: (Your nationality)<br>- Organisation / Company: (Any value)<br>- Group: (Name for `Group 4`)<br>- User Type: User<br>- Position / Job Title: (Your position / job title)<br>- Reason for Request: Test 2.1.19<br>- Email: (A unique address for this test run, e.g. [surname].[date]@rejecting.example)<br>- Additional Email: (Your email address)<br>- Phone: (Your phone number)<br>- Address fields: (Your address)<br>Click `Send Request`. | A message is displayed stating the request has been received. An email is received by `User 9` stating that there is no Head of Delegation to approve the request. |

#### 2.2.13 National Head of Delegation Approval Updates Existing Requests

This test ensures that when a National Head of Delegation is approved, any existing Head of Delegation requests for the same Nationality are updated to require approval by the newly activated account.

> Prerequisites:
> - User must be logged out of the system.
> - Tests 2.1.4, 2.1.5 and 2.1.19 must be completed.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as `User 4`. Use `Add Group` to create a Head of Delegation request to `Group 4` (see test 2.1.14 steps 2 - 4). | A Head of Delegation request to `Group 4` is created. `User 9` recieves an email notifying of the pending request. |
2 | Log in to the system as `User 5`. Use `Add Group` to create a Head of Delegation request to `Group 4` (see test 2.1.14 steps 2 - 4). | A Head of Delegation request to `Group 4` is created. `User 9` recieves an email notifying of the pending request. |
3 | Log in to the system as `User 9`. Click `My Groups` followed by the name of `Group 4`. Within the side bar click `Pending Access Requests`. | A list of pending access requests are shown. The requests from step 1 and 2 are both shown. |
4 | Activate the request created in step 1 for `User 4`. | Request is successfully activated and the request for `User 5` is no longer shown. `User 4` recieves 2 emails, one stating that they have been added to the group, and one stating that `User 5` has created an access request. |

### 2.3 Current User Management

These tests ensure that a logged in user can manage their account.

#### 2.3.1 My Account View

This test ensures that a user can navigate to the view with their account details.

> Prerequisites: User must be logged in to the system (using any account; see test 1.1.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click the username shown in the top-right corner of the screen. Click `My Account`. | User Details page is displayed. The information displayed matches the details of the logged in user. |

#### 2.3.2 Update User Details

This test ensures that a user can update their own details.

> Prerequisites:
> - User must be logged in to the system (using any account; see test 1.1.1).
> - User has navigated to the `My Account` view (see test 2.2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click `Edit`. | Update page is displayed. |
2 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |
3 | Click `Cancel`. | My Account page is displayed. |
4 | Navigate back to the Update page (see step 1). Change some of the form fields to a different, valid value (e.g. change the address fields to a different address). Click `Save Changes`. | User Information is shown with updated details. A Changes Saved message is shown. |

##### User Update Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Working Entity | Required |
Mil / Civ | Required if `Working Entity` is not set to `Industry` |
Rank | Required if `Mil / Civ` is set to `Military` |
Military Service | Required if `Mil / Civ` is set to `Military` |
Title | Required if `Working Entity` is set to `Industry` or if `Mil / Civ` is set to `Civilian` |
Last Name | Required |
&nbsp; | Maximum length: 50 characters |
First Name | Required |
&nbsp; | Maximum length: 50 characters |
Nationality | Disabled (cannot be changed) |
Organisation / Company | Required if `Working Entity` is not set to `NATO` |
&nbsp; | Maximum length: 50 characters |
Position / Job Title | Required |
&nbsp; | Maximum length: 50 characters |
Email | Disabled (cannot be changed) |
Additional Email | Optional |
&nbsp; | Must be a valid email address |
&nbsp; | Maximum length: 255 characters |
NATO / National Communications Network | Optional |
&nbsp; | Can only contain letters, numbers, hyphens and spaces |
&nbsp; | Maximum length: 20 characters |
Phone | Required |
&nbsp; | Can only contain numbers |
&nbsp; | Maximum length: 20 characters |
Fax | Optional |
&nbsp; | Can only contain numbers |
&nbsp; | Maximum length: 20 characters |
Address Line 1<br>Address Line 2<br>Address Line 3 | At least one is required (Only validates if the rest of form is valid and the `Send Request` button is clicked) |
&nbsp; | Maximum length: 200 characters |
City | Required |
&nbsp; | Maximum length: 200 characters |
State | Optional |
&nbsp; | Maximum length: 200 characters |
ZIP Code | Required |
&nbsp; | Maximum length: 200 characters |
Country | Required |

#### 2.3.3 Change Password

This test ensures that a user can change their own password.

> Prerequisites: User must be logged in to the system (using any account; see test 1.1.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click the username shown in the top-right corner of the screen. Click `Change Password`. | Change Password page is displayed. |
2 | Click `Change Password`. | All fields show an error stating they are required. |
3 | Enter an incorrect password in the `Current Password` field. Enter a valid password in the `New Password` field. Enter the same password in the `Confirm New Password` field. Click `Change Password`. | Error message is shown stating Unable to change password. |
4 | Enter the correct password in the `Current Password` field. Enter a valid password in the `New Password` field. Enter a different valid password in the `Confirm New Password` field. Click `Change Password`. | Error message is shown stating the new and confirm passwords do not match. |
5 | Enter the correct password in the `Current Password` field. Enter an invalid password in the `New Password` field (e.g. a single letter). Enter the same invalid password in the `Confirm New Password` field. Click `Change Password`. | Error message is shown stating the new password does not meet security requirements. |
6 | Enter the correct password in the `Current Password` field. Enter a valid password in the `New Password` field. Enter the same password in the `Confirm New Password` field. Click `Change Password`. | Message shows stating the password has been successfully changed. Make a note of the new password for the account. |
7 | Log out of the system (see test 1.1.2). Log in using the same username used in this test while using the old password (see test 1.1.1). | Message shows stating the user name or password is incorrect. |
8 | Log in to the system using the new password (see test 1.1.1). | Home page is shown. |

## 3 Meeting Management Module

### 3.1 Meeting Management

Meetings can be created and managed for a group, accessible via an interface to a user with the `Group Manager` role.

> Prerequisite: the user must have the `Meetings: Meeting Management` permission.

#### 3.1.1 Meetings - View

Ensure a user with the `Meetings: Meeting Management` permission can view the list of meetings that have been held, and are planned.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to `My Group` and select a group. On the left hand side navigation bar, click `Manage Meetings`. | The `Meetings` page is displayed, showing the current and previous meetings to be/have been held. This list may be empty if there are no previous meetings for the group. |
2 | On the `Meetings` page, observe that the table contains the following headings: `Number`, `Start Date`, `End Date`, `Host`, `Location` and `Meeting Status`. Also observe that each column in the table is sortable. | The stated table headings are present within the table and each column is sortable. |
3 | On the `Meetings` page, click the `New…` link. | The `New Meeting` page is shown, with a form for creating a new Meeting. |
4 | On the `New Meeting` page, ensure that the following form elements are present: `Number`, `Start Date`, `End Date`, `Host`, `Location` and `Releasability`. | The form contains the stated elements with the stated elements being pre-populated with the correct values. |
5 | Click on the `Start Date` field. | A date picker is shown. |
6 | Click on the `End Date` field. | A date picker is shown. |
7 | Click on the `Host` drop down list. | The list is pre-populated with all of the Nations configured within the CMS, sorted alphabetically. |
8 | Click on the `Releasability` drop down list. | The list is pre-populated with all of the Releasabilities configured within the CMS. |

#### 3.1.2 Meetings - New

Ensure a user with the `Meetings: Meeting Management` permission can create a new meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `New Meeting` page. Remove data from all fields, and click the `Create` button. | Error message shown stating that the `Location`, `Host`, `Releasability`, `Number`, `Start Date` and `End Date` fields are required. |
2 | Select a `Start Date` to be later than the `End Date`. Also fill out the `Meeting Number`, `Host`, `Nation` and `Location` fields. | An error message is shown stating that the meeting cannot be started before it is ended. |
3 | Refresh the page. Enter the `Start Date` value to be the current date, and the `End Date` value to be a week from the current date. Select a `Host`, enter a `Location` and select a `Releasability`. Click the `Create` button. | The `Meetings` page is shown, with the newly created meeting being present within the list shown. The `Status` of the meeting should be set to `Planned` if a previous meeting existed, or `Open` if the new meeting was the first meeting for a Group. |

#### 3.1.3 Meetings - Edit

Ensure a user with the `Meetings: Meeting Management` permission can edit the details of a meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Meetings` page. Click on the `Number` link for the meeting created in [test 3.1.2](#312-meetings-new). | The Update Meeting form is shown. |
2 | Change the `Start Date` field to be greater than the `End Date` field. Click the `Update` button. | An error message is shown stating that the `Start Date` cannot be set to after the `End Date`. |
3 | Remove the value from the `Number` field and click the `Update` button. | An error message is shown stating that the `Number` field is required. |
4 | Remove the value from the `Location` field and click the `Update` button. | An error message is shown stating that the `Number` field is required. |
5 | Select a blank `Releasability` value and click the `Update` button. | An error message is shown stating that the `Releasability` field is required. |
6 | Select a blank `Host` value and click the `Update` button. | An error message is shown stating that the `Host` field is required. |
7 | Change the `Number` value to a different number and click the `Update` button. | The `Meetings` page is shown. The `Number` value has been updated for the meeting. |
8 | Change the `Host` value to a different host and click the `Update` button. | The `Meetings` page is shown. The `Host` value has been updated for the meeting. |
9 | Change the `Location` value to a different value and click the `Update` button. | The `Meetings` page is shown. The `Location` value has been updated for the meeting. |
10 | Change the `Releasability` value to a different value and click the `Update` button. | The `Meetings` page is shown. The `Releasability` value has been updated for the meeting. |
11 | Change the `Start Date` value to be two days before the current date. Click the `Update` button. | The `Meetings` page is shown. The `Start Date` value has been updated for the meeting. |
12 | Change the `End Date` value to be two weeks after the current date. Click the `Update` button. | The `Meetings` page is shown. The `End Date` value has been updated for the meeting. |

#### 3.1.4 Meetings - Start

Ensure a user with the `Meetings: Meeting Management` permission can start a meeting that is planned.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

**Note:** If a meeting is currently taking place, then a new meeting cannot be started.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | On the `Meetings` page, click on the `Number` of the meeting created in test [test 3.1.2](#312-meetings-new). | The details of the meeting are shown within the `Update Meeting` page. |
2 | Click on the `Open Meeting` button to open a meeting. | The fields for starting a Voting Period are shown. |
3 | Examine the `Period Start` field. | The value is the same as the current date, as that is when the Voting Period starts. |
4 | Examine the `Period End` field. | The value is two Friday dates from the `Start Date` value provided in test [test 3.1.2](#312-meetings-new). |
5 | Examine the `Document Voting Association End` field. | The value is two Friday dates from the `Period End` value. |
6 | Change the `Document Voting Association End` to be before the `Period End` value. | An error message is shown stating that the value cannot be before the `Period End` value. |
7 | Change the `Voting Period` to be before the `Period Start` field. | An error message is shown stating that the `Period End` cannot be before the `Period Start`.
8 | Select a valid `Period End` and `Document Voting Association End`, and click the `Create` button. | The `Meetings` page is shown, and the meeting that has been updated has a status of `Open`.

### 3.2 Meeting Agenda Management

Once a meeting has been created and is under way, a user for the meeting may edit the items to be discussed within the agenda for the meeting.

The agenda can be modified via an interface accessible to users with the `Meetings: Meeting Management` permission.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

#### 3.2.1 Meeting Agenda - Manage Meeting

Ensure that a user can view the `Manage Meeting` page.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Meetings` page for the group that was used in Module `3.2`. Click on the `View Meeting Reports` link for the meeting that was created. | The `Manage Meeting` view is shown. |

#### 3.2.2 Meeting Agenda - Manage Agenda

Ensure that a user can view the `Manage Agenda` page.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Meeting` page, click on the `Meeting Agenda` button. | The `Manage Agenda` page is shown. |

#### 3.2.3 Meeting Agenda - Add Section

Ensure that a user can add a Section to Agenda for a meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Meeting` page, click on the `Add` button within the `Sections` panel. | The `Section Title` and `Position In Agenda` fields are shown within the panel. |
2 | Click the red cross in the corner of the panel. | The fields are removed from the panel. |
3 | Click on the 'Add' button within the 'Sections' panel. click the `Save` button. | An error message is shown stating that the `Section Title` field cannot be blank. |
4 | Add a `Section Title` value, such as `Introduction`, and click the `Save` button. | The panel is hidden, and the header is displayed in the right hand of the screen, with the number `1.` associated with it. |
5 | Examine the drop down list included within the `Sections` panel. | The `Section Title` entered in step 4 is shown within the drop down list. |
6 | Create another Section, changing the `Position In Agenda` value to be `1`. | The new Section is positioned above the previously created Section. |

#### 3.2.4 Meeting Agenda - Edit Section

Ensure that a user can edit a Section that has already been added to the Agenda.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Select an added Section via the drop down list within the `Sections` panel. Click the `Edit` button. | The values for the Section are shown, with the header `Edit (Section Name)` shown. |
2 | Change the `Position in Agenda` value to be a different value. Click the `Update` button. | The Section will be inserted in the order provided in the `Position in Agenda` field. The other section(s) will be moved below. |
3 | Remove the `Section Title` field value. Click the `Update` button. | An error message is shown stating that the `Section Title` cannot be blank. |
4 | Change the `Section Title` to be a valid value, and click the `Update` button. | The Section shown within the right panel is updated. |

#### 3.2.5 Meeting Agenda - Delete Section

Ensure that a user can delete a Section that has been added to the Agenda.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Select an added Section via the drop down list within the `Sections` panel. Click on the `Edit` button. | The values for the Section are shown underneath the `Edit Introduction` header. |
2 | Click the `Delete` button. | A modal is shown confirming whether to delete the Section. |
3 | Click the `Cancel` button. | The modal is hidden. |
4 | Click the `Delete` button once more, and click the `Delete` button within the confirmation modal. | The Section is removed from the right hand panel. |
5 | Examine the drop-down list within the `Sections` panel. | The value deleted in step 4 is not included within the drop-down list. |

#### 3.2.6 Meeting Agenda - Add Agenda Item

Ensure that a user can add an Agenda Item to an Agenda.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, select a section within the `Sections` panel. Click the `Add` button within the `Agenda Item` panel. | Fields for adding a new Agenda Item are shown, under the header `Add New Agenda Item`. |
2 | Click the red cross in the corner of the `Add New Agenda Item` panel. | New Agenda Item fields are removed from the panel. |
3 | Click the `Add` button within the `Agenda Item` panel. Click the `Save` button. | An error message is shown stating that the `Agenda Title` field cannot be blank. |
4 | Enter the `Agenda Title` value of `Apologies on Behalf`. Click the `Save` button. | The Agenda Item is added to the preview panel on the right of the screen. |
5 | Create an additional Agenda Item with the `Position in Agenda` value of `1`. | The Agenda Item is placed above the Agenda Item created in step 4. |

#### 3.2.7 Meeting Agenda - Edit Agenda Item

Ensure that a user can edit an Agenda Item that has already been created.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, select an Agenda Item within a Section. Click the `Edit` button. | The values for the Agenda Item are shown within the panel. |
2 | Change the `Agenda Title` value, and click the `Update` button within the `Agenda Item` panel. | The values are hidden, and the name of the Agenda Item is shown within the drop down list, and in the preview screen on the right of the screen. |
3 | Change the `Position in Agenda` value to be later or before another Agenda Item. Click the `Update` button. | The Agenda Item is moved to the order specified. |

#### 3.2.8 Meeting Agenda - Delete Agenda Item

Ensure that a user can delete an Agenda Item that has already been created.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, select an Agenda Item within a Section. Click the `Edit` button. | The values for the Agenda Item are shown within the panel. |
2 | Click the `Delete` button within the panel. | A confirmation modal is shown asking to confirm the deletion operation. |
3 | Click the `Cancel` button within the modal. | The modal is hidden from the page. |
4 | Click the `Delete` button within the panel, and the `Delete` button within the confirmation modal. | The Agenda Item is removed from the drop-down list within the `Agenda Item` panel, and from the preview area on the right of the screen. |

#### 3.2.9 Meeting Agenda - Add Reference

Ensure that a user can add a Reference to an Agenda.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, select an Agenda Item within a Section. | The `References` panel is shown. |
2 | Examine the `Filter By Group` field. | The drop down list is populated with all groups within the CMS. |
3 | Examine the `Filter By Type` field. | The different types of documents are displayed within the drop down list. |
4 | Examine the `Document` field. | The documents within the `Group` and `Type` selected are displayed within the drop down list. |
5 | Select a `Group` that has documents associated to it (The `TDL CAT` group is an example of this.). Select a type of document, such as the `Working Paper` type. Select a `Document`, provide an `Order` of `1`, and click the `Add` button. | The Reference is added to a list of References below the panel, and also to the panel on the right side of the screen. |
6 | Create a new Reference, providing an Order of `1`. | The new Reference is added, placed above the Reference created in step 5. |

#### 3.2.10 Meeting Agenda - Delete Reference

Ensure that a user can delete a Reference that has already been created.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, select an Agenda Item within a Section that contains references. | The `References` panel is shown. |
2 | Click on the `Delete` button for one of the references shown. | A modal is shown asking for confirmation of the delete action. |
3 | Click on the `Cancel` button within the `Confirm Removal` modal. | The modal is hidden. |
4 | Click on the `Delete` button for one of the references shown, and click the `Delete` button within the `Confirm Removal` modal. | The Reference is removed from the list below the `References` panel, and is also removed from the preview panel on the right of the page. |

#### 3.2.11 Meeting Agenda - Add Action

Ensure that a user can add an Action to an Agenda.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, select an Agenda Item within a Section. | The `Actions` panel is shown. |
2 | Click the `Add` button within the `Actions` panel. An error message is shown stating that the `Title` field cannot be blank. |
3 | Enter a `Title` value, and click the `Add` button. | The Action is added to the list of actions within the `Actions` panel, and is also added to the preview area to the right of the page. |
4 | Create another Action, with a Position of `1`. | The Action is created, but is placed above the Action created in step 3. |

#### 3.2.12 Meeting Agenda - Edit Action

Ensure that a user can edit an Action already created for an Agenda.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, select an Agenda Item within a Section, that contains Actions. | The `Actions` panel is shown. |
2 | For one of the Actions, click the `Edit`. | A modal is shown containing the values for the Action. |
3 | Change the value of the `Description` field, and click the `Close` button. | The modal is hidden, and the Action has not been modified. |
4 | Click the `Edit` button, and remove the `Description` field value. Click the `Update` button. | An error message is shown within the modal stating that the `Description` field cannot be blank. |
5 | Change the `Position` button to be less or more than an Action that already exists for the Agenda Item. Click the `Update` button. | The Action is re-ordered within the list in the `Actions` panel. Also, the Action is reordered in the preview panel on the right of the page. |
6 | Click the `Edit` button, and change the `Title` value for the Action. Click the `Update` button. | The Action's `Title` is updated within the list in the `Actions` panel. Also, the Action's `Title` within the preview panel on the right of the page is also updated. |

#### 3.2.13 Meeting Agenda - Delete Action

Ensure that a user can delete an Action already created for an Agenda.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, select an Agenda item within a Section, that contains Actions. | The `Actions` panel is shown. |
2 | Click on the `Delete` button for one of the Actions. | A modal is shown asking for confirmation of the delete action. |
3 | Click on the `Cancel` button within the `Confirm Removal` modal. | The modal is hidden. |
4 | Click on the `Delete` button for one of the references shown, and click the `Delete` button within the `Confirm Removal` modal. | the Action is removed from the list below the `Actions` panel, and is also removed from the preview panel on the right of the page. |

#### 3.2.14 Meeting Agenda - View Agenda

Ensure that a user can view an Agenda, containing all of the elements that have been added to it.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, click on the `View Agenda` button. | A new window is opened, containing a plain text representation of the Agenda within the page. |
2 | Return to the `Manage Meeting` page, and click on the `Meeting Agenda` button underneath the `View Meeting Reports` header. | The same page is shown as in step 2. |

#### 3.2.15 Meeting Agenda - Download Word Document

Ensure that a user can download a copy of the Agenda in a Word document.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, click on the `Download Agenda Document` button. | A word document is downloaded. |
2 | Examine the Word document downloaded in step 1. | The Word Document contains the same headers as defined in the Agenda configuration. |
3 | Navigate to the `View Agenda` page, by clicking on the `View Agenda` button within the `Manage Agenda For Meeting` page. | The Agenda is shown in plain text. |
4 | Click on the `Download As Word Document` button. | A word document is downloaded. |
5 | Examine the Word document downloaded in step 4. | The Word document contains the same headers as defined in the `View Agenda` page. |

#### 3.2.16 Meeting Agenda - Agree Agenda

Ensure that a user can agree the Agenda and use it as a template for the Record of Meeting.

**Note: It is only possible to agree the Agenda if the meeting start-end date contains the current date. If this is not the case, modify the meeting start-end dates.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Manage Agenda for Meeting` page, click on the `Agree Agenda` button. | A modal is shown confirming whether the agenda should be agreed. |
2 | Click the `Close` button. | The modal is hidden, and the agenda is not agreed. |
3 | Click the `Agree Agenda` button, and the `Confirm` button within the modal. | The `Record of Meeting` page is shown, and the agenda is agreed. |

### 3.3 Record of Meeting Management

A Record of Meeting is a processing of logging the interactions in a meeting, including comments on items raised in the Agenda, and raising Action Items.

In order for a Record of Meeting to be under-way, the Agenda for the meeting must be agreed by users with the `Meetings: Meeting Management` permission.

The Record of Meeting can be modified via an interface accessible to users with the `Meetings: Meeting Management` permission.

> Prerequisite: User must have the `Meetings: Meeting Management` permission. User must be member of the group that the meeting is being held for.

#### 3.3.1 Record of Meeting - View

Ensure that a user can view the Record of Meeting page.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Manage Meetings` page. | If the Agenda has been agreed, a button will be shown labelled `Record of Meeting`. |
2 | Click on the `Record of Meeting` button. | The `Record of Meeting` page is shown, which details the Agenda that has been agreed. |

#### 3.3.2 Record of Meeting - Add Section Comments

Ensure a user can add Section comments.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Record of Meeting` page. Under the `Sections` panel, click on the `Insert Meeting Comments` button. | A modal is shown for inserting comments into the Section. |
2 | Enter text into the field, and click the `Close` button. | The modal is hidden, and no comment is added to the Section. |
3 | Click the `Insert Meeting Comments` button, and enter text into the field. Click the `Save` button. | The modal is hidden, and the comment is added underneath the relevant Section within the preview panel on the right of the screen. |
4 | Add another comment, placing it on a new line within the comment field. | The comment is added to the relevant Section within the preview window, with a number indicating which comment is which. |

#### 3.3.3 Record of Meeting - Add Agenda Item Comments

Ensure a user can add Agenda Item comments.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Record of Meeting` page. Under the `Agenda Items` panel, click on the `Insert Meeting Comments` button. | A modal is shown for inserting comments into the Agenda Item. |
2 | Enter text into the field, and click the `Close` button. | The modal is hidden, and no comment is added to the Agenda Item. |
3 | Click the `Insert Meeting Comments` button, and enter text into the field. Click the `Save` button. | The modal is hidden, and the comment is added underneath the relevant Agenda Item within the preview panel on the right of the screen. |
4 | Add another comment, placing it on a new line within the comment field. | The comment is added to the relevant Agenda Item within the preview window, with a number indicating which comment is which. |

#### 3.3.4 Record of Meeting - Add Action Comments

Ensure a user can add Action comments.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Record of Meeting` page. Under the `Actions` panel, click on the `Insert Meeting Comments` button. | A modal is shown for inserting comments into the Action. |
2 | Enter text into the field, and click the `Close` button. | The modal is hidden, and no comment is added to the Action. |
3 | Click the `Insert Meeting Comments` button, and enter text into the field. Click the `Save` button. | The modal is hidden, and the comment is added underneath the relevant Action within the preview panel on the right of the screen. |
4 | Add another comment, placing it on a new line within the comment field. | The comment is added to the relevant Action within the preview window, with a number indicating which comment is which. |

#### 3.3.5 Record of Meeting - Add Section

Ensure that a user can add a Section to a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, click on the `Add` button within the `Sections` panel. | The `Section Title` and `Position In Report` fields are shown within the panel. |
2 | Click the red cross in the corner of the panel. | The fields are removed from the panel. |
3 | Click on the 'Add' button within the 'Sections' panel. click the `Save` button. | An error message is shown stating that the `Section Title` field cannot be blank. |
4 | Add a `Section Title` value, such as `Introduction`, and click the `Save` button. | The panel is hidden, and the header is displayed in the right hand of the screen, with the number `1.` associated with it. |
5 | Examine the drop down list included within the `Sections` panel. | The `Section Title` entered in step 4 is shown within the drop down list. |
6 | Create another Section, changing the `Position In Report` value to be `1`. | The new Section is positioned above the previously created Section. |

#### 3.3.6 Record of Meeting - Edit Section

Ensure that a user can edit a Section that has already been added to the Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Select an added Section via the drop down list within the `Sections` panel. Click the `Edit` button. | The values for the Section are shown, with the header `Edit (Section Name)` shown. |
2 | Change the `Position in Report` value to be a different value. Click the `Update` button. | The Section will be inserted in the order provided in the `Position in Report` field. The other section(s) will be moved below. |
3 | Remove the `Section Title` field value. Click the `Update` button. | An error message is shown stating that the `Section Title` cannot be blank. |
4 | Change the `Section Title` to be a valid value, and click the `Update` button. | The Section shown within the right panel is updated. |

#### 3.3.7 Record of Meeting - Add Agenda Item

Ensure that a user can add an Agenda Item to a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, select a section within the `Sections` panel. Click the `Add` button within the `Agenda Item` panel. | Fields for adding a new Agenda Item are shown, under the header `Add New Agenda Item`. |
2 | Click the red cross in the corner of the `Add New Agenda Item` panel. | New Agenda Item fields are removed from the panel. |
3 | Click the `Add` button within the `Agenda Item` panel. Click the `Save` button. | An error message is shown stating that the `Agenda Item` field cannot be blank. |
4 | Enter the `Agenda Item` value of `Discussion on Item`. Click the `Save` button. | The Agenda Item is added to the preview panel on the right of the screen. |
5 | Create an additional Agenda Item with the `Position in Agenda` value of `1`. | The Agenda Item is placed above the Agenda Item created in step 4. |

#### 3.3.8 Record of Meeting - Edit Agenda Item

Ensure that a user can edit an Agenda Item that has already been created for a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, select an Agenda Item within a Section. Click the `Edit` button. | The values for the Agenda Item are shown within the panel. |
2 | Change the `Agenda Title` value, and click the `Update` button within the `Agenda Item` panel. | The values are hidden, and the name of the Agenda Item is shown within the drop down list, and in the preview screen on the right of the screen. |
3 | Change the `Position within Section` value to be later or before another Agenda Item. Click the `Update` button. | The Agenda Item is moved to the order specified. |

#### 3.3.9 Record of Meeting - Add Action

Ensure that a user can add an Action to Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, select an Agenda Item within a Section. | The `Actions` panel is shown. |
2 | Click the `Add` button within the `Actions` panel. An error message is shown stating that the `Title` field cannot be blank. |
3 | Enter a `Title` value, and click the `Add` button. | The Action is added to the list of actions within the `Actions` panel, and is also added to the preview area to the right of the page. |
4 | Create another Action, with a Position of `1`. | The Action is created, but is placed above the Action created in step 3. |

#### 3.3.10 Record of Meeting - Edit Action

Ensure that a user can edit an Action already created for a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, select an Agenda Item within a Section, that contains Actions. | The `Actions` panel is shown. |
2 | For one of the Actions, click the `Edit`. | A modal is shown containing the values for the Action. |
3 | Change the value of the `Description` field, and click the `Close` button. | The modal is hidden, and the Action has not been modified. |
4 | Click the `Edit` button, and remove the `Description` field value. Click the `Update` button. | An error message is shown within the modal stating that the `Description` field cannot be blank. |
5 | Change the `Position` button to be less or more than an Action that already exists for the Agenda Item. Click the `Update` button. | The Action is re-ordered within the list in the `Actions` panel. Also, the Action is reordered in the preview panel on the right of the page. |
6 | Click the `Edit` button, and change the `Title` value for the Action. Click the `Update` button. | The Action's `Title` is updated within the list in the `Actions` panel. Also, the Action's `Title` within the preview panel on the right of the page is also updated. |

#### 3.3.11 Record of Meeting - Add Reference

Ensure that a user can add a Reference to a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, select an Agenda Item within a Section. | The `References` panel is shown. |
2 | Examine the `Filter By Group` field. | The drop down list is populated with all groups within the CMS. |
3 | Examine the `Filter By Type` field. | The different types of documents are displayed within the drop down list. |
4 | Examine the `Document` field. | The documents within the `Group` and `Type` selected are displayed within the drop down list. |
5 | Select a `Group` that has documents associated to it (The `TDL CAT` group is an example of this.). Select a type of document, such as the `Working Paper` type. Select a `Document`, provide an `Order` of `1`, and click the `Add` button. | The Reference is added to a list of References below the panel, and also to the panel on the right side of the screen. |
6 | Create a new Reference, providing an Order of `1`. | The new Reference is added, placed above the Reference created in step 5. |

#### 3.3.12 Record of Meeting - Edit Reference

Ensure that a user can add a Reference to a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, select an Agenda Item within a Section. | The `References` panel is shown. |
2 | Examine the `Filter By Group` field. | The drop down list is populated with all groups within the CMS. |
3 | Examine the `Filter By Type` field. | The different types of documents are displayed within the drop down list. |
4 | Examine the `Document` field. | The documents within the `Group` and `Type` selected are displayed within the drop down list. |
5 | Select a `Group` that has documents associated to it (The `TDL CAT` group is an example of this.). Select a type of document, such as the `Working Paper` type. Select a `Document`, provide an `Order` of `1`, and click the `Add` button. | The Reference is added to a list of References below the panel, and also to the panel on the right side of the screen. |
6 | Create a new Reference, providing an Order of `1`. | The new Reference is added, placed above the Reference created in step 5. |

#### 3.3.13 Record of Meeting - Add Reference Comments

Ensure that a user can add Comments to a Reference that has been added to a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, select an Agenda Item within a Section that has References. | A list of References is shown within the `References` panel. |
2 | Click on the `Insert Meeting Comments` button. | A modal is shown, providing a text box for inserting comments. |
3 | Enter text into the field, and click the `Close` button. | The modal is hidden, and no comment is added to the Action. |
4 | Click the `Insert Meeting Comments` button, and enter text into the field. Click the `Save` button. | The modal is hidden, and the comment is added underneath the relevant Reference within the preview panel on the right of the screen. |
5 | Add another comment, placing it on a new line within the comment field. | The comment is added to the relevant Reference within the preview window, with a number indicating which comment is which. |

#### 3.3.14 Record of Meeting - Add Action Item

Ensure that a user can add Action Items to a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, click on the `Add` button within the `Action Items` panel. | A modal is shown for adding a new Action Item. |
2 | Click the `Save` button. | Error message are shown stating that the `Action` and `Deadline` fields must have a value. |
3 | Examine the `Select From Actionees` field. | The values inside it are the abbreviations of all the countries. |
4 | Click on the `All nations and SC's` check-box. | The `Included Actionees` field is hidden, as all nations are now selected. |
5 | Deselect the `All nations and SC's` check-box selected in step 4. | The `Included Actionees` field is shown within the form. |
6 | Select a nation from the list of `Actionees`. Click on the `Include` button. | The Actionee is placed into the `Included Actionees` list box. |
7 | Select a nation from the list of `Actionees`. Click on the `Exempt` button. | The Actionee is placed into the `Exempt Actionees` list box. |
8 | Select a nation from the list of `Exempt Actionees`. Click on the arrow pointing to the left. | The Actionee is placed into the `Included Actionees` list box. |
9 | Select the nation moved in step 8 from the `Included Actionees` field. Click on the arrow pointing to the right. | The Actionee is placed into the `Exempt Actionees` list box. |
10 | Click on the `Toggle Lists` button. | The `Included Actionees` and `Exempt Actionees` values are swapped. |
11 | Enter text into the `Action` field, such as `Amend additions to Document`, and enter a deadline date. Select one Actionee and exempt one Actionee. Click the `Save` button. | The Action Item is added to the list of Action Items at the bottom of the `Action Items` panel, and added to the preview panel on the right of the screen. Within the preview screen, the action item is ` |
12 | Create an additional Action Item for editing purposes in future tests. | Action Item is added successfully. |

#### 3.3.15 Record of Meeting - Edit Action Item

Ensure that a user can edit an Action Item that has been added to a Record of Meeting.

> Prerequisites: The user must have the `Meetings: Meeting Management` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | From the `Record of Meeting` page, click on the `Edit` button for an existing Action Item. | The values for the Action Item are shown. |
2 | Remove the `Action` field value and click `Save`. | An error message is shown stating that the Action needs to be filled in. |
3 | Remove the `Deadline` field value and click `Save`. | An error message is shown stating that the Deadline needs to be filled in. |
4 | Add new `Deadline` and `Action` values and click the `Save` button. | The modal is hidden, and the Action Item is updated with the values. |

### 3.4 Action Item Status List

When Action Items are raised at a meeting, this is reflected within the `Action Item Status List` for the current meeting.

This page can be viewed by a user of any Role, as long as they are part of the group that the meeting is for.

However, only users with the `Meetings: Respond to Action Items` permission can respond to the Action Items.

Ensure that the Action Items raised at a Record of Meeting are indicated within the `Action Item Status List` page.

#### 3.4.1 Action Item Status List - View

Ensure that users can view the Action Items raised at a Record of Meeting.

> Prerequisites: User must be a member of the group the Record of Meeting was raised for

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user with the `Meeting: Meeting Management` permission, add an Action Item to a Record of Meeting. Add all of the nations as Actionees. Make sure the `Deadline` value is in the future. See test `3.3.14` for more information on adding Action Items. | The Action Item is created successfully.
2 | Navigate to the `Action Item Status List` page. | The `Action Item Status List` page is shown, stating the Action Items that have been raised at the meeting. No button is shown to respond to the Action Item. |
3 | Examine the `Actionees` column on the Action Item created in step 1. | The abbreviations of the Actionees are shown, the abbreviation for the user's Nationality is highlighted. |
4 | Return to the Record of Meeting and remove the current user's Nation from the list of `Actionees`. Return to the `Action Item Status List` page. | The Action Item modified is no longer shown within the list of Action Items, as the Nation is neither an Actionee or Exempt. |
5 | Return to the Record of Meeting and add the current user's Nation to the `Exempt Actionees` list. Return to the `Action Item Status` page. | The Action Item modified is shown within the list of Action Items, as the nation is exempt from responding, but can still view the Action Item. |

#### 3.4.2 Action Item Status List - Respond

Ensure that a user can respond to the Action Item raised at a Record of Meeting.

**Note:** Action Items can only be responded to if:

1. The user has the `Meetings: Respond to Action Items` permission.
1. The user is not associated with a Support Staff.
1. The nationality of the user is included within the list of Actionees.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user with the `Meeting: Meeting Management` permission, create an Action Item with a deadline in the future and including all nations as Actionees. | The Action Item is created successfully. |
2 | View the `Action Item Status List` page. | The `Action Item Status List` page is shown. The Action Item created in step 1 is included within the list of Action Items. |
3 | Examine the `Action` column for the Action Item created in step 1. | A button is shown labelled `Action`. |
4 | Click the `Action` button. | The `Respond to Action Item` page is shown. |
5 | Examine the `Group` field within the `Filter Documents By` panel. | The drop down list is populated with the groups within the CMS. |
6 | Examine the `Type` field within the `Filter Documents By` panel. | The different types of document are included within the drop down list. |
7 | Examine the `Documents` field within the `Documents` panel. | Documents populated within the list belong to the `Group` and `Type` specified in the `Filter Documents By` panel. |
8 | Select a Document, and click the `Add Response` button. | The name of the document is added to the `Responses Received` column. |
9 | Click the `Add Response` button again. | An error message is shown stating that the Document already exists as a response. |
10 | Select a `Group` and `Type` that does not contain any documents. | The `Documents` panel displays a message that no documents exist. |
11 | Click on the `Exempt Self` button. | The button's text changes to `Are you Sure?`. |
12 | Click on the `Are you sure?` button. | A message is shown stating that the user cannot longer respond to the Action Item. The `Documents` and `Filter Documents By` panels are hidden. |
13 | Return to the `Action Item Status List` page. | The user's Nation's abbreviation has been added to the `Exemptions` list. The `Responses Received` column has been updated with the response added in step 8. |
14 | As a Group Manager, return to the `Record of Meeting` page. Click on the `Edit` button for the Action Item responded to in step 8. | The `Exempt Actionees` value has been updated with the exempt nation added in step 12. |

#### 3.4.3 Action Item Status List - Download As Word Document

Ensure that a user can download the `Action Item Status` within a Word Document. This is accessible to a user of any Role. However, they must be a member of the group that has held the meeting.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user of the group the meeting is held for, navigate to the `Action Item Status List` page. | The `Action Item Status List` page is shown, with the Action Items raised at the meeting shown. |
2 | Click on the `Download As Word Document` button. | A Word Document is downloaded. |
3 | Examine the Word document downloaded in Step 2. | The document contains a list of the Action Items shown in the `Action Item Status List` page.

### 3.5 Close Meeting

Group Managers have the ability to close a Meeting, if the following conditions are met:

1. A new Meeting has been created.
1. All Actions must be discussed (Set to the `Closed` or `Revisit` state).
1. All Change Proposals have a movement for the meeting.

**Note:** This test module does not test the voting of movements for a document. In order to test this functionality, see the `Voting - Movements` module.

#### 3.5.1 Close Meeting - Close

Ensure that a user can close a meeting.

> Prerequisite: The meeting must have Actions associated to it. The user must have the `Meetings: Meeting Management` permission.

**Note:** Make a note of the elements within the Record of Meeting that are marked for deletion or not added to the next Agenda.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Record of Meeting` page. Select an Action, and change the `Status` column within the table to `Open`. | The Action Item within the preview window is not appended with the `strike-through` style. |
2 | Return to the `Manage Meeting` screen. Click the `Close Meeting` button. | A message is shown stating that the Actions have not been discussed. |
3 | Return to the `Record of Meeting` page, and change the status of the Action selected in Step 1 to be `Closed`. | Within the preview window, the action has had the `strike-through` style appended to it. |
4 | Return to the `Close Meeting` page. | The message stating that Actions had not been discussed is changed to all Actions have been completed. |
5 | Examine the message below the `Actions` message. | If a meeting has been planned to start after the current meeting, the message will state that the next meeting has opened. Otherwise, an error message will be shown stating that the next meeting must be opened. |
6 | (**Situational**) If no meeting has been created to follow the current meeting, create a meeting to start after the current meeting. Return to the `Close Meeting` page. | The Meeting message states that the next meeting has been opened. |
7 | Return to the `Record of Meeting` page. Add a new Agenda Item, however do not select the `Add to Next Agenda` field. This will refrain from adding the Agenda Item to the next Agenda. | The Agenda Item is created successfully. |
8 | Create a new Section, but do not select the `Add to Next Agenda` field. This will refrain from adding the Section to the next Agenda. | The section is created successfully. |
9 | Create a new Action, but do not select the `Add to Next Agenda` field. This will refrain from adding the Action to the next Agenda. | The Action is created successfully. |
10 | Create a new Reference, but select the `Mark for Deletion` check-box. This will refrain from adding the Reference to the next Agenda. | The Reference is created successfully. |
11 | Navigate to the `Close Meeting` page. Make sure that all of the Change Proposal documents associated with the meeting have movements associated with them (see the `Voting` module). | No error messages are shown, and the `Confirm voting End Dates` are shown. |
12 | Select a `Voting End Period` and a `Document Association Period End` value, and click the `Close Meeting` button. | A message is shown stating that the next meeting's Agenda has been created. |

#### 3.5.2 Close Meeting - View Agenda

Ensure that an Agenda that has been carried on from a previous meeting contains the elements that were to be re-visited.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | View the Agenda that has proceeded from the meeting closed within the previous test. | The Agenda for the meeting is shown. |
2 | Examine the `Sections` panel. | The sections from the previous meeting that were marked as `Add to Next Agenda` are shown. |
3 | Examine the `Actions` panel. | The Actions from the previous meeting that were marked as `Add to Next Agenda` are shown. |
4 | Examine the `References` panel. | The References from the previous meeting that were **not** marked as `Mark for Deletion` are shown. |
5 | Examine the `Previous Meeting Action Items` panel. | The Action Items from the previous meeting there were marked as `Revisit` are shown here.

## 4 Documents Module

These tests ensure that the Documents management modules of the CMS work correctly.

Documents can be uploaded, checked out and viewed via an interface within the CMS.

The permissions for these operations is controlled via the `Permissions Matrix` interface, accessible to an Administrator user.

To change the permissions for a user, see module `Permissions Matrix Management`.

> Prerequisites: A meeting must already be open.

### 4.1 Working Paper

These tests ensure that the Document Management for the Working Paper type is correct.

#### 4.1.1 Create Document - Working Paper - Upload Document

Ensure that a user can create a Working Paper document from scratch, without using a template.

> Prerequisites: The user must have the `View Draft Details` permission and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user without the `Create/Edit Draft Documents` permission, navigate to the `Create Document` page for the group. | The `Create Document` page is shown. |
2 | Examine the `Selected Group` panel. | The current group is selected within the panel. |
3 | Click on the `Working Paper` document type within the `Select Document Type` panel. | An error is shown stating that the user does not have the relevant permissions. |
4 | As a user **with** the `Create/Edit Draft Documents`, follow steps `1-3`. | The `Document Details` panel is shown. |
5 | Examine the `Classification` field. | All of the Classifications defined within the CMS are shown within the drop down list. |
6 | Examine the `Releasability` field. | All of the Releasabilities defined within the CMS are shown within the drop down list. |
7 | Leave the `Title`, `Classification` and `Releasability` fields blank, and click the `Create Working Paper` button. | An error is shown stating that the `Title`, `Classification` and `Releasability` field are required. |
8 | Leave the `Template Type` blank. Click the `Create Working Paper` button. | An error is shown stating that the `Template Type` is required. |
9 | Enter text into the `Title` field. | The `Document Number` is appended with the content of the `Title` field. |
10 | Examine the `Document Number` field. | The `Document Number` field is structured in the following:<br>1. `Abbreviation of Group`<br>2. `Abbreviation of the Participating Entity` (Nationality of user or of the Support Staff)<br>3. `Meeting Number`<br>4. `WP` and incremental number of the Working Paper added to the meeting. For example - `WP04` would represent the 4th Working Paper submitted at the meeting.<br>5. Title of the document.
11 | Enter a `Title`, select a `Classification`, a `Releasability` that contains the Nation of the current user, and click the `Upload Document` radio button. | The `Template Type` field is removed. |
12 | Click the `Create Working Paper` button. | A message is shown stating that an electronic copy of the draft revision does not exist. |

#### 4.1.2 Create Document - Working Paper - Template (Document)

Ensure that a user can create a Working Paper document from a `Document` template.

> Prerequisites: The user must have the `View Draft Details` permission, and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Create Document` page. Select a group and the `Working Paper` Document Type. | The `Document Details` panel is shown. |
2 | Enter a `Title`, select a `Classification` and select a `Releasability` that contains the Nation of the current user. Make sure the `Template` field is selected to `Use Template`. Leave the `Template Type` blank. Click the `Create Working Paper` button. | An error message is shown stating that the `Template Type` is required. |
3 | Select the `Document` Template type. Click the `Create Working Paper` button. | The `Document Details` page is shown. The `Draft Revision` panel shows that the document has been created, and is currently checked out to the current user. |

#### 4.1.3 Create Document - Working Paper - Template (Spreadsheet)

Ensure that a user can create a Working Paper document from a `Spreadsheet` template.

> Prerequisites: The user must have the `View Draft Details` permission, and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Create Document` page. Select a group and the `Working Paper` Document Type. | The `Document Details` panel is shown. |
2 | Enter a `Title`, and select a `Classification` and select a `Releasability` that contains the Nation of the current user. Make sure the `Template` field is selected to `Use Template`. Select the `Spreadsheet` Document Type. Click the `Create Working Paper` button. | The Document Details page is shown. The `Draft Revision` panel shows that the document has been created, and is currently checked out to the current user. |

#### 4.1.4 Discard Document - Working Paper

Ensure that a user can discard the check out, and the corresponding changes, of a Working Paper document.

> Prerequisites: The user must have the `View Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Working Paper via a template. | The Working Paper is created successfully, and the user is taking to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 4.1.5 Check In Document - Working Paper

Ensure that a user can check in a Working Paper document.

> Prerequisites: The user must have the `View Draft Documents` and the `Check Out/In Draft` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Working Paper document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 4.1.6 View Document - Working Paper

Ensure that a user can view a Working Paper document that has been checked in.

> Prerequisites: The user must have the `View Draft Documents` permission Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Working Paper document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Working Paper template. Check in the document, and view it. | The document uses the Working Paper template. |

#### 4.1.7 Edit Document - Working Paper

Ensure that a user can edit a Working Paper document.

> Prerequisites: The user must have the `View Draft Documents` and `Create/Edit Draft Documents` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Working Paper document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 4.1.8 Check Out Document - Working Paper

Ensure that a user can check out a Working Paper document.

> Prerequisites: The user must have the `View Draft Documents` and `Check Out/In Draft` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Working Paper document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In.` |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 4.1.9 Request Publish to a Document - Working Paper

Ensure that a user can request the publishing of a Working Paper.

> Prerequisites: The user must have the `View Draft Documents` and `Request Publish` permissions. They must not have the `Publish or Reject Documents` permission. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Working Paper document that has been checked in. | The `Document Details` page is shown. The `Request Publish` button is shown. |
2 | Click on the `Request Publish` button. | A message is shown stating that the Draft has been submitted for approval. |
3 | Examine the `Publish Status` field within the `Draft Revision` panel. | The value is set to `Awaiting Head of Delegation Approval`. If a Head of Delegation exists for the nationality in the group, an email is sent to the Head of Delegation(s) stating that document is awaiting approval/rejection. If a Head of Delegation does not exist, the email will be sent to users who possess the `Publish or Reject Documents` permission. |

#### 4.1.10 Reject Publishing of a Document - Working Paper

Ensure that a user can reject a Working Paper document awaiting publishing.

> Prerequisites: The user must have the `Publish or Reject Documents` and `View Draft Documents` permissions. The publishing user must also be of the same nationality as the user that uploaded the document, and a Head of Delegation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Working Paper document that has been checked in and is awaiting publishing. Make sure that the user has the `Publish or Reject Documents` permission, or is a Head of Delegation for the nationality of the document. | The `Document Details` page is shown. The `Publish` and `Reject` buttons are shown as well as the `View` button within the `Draft Revision` panel footer. |
2 | Click on the `Reject` button. | A modal is shown requesting a `Reason for Rejection`. |
3 | Click on the `Cancel` button. | The modal is hidden. The document remains in Draft. |
4 | Click on the `Reject Draft` button, and the `Reject Draft` button within the modal. | A message is shown stating that the `Reason for Rejection` field is required. |
5 | Provide a value for the `Reason for Rejection` field, and click the `Reject Draft` button. | An email is sent to the users of the same nation in the group, stating the reason of the rejection. Also, a message is shown within the modal stating that the draft was rejected successfully. |

#### 4.1.11 Approve Publishing of a Document - Working paper

Ensure that a user can approve a Working Paper document awaiting publishing.

> Prerequisites: The user must have the `Publish or Reject Documents` and `View Draft Documents` permissions. The publishing user must also be of the same nationality as the user that uploaded the document, and a Head of Delegation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Working Paper document that has been checked in and is awaiting publishing. Make sure that the user has the `Publish or Reject Documents` permission, or is a Head of Delegation for the nationality of the document. | The `Document Details` page is shown. The `Publish` and `Reject` buttons are shown as well as the `View` button within the `Draft Revision` panel footer. |
2 | Click the `Publish` button. | The `Document Details` page is shown, showing the first published revision of the document. Also, an email is sent to all users who are within the group and contained within the Releasability of the document. |

#### 4.1.12 Create Revision - Working Paper

Ensure that user can create a new Revision of a Working Paper, and that the document number is updated accordingly.

Revision numbers are calculated incrementally from the first published revision. For example, the first revision made after the original document would be `Revision 1`.

This is represented by an `R(Number)` included within the Document Number. The pattern for the document number is then represented as such: `{Group}`-`{Nation}`-`{Meeting}`-`{Document Type / Number}`-`{Revision Number}`-`{Title}`

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `Documents: Raise New Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Working Paper document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 4.2 Information Paper

These tests ensure that the Document Management for the Information Paper type is correct.

#### 4.2.1 Create Document - Information Paper - Upload Document

Ensure that a user can create an Information Paper document from scratch, without using a template.

> Prerequisites: The user must have the `View Draft Details` permission and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user without the `Create/Edit Draft Documents` permission, navigate to the `Create Document` page for the group. | The `Create Document` page is shown. |
2 | Examine the `Selected Group` panel. | The current group is selected within the panel. |
3 | Click on the `Information Paper` document type within the `Select Document Type` panel. | An error is shown stating that the user does not have the relevant permissions. |
4 | As a user **with** the `Create/Edit Draft Documents`, follow steps `1-3`. | The `Document Details` panel is shown. |
5 | Examine the `Classification` field. | All of the Classifications defined within the CMS are shown within the drop down list. |
6 | Examine the `Releasability` field. | All of the Releasabilities defined within the CMS are shown within the drop down list. |
7 | Leave the `Title`, `Classification` and `Releasability` fields blank, and click the `Create Information Paper` button. | An error is shown stating that the `Title`, `Classification` and `Releasability` field are required. |
8 | Leave the `Template Type` blank. Click the `Create Information Paper` button. | An error is shown stating that the `Template Type` is required. |
9 | Enter text into the `Title` field. | The `Document Number` is appended with the content of the `Title` field. |
10 | Examine the `Document Number` field. | The `Document Number` field is structured in the following:<br>1. `Abbreviation of Group`<br>2. `Abbreviation of the Participating Entity` (Nationality of user or of the Support Staff)<br>3. `Meeting Number`<br>4. `IP` and incremental number of the Information Paper added to the meeting. For example - `WP04` would represent the 4th Information Paper submitted at the meeting.<br>5. Title of the document.
11 | Enter a `Title`, select a `Classification`, a `Releasability` that contains the Nation of the current user, and click the `Upload Document` radio button. | The `Template Type` field is removed. |
12 | Click the `Create Information Paper` button. | A message is shown stating that an electronic copy of the draft revision does not exist. |

#### 4.2.2 Create Document - Information Paper - Template (Document)

Ensure that a user can create an Information Paper document from a `Document` template.

> Prerequisites: The user must have the `View Draft Details` permission, and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Create Document` page. Select a group and the `Information Paper` Document Type. | The `Document Details` panel is shown. |
2 | Enter a `Title`, select a `Classification` and select a `Releasability` that contains the Nation of the current user. Make sure the `Template` field is selected to `Use Template`. Leave the `Template Type` blank. Click the `Create Information Paper` button. | An error message is shown stating that the `Template Type` is required. |
3 | Select the `Document` Template type. Click the `Create Information Paper` button. | The `Document Details` page is shown. The `Draft Revision` panel shows that the document has been created, and is currently checked out to the current user. |

#### 4.2.3 Create Document - Information Paper - Template (Spreadsheet)

Ensure that a user can create an Information Paper document from a `Spreadsheet` template.

> Prerequisites: The user must have the `View Draft Details` permission, and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Create Document` page. Select a group and the `Information Paper` Document Type. | The `Document Details` panel is shown. |
2 | Enter a `Title`, and select a `Classification` and select a `Releasability` that contains the Nation of the current user. Make sure the `Template` field is selected to `Use Template`. Select the `Spreadsheet` Document Type. Click the `Create Information Paper` button. | The Document Details page is shown. The `Draft Revision` panel shows that the document has been created, and is currently checked out to the current user. |

#### 4.2.4 Discard Check Out - Information Paper

Ensure that a user can discard the check out, and the corresponding changes, of an Information Paper document.

> Prerequisites: The user must have the `View Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create an Information Paper via a template. | The Information Paper is created successfully, and the user is taking to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 4.2.5 Check In Document - Information Paper

Ensure that a user can check in an Information Paper document.

> Prerequisites: The user must have the `View Draft Documents` and the `Check Out/In Draft` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of an Information Paper document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 4.2.6 View Document - Information Paper

Ensure that a user can view an Information Paper document that has been checked in.

> Prerequisites: The user must have the `View Draft Documents` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of an Information Paper document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Information Paper template. Check in the document, and view it. | The document uses the Information Paper template. |

#### 4.2.7 Edit Document - Information Paper

Ensure that a user can edit an Information Paper document.

> Prerequisites: The user must have the `View Draft Documents` and `Create/Edit Draft Documents` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an Information Paper document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 4.2.8 Check Out Document - Information Paper

Ensure that a user can check out an Information Paper document.

> Prerequisites: The user must have the `View Draft Documents` and `Check Out/In Draft` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an Information Paper document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 4.2.9 Request Publish to a Document - Information Paper

Ensure that a user can request the publishing of an Information Paper.

> Prerequisites: The user must have the `View Draft Documents` and `Request Publish` permissions. They must not have the `Publish or Reject Documents` permission. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an Information Paper document that has been checked in. | The `Document Details` page is shown. The `Request Publish` button is shown. |
2 | Click on the `Request Publish` button. | A message is shown stating that the Draft has been submitted for approval. |
3 | Examine the `Publish Status` field within the `Draft Revision` panel. | The value is set to `Awaiting Head of Delegation Approval`. If a Head of Delegation exists for the nationality in the group, an email is sent to the Head of Delegation(s) stating that document is awaiting approval/rejection. If a Head of Delegation does not exist, the email will be sent to users who possess the `Publish or Reject Documents` permission. |

#### 4.2.10 Reject Publishing of a Document - Information Paper

Ensure that a user can reject an Information Paper document awaiting publishing.

> Prerequisites: The user must have the `Publish or Reject Documents` and `View Draft Documents` permissions. The publishing user must also be of the same nationality as the user that uploaded the document, and a Head of Delegation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an Information Paper document that has been checked in and is awaiting publishing. Make sure that the user has the `Publish or Reject Documents` permission, or is a Head of Delegation for the nationality of the document. | The `Document Details` page is shown. The `Publish` and `Reject` buttons are shown as well as the `View` button within the `Draft Revision` panel footer. |
2 | Click on the `Reject` button. | A modal is shown requesting a `Reason for Rejection`. |
3 | Click on the `Cancel` button. | The modal is hidden. The document remains in Draft. |
4 | Click on the `Reject Draft` button, and the `Reject Draft` button within the modal. | A message is shown stating that the `Reason for Rejection` field is required. |
5 | Provide a value for the `Reason for Rejection` field, and click the `Reject Draft` button. | An email is sent to the users of the same nation in the group, stating the reason of the rejection. Also, a message is shown within the modal stating that the draft was rejected successfully. |

#### 4.2.11 Approve Publishing of a Document - Information Paper

Ensure that a user can approve an Information Paper document awaiting publishing.

> Prerequisites: The user must have the `Publish or Reject Documents` and `View Draft Documents` permissions. The publishing user must also be of the same nationality as the user that uploaded the document, and a Head of Delegation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an Information Paper document that has been checked in and is awaiting publishing. Make sure that the user has the `Publish or Reject Documents` permission, or is a Head of Delegation for the nationality of the document. | The `Document Details` page is shown. The `Publish` and `Reject` buttons are shown as well as the `View` button within the `Draft Revision` panel footer. |
2 | Click the `Publish` button. | The `Document Details` page is shown, showing the first published revision of the document. Also, an email is sent to all users who are within the group and contained within the Releasability of the document. |

#### 4.2.12 Create Revision - Information Paper

Ensure that user can create a new Revision of an Information Paper, and that the document number is updated accordingly.

Revision numbers are calculated incrementally from the first published revision. For example, the first revision made after the original document would be `Revision 1`.

This is represented by an `R(Number)` included within the Document Number. The pattern for the document number is then represented as such: `{Group}`-`{Nation}`-`{Meeting}`-`{Document Type / Number}`-`{Revision Number}`-`{Title}`

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `Documents: Raise New Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an Information Paper document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 4.3 Presentations

These tests ensure that the Document Management for the Presentation type is correct.

#### 4.3.1 Create Document - Presentation - Upload Document

Ensure that a user can create a Presentation document from scratch, without using a template.

> Prerequisites: The user must have the `View Draft Details` permission and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user without the `Create/Edit Draft Documents` permission, navigate to the `Create Document` page for the group. | The `Create Document` page is shown. |
2 | Examine the `Selected Group` panel. | The current group is selected within the panel. |
3 | Click on the `Presentation` document type within the `Select Document Type` panel. | An error is shown stating that the user does not have the relevant permissions. |
4 | As a user **with** the `Create/Edit Draft Documents`, follow steps `1-3`. | The `Document Details` panel is shown. |
5 | Examine the `Classification` field. | All of the Classifications defined within the CMS are shown within the drop down list. |
6 | Examine the `Releasability` field. | All of the Releasabilities defined within the CMS are shown within the drop down list. |
7 | Leave the `Title`, `Classification` and `Releasability` fields blank, and click the `Create Presentation` button. | An error is shown stating that the `Title`, `Classification` and `Releasability` field are required. |
8 | Leave the `Template Type` blank. Click the `Create Presentation` button. | An error is shown stating that the `Template Type` is required. |
9 | Enter text into the `Title` field. | The `Document Number` is appended with the content of the `Title` field. |
10 | Examine the `Document Number` field. | The `Document Number` field is structured in the following:<br>1. `Abbreviation of Group`<br>2. `Abbreviation of the Participating Entity` (Nationality of user or of the Support Staff)<br>3. `Meeting Number`<br>4. `PT` and incremental number of the Information Paper added to the meeting. For example - `PT04` would represent the 4th Presentation submitted at the meeting.<br>5. Title of the document.
11 | Enter a `Title`, select a `Classification`, a `Releasability` that contains the Nation of the current user, and click the `Upload Document` radio button. | The `Template Type` field is removed. |
12 | Click the `Upload Document` button. | A message is shown stating that an electronic copy of the draft revision does not exist. |

#### 4.3.2 Create Document - Presentation - Template

Ensure that a user can create a Presentation document from a `Document` template.

> Prerequisites: The user must have the `View Draft Details` permission, and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Create Document` page. Select a group and the `Information Paper` Document Type. | The `Document Details` panel is shown. |
2 | Enter a `Title`, select a `Classification` and select a `Releasability` that contains the Nation of the current user. Make sure the `Template` field is selected to `Use Template`. Click the `Create Presentation` button. | The `Document Details` page is shown. The `Draft Revision` panel shows that the document has been created, and is currently checked out to the current user. |

#### 4.3.3 Discard Check Out - Presentation

Ensure that a user can discard the check out, and the corresponding changes, of a Presentation document.

> Prerequisites: The user must have the `View Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Presentation via a template. | The Presentation is created successfully, and the user is taken to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 4.3.4 Check In Document - Presentation

Ensure that a user can check in a Presentation document.

> Prerequisites: The user must have the `View Draft Documents` and the `Check Out/In Draft` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Presentation document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 4.3.5 View Document - Presentation

Ensure that a user can view a Presentation document that has been checked in.

> Prerequisites: The user must have the `View Draft Documents` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Presentation document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |

#### 4.3.6 Edit Document - Presentation

Ensure that a user can edit a Presentation document.

> Prerequisites: The user must have the `View Draft Documents` and `Create/Edit Draft Documents` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Presentation document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 4.3.7 Check Out Document - Presentation

Ensure that a user can check out a Presentation document.

> Prerequisites: The user must have the `View Draft Documents` and `Check Out/In Draft` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Presentation document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 4.3.8 Request Publish to a Document - Presentation

Ensure that a user can request the publishing of a Presentation.

> Prerequisites: The user must have the `View Draft Documents` and `Request Publish` permissions. They must not have the `Publish or Reject Documents` permission. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Presentation document that has been checked in. | The `Document Details` page is shown. The `Request Publish` button is shown. |
2 | Click on the `Request Publish` button. | A message is shown stating that the Draft has been submitted for approval. |
3 | Examine the `Publish Status` field within the `Draft Revision` panel. | The value is set to `Awaiting Head of Delegation Approval`. If a Head of Delegation exists for the nationality in the group, an email is sent to the Head of Delegation(s) stating that document is awaiting approval/rejection. If a Head of Delegation does not exist, the email will be sent to users who possess the `Publish or Reject Documents` permission. |

#### 4.3.9 Reject Publishing of a Document - Presentation

Ensure that a user can reject a Presentation document awaiting publishing.

> Prerequisites: The user must have the `Publish or Reject Documents` and `View Draft Documents` permissions. The publishing user must also be of the same nationality as the user that uploaded the document, and a Head of Delegation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Presentation document that has been checked in and is awaiting publishing. Make sure that the user has the `Publish or Reject Documents` permission, or is a Head of Delegation for the nationality of the document. | The `Document Details` page is shown. The `Publish` and `Reject` buttons are shown as well as the `View` button within the `Draft Revision` panel footer. |
2 | Click on the `Reject` button. | A modal is shown requesting a `Reason for Rejection`. |
3 | Click on the `Cancel` button. | The modal is hidden. The document remains in Draft. |
4 | Click on the `Reject Draft` button, and the `Reject Draft` button within the modal. | A message is shown stating that the `Reason for Rejection` field is required. |
5 | Provide a value for the `Reason for Rejection` field, and click the `Reject Draft` button. | An email is sent to the users of the same nation in the group, stating the reason of the rejection. Also, a message is shown within the modal stating that the draft was rejected successfully. |

#### 4.3.10 Approve Publishing of a Document - Presentation

Ensure that a user can approve a Presentation document awaiting publishing.

> Prerequisites: The user must have the `Publish or Reject Documents` and `View Draft Documents` permissions. The publishing user must also be of the same nationality as the user that uploaded the document, and a Head of Delegation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Presentation document that has been checked in and is awaiting publishing. Make sure that the user has the `Publish or Reject Documents` permission, or is a Head of Delegation for the nationality of the document. | The `Document Details` page is shown. The `Publish` and `Reject` buttons are shown as well as the `View` button within the `Draft Revision` panel footer. |
2 | Click the `Publish` button. | The `Document Details` page is shown, showing the first published revision of the document. Also, an email is sent to all users who are within the group and contained within the Releasability of the document. |

#### 4.3.11 Create Revision - Presentation

Ensure that user can create a new Revision of a Presentation, and that the document number is updated accordingly.

Revision numbers are calculated incrementally from the first published revision. For example, the first revision made after the original document would be `Revision 1`.

This is represented by an `R(Number)` included within the Document Number. The pattern for the document number is then represented as such: `{Group}`-`{Nation}`-`{Meeting}`-`{Document Type / Number}`-`{Revision Number}`-`{Title}`

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `Documents: Raise New Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Presentation document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 4.4 Configuration Items

These tests ensure that Configuration Item Management functions as intended.

Configuration Items are standards of implementation, to which Change Proposal documents are raised against.

#### 4.4.1 Add Configuration Item

Ensures that the user can add a Configuration Item to the CMS.

> Prerequisites: The user must have the `Change Proposals: Manage Configuration Items` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Configuration Items` page, found via the `Configuration Items` link within the side navigation bar. | The `Configuration Items` page is shown. A list of existing Configuration Items is shown. |
2 | Click on the `New` link at the top of the page. | The `New Configuration Item` page is shown. |
3 | Click on the `Create` button without entering any values into the `Name` and `Abbreviation` fields. | An error message is shown stating that a Name and Abbreviation is required. |
4 | Enter a `Name` and `Abbreviation` value, select a `Custodian`, and click the `Create` button. | The `Configuration Items` page is shown. The newly created Configuration Item is shown within the list of existing Configuration Items. |

#### 4.4.2 Edit Configuration Item

Ensures that the user can edit a Configuration Item that has already been created.

> Prerequisites: The user must have the `Change Proposals: Manage Configuration Items` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Configuration Items` page. | The `Configuration Items` page is shown. A list of existing Configuration Items is shown. |
2 | Click on the `Name` link for a Configuration Item. | The `Update Configuration Item` page is shown, with the existing details of the Configuration Item. |
3 | Remove the `Name` and `Abbreviation` values, and click the `Update` button. | An error message is shown stating that a Name and Abbreviation is required. |
4 | Modify the `Name`, `Abbreviation` and `Custodian` values. Click the `Update` button. | The `Configuration Items` page is shown. The updated Configuration Item is shown within the list of existing Configuration Items. |

#### 4.4.3 Delete Configuration Item

Ensures that the user can delete a Configuration Item that has already been created.

> Prerequisites: The user must have the `Change Proposals: Manage Configuration Items` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Configuration Items` page. | The `Configuration Items` page is shown. A list of existing Configuration Items is shown. |
2 | Click on the `Delete` button for a Configuration Item. | A confirmation screen is shown, confirming the deletion of the Configuration Item. |
3 | Click on the `Delete` button. | The `Configuration Items` page is shown. The Configuration Item deleted is no longer shown in the list of Configuration Items. |

#### 4.4.4 Add Configuration Item Edition

Ensures that the user can add a Configuration Item Edition.

> Prerequisites: The user must have the `Change Proposals: Manage Configuration Items` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Configuration Items` page. | The `Configuration Items` page is shown. A list of existing Configuration Items is shown. |
2 | Click on the `Editions` link for a Configuration Item. | The `Editions` page is shown, showing a list of Editions that are associated with the Configuration Item. |
3 | Click on the `New` link. | The `New Configuration Item Edition` page is shown. |
4 | Click on the `Create` button, without providing a `Name` value. | An error message is shown, stating that the `Name` field is required. |
5 | Provide a `Name` value, and click the `Create` button. | The user is returned to the `Editions` page. The newly created Configuration Item Edition is shown within the list of Configuration Item Editions. |

#### 4.4.5 Delete Configuration Item Edition

Ensures that the user can delete a Configuration Item Edition.

> Prerequisites: The user must have the `Change Proposals: Manage Configuration Items` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Configuration Items` page. | The `Configuration Items` page is shown. A list of existing Configuration Items is shown. |
2 | Click on the `Editions` link for a Configuration Item that contains Editions. | The `Editions` page is shown, showing a list of Editions that are associated with the Configuration Item. |
3 | Click on the `Delete` button for a Configuration Item. | A confirmation page is shown for deleting the Configuration Item. |
4 | Click on the `Delete` button. | The `Editions` page is shown. The Configuration Item Edition deleted is no longer shown in the list of Configuration Item Editions. |

#### 4.4.6 Edit Configuration Item Edition

Ensures that the user can edit a Configuration Item Edition.

> Prerequisites: The user must have the `Change Proposals: Manage Configuration Items` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Configuration Items` page. The `Configuration Items` page is shown. A list of existing Configuration Items is shown. |
2 | Click on the `Editions` link for a Configuration Item that contains Editions. | The `Editions` page is shown, showing a list of Editions that are associated with the Configuration Item. |
3 | Click on the `Name` link for a Configuration Item Edition. | The `Update Configuration Item Edition` page is shown. |
4 | Remove the `Name` field value, and click the `Update` button. | An error message is shown stating that the `Name` field is required. |
5 | Provide a `Name` field value, and click the `Update` button. | The `Editions` page is shown. The Edition edited is shown to be updated. |

### 4.5 Change Proposals

These tests ensure that the Document Management for the Presentation type is correct.

#### 4.5.1 Create Document - Change Proposal - Upload Document

Ensures that a user can create a Change Proposal document from scratch, without using a template.

Change Proposals are different from Working Papers, Information Papers and Presentations in that they can either be `Single` or `Multi` documents.

`Multi Document` Change Proposals are Change Proposals that are related to each other.

> Prerequisites: The user must have the `Create Change Proposal` permission and the `View Draft Change Proposals` permissions.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user without the `Create Change Proposal` permission, navigate to the `Create Document` page for the group. | The `Create Document` page is shown. |
2 | Examine the `Selected Group` panel. | The current group is selected within the panel. |
3 | Click on the `Change Proposal` document type within the `Select Document Type` panel. | An error is shown stating that the user does not have the relevant permissions. |
4 | As a user **with** the `Create/Edit Draft Documents`, follow steps `1-3`. | The `Document Details` panel is shown. |
5 | Examine the `Type` field. | The two types `Single Document` and `Multi Document` are present within the drop down list. |
6 | Change the `Type` field to being `Multi Document`. | The `New / Existing Multi Document` field is shown. |
7 | Change the `New / Existing Multi Document` value to `Existing`. | The `Existing Multi Document Number` field is shown. |
8 | Examine the `Existing Multi Document Number` field. | The drop down list is populated with the existing Multi Link Document Group numbers. |
9 | Examine the `Configuration Item` field. | The drop down list is populated with the Configuration Items configured within the CMS. |
10 | Examine the `Classification` field. | All of the Classifications defined within the CMS are shown within the drop down list. |
11 | Examine the `Releasability` field. | All of the Releasabilities defined within the CMS are shown within the drop down list. |
12 | Leave the `Type`, `Title`, `Configuration Item`, `Classification` and `Releasability` fields blank, and click the `Create Change Proposal` button. | An error is shown stating that the `Type`, `Title`, `Configuration Item`, `Classification` and `Releasability` field are required. |
13 | Leave the `Template Type` blank. Click the `Create Presentation` button. | An error is shown stating that the `Template Type` is required. |
14 | Select the `Type` to be `Single Document`, and enter text into the `Title` field. Select a Configuration Item. | The `Document Number` is shown. |
15 | Examine the `Document Number` field. | The `Document Number` field is structured with the following:<br>1. `Abbreviation of Group`<br>2. `Type of Change Proposal` (SD or MD)<br>3. `Sequential number of the Change Proposal submitted against the Configuration Item`<br>4. `Configuration Item Abbreviation` </br> 5. `Abbreviation of the Participating Entity` (Nationality of user or of the Support Staff)<br>4. `Meeting Number`<br>5. `R0`, representing the first Revision of the Change Proposal.
16 | Select the `Single Document` type, enter a `Title`, select a `Configuration Item`, a `Classification`, a `Releasability` that contains the Nation of the current user, and click the `Upload Document` radio button. | The `Template Type` field is removed. |
17 | Click the `Create Change Proposal` button. | The user taken to the `Change Proposal Details` page. |

#### 4.5.2 Create Document - Change Proposal - Template

Ensure that a user can create a Change Proposal document from a `Document` template.

> Prerequisites: The user must have the `View Draft Change Proposals` permission, and the `Create Change Proposal` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Create Document` page. Select a group and the `Change Proposal` Document Type. | The `Document Details` panel is shown. |
2 | Select the `Single Document` type, enter a `Title`, select a `Configuration Item`, `Classification` and select a `Releasability` that contains the Nation of the current user. Make sure the `Template` field is selected to `Use Template`. Click the `Create Change Proposal` button. | The `Document Details` page is shown. The `Draft Revision` panel shows that the document has been created, and is currently checked out to the current user. |

#### 4.5.3 Discard Check Out - Change Proposal

Ensure that a user can discard the check out, and the corresponding changes, of a Change Proposal document.

> Prerequisites: The user must have the `View Draft Change Proposals` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Single Document Change Proposal via a template. | The Change Proposal is created successfully, and the user is taken to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template. |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 4.5.4 Check In Document - Change Proposal

Ensure that a user can check in a Change Proposal document.

> Prerequisites: The user must have the `View Draft Change Proposals` and the `Change Proposals: Check Out/In Draft` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Change Proposal document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 4.5.5 View Document - Change Proposal

Ensure that a user can view a Change Proposal document that has been checked in.

> Prerequisites: The user must have the `View Draft Change Proposals` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Presentation document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Change Proposal template. Check in the document, and view it. | The document uses the Information Paper template. |

#### 4.5.6 Edit Document - Change Proposal

Ensure that a user can edit a Change Proposal document.

> Prerequisites: The user must have the `View Draft Change Proposals` and `Create Change Proposal` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Change Proposal document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 4.5.7 Check Out Document - Change Proposal

Ensure that a user can check out a Change Proposal document.

> Prerequisites: The user must have the `View Draft Change Proposals` and `Check Out/In Draft` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Change Proposal document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 4.5.8 Request Publish to a Document - Change Proposal

Ensure that a user can request the publishing of a Change Proposal.

> Prerequisites: The user must have the `View Draft Change Proposals` and `Change Proposals: Request Publish` permissions. They must not have the `Change Proposals: Publish or Reject Documents` permission. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Change Proposal document that has been checked in. | The `Document Details` page is shown. The `Request Publish` button is shown. |
2 | Click on the `Request Publish` button. | A message is shown stating that the Draft has been submitted for approval. |
3 | Examine the `Publish Status` field within the `Draft Revision` panel. | The value is set to `Awaiting Head of Delegation Approval`. If a Head of Delegation exists for the nationality in the group, an email is sent to the Head of Delegation(s) stating that document is awaiting approval/rejection. If a Head of Delegation does not exist, the email will be sent to users who possess the `Publish or Reject Documents` permission. |

#### 4.5.9 Reject Publishing of a Document - Change Proposal

Ensure that a user can reject a Change Proposal document awaiting publishing.

> Prerequisites: The user must have the `Publish or Reject Change Proposals` and `View Draft Change Proposals` permissions. The publishing user must also be of the same nationality as the user that uploaded the document, and a Head of Delegation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Change Proposal document that has been checked in and is awaiting publishing. Make sure that the user has the `Publish or Reject Documents` permission, or is a Head of Delegation for the nationality of the document. | The `Document Details` page is shown. The `Publish` and `Reject` buttons are shown as well as the `View` button within the `Draft Revision` panel footer. |
2 | Click on the `Reject` button. | A modal is shown requesting a `Reason for Rejection`. |
3 | Click on the `Cancel` button. | The modal is hidden. The document remains in Draft. |
4 | Click on the `Reject Draft` button, and the `Reject Draft` button within the modal. | A message is shown stating that the `Reason for Rejection` field is required. |
5 | Provide a value for the `Reason for Rejection` field, and click the `Reject Draft` button. | An email is sent to the users of the same nation in the group, stating the reason of the rejection. Also, a message is shown within the modal stating that the draft was rejected successfully. |

#### 4.5.10 Approve Publishing of a Document - Change Proposal

Ensure that a user can approve a Change Proposal document awaiting publishing.

> Prerequisites: The user must have the `Publish or Reject Change Proposals` and `View Change Proposals` permissions. The publishing user must also be of the same nationality as the user that uploaded the document, and a Head of Delegation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Change Proposal document that has been checked in and is awaiting publishing. Make sure that the user has the `Publish or Reject Documents` permission, or is a Head of Delegation for the nationality of the document. | The `Document Details` page is shown. The `Publish` and `Reject` buttons are shown as well as the `View` button within the `Draft Revision` panel footer. |
2 | Click the `Publish` button. | The `Document Details` page is shown, showing the first published revision of the document. Also, an email is sent to all users who are within the group and contained within the Releasability of the document. |

#### 4.5.11 Create Revision - Change Proposal

Ensure that user can create a new Revision of a Change Proposal, and that the document number is updated accordingly.

Revision numbers are calculated incrementally from the first published revision. For example, the first revision made after the original document would be `Revision 1`.

This is represented by an `R(Number)` included within the Document Number. The pattern for the document number is then represented as such: `{Group}`-`{Nation}`-`{Meeting}`-`{Document Type / Number}`-`{Revision Number}`-`{Title}`

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `Change Proposals: Raise New Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a Change Proposal document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

#### 4.5.12 Create New Multi Link Document - Change Proposal

Ensure that a user can create a new Multi Link Change Proposal, not being part of any existing Multi Link groups.

> Prerequisites: The user must have the `View Draft Details` permission and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Create Document` page for the group. | The `Create Document` page is shown. |
2 | Change the `Type` field to `Multi Document`. | The `New / Existing Multi Document` field is shown. |
3 | Change the `New / Existing Multi Document` to be `New`. Complete the rest of the Change Proposal Details. | The `Document Number` contains the `MD{Number}` structure, indicating that it is a multi-linked document. |
4 | Click the `Create Change Proposal` button. | The Change Proposal is created successfully, the `Change Proposal Details` screen is shown. |
5 | Examine the `Summary` panel. | The field `Companion Change Proposals` is present, and contains no entries, as it is the first Change Proposal within the Multi Link group. |

#### 4.5.13 Create Multi Link Document with Existing Multi Link Group - Change Proposal

Ensure that a user can create a new Multi Link Change Proposal that is part of a Multi Link group.

> Prerequisites: The user must have the `View Draft Details` permission and the `Create/Edit Draft Documents` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Create Document` page for the group. | The `Create Document` page is shown. |
2 | Change the `Type` field to `Multi Document`. | The `New / Existing Multi Document` field is shown. |
3 | Change the `New / Existing Multi Document` field to `Existing`. | The `Existing Multi Document Number` field is shown. |
4 | Select a `Multi Document Number` for the Multi Document Change Proposal created in the previous task. Continue to create the Change Proposal. | Change Proposal is created successfully. User is taken to the `Change Proposal Details` page. |
5 | Examine the `Companion Change Proposals` field within the `Summary` panel. | The Change Proposals that are also in the Multi Link Group are also shown as links. |
6 | Click on the link of a `Companion Change Proposal` within the `Company Change Proposals` field. | The `Change Proposal Details` page for the Change Proposal is shown. |

#### 4.5.14 Convert to New Multi Link Document - Change Proposal

Ensure that a user can convert a Single Document Change Proposal into a new Multi Document Group document.

> Prerequisites: The user must have the `View Draft Details` permission and the `Create/Edit Draft Documents` permissions. In order to convert the document to a Multi Document, the user must be a Group Manager.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Change Proposal with the `Single Document` type. | The Change Proposal is created successfully. The `Change Proposal Details` page is shown. |
2 | Examine the `Summary` panel. | The `Convert to Multi Document` button is shown. |
3 | Log out, and re-visit the page as a user without the `Group Manager` role. | The button is no longer shown. |
4 | Log out, and re-visit the page as a Group Manager of the group. Click the `Convert To Multi Document` button. | The `Convert To Multi Document` modal is shown. |
5 | Click on the `Convert to Multi Document` button. | An error message is shown stating that the `New / Existing Multi Document` field is required. |
6 | Change the `New / Existing Multi Document` field to `New`. Click the `Convert To Multi Document` button. | The page is refreshed. The `Companion Change Proposals` field is added to the `Summary` field. |
7 | Examine the `Change Proposal Number` field within the `Summary` panel. | The number has changed from an `SD` document to a `MD(Number)` document. |
8 | Examine the `Companion Change Proposals` field within the `Summary` panel. | No Change Proposals are listed, as the document is the first one in the new Multi Document Group. |
9 | Examine the most recent Revision within the `Revisions` panel. | The `Document Number` contains the `SD` document type, as it was the original revision. |
10 | Create a new revision, using the `New Revision` button. Investigate the `Document Number` of the new revision. | The new revision contains the `MD(Number)` convention. |

#### 4.5.15 Convert to Existing Multi Link Document - Change Proposal

Ensure that a user can convert a Single Document Change Proposal into an existing Multi Document Group document.

> Prerequisites: The user must have the `View Draft Details` permission and the `Create/Edit Draft Documents` permissions. In order to convert the document to a Multi Document, the user must be a Group Manager.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Change Proposal with the `Single Document` type. | The Change Proposal is created successfully. The `Change Proposal Details` page is shown. |
2 | Click on the `Convert to Multi Document` button. | The `Convert To Multi Document` modal is shown. |
3 | Change the `New / Existing Multi Document` field to `Existing`. | The `Existing Multi Document Number` field is shown. |
4 | Select an existing `Multi Document Number` value. Click the `Convert To Multi Document` button. | The page is refreshed. The `Companion Change Proposals` field is added to the `Summary` field. |
5 | Examine the most recent Revision within the `Summary` panel. | The number has changed from an `SD` document to a `MD(Number)` document. |
6 | Examine the `Companion Change Proposals` field within the `Summary` panel. | The Change Proposals that are also part of the Multi Document Group are shown. |
7 | Examine the most recent Revision within the `Revisions` panel. | The `Document Number` contains the `SD` document type, as it was the original revision. |
8 | Create a new revision, using the `New Revision` button. Investigate the `Document Number` of the new revision. | The new revision contains the `MD(Number)` convention. |

### 4.6 Comment Sheets - Change Proposals

These tests ensure that the Document Management for Comment Sheets is correct.

Comment Sheets can be created and raised against published Change Proposal documents.

#### 4.6.1 Comment Sheets - Create - Single Document Change Proposal

Ensures that a user can create a Comment Sheet against a Single Document Change Proposal.

> Prerequisites: The user must have the `Change Proposal Comments Sheets - Generate New Comment Sheets`, `View Published Change Proposals` and `Change Proposal Comment Sheets: View Drafts` permissions. The document must be a published Change Proposal.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Single Document Change Proposal. | The Change Proposal is created successfully. |
2 | Navigate to the `Change Proposal Details` page for the Change Proposal created in step 1. | The `Change Proposal Details` page is shown. The newly created revision is shown within the `Revisions` panel. |
3 | Examine the `Comment Sheets` panel. | The `New Comment` button is present. |
4 | Click the `New Comment` button. | The `New Comment` screen is shown. |
5 | Examine the `Classification` field. | All the Classifications registered within the CMS are shown within the drop-down list. |
6 | Examine the `Releasability` field. | All the Releasabilities registered within the CMS are shown within the drop-down list. |
7 | Select a `Classification` and `Releasability`, and click the `Create` button. | The user is taken to the `Comment Sheet Details` page. |
8 | Examine the `Associated Change Proposal(s)` field within the `Summary` panel. | The number of the Change Proposal created in step 1 is shown. |
9 | Examine the `Revisions` panel. | No revisions are shown within the `Revisions` panel. |
10 | Examine the `Comment Sheet Number` field within the `Summary` panel. | The number is structured in the following way: `{Group Abbreviation}-{SD(Number)}-{Nation Abbreviation}-C-{Meeting Number}`. |

#### 4.6.2 Comment Sheets - Create - Multi Document Change Proposal

Ensures that a user can create a Comment Sheet against a Multi Document Change Proposal.

> Prerequisites: The user must have the `Change Proposal Comment Sheets - Generate New Comment Sheets` and the `View Published Change Proposals` permissions. The document must be a published Change Proposal.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Multi Document Change Proposal. | The Change Proposal is created successfully. |
2 | Navigate to the `Change Proposal Details` page for the Change Proposal created in step 1. | The `Change Proposal Details` page is shown. The newly created revision is shown within the `Revisions` panel. |
3 | Examine the `Comments Sheets` panel. | The `New MD Comment` button is shown underneath the `Comment Sheets for Entire Multi Document Group` header. |
4 | Click on the `New MD Comment` button. | The `New Comment` screen is shown. |
5 | Select a `Classification` and `Releasability`, and click the `Create` button. | The user is taken to the `Comment Sheet Details` page. |
6 | Examine the `Associated Change Proposal(s)` field within the `Summary` panel. | The number of the Change Proposal created in step 1 is shown. |
7 | Examine the `Revisions` panel. | No revisions are shown within the `Revisions` panel. |
8 | Examine the `Comment Sheet Number` field within the `Summary` panel. | The number is structured in the following way: `{Group Abbreviation}-{SD(Number)}-{Nation Abbreviation}-C-{Meeting Number}`. |
9 | Return to the `Change Proposal Details` page for the Change Proposal created in step 1. | The `Change Proposal Details` page is shown. |
10 | Examine the table underneath the `Comment Sheets for Entire Multi Document Group` header. | The table contains the Comment Sheet created in step 5. |

#### 4.6.3 Comment Sheets - Edit

Ensure that a user can edit a Comment Sheet that has been submitted to a Change Proposal.

> Prerequisites: The user must have the `Change Proposal Comment Sheets: View Drafts` and the `Change Proposal Comment Sheets: Generate New Comment Sheets` permissions. The Comment Sheet must be in the `Draft` state.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Comment Sheet for a Change Proposal. | The Comment Sheet is created successfully. |
2 | Navigate to the `Change Proposal Details` page for the Change Proposal that the Comment Sheet was created for. | The `Change Proposal Details` page is shown. The newly created Comment Sheet is shown within the `Comment Sheets` panel. |
3 | Click on the `Details` button within the `Status` column for the Comment Sheet created in step 1. | The `Comment Sheet Details` page is shown. |
4 | Click on the `Edit` button within the `Draft Revision` panel. | A Word Document is downloaded. |
5 | Examine the Word Document downloaded in step 4. | The document is constructed using the `Comment Sheet` template. |

#### 4.6.4 Comment Sheets - Check In

Ensure that a user can check in a Comment Sheet that has been submitted to a Change Proposal.

> Prerequisites: The user must have the `Change Proposal Comment Sheets: View Drafts`, `Change Proposal Comment Sheets: Generate New Comment Sheets` and the `Change Proposal Comment Sheets: Check Out/In Draft` permissions. The Comment Sheet must be checked out to the user.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Comment Sheet for a Change Proposal. | The Comment Sheet is created successfully. |
2 | Navigate to the `Change Proposal Details` page for the Change Proposal that the Comment Sheet was created for. | The `Change Proposal Details` page is shown. The newly created Comment Sheet is shown within the `Comment Sheets` panel. |
3 | Click on the `Details` button within the `Status` column for the Comment Sheet created in step 1. | The `Comment Sheet Details` page is shown. |
4 | Make sure that the document is checked out to the current user, and click the `Check In` button. | The `Check In` page is shown. |
5 | Select a document via the `Document Field` upload button. Enter a `Check In Message` value, and click the `Check In` button. | An email is sent to all users of the Releasability nation for the document within the group, stating that a document was checked in. The `Comment Sheet Details` page is shown. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 4.6.5 Comment Sheets - Discard Check Out

Ensure that a user can discard the check out for a document that has been submitted to a Change Proposal.

> Prerequisites: The user must have the `Change Proposal Comment Sheets: View Drafts`, `Change Proposal Comment Sheets: Generate New Comment Sheets` and the `Change Proposal Comment Sheets: Check Out/In Draft` permissions. The Comment Sheet must be checked out to the user.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Comment Sheet for a Change Proposal | The Comment Sheet is created successfully. |
2 | Navigate to the `Change Proposal Details` page for the Change Proposal that the Comment Sheet was created for. | The `Change Proposal Details` page is shown. The newly created Comment Sheet is shown within the `Comment Sheets` panel. |
3 | Click on the `Details` button within the `Status` column for the Comment Sheet created in step 1. | The `Comment Sheet Details` page is shown. |
4 | Make sure that the document is checked out to the current user, and click the `Discard Check Out` button. | An email is sent to all users of the Releasability nation for the document within the group, stating that a document was checked in. The `Comment Sheet Details` page is shown. |
5 | Examine the `Check Out Status` field within the `Draft Revision` panel. | The status is set to `Checked In`. |
6 | Examine the `Publish Status` field within the `Draft Revision` panel. | The status is set to `Not Published`. |

#### 4.6.6 Comment Sheets - Request Publish

Ensure that a user can publish a Comment Sheet for a document that has been submitted to a Change Proposal.

> Prerequisites: The user must have the `Change Proposal Comment Sheets: View Drafts`, `Change Proposal Comment Sheets: Generate new Comment Sheets`, `Change Proposal Comment Sheets: Check Out/In Draft` and the `Change Proposal Comment Sheet: Request Publish` permissions. The Comment Sheet must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Comment Sheet for a Change Proposal. | The Comment Sheet is created successfully. |
2 | Navigate to the `Change Proposal Details` page for the Change Proposal that the Comment Sheet was created for. | The `Change Proposal Details` page is shown. The newly created Comment Sheet is shown within the `Comment Sheets` panel. |
3 | Click on the `Details` button within the `Status` column for the Comment Sheet created in step 1. | The `Comment Sheet Details` page is shown. |
4 | Click on the `Request Publish` button. | An email is sent to the users with the `Head of Delegation` role. |
5 | Examine the `Publish Status` field within the `Draft Revision` panel. | The status is set to `Awaiting Head of Delegation Approval`. |

#### 4.6.7 Comment Sheets - Approve Publish

Ensure that a user can approve a request for publishing for a Comment Sheet that has been submitted to a Change Proposal.

> Prerequisites: The user must have the `Change Proposal Comment Sheets: View Drafts`, `Change Proposal Comment Sheets: Generate new Comment Sheets`, `Change Proposal Comment Sheets: Check Out/In Draft` and the `Change Proposal Comment Sheet: Publish or Reject Change Proposal Comment Sheets` permissions. The Comment Sheet must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Comment Sheet for a Change Proposal. | The Comment Sheet is created successfully. |
2 | Navigate to the `Change Proposal Details` page for a Change Proposal that has had a Comment Sheet checked in to it. A user must have requested publishing for the Comment Sheet previously. The `Change Proposal Details` page is shown. |
3 | Click on the `Details` button within the `Status` column for the Comment Sheet created in step 1. | The `Comment Sheet Details` page is shown. |
4 | Examine the `Publish Status` field within the `Draft Revision` panel. | The status is set to `Awaiting Head of Delegation Approval`. |
5 | Click on the `Publish` button. | An email is sent to all users of the Releasability nation for the document within the group, stating that document was checked in. | The `Comment Sheet Details` page is shown. |
6 | Examine the `Revisions` panel. | The revision published in step 5. |

#### 4.6.8 Comment Sheets - Reject Publish

Ensure that a user can reject a request for publishing for a Comment Sheet that has been submitted to a Change Proposal.

> Prerequisites: The user must have the `Change Proposal Comment Sheets: View Drafts`, `Change Proposal Comment Sheets: Generate new Comment Sheets`, `Change Proposal Comment Sheets: Check Out/In Draft` and the `Change Proposal Comment Sheet: Publish or Reject Change Proposal Comment Sheets` permissions. The Comment Sheet must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Comment Sheet for a Change Proposal. | The Comment Sheet is created successfully. |
2 | Navigate to the `Change Proposal Details` page for a Change Proposal that has had a Comment Sheet checked in to it. A user must have requested publishing for the Comment Sheet previously. The `Change Proposal Details` page is shown. |
3 | Click on the `Details` button within the `Status` column for the Comment Sheet created in step 1. | The `Comment Sheet Details` page is shown. |
4 | Examine the `Publish Status` field within the `Draft Revision` panel. | The status is set to `Awaiting Head of Delegation Approval`. |
5 | Click on the `Reject` button. | A modal is shown requesting a reason for rejection. |
6 | Click the `Reject Draft` button without entering a `Reason for Rejection`. | A validation message is shown stating that the Reason for Rejection field is required. |
7 | Enter a `Reason for Rejection` and click the `Reject Draft` button. | An email is sent to the user requesting the publish of the Comment Sheet, stating that the Comment Sheet was rejecting, and stating the reason. The `Comment Sheet Details` page is shown. |
8 | Examine the `Publish Status` within the `Draft Revision` panel. | The status is set to `Not Published`. |

### 4.7 Collaborations

These tests ensure that Collaboration Management for documents works as intended.

> Prerequisites: In order for a Collaboration to be started, the document must be checked in and not published. The collaboration can be started by any user of the group that the document is in draft for.

#### 4.7.1 Start Collaboration

Ensures that a user can start a Collaboration, adding users as collaborators.

> Prerequisites: In order for a user to be a collaborator, they must not be able to edit the document already. For example, all users within the group that the document has been created in will not be able to be added as collaborators, as they can already edit the document. Also, the user starting the collaboration must also

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a document and discard/check in the checkout. | The document is created and checked in successfully. |
2 | Navigate to the `Document Details` page for the document created in step 1. | The `Document Details` page is shown. The `Start Collaboration` button is shown within the `Draft Revision` panel footer. |
3 | Click on the `Start Collaboration` button. | The `New Collaboration Details` modal is shown. |
4 | Without adding a collaborator, click on the `Start` button. | An error message is shown stating that the collaboration cannot start without collaborators. |
5 | Remove the `End Date` field. Click the `Start` button. | An error message is shown stating that the `End Date` field is required. |
6 | Set the `End Date` to be before the current date. Click the `Start` button. | An error message is shown stating that the `End Date` cannot be before the current date and time. |
7 | Within the `Collaborators` field, enter the name of a user that is already within the group the document is for. | The name of the user is not shown, as they are already editors of the document. |
8 | Within the `Collaborators` field, enter the name of a user that is not a member of the group. For example, if the user's name is `Jonathan`, enter the characters `Jo`. | A drop-down list of users is shown, matching the characters entered. |
9 | Select a user within the drop down list provided. | The user's name is populated inside the `Collaborator` field. |
10 | Click the `+` button. | The Collaborator is added to the list of collaborators. |
11 | Click on the `-` button next to the name of the collaborator added in step 10. | The collaborator is removed from the list of collaborators. |
12 | Re-add the collaborator, and enter a collaboration message. Enter an `End Date` that is in the future, and click the `Start` button. | An email is sent to the collaborators, and the user that started the collaboration. The email indicates that the collaboration was started. The `Document Details` page is shown once more. |
13 | Examine the `Publish Status` field within the `Draft Revision` panel. | The `Publish Status` is set to `Under Collaboration`. |
14 | Examine the `Collaborators` field. | The Collaborators selected for the collaboration are shown. |
15 | Examine the `Collaboration Messages` panel. | The message entered in step 12 is shown as the first collaboration message. |

#### 4.7.2 Collaboration Access Rights

Ensures that a user with the `Read Only` or `Read / Write` Access Rights within a collaboration can only view or edit the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a collaboration on a draft document, and add a collaborator with the `Read Only` access rights. | The Collaboration is created successfully. |
2 | Log in as the collaborator specified in step 1. | The `Documents you have been invited to collaborate on` panel shows the collaboration created in step 1. |
3 | Click on the `File Name` link for the collaboration created in step 1. | The `Document Details` page is shown. |
4 | Examine the `Draft Revision` panel. | The `View` button is present, as the user has `Read Only` access rights. |
5 | Click on the `View` button. | A document is downloaded. |
6 | Examine the document downloaded in step 5. | The document is the document that is in draft. |
7 | Create another collaboration, and add a collaborator with the `Read/Write` access rights. | The Collaboration is created successfully. |
8 | Log in as the collaborator specified in step 7. Navigate to the `Document Details` page for the collaboration. |
9 | Examine the `Publish Status` field within the `Draft Revision` panel. | The `Publish Status` is set to `Under Collaboration`. |
10 | Examine the `Draft Revision` panel. | The panel contains the `View` and `Check Out` buttons. |
11 | Click the `View` button within the `Draft Revision` panel. | A document is downloaded.
12 | Examine the document downloaded in step 11. | The document is the draft document that is being collaborated on. |
13 | Click the `Check Out` button within the `Draft Revision` panel. | The document is checked out to the user, and the `Draft Revision` panel is updated with an `Edit` and `Check In` button. |

#### 4.7.3 Add Collaboration Message

Ensures that a user that is part of the collaboration can add a collaboration message.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for a document that the user is part of a collaboration for. | The `Document Details` page is shown. |
2 | Within the `Collaboration Messages` panel, click the `Add Message` button. | A modal is shown for adding a message to the collaboration. |
3 | Click the `Save` button, without adding any content to the `Message` field. | An error message is shown stating that the `Message` field is required. |
4 | Enter content into the `Message` field and click the `Save` button. | An email is sent to the members of the collaboration that a message has been added. |
5 | Examine the `Collaboration Messages` panel. | The message saved in step 4 is shown within the panel. The content, user and time is shown within the message body. |

#### 4.7.4 End Collaboration

Ensures that a user that started the collaboration can end the collaboration.

> Prerequisites: The user must be the user that started the collaboration.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the creator of a collaboration. | The home screen is shown. |
2 | Examine the `Documents you have opened for collaboration` panel. | All of the collaborations that the user has started are shown. |
3 | Click on the `File Name` for a collaboration that has already been started. |
4 | Navigate to the `Document Details` page for a document that the user started the collaboration for. | The `Document Details` page is shown. |
5 | Within the `Draft Revision` panel, click the `Stop Collaboration` button. | A modal is shown confirming the stoppage of the collaboration. |
6 | Click the `Stop Collaboration` button. | An email is sent to all collaborators stating that the collaboration has been ended. |
7 | Create a new collaboration, and log in as one of the collaborators. Check out the document. Log back in as the user who started the collaboration. Navigate to the `Change Proposal Details` page for the document. | The `Document Details` page is shown. |
8 | Click on the `Stop Collaboration` button. | The `Stop Collaboration` modal is shown. A warning is shown stating that the revision is currently checked out. |
9 | Click on the `Notify Collaborator` button. | An email is sent to the collaborator that has the document checked out, stating that the originator wishes to close the collaboration. The user is returned to the `Document Details` page. |
10 | Click on the `Stop Collaboration` button. Within the modal, click the `Discard` button. | An email is sent to all collaborators that the collaboration has ended. The user is returned to the `Document Details` page. |
11 | Examine the `Draft Revision` panel. | The `Publish Status` is set to `Not Published`, and the `Start Collaboration` button is present, as the collaboration has finished. |

### 4.8 My Submissions

These tests ensure that the `My Submissions` page is updated with the submissions for a group.

> Prerequisites: The user must have the relevant permissions to upload, request publish and approve a document. A meeting must be open to view the submissions at the meeting. Review previous tests for more information on how to create, request publishing, and publish a document.

#### 4.8.1 Change Proposals - Draft

Ensures that a Change Proposal that is placed into the Draft status is shown within the `Change Proposals` section in the `My Submissions` page.

> Prerequisites: The user must have the permissions to create a Change Proposal.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a new Change Proposal. | The Change Proposal is created successfully. |
2 | Navigate to the `My Submissions` page, found within the navigation bar for the group on the left side of the screen. | The `My Submissions` page is shown. |
3 | Examine the `Draft - Change Proposals` section. | The Change Proposal created in step 1 is included within the list of Change Proposals. |

#### 4.8.2 Change Proposals - Approval Pending

Ensures that a Change Proposal that is placed into the Approval Pending status is shown within the `Change Proposals` section in the `My Submissions` page.

> Prerequisites: The user must have the permissions to create a Change Proposal and to request publishing of a Change Proposal.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a Change Proposal, and request publish for the document. | The document is created successfully, and an email is sent to the Head of Delegation for the group. |
2 | Navigate to the `My Submissions` page. | The `My Submissions` page is shown. |
3 | Examine the `Approval Pending - Change Proposals` section. | The Change Proposal that was requested publishing in step 1 is included within the list of Change Proposals. |
4 | Reject the Change Proposal created in step 1. Navigate back to the `My Submissions` page. | The Change Proposal has been removed from the `Approval Pending` section, and placed into the `Draft` section. |

#### 4.8.3 Change Proposals - Approved

Ensures that a Change Proposal that is published is shown within the `Change Proposals` section in the `My Submissions` page.

> Prerequisites: The user must have the permissions to create a Change Proposal, to request publishing of a Change Proposal, and to publish a Change Proposal.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Change Proposal. | The Change Proposal is created successfully. |
2 | Navigate to the `My Submissions` page. | The `My Submissions` page is shown. |
3 | Examine the `Approved` section. | The Change Proposal that was approved is included within the list of Change Proposals. |

#### 4.8.4 Comment Sheets - Draft

Ensures that a Comment Sheet that is placed into the Draft status is shown within the `Comment Sheets` section in the `My Submissions` page.

> Prerequisites: The user must have the permissions to create a Comment Sheet.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Change Proposal. Raise a draft Comment Sheet against the Change Proposal. | The Change Proposal and corresponding Comment Sheet is created successfully. |
2 | Navigate to the `My Submissions` page, found within the navigation bar for the group on the left side of the screen. | The `My Submissions` page is shown. |
3 | Examine the `Draft - Comment Sheets` section. | The Comment Sheet created in step 1 is included within the list of Change Proposals. |

#### 4.8.5 Comment Sheets - Approval Pending

Ensures that a Comment Sheet that is placed into the Approval Pending status is shown within the `Comment Sheets` section in the `My Submissions` page.

> Prerequisites: The user must have the permissions to create a Comment Sheet and to request publishing of a Comment Sheet.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Change Proposal. Raise a draft Comment Sheet against the Change Proposal and request publish for the Comment Sheet. | The document is created successfully, and an email is sent to the Head of Delegation for the group. |
2 | Navigate to the `My Submissions` page. | The `My Submissions` page is shown. |
3 | Examine the `Approval Pending - Comment Sheets` section. | The Comment Sheet that was requested publishing in step 1 is included within the list of Comment Sheets. |
4 | Reject the Comment Sheet created in step 1. Navigate back to the `My Submissions` page. | The Comment Sheet has been removed from the `Approval Pending` section, and placed into the `Draft` section. |

#### 4.8.6 Comment Sheets - Approved

Ensures that a Comment Sheet that is published is shown within the `Comment Sheet` section in the `My Submissions` page.

> Prerequisites: The user must have the permissions to create a Comment Sheet, to request publishing of a Comment Sheet and to publish a Comment Sheet

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Change Proposal. Raise and publish a Comment Sheet against the Change Proposal. | The Change Proposal and Comment Sheet are created successfully. |
2 | Navigate to the `My Submissions` page. | The `My Submissions` page is shown. |
3 | Examine the `Approved` section. | The Comment Sheet that was approved is included within the list of Comment Sheets. |

#### 4.8.7 Documents - Draft

Ensures that a document that is placed into the Draft status is shown within the `Documents` section in the `My Submissions` page. A `Document` is classed as any document that is *Not* a Change Proposal or Comment Sheet.

> Prerequisites: The user must have the permissions to create a standard Document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a document (For example, a Working Paper), and leave it in the `Draft` status. | The document is created successfully. |
2 | Navigate to the `My Submissions` page, found within the navigation bar for the group on the left side of the screen. | The `My Submissions` page is shown. |
3 | Examine the `Documents` section. | The document created in step 1 is included within the list of documents. |

#### 4.8.8 Documents - Approval Pending

Ensures that a document that is placed into the Approval Pending status is shown within the `Documents` section in the `My Submissions` page. A `Document` is classed as any document that is *Not* a Change Proposal or Comment Sheet.

> Prerequisites: The user must have the permissions to create a standard Document and to request publishing of a Document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Document. | The document is created successfully, and an email is sent to the Head of Delegation for the group. |
2 | Navigate to the `My Submissions` page. | The `My Submissions` page is shown. |
3 | Examine the `Approval Pending - Documents` section. | The document that was requested publishing in step 1 is included within the list of document. |
4 | Reject the document created in step 1. Navigate back to the `My Submissions` page. | The Comment Sheet has been removed from the `Approval Pending` section, and placed into the `Draft` section. |

#### 4.8.9 Documents - Approved

Ensures that a document that is published is shown within the `Documents` section in the `My Submissions` page.

> Prerequisites: The user must have the permissions to create a document, to request publishing of a document and to publish a document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Document. | The document is created successfully. |
2 | Navigate to the `My Submissions` page. | The `My Submissions` page is shown. |
3 | Examine the `Added Since Last Meeting` section. | The document that was approved is included within the list of Documents. |

### 4.9 Change Proposals Search

These tests ensure that the `Change Proposals` search functionality functions as intended. The `Change Proposal` search page can be found within the group section in the left sidebar.

The page allows users of a group to search for all Change Proposals that were published, and provide search criteria to filter down the results.

> Prerequisites: To access the `Change Proposal Search` page, the user must be logged in as a member to which the Change Proposals were

#### 4.9.1 Search - Change Proposal Number

Ensures that a Change Proposal can be searched for via its `Change Proposal Number` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposals` search page, accessible in the left hand navigation bar. | The `Change Proposals` page is shown. |
2 | Enter a partial `Change Proposal Number` value, for example, `141`. Click the `Search` button. | All Change Proposal documents with that partial change proposal number are shown. |

#### 4.9.2 Search - Meeting

Ensures that a Change Proposal can be searched for via its `Meeting` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposals` search page, accessible in the left hand navigation bar. | The `Change Proposals` page is shown. |
2 | Clear all other query options, and click on the `Meeting` search field. | A drop-down list is shown of all meetings that have been held within the CMS for the group. |
3 | Select a Meeting, and click the `Search` button. | All Change Proposal documents that were submitted at the meeting selected are shown. |

#### 4.9.3 Search - Title

Ensures that a Change Proposal can be searched for via its `Title` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposals` search page, accessible in the left hand navigation bar. | The `Change Proposals` page is shown. |
2 | Clear all other query options, and enter a partial `Title` value, for example, `Aircraft`. Click the `Search` button. | All Change Proposal documents that contains the `Title` value entered are shown. |

#### 4.9.4 Search - Configuration Item

Ensures that a Change Proposal can be searched for via its `Configuration Item` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposals` search page, accessible in the left hand navigation bar. | The `Change Proposals` page is shown. |
2 | Clear all other query options, and click on the `Configuration Item` search field. | A drop-down list is shown of all Configuration Items that have been created within the CMS for the group. |
3 | Select a Configuration Item, and click the `Search` button. | All Change Proposal documents that were submitted against the Configuration Item selected are shown. |

#### 4.9.5 Search - Incorporated In

Ensures that a Change Proposal can be searched for via its `Incorporated In` field. The `Incorporated in` field is defined as the `Edition` of the `Configuration Item` selected.

 Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposals` search page, accessible in the left hand navigation bar. | The `Change Proposals` page is shown. |
2 | Clear all other query options, and select a `Configuration Item` that contains Editions. Click on the `Incorporated In` query field. | The drop-down list is populated with the Editions for the Configuration Item. |
3 | Select an `Incorporated In` value. Click the `Search` button. | All Change Proposal documents that were submitted against the Edition selected are shown. |

#### 4.9.6 Search - Originator

Ensures that a Change Proposal can be searched for via its `Originator` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposals` search page, accessible in the left hand navigation bar. | The `Change Proposals` page is shown. |
2 | Clear all other query options, and click on the `Originator` search field. | A drop-down list is shown of all Originator nations that have been created within the CMS for the group. |
3 | Select an Originator, and click the `Search` button. | All Change Proposal documents that were submitted against the Originator selected are shown. |

#### 4.9.7 Search - Section

Ensures that a Change Proposal can be searched for via its `Section` field. The `Section` is the voting status of the document, assigned by the Group Manager.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposals` search page, accessible in the left hand navigation bar. | The `Change Proposals` page is shown. |
2 | Clear all other query options, and click on the `Sections` search field. | A list of Sections are shown within the drop down list, in the following order:<br>1. B<br>2. C<br>3. D<br>4. E<br>5. H<br>6. F<br>7. I<br>8. G<br>9. W. |

#### 4.9.8 Search - Create Change Proposal

Ensures that clicking the `Create Change Proposal` button navigates the user to the `Create Document` page.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposals` search page, accessible in the left hand navigation bar. | The `Change Proposals` page is shown. |
2 | Click on the `Create Change Proposal` button. | User is taken to the `Create Document` page. |
3 | Examine the `Selected Group` field. | The group is set to the current group. |
4 | Examine the `Selected Document Type` field. | The `Document Type` is set to `Change Proposal`. |

### 4.10 Documents Search

These tests ensure that the Document Search functionality is functioning as intended.

A `Document` is classified as a document that is *not* an AC322 Document submission, or a Change Proposal submission.

The `Document` search page can be found within the group section of the navigation bar on the left side of the screen.

> Prerequisites: In order for the documents to be shown within the `Documents` page, the document must be published.

#### 4.10.1 Search - Title

Ensures that a Document can be searched for via its `Title` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document` search page. | The `Document` search page is shown. |
2 | Enter a partial value into the `Title` field. For example, `Platform`. Click the `Search` button. | All documents with the value entered within the title are shown. |

#### 4.10.2 Search - Meeting

Ensures that a Document can be searched for via its `Meeting` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document` search page. | The `Document` search page is shown. |
2 | Click on the `Meeting` drop-down list. | The drop down list is populated with all Meetings that have been held within the CMS. |
3 | Select a `Meeting` value. Click the `Search` button. | All documents that have been submitted to the Meeting selected are shown. |

#### 4.10.3 Search - Originator

Ensures that a Document can be searched for via its `Originator` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document` search page. | The `Document` search page is shown. |
2 | Click on the `Originator` drop-down list. | The drop-down list is populated with all Originators that are configured within the CMS. |
3 | Select an `Originator` value. Click the `Search` button. | All documents that have been submitted by the Originator selected are shown.

#### 4.10.4 Search - Types

Ensures that a Document can be searched for via its `types` field.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document` search page. | The `Document` search page is shown. |
2 | Click on the `Types` drop-down list. | The drop-down list is populated with all document types, excluding AC322 and Change Proposals. |
3 | Select a `Type` value. Click the `Search` button. | All documents that have been submitted with the type selected are shown. |

## 5 Voting Management

These tests ensure that the Voting Management module functions as intended throughout the NATO CMS.

Voting can only occur on Change Proposal Documents. The ability to manage the Voting Period, view Voting Information and to cast votes, is controlled by the Permissions Matrix. By default, the permissions are as follows:

Role | Manage Voting Period | Cast Vote | View Voting Information | Manage Movements
:--|:-:|:-:|:-:|:-:
Administrator | No | No | Yes | No
Group Manager | Yes | Yes | Yes | Yes
Head of Delegation | No | Yes | Yes | No
User | No | No | Yes | No
Limited Head of Delegation | No | No | Yes | No
Limited User | No | No | Yes | No
Industry | No | No | Yes | No

Voting is only available to Nations that are part of the NATO Organisation. Data Link Support Staff users cannot vote on documents.

### 5.1 Voting Periods

Ensures that a user can manage the Voting Period that the documents are submitted to.

#### 5.1.1 Edit Document Association End

Ensures that a user with the `Voting: Manage Voting Periods` permission can edit the `Document Association End Date` of a meeting.

The `Document Association End Date` value indicates whether a Document submitted within the date period is automatically submitted for Voting.

If the document is not submitted within the `Document Association End Date` value, then it must be manually added to the Voting Period for Voting.

> Prerequisites: A meeting must be open for the `Document Association End` value to be changed for the meeting. The user must have the `Voting: Manage Voting Periods` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user with the `Voting: Manage Voting Periods` permission, navigate to the `Voting Management` page. The page can be found in the left navigation bar, under the `(Group Name) Manager` section. | The `Voting Management` page is shown. |
2 | Examine the `Details` table. | The table contains the details of the current Voting Period, and the `Document Voting Association End` date. |
3 | Examine the `Documents` table. | The table contains the Documents that are currently available for Voting. |
4 | Within the `Details` table, click on the `Edit Voting Period` link. | The `Edit Voting Period` page is shown. |
5 | Change the `Document Voting Association End` value to be before the current date. Click the `Save Changes` button. | The `Voting Management` page is shown. |
6 | Create and publish a Change Proposal document. Make a note of the document number. Return to the `Voting Management` page. | The Change Proposal is created successfully, but it is not added to the `Documents` table. This is because the document was not submitted within the `Document Association End` period. |
7 | Return to the `Voting Management` page. Click on the `Edit Voting Period` link. | The `Edit Voting Period` page is shown. |
8 | Change the `Document Voting Association End` value to be after the current date. Click the `Save Changes` button. | The `Voting Management` page is shown. |
9 | Create and publish a Change Proposal document. Make a note of the document number. Return to the `Voting Management` page. | The Change Proposal is created successfully. The Change Proposal can be found within the `Documents` table, as it was submitted during the `Document Association End Date`. |

#### 5.1.2 Edit Voting Period End

Ensures that a user with the `Voting: Manage Voting Periods` permission can edit the `Voting Period` of a meeting.

The `Voting Period` `Start` and `End` date values denote whether a Vote can be cast on the document.

> Prerequisites: A meeting must be open for the `Voting Period Start` and `Voting Period End` values to be changed for the meeting. The user must have the `Voting: Manage Voting Periods` permission. A second user must have the `Voting: Vote on Change Proposals` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user with the `Voting: Manage Voting periods` permission, navigate to the `Voting Management` page. The page can be found in the left navigation bar, under the `(Group Name) Manager` section. | The `Voting Management` page is shown. |
2 | Within the `Details` table, click on the `Edit Voting Period` link. | The `Edit Voting Period` page is shown. |
3 | Change the `Period End` value to be before the current date. Click the `Save Changes` button. | The `Voting Management` page is shown. The `Period End` field within the `Details` table is updated with the value provided. |
4 | Make sure that Change Proposals are present within the `Documents` table. This can be achieved through automatic association `(See Previous Test)` or manual association `(See test 5.1.3)`. Log in as a user with the `Voting: Vote on Change Proposals` permission, and has a Nationality of a Nation that is of the NATO organisation. Click on the `Cast Votes` link, found within the left side navigation bar. | The `Cast Votes` page is shown. |
5 | Examine the table shown within the page. | No documents are shown, as the Voting Period for the meeting has passed. |
6 | Return to the `Voting Management` page, and modify the `Period End` value to be later than the current date. As a user with the required permissions, log in and navigate to the `Cast Votes` page. | The `Cast Votes` page is shown. |
7 | Examine the table shown within the page. | The documents that were selected for Voting are now shown, as the current date is before the `Voting Period End` value. |

#### 5.1.3 Add Document To Voting Period

Ensures that a user with the `Voting: Manage Voting Periods` permission can manually associate a Change Proposal to a Voting Period.

When a document cannot be associated to the Meeting, due to the `Document Voting Association` being earlier than the current date, the document can be manually assigned to the Meeting.

The `Period End` for the meeting must still be later than the current date, in order to vote on the manually added Change Proposal.

> Prerequisites: A meeting must be open for the `Voting Period Start` and `Voting Period End` values to be changed for the meeting. The user must have the `Voting: Manage Voting Periods` permission. A second user must have the `Voting: Vote on Change Proposals` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a user with the `Voting: Manage Voting periods` permission, navigate to the `Voting Management` page. The page can be found in the left navigation bar, under the `(Group Name) Manager` section. | The `Voting Management` page is shown. |
2 | Within the `Details` table, click on the `Edit Voting Period` link. | The `Edit Voting Period` page is shown. |
3 | Change the `Document Voting Association` value to before the current date. Click the `Save Changes` button. | The `Voting Management` page is shown. The `Document Voting Association End` field within the `Details` table is updated with the value provided. |
4 | Create and publish a Change Proposal document. Return back to the `Voting Management` page. | The `Voting Management` page is shown. |
5 | Examine the `Documents` table. | The Change Proposal created in step 4 is not included within the list of Documents, as it is not automatically associated. |
6 | Click on the `Add Document to Voting Period` button. | A list of documents that are published, but not up for voting, are shown. |
7 | Find the Change Proposal created in step 4. Click on the `Add To Votes` check box. Click on the `Submit Documents For Voting` button. | The `Voting Management` page is shown. |
8 | Examine the `Documents` table. | The Change Proposal added to `Votes` in step 7 is shown within the `Documents` table. |
9 | Log in as a user with the `Voting: Vote on Change Proposals` permission. Navigate to the `Cast Votes` page. | The `Cast Votes` page is shown, with a list of Change Proposals to vote on. |
10 | Examine the list of Change Proposals displayed. | The Change Proposal manually added to the meeting in step 7 is shown. |

### 5.2 Casting Votes

These tests ensure that Casting Votes module functions as intended.

Votes can be cast by users of any Nation that is part of the NATO organisation. The user must have the `Voting: Vote on Change Proposals` permission.

#### 5.2.1 Cast Vote - Non NATO Nation

Ensures that a user that is not of a NATO associated Nation cannot vote on NATO Change Proposals.

> Prerequisites: The user must not be of a NATO associated Nation (For example, `Ireland`). The user must have the `Voting: Vote on Change Proposals` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `Voting Management` module, make sure that multiple Change Proposals are added to the Voting Period. | Multiple Change Proposals are added to the Voting Period. |
2 | Log in as a user that is not of a NATO associated Nation, and has the `Voting: Vote on Change Proposals` permission. Navigate to the `Cast Votes` page. | The `Cast Votes` page is shown. |
3 | Examine the `Cast Votes` page. A message is shown stating that there are no Documents awaiting votes. |

#### 5.2.2 Cast Vote - NATO Nation

Ensures that a user that is of a NATO associated Nation can vote on NATO Change Proposals.

> Prerequisites: The user must be of a NATO associated Nation (For example, `United Kingdom`). The user must have the `Voting: Vote on Change Proposals` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `Voting Management` module, make sure that multiple Change Proposals are added to the Voting Period. | Multiple Change Proposals are added to the Voting Period. |
2 | Log in as a user that is of a NATO associated Nation, and has the `Voting: Vote on Change Proposals` permission. Navigate to the `Cast Votes` page. | The `Cast votes` page is shown. |
3 | Examine the table shown under the `Documents Awaiting Votes` header. | A list of Change Proposals that are active within the Voting Period are shown. |
4 | Click on the `Cast Votes` button, without selecting a Vote. | An error message is shown stating that at least 1 vote must be selected to proceed. \
5 | Select a Vote for a Change Proposal, for example, `C`. Make a note of the Change Proposal that the vote is being made for. Click the `Cast Votes` button. | A confirmation page is shown stating the vote that has been made. |
6 | Do not select a Vote, and click the `Confirm Vote(s)` button. A confirmation modal is shown, stating how many votes are confirmed. Click the `Yes` button. | A message is shown stating that no votes have been confirmed. |
7 | Confirm the vote, by clicking on the `Confirmed` check-box for the Change Proposal. Click the `Yes` button within the confirmation modal. | The `Cast Votes` page is shown. |
8 | Examine the vote section for the Change Proposal voted on in step 7. | The table cell containing the vote has been coloured green. Previous options (For example, `B` for a `C` vote), are coloured grey. |
9 | Examine the `Current Vote` column value for the Change Proposal voted on in step 7. | The value is changed to the vote confirmed in step 7. |

### 5.3 Movements

These tests ensure that the Movements module functions as intended within the CMS.

Movements are assigned to a Change Proposal, typically at the end of a Meeting, to show what `Section` the document is in. This is often decided by the votes of each Nation within the group.

#### 5.3.1 Adding a Movement

Ensures that the user can view and add Movement information.

> Prerequisites: A meeting has been opened. The user must have the `Change Proposals: Manage Movements` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Change Proposal document. Navigate to the `Change Proposal Details` page for the document. Examine the `Movements` section. | A single Movement is present, with the `Section` `B` assigned to it. This is the first `Section` that a Change Proposal is assigned by default. |
2 | Click on the `New Movement` button. | The `New Movement` modal is shown. |
3 | Click the `Add` button, without changing any field values. | An error message is shown stating that the user must select a Movement and a Meeting. |
4 | Click on the `Movement` drop down list. | The possible Movement values are shown, in the following order: `B`, `C`, `D`, `E`, `F`, `G`, `H`, `I`, `W`. |
5 | Click on the `Meeting` drop down list. | The Meetings that have been held for the group within the CMS are shown. |
6 | Select the current `Meeting`, and select the `C` Movement. Click on the `Add` button. | The modal is hidden, and the user is returned to the `Change Proposal Details` page. |
7 | Examine the `Movements` section. | The Movement added in step 6 is shown within the table. |
8 | Navigate to the `Change Proposal Search` page, found via the `Change Proposals` link via the navigation bar on the left side of the screen. | The `Change Proposals` search page is shown. |
9 | Search for the Change Proposal that the Movement was created against in step 6. | The Change Proposal's details are shown within the `Results` table. |
10 | Examine the `Section` value for the Change Proposal. | It is set to the value of the Movement assigned in step 6. |

#### 5.3.2 Deleting a Movement

Ensures that the user can delete Movement information.

> Prerequisites: A meeting has been opened. The Change Proposal that the deletion of a Movement will occur for must have a Movement assigned to it. The user must have the `Change Proposals: Manage Movements` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Change Proposal document. Add a Movement to the Change Proposal of Section `C`. | The Change Proposal and associated Movement are created successfully. |
2 | Return to the `Change Proposal Details` page for the Change Proposal created in step 1. Within the `Movements` section, click on the `Delete` button for the `Movement` associated in step 1, containing the `Section` value of `C`. | A confirmation page is shown, confirming the deletion of the Movement. |
3 | Click on the `Delete` button. | The user is returned to the `Change Proposal Details` page. |
4 | Examine the `Movements` section. | The Movement deleted in step 3 is not shown within the list of Movements. |
5 | Navigate to the `Change Proposal Search` page, found via the `Change Proposals` link via the navigation bar on the left side of the screen. | The `Change Proposals` search page is shown. |
6 | Search for the Change Proposal that the Movement was deleted for in step 3. | The Change Proposal's details are shown within the `Results` table. |
7 | Examine the `Section` value for the Change Proposal. | It is set to the Movement before the Movement that was deleted. In this case - `B`. |

#### 5.3.3 Change Proposal Status Record - View

Ensures that the user can view the `Change Proposal Movement Record` page.

The Change Proposal Status Record page indicates the Change Proposals that are associated to the Meeting, and the current Movements that are associated to it.

> Prerequisites: A meeting has been opened, and Change Proposals are associated to it. The user must have the `Documents: View Change Proposal Movement Record` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposal Movement Record` page, found via the `Change Proposal Status Record` link within the left navigation bar. | The `Change Proposal Movement Record` page is shown. |
2 | Examine the `Single Document Change Proposals` section. | The section is completed with Change Proposals that are raised against an individual Configuration Item. |
3 | Examine the `Section At Last Meeting` column for a Change Proposal. | The column contains the `Movement` associated to the Change Proposal at the last meeting. |
4 | Examine the `Online Voting Status` column for a Change Proposal. | The `Status` is the lowest vote made against the Change Proposal. For example, if Nation 1 were to vote `C`, and Nation 2 were to vote `B`, the `Status` would be set to `B`. |
5 | Examine the `Last Movement in Meeting Period` column for a Change Proposal. | The previous Movement made is shown within the column. |

#### 5.3.4 Change Proposal Status Record - Download Word Document

Ensures that the user can download a Word Document copy of the `Change Proposal Movement Record` page.

> Prerequisites: A meeting has been opened, and Change Proposals are associated to it. The user must have the `Documents: View Change Proposal Movement Record` permission associated to the meeting.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Change Proposal Movement Record` page, found via the `Change Proposal Status Record` link within the left navigation bar. | The `Change Proposal Movement Record` page is shown. |
2 | Click on the `Download As Word Document` button. | A Word Document is downloaded. |
3 | Examine the Word Document downloaded in step 2. | The Word Document contains the Change Proposals shown within the `Change Proposal Status Record` page. |

### 5.4 Voting Information

These tests ensure that the Voting Information module functions as intended within the CMS.

Voting Information can be viewed by any user with the `Voting: View Voting Results` permission.

#### 5.4.1 View Voting Information

Ensures that the user can view Voting Information for the current Group.

> Prerequisites: A meeting has been opened. The user must have the `Voting: View Voting Results` permission and the `Cast Votes` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create and publish a Change Proposal, and cast a vote for the Change Proposal. Make a note of the Change Proposal, the user's Nation, and the exact vote cast. Click on the `Voting Information` link within the Group Navigation bar, on the left side of the screen. | The `Voting Information` page is shown. |
2 | Examine the table used to display Voting Information. | The Change Proposal created and voted on in step 1 is shown within the table. The current `Section` is shown for the Change Proposal, as well as the vote that was made in step 1. |
3 | Change the `Voting Period` field to be a previous Voting Period. | The `Voting Information` table is updated, to show the votes for the selected Voting Period. |

## 6 IMS Document Management

These tests ensure that the IMS document modules of the CMS work correctly.

### 6.1 AC/322 Document Management

These tests ensure that AC/322 documents can be managed correctly.

#### 6.1.1 AC/322 Document Details Form Validation

This test ensures that validation of input fields on the AC/322 Document Details form function correctly.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. AC/322 is an option. |
3 | Within the `2) Select Document Type` panel click the `AC/322` document type. | Document Details section is populated. |
4 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data and clicking the `Create AC/322 Document` button. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |

##### AC/322 Document Details Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Year | Required |
Document Type | Required |
Caveat | Required |
Panel | Required |
Title | Required |
Classification | Required |
Releasability | Required |
Action Sheet | Required |
French | Required |
Action | Required |
End of Comment/Silence | Required if `Action` is not set to `None` |
&nbsp; | Must be a date |
&nbsp; | Cannot be in the past |
Time (hh:mm) | Required if `Action` is not set to `None` |
&nbsp; | Must be a valid 24-hour time |
Action Officer | Required |
SSDL or Addressee | Required |
Remarks | Optional |
Template | Required |
Template Type | Required if `Template` is set to `Use Template` |
Header Logo | Required if `Template Type` is set to `Document` |

#### 6.1.2 Create Draft AC/322 Agenda Document

This test ensures that an AC/322 document with a document type of Agenda can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. AC/322 is an option. |
3 | Within the `2) Select Document Type` panel click the `AC/322` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Year: (Any value)<br>- Document Type: Agenda<br>- Caveat: (Any value)<br>- Panel (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>- Template Type: Document<br>- Header Logo: (Any value)<br>Click `Create AC/322 Document`. | AC/322 Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an AC/322 agenda document. |

#### 6.1.3 Create Draft AC/322 Decision Sheet Document

This test ensures that an AC/322 document with a document type of Decision Sheet can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. AC/322 is an option. |
3 | Within the `2) Select Document Type` panel click the `AC/322` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Year: (Any value)<br>- Document Type: Decision Sheet<br>- Caveat: (Any value)<br>- Panel (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>- Template Type: Document<br>- Header Logo: (Any value)<br>Click `Create AC/322 Document`. | AC/322 Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an AC/322 decision sheet document. |

#### 6.1.4 Create Draft AC/322 Document

This test ensures that an AC/322 document with a document type of Document can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. AC/322 is an option. |
3 | Within the `2) Select Document Type` panel click the `AC/322` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Year: (Any value)<br>- Document Type: Document<br>- Caveat: (Any value)<br>- Panel (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>- Template Type: Document<br>- Header Logo: (Any value)<br>Click `Create AC/322 Document`. | AC/322 Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an AC/322 document. |

#### 6.1.5 Create Draft AC/322 Notice Document

This test ensures that an AC/322 document with a document type of Notice can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. AC/322 is an option. |
3 | Within the `2) Select Document Type` panel click the `AC/322` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Year: (Any value)<br>- Document Type: Notice<br>- Caveat: (Any value)<br>- Panel (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>- Template Type: Document<br>- Header Logo: (Any value)<br>Click `Create AC/322 Document`. | AC/322 Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an AC/322 notice document. |

#### 6.1.6 Create Draft AC/322 Record Document

This test ensures that an AC/322 document with a document type of Record can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. AC/322 is an option. |
3 | Within the `2) Select Document Type` panel click the `AC/322` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Year: (Any value)<br>- Document Type: Record<br>- Caveat: (Any value)<br>- Panel (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>- Template Type: Document<br>- Header Logo: (Any value)<br>Click `Create AC/322 Document`. | AC/322 Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an AC/322 record document. |

#### 6.1.7 Create Draft AC/322 Working Paper Document

This test ensures that an AC/322 document with a document type of Working Paper can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. AC/322 is an option. |
3 | Within the `2) Select Document Type` panel click the `AC/322` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Year: (Any value)<br>- Document Type: Working Paper<br>- Caveat: (Any value)<br>- Panel (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>- Template Type: Document<br>- Header Logo: (Any value)<br>Click `Create AC/322 Document`. | AC/322 Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an AC/322 working paper document. |

#### 6.1.8 Discard Draft AC/322 Document

Ensure that a user can discard the check out, and the corresponding changes, of an AC/322 document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create an AC/322 document (see test 6.1.4). | The document is created successfully, and the user is taken to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template. |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 6.1.9 Check In Draft AC/322 Document

Ensure that a user can check in an AC/322 document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of an AC/322 document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 6.1.10 View Draft AC/322 Document

Ensure that a user can view an AC/322 document that has been checked in.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Working Paper document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Working Paper template. Check in the document, and view it. | The document uses the Working Paper template. |

#### 6.1.11 Edit Draft AC/322 Document

Ensure that a user can edit an AC/322 document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an AC/322 document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 6.1.12 Check Out Draft AC/322 Document

Ensure that a user can check out an AC/322 document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an AC/322 document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In.` |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 6.1.13 Create Revision of Draft AC/322 Document

Ensure that user can create a new Revision of an AC/322 document, and that the document number is updated accordingly.

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `DGWM: New DGWM Document Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an AC/322 document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 6.2 IMSTAM Document Management

These tests ensure that IMSTAM documents can be managed correctly.

#### 6.2.1 IMSTAM Document Details Form Validation

This test ensures that validation of input fields on the IMSTAM Document Details form behave correctly.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. IMSTAM is an option. |
3 | Within the `2) Select Document Type` panel click the `IMSTAM` document type. | Document Details section is populated. |
4 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data and clicking the `Create IMSTAM Document` button. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |

##### IMSTAM Document Details Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Year | Required |
Title | Required |
Classification | Required |
Releasability | Required |
Action Sheet | Required |
French | Required |
Action | Required |
End of Comment/Silence | Required if `Action` is not set to `None` |
&nbsp; | Must be a date |
&nbsp; | Cannot be in the past |
Time (hh:mm) | Required if `Action` is not set to `None` |
&nbsp; | Must be a valid 24-hour time |
Action Officer | Required |
SSDL or Addressee | Required |
Remarks | Optional |
Template | Required |

#### 6.2.2 Create Draft IMSTAM Document

This test ensures that an IMSTAM document can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. IMSTAM is an option. |
3 | Within the `2) Select Document Type` panel click the `IMSTAM` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Year: (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>Click `Create IMSTAM Document`. | IMSTAM Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an IMSTAM document. |

#### 6.2.3 Discard Draft IMSTAM Document

Ensure that a user can discard the check out, and the corresponding changes, of an IMSTAM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create an IMSTAM document (see test 6.1.4). | The document is created successfully, and the user is taken to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template. |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 6.2.4 Check In Draft IMSTAM Document

Ensure that a user can check in an IMSTAM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of an IMSTAM document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 6.2.5 View Draft IMSTAM Document

Ensure that a user can view an IMSTAM document that has been checked in.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Working Paper document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Working Paper template. Check in the document, and view it. | The document uses the Working Paper template. |

#### 6.2.6 Edit Draft IMSTAM Document

Ensure that a user can edit an IMSTAM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSTAM document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 6.2.7 Check Out Draft IMSTAM Document

Ensure that a user can check out an IMSTAM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSTAM document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In.` |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 6.2.8 Create Revision of Draft IMSTAM Document

Ensure that user can create a new Revision of an IMSTAM document, and that the document number is updated accordingly.

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `DGWM: New DGWM Document Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSTAM document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 6.3 NHQC3S Document Management

These tests ensure that NHQC3S documents can be managed correctly.

#### 6.3.1 NHQC3S Document Details Form Validation

This test ensures that validation of input fields on the NHQC3S Document Details form behave correctly.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. NHQC3S is an option. |
3 | Within the `2) Select Document Type` panel click the `NHQC3S` document type. | Document Details section is populated. |
4 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data and clicking the `Create NHQC3S Document` button. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |

##### NHQC3S Document Details Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Year | Required |
Branch | Required |
Title | Required |
Classification | Required |
Releasability | Required |
Action Sheet | Required |
French | Required |
Action | Required |
End of Comment/Silence | Required if `Action` is not set to `None` |
&nbsp; | Must be a date |
&nbsp; | Cannot be in the past |
Time (hh:mm) | Required if `Action` is not set to `None` |
&nbsp; | Must be a valid 24-hour time |
Action Officer | Required |
SSDL or Addressee | Required |
Remarks | Optional |
Template | Required |
Template Type | Required if `Template` is set to `Use Template` |

#### 6.3.2 Create Draft NHQC3S Document

This test ensures that an NHQC3S document can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. NHQC3S is an option. |
3 | Within the `2) Select Document Type` panel click the `NHQC3S` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Year: (Any value)<br>- Branch: (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>- Template Type: Document<br>Click `Create NHQC3S Document`. | NHQC3S Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an NHQC3S document. |

#### 6.3.3 Discard Draft NHQC3S Document

Ensure that a user can discard the check out, and the corresponding changes, of an NHQC3S document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create an NHQC3S document (see test 6.1.4). | The document is created successfully, and the user is taken to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template. |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 6.3.4 Check In Draft NHQC3S Document

Ensure that a user can check in an NHQC3S document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of an NHQC3S document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 6.3.5 View Draft NHQC3S Document

Ensure that a user can view an NHQC3S document that has been checked in.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Working Paper document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Working Paper template. Check in the document, and view it. | The document uses the Working Paper template. |

#### 6.3.6 Edit Draft NHQC3S Document

Ensure that a user can edit an NHQC3S document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an NHQC3S document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 6.3.7 Check Out Draft NHQC3S Document

Ensure that a user can check out an NHQC3S document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an NHQC3S document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In.` |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 6.3.8 Create Revision of Draft NHQC3S Document

Ensure that user can create a new Revision of an NHQC3S document, and that the document number is updated accordingly.

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `DGWM: New DGWM Document Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an NHQC3S document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 6.4 IMSWM Document Management

These tests ensure that IMSWM documents can be managed correctly.

#### 6.4.1 IMSWM Document Details Form Validation

This test ensures that validation of input fields on the IMSWM Document Details form behave correctly.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. IMSWM is an option. |
3 | Within the `2) Select Document Type` panel click the `IMSWM` document type. | Document Details section is populated. |
4 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data and clicking the `Create Document` button. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |

##### IMSWM Document Details Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Document Number | Required |
Year | Required |
Title | Required |
Classification | Required |
Releasability | Required |
Action Sheet | Required |
French | Required |
Action | Required |
End of Comment/Silence | Required if `Action` is not set to `None` |
&nbsp; | Must be a date |
&nbsp; | Cannot be in the past |
Time (hh:mm) | Required if `Action` is not set to `None` |
&nbsp; | Must be a valid 24-hour time |
Action Officer | Required |
SSDL or Addressee | Required |
Remarks | Optional |
Template | Required |

#### 6.4.2 Create Draft IMSWM Document

This test ensures that an IMSWM document can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. IMSWM is an option. |
3 | Within the `2) Select Document Type` panel click the `IMSWM` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Document Number: (Any value)<br>- Year: (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>Click `Create Document`. | IMSWM Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an IMSWM document. |

#### 6.4.3 Discard Draft IMSWM Document

Ensure that a user can discard the check out, and the corresponding changes, of an IMSWM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create an IMSWM document (see test 6.1.4). | The document is created successfully, and the user is taken to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template. |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 6.4.4 Check In Draft IMSWM Document

Ensure that a user can check in an IMSWM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of an IMSWM document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 6.4.5 View Draft IMSWM Document

Ensure that a user can view an IMSWM document that has been checked in.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Working Paper document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Working Paper template. Check in the document, and view it. | The document uses the Working Paper template. |

#### 6.4.6 Edit Draft IMSWM Document

Ensure that a user can edit an IMSWM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSWM document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 6.4.7 Check Out Draft IMSWM Document

Ensure that a user can check out an IMSWM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSWM document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In.` |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 6.4.8 Create Revision of Draft IMSWM Document

Ensure that user can create a new Revision of an IMSWM document, and that the document number is updated accordingly.

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `DGWM: New DGWM Document Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSWM document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 6.5 IMSM Document Management

These tests ensure that IMSM documents can be managed correctly.

#### 6.5.1 IMSM Document Details Form Validation

This test ensures that validation of input fields on the IMSM Document Details form behave correctly.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. IMSM is an option. |
3 | Within the `2) Select Document Type` panel click the `IMSM` document type. | Document Details section is populated. |
4 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data and clicking the `Create Document` button. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |

##### IMSM Document Details Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Document Number | Required |
Year | Required |
Title | Required |
Classification | Required |
Releasability | Required |
Action Sheet | Required |
French | Required |
Action | Required |
End of Comment/Silence | Required if `Action` is not set to `None` |
&nbsp; | Must be a date |
&nbsp; | Cannot be in the past |
Time (hh:mm) | Required if `Action` is not set to `None` |
&nbsp; | Must be a valid 24-hour time |
Action Officer | Required |
SSDL or Addressee | Required |
Remarks | Optional |
Template | Required |

#### 6.5.2 Create Draft IMSM Document

This test ensures that an IMSM document can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. IMSM is an option. |
3 | Within the `2) Select Document Type` panel click the `IMSM` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Document Number: (Any value)<br>- Year: (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>Click `Create Document`. | IMSM Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an IMSM document. |

#### 6.5.3 Discard Draft IMSM Document

Ensure that a user can discard the check out, and the corresponding changes, of an IMSM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create an IMSM document (see test 6.1.4). | The document is created successfully, and the user is taken to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template. |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 6.5.4 Check In Draft IMSM Document

Ensure that a user can check in an IMSM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of an IMSM document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 6.5.5 View Draft IMSM Document

Ensure that a user can view an IMSM document that has been checked in.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Working Paper document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Working Paper template. Check in the document, and view it. | The document uses the Working Paper template. |

#### 6.5.6 Edit Draft IMSM Document

Ensure that a user can edit an IMSM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSM document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 6.5.7 Check Out Draft IMSM Document

Ensure that a user can check out an IMSM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSM document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In.` |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 6.5.8 Create Revision of Draft IMSM Document

Ensure that user can create a new Revision of an IMSM document, and that the document number is updated accordingly.

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `DGWM: New DGWM Document Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an IMSM document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 6.6 MCM Document Management

These tests ensure that MCM documents can be managed correctly.

#### 6.6.1 MCM Document Details Form Validation

This test ensures that validation of input fields on the MCM Document Details form behave correctly.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. MCM is an option. |
3 | Within the `2) Select Document Type` panel click the `MCM` document type. | Document Details section is populated. |
4 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data and clicking the `Create Document` button. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |

##### MCM Document Details Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Sequence Number | Required |
&nbsp; | Must be a number between 1 and 9999 inclusive |
Year | Required |
Title | Required |
Classification | Required |
Releasability | Required |
French | Required |
Action Officer | Required |
TTE Number | Optional |
&nbsp; | Must be a number |
Remarks | Optional |
Template | Required |

#### 6.6.2 Create Draft MCM Document

This test ensures that an MCM document can be created.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `My Documents` > `Create Document`. | Create Document page is shown. |
2 | Within the `1) Select Group` panel click the name of any group. | Select Document Type section is populated. MCM is an option. |
3 | Within the `2) Select Document Type` panel click the `MCM` document type. | Document Details section is populated. |
4 | Enter the following values:<br>- Sequence Number: (Any value)<br>- Year: (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- French: (Any value)<br>- Action Officer: (Any value)<br>- TTE Number: (Any value)<br>- Remarks: (Any value)<br>- Template: Use Template<br>Click `Create Document`. | MCM Document Details page is shown. The information entered on the Document Details form is shown. |
5 | Click `Edit`. | The draft document downloads. Opening the downloaded document shows the generated template for an MCM document. |

#### 6.6.3 Discard Draft MCM Document

Ensure that a user can discard the check out, and the corresponding changes, of an MCM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create an MCM document (see test 6.1.4). | The document is created successfully, and the user is taken to the `Document Details` page. |
2 | Examine the `Draft Revision` panel. | The `Check Out Status` field is set to `Checked Out`. |
3 | Examine the `Checked Out To` field. | It is set to the user that created the document with a template. |
4 | Examine the `Publish Status` field. | It is set to `Not Published`. |
5 | Click the `Discard Check Out` button within the `Draft Revision` panel. | An email is sent to the other users of that nation in the group, stating that the document has been discarded. |
6 | Examine the `Check Out Status` within the `Draft Revision` panel. | It is set to `Checked In`. |
7 | Examine the buttons within the footer of the `Draft Revision` panel. | The buttons available are:<br>1. View<br>2. Check Out<br>3. Publish<br>4. Start Collaboration

#### 6.6.4 Check In Draft MCM Document

Ensure that a user can check in an MCM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of an MCM document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` field is set to the user who checked out the document. |
2 | Click on the `Check In` button. | The `Check In` page is shown. A panel containing the Document Number is also shown. |
3 | Click on the `Cancel` button. | The `Document Details` page is shown. |
4 | Click on the `Check In` button once more. Click the `Check In` button. | Error messages are shown stating that a check-in message is required and that a document file is to be selected. |
5 | Enter a check in message, and select a file to upload. Click the `Check In` button. | An email is sent to the other users of that nation in the group, stating that the document was checked in. The user is returned to the `Document Details` page. A message is displayed stating that the Draft has been checked in. |
6 | Inspect the `Check Out Status` within the `Draft Revision` panel. | The status is set to `Checked In.` |

#### 6.6.5 View Draft MCM Document

Ensure that a user can view an MCM document that has been checked in.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` permission. Also, the user must have the same Participating Entity nationality as the user that created the document.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page of a Working Paper document that has been checked in to the system. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In`. |
2 | Click on the `View` button. | A document is downloaded. |
3 | Examine the document that was downloaded in step 2. | The document is the same document that was checked in originally. |
4 | Create a document using the Working Paper template. Check in the document, and view it. | The document uses the Working Paper template. |

#### 6.6.6 Edit Draft MCM Document

Ensure that a user can edit an MCM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked out.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an MCM document that has been checked out. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked Out`. The `Checked Out To` page is set to the user who checked out the document. |
2 | Click on the `Edit` button within the `Draft Revision` panel. | A document is downloaded. |
3 | Open the file downloaded in step 2. Make a change to the document, and save on your local disk drive. |
4 | Check in the document, using the file saved in step 3. | Document is checked in successfully. An email is sent to the user stating that the check in was successful. |
5 | Click on the `View` button for the document checked in in step 4. | A document is downloaded. |
6 | Examine the document. | The document contains the changes made in Step 3. |

#### 6.6.7 Check Out Draft MCM Document

Ensure that a user can check out an MCM document.

> Prerequisites: The user must have the `DGWM: View Draft DGWM Document` and the `DGWM: Check out/in draft DGWM document` permissions. The document must be checked in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an MCM document that has been checked in. | The `Document Details` page is shown. The `Check Out Status` is set to `Checked In.` |
2 | Click on the `Check Out` button. | A message is shown stating that the draft has been checked out to the user. An email is sent to the users of the same nation in the group, stating that the document was checked out. |
3 | Examine the `Check Out Status` field for the `Draft Revision` panel. | The status is set to `Checked Out`. |
4 | Examine the `Checked Out To` field. | The field is set to the user who checked out the document. |

#### 6.6.8 Create Revision of Draft MCM Document

Ensure that user can create a new Revision of an MCM document, and that the document number is updated accordingly.

> Prerequisites: The document must already be published, and have no draft revisions currently assigned to it. Also, the user raising the revision must have the `DGWM: New DGWM Document Revision` permission.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `Document Details` page for an MCM document that has already been published. | The `Document Details` page is shown. |
2 | Examine the `Revisions` panel. | A list of revisions for the current document are shown. The list contains at list one item, as the document has been published. |
3 | Make a note of the `Document Number` of the document, and click the `New Revision` button. | The `New Revision` page is shown. |
4 | Examine the `Classification` field. | It contains all of the registered Classifications within the CMS. |
5 | Examine the `Releasability` field. | It contains all of the registered Releasabilities within the CMS. |
6 | Select a Classification and a Releasability. Click the `Create` button. | The user is returned to the `Document Details` page. The panel `Draft Revision` is shown. |
7 | Click on the `New Revision` button within the `Revisions` panel. | An error message is shown stating that the document already has a document in the draft/pending process. |
8 | Publish the current revision. | The revision is published successfully. An email is sent to all users within the group who are within the Nations defined in the Releasability. The `Draft Revision` panel is hidden, and a message is shown stating that the Revision has been published to the group. |
9 | Examine the `Revisions` panel. | The revision published in step 8 has been added to the list of revisions. |
10 | Examine the revision in the list of revisions that was created in step 8. | The `Document Number` associated with the revision has an incremental revision number included within it. |

### 6.7 Document Review Management

These tests ensure that the document review process on AC/322 documents can be correctly managed.

#### 6.7.1 Configure Global CMS Roles

This test ensures that Global CMS Roles can be configured.

> Prerequisites:
> - Section 2.1 (Request Access) must be completed.
> - User must be logged in to the system as `Super User` from the `Users Created` table (see section 2.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `Administration` > `Global CMS Roles`. | Global CMS Role Management page is shown. |
2 | Click `Cancel`. | Home page is shown. |
3 | Repeat step 1. Using the users from the `Users Created` table set the fields to the following accounts:<br>- Director: `User 1`<br>- Deputy Director: `User 2`<br>- National Co Vice Chairman: `User 3`<br>- iHub Publishing: `User 4` (Click the `+` button after selecting this user)<br>Click `Save`. | Success message is shown. |

#### 6.7.2 Start Document Review

This test ensures that the Document Review process can be started on a document.

> Prerequisites:
> - Test 6.7.1 must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).
> - Have created an AC/322 document to review (see test 6.1.4; make a note of the `Document Number` once the document has been created).
> - Document created in the previous prerequisite is `Checked In` (click `Discard Check Out` if it is not).
> - User has navigated to the `Document Details` view for the document created in the above prerequisite.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click `Start Review`. | Confirm Review Actions page is shown. |
2 | Click `Add Contributor`. | An additional `Contributor` row appears. |
3 | Click `Confirm`. | Document Review Workflow page is shown. An email is received by the Deputy Director (`User 2`). |
4 | Click `Document Details`. | Document Details page is shown. |

#### 6.7.3 Comment on Document Review

This test ensures that a Document Review can be commented on.

> Prerequisites:
> - Test 6.7.2 must be completed.
> - User must be logged in to the system as `User 2` from the `Users Created` table (see section 2.1).
> - User has navigated to the `Document Details` view for the document created in the prerequisites for test 6.7.2.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click `Manage Review`. | Document Review Workflow page is shown. Deputy Director (`User 2`) is highlighted. |
2 | Click `Add`. | Add Comment dialog is shown. |
3 | Click `Close`. | Add Comment dialog is closed. Comment is not added. |
4 | Repeat step 2. Click `Add`. | Error message is shown stating the comment is required. |
5 | Enter some text in the comment box. Click `Add`. | Comment is added under the `Comment` column on the review table. |
6 | Click the red cross button next to the comment. | Comment is deleted. |

#### 6.7.4 Reject Document Review

This test ensures that a Document Review step can be rejected.

> Prerequisites:
> - Test 6.7.2 must be completed.
> - User must be logged in to the system as `User 2` from the `Users Created` table (see section 2.1).
> - User has navigated to the `Document Details` view for the document created in the prerequisites for test 6.7.2.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click `Manage Review`. | Document Review Workflow page is shown. Deputy Director (`User 2`) is highlighted. |
2 | Click `Review`. | Submit Review Decision dialog is shown. |
3 | Click `Close`. | Submit Review Decision dialog closes. Review is not rejected. |
4 | Repeat step 2. Set `Review Decision` to `Rejected`. Set `Select Review` to the Originator (`User 1`). Click `Save`. | Current status for Deputy Director changes to Rejected. Originator is highlighted as the current reviewer. |

#### 6.7.5 Approve Document Review

This test ensures that a Document Review step can be approved.

> Prerequisites:
> - Test 6.7.4 must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).
> - User has navigated to the `Document Details` view for the document created in the prerequisites for test 6.7.2.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click `Manage Review`. | Document Review Workflow page is shown. Originator (`User 1`) is highlighted. |
2 | Click `Review`. | Submit Review Decision dialog is shown. |
3 | Set `Review Decision` to `Approved`. Click `Save`. | Current status for Originator changes to Approved. Deputy Director is highlighted as the current reviewer. |
4 | Log out of the system (see test 1.1.2). | Log in page is shown. |
5 | Log in to the system as Deputy Director (`User 2`) (see test 1.1.1). | Home page is shown. |
6 | Click the notification flag in the nav bar. Click the first notification in the list (Document _Document Number_ is ready for your approval). | Document Review Workflow page is shown. Deputy Director (`User 2`) is highlighted. |
7 | Click `Review`. | Submit Review Decision dialog is shown. |
8 | Set `Review Decision` to `Approved`. Click `Save`. | Current status for Deputy Director changes to Approved. National Co Vice Chairman is highlighted as the current reviewer. |
9 | Log out of the system (see test 1.1.2). | Log in page is shown. |
10 | Log in to the system as National Co Vice Chairman (`User 3`) (see test 1.1.1). | Home page is shown. |
11 | Click the notification flag in the nav bar. Click the first notification in the list (Document _Document Number_ is ready for your approval). | Document Review Workflow page is shown. National Co Vice Chairman (`User 3`) is highlighted. |
12 | Click `Review`. | Submit Review Decision dialog is shown. |
13 | Set `Review Decision` to `Approved`. Click `Save`. | Current status for National Co Vice Chairman changes to Approved. Director is highlighted as the current reviewer. |
14 | Log out of the system (see test 1.1.2). | Log in page is shown. |
15 | Log in to the system as Director (`User 1`) (see test 1.1.1). | Home page is shown. |
16 | Click the notification flag in the nav bar. Click the first notification in the list (Document _Document Number_ is ready for your approval). | Document Review Workflow page is shown. Director (`User 1`) is highlighted. |
17 | Click `Review`. | Submit Review Decision dialog is shown. |
18 | Set `Review Decision` to `Approved`. Click `Save`. | Current status for Director changes to Approved. iHub Publishing is highlighted as the current reviewer. |

#### 6.7.6 Publish Document Review

This test ensures that a Document Review can be published by iHub Publishing.

> Prerequisites:
> - Test 6.7.5 must be completed.
> - User must be logged in to the system as `User 4` from the `Users Created` table (see section 2.1).
> - User has navigated to the `Document Details` view for the document created in the prerequisites for test 6.7.2.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click `Manage Review`. | Document Review Workflow page is shown. iHub Publishing (`User 4`) is highlighted. |
2 | Click `Review`. | Submit Review Decision dialog is shown. |
3 | Set `Review Decision` to `Published`. Click `Save`. | Current status for iHub Publishing changes to Approved. Current State changes to Closed. |

### 6.8 Create AC/322 Extension

These tests ensure that extensions can be created for AC/322 documents.

#### 6.8.1 Create AC/322 Extension

This test ensures that an extension can be created for an AC/322 document.

> Prerequisites:
> - Test 6.7.6 must be completed.
> - User must be logged in to the system as `User 1` from the `Users Created` table (see section 2.1).
> - User has navigated to the `Document Details` view for the document published in test 6.7.6.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click `Create Extension`. | Create AC/322 Extension page is shown. |
2 | A table containing a list of fields (and their requirements) is located after this test. For each field in the table, attempt to fail the expected validation by entering invalid data and clicking the `Create AC/322 Extension Document` button. Mark each field requirement in the table with the result of the validation. | All field requirements successfully perform validation. |
3 | Enter the following values:<br>- Document Type: (Any value)<br>- Title: (Any value)<br>- Classification (Any value)<br>- Releasability (Any value)<br>- Action Sheet: (Any value)<br>- French: (Any value)<br>- Action: None (If shown)<br>- Action Officer: (Any value)<br>- SSDL or Addressee: (Any value)<br>- Remarks: (Any value)<br>Header Logo: (Any value)<br>- Template: Use Template<br>Click `Create AC/322 Extension Document`. | Document Details page for created extension document is shown. |

##### Create AC/322 Extension Field Validation Table

Field | Expected Validation | Validates (Y/N)
:--|:--|:-:
Document Type | Required |
Title | Required |
Classification | Required |
Releasability | Required |
Action Sheet | Required |
French | Required |
Action | Required if `Document Type` is not `Action Sheet` |
End of Comment/Silence | Required if `Action` is not set to `None` |
&nbsp; | Must be a date |
&nbsp; | Cannot be in the past |
Time (hh:mm) | Required if `Action` is not set to `None` |
&nbsp; | Must be a valid 24-hour time |
Action Officer | Required |
SSDL or Addressee | Required |
Remarks | Optional |
Header Logo | Required |
Template | Required |

## 7 NTDLIP Module

These tests ensure that the NTDLIP functionality is working as intended.

The NTDLIP module is responsible for the creation, modification and viewing of `Data Link Implementations`, which are `Platforms` that implement `Data Links`.

> Prerequisites: In order to access the NTDLIP functionality, the user must be a member of the `TDL CAT` group. The NTDLIP module is specific to the `TDL CAT` group.

### 7.1 NTDLIP Search

These tests ensure that the user can search for a particular Data Link Implementation.

#### 7.1.1 Search - Nation

Ensures that the user can search for `Data Link Implementations`, using the `Nation` field within the `Query` section.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the `NTDLIP` page, found in the `TDL CAT` section within the navigation bar on the left side of the screen. | The `NTDLIP` page is shown. |
2 | Examine the table in the centre of the page. | The table contains all of the Data Link Implementations for the NTDLIP module. |
3 | Click on the `Nation` field within the `Query` section. | A drop-down list is shown. The values within the drop-down list represent the Nations within the CMS. |
4 | Select a `Nation` value, and click the `Search` button within the `Query` section. | The table showing the Data Link Implementations is updated. |
5 | Examine the results table. | The Data Link Implementations all belong to the Nation selected in step 4. |

#### 7.1.2 Search - Data Link

Ensures that the user can search for `Data Link Implementations`, using the `Data Link` field within the `Query` section.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, clear the other search fields within the `Query` section. Click on the `Data Link` field. | A drop-down list is shown. The values within the drop-down list represents the Data Links that Implementations are made of. |
2 | Select a `Data Link` value, and click the `Search` button within the `Query` section. | The table showing the Data Link Implementations is updated. |
3 | Within the results table, click on the `Details` button for an entry. | A modal is shown, showing the details of the Data Link Implementation. |
4 | Examine the `Data Links` list. | The Data Link selected in step 2 is shown within the list of Data Links. |
5 | Repeat steps `3 - 4` for the remaining entries in the table. | All entries within the results table include the Data Link selected in step 2. |

#### 7.1.3 Search - Source Release - From

Ensures that a user can search for `Data Link Implementations`, using the `Source Release - From` field within the `Query` section.

The `Source Release` value is the `Source Release Date` of the Platform.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, clear the other search fields within the `Query` section. Click on the `From` field, underneath the `Source Release` header. | A date picker control is shown. |
2 | Select a date value, and click the `Search` button within the `Query` section. | The table showing the Data Link Implementations is updated. |
3 | Within the results table, click on the `Details` button for an entry. | A modal is shown, showing the details of the Data Link Implementation. |
4 | Examine the `Source Release Date` value. | The value is greater than the date specified in step 2. |
5 | Repeat steps `3 - 4` for the remaining entries in the table. | All entries within the results table have a greater `Source Release Date` than the value specified in step 2. |

#### 7.1.4 Search - Source Release - To

Ensures that a user can search for `Data Link Implementations`, using the `Source Release - To` field within the `Query` section.

The `Source Release` value is for the `Source Release Date` of the Platform.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, clear the other search fields within the `Query` section. Click on the `To` field, underneath the `Source Release` header. | A date picker control is shown. |
2 | Select a date value within the `To` field. Select a value that is greater within the `From` field. Click the `Search` button. | A message is shown stating that the Source Release `To` value cannot be lesser than the `From` value. |
3 | Clear the `Source Release - From` value, and enter a `Source Release - To` value. Click the `Search` button. | The table showing the Data Link Implementations is updated. |
4 | Within the results table, click on the `Details` button for an entry. | A modal is shown, showing the details of the Data Link Implementation. |
5 | Examine the `Source Release Date` value. | The value is lesser than the date specified in step 3. |
6 | Repeat steps `4 - 5` for the remaining entries in the table. | All entries within the results table have a greater `Source Release Date` than the value specified in step 3. |
7 | Enter a value into the `Source Release - From` value, and click the `Search` button within the `Query` section.  | The table showing the Data Link Implementations is updated. |
8 | Within the results table, click on the `Details` button for an entry. | A modal is shown, showing the details of the Data Link Implementation. |
9 | Examine the `Source Release Date` value. | The value is lesser than the `Source Release - To` value specified in step 3, and greater than the `Source Release - From` value specified in step 7. |

#### 7.1.5 Search - Text Search

Ensures that a user can search for `Data Link Implementations`, using the `Text Search` field within the `Query` section.

The `Text Search` field can be used to search for an Implementation's `Platform`, `Role`, `Version`, or `Comments`.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, clear the other search fields within the `Query` section. Enter a value into the `Text Search` field which would represent a `Platform` name (Example - `Apache`). Click the `Search` button. | The table showing the Data Link Implementations is updated. |
2 | Within the results table, click on the `Details` button for an entry. | A modal is shown, showing the details of the Data Link Implementation. |
3 | Examine the `Platform`, `Role`, `Version` and `Comment` fields. | One of the fields contains the text specified in step 2. |
4 | Repeat steps `2 - 3` for the remaining entries in the table. | All entries within the results table have a `Platform`, `Role`, `Version` or `Comment` field containing the text entered in step 2. |

#### 7.1.6 Search - Data Link In Service - From

Ensures that a user can search for `Data Link Implementations`, using the `Data Link In Service - From` field within the `Query` section.

The `Data Link In Service` value represents the `Start Year` and `End Year` values for the Data Link Implementation.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, clear the other search fields within the `Query` section. Enter an alphabetical value into the `Data Link In Service - From` (Example - `Ninety Ninety Four`). Click the `Search` button. | An error is shown stating that the value has to be a numerical value. |
2 | Enter a negative value into the `Data Link In Service - From` field (Example - `-1994`). Click the `Search` button. | An error is shown stating that the value must be a positive value. |
3 | Enter a valid year value (Example `2004`). Click the `Search` button. | The table showing the Data Link Implementations is updated. |
4 | Within the results table, click on the `Details` button for an entry. | A modal is shown, showing the details of the Data Link Implementation. |
5 | Examine the `Start Year` and `End Year` values. | The `Data Link In Service - From` value entered in step 3 is between these two values. |
6 | Repeat steps `4 - 5` for the remaining entries in the table. | All entries within the results table have a `Start Year` and `End Year` that encloses the value entered in step 3. |

#### 7.1.7 Search - Data Link In Service - To

Ensures that a user can search for `Data Link Implementations`, using the `Data Link In Service - To` field within the `Query` section.

The `Data Link In Service` value represents the `Start Year` and `End Year` values for the Data Link Implementation.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` permission associated to them.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, clear the other search fields within the `Query` section. Enter an alphabetical value into the `Data Link In Service - To` (Example - `Ninety Ninety Four`). Click the `Search` button. | An error is shown stating that the value has to be a numerical value. |
2 | Enter a negative value into the `Data Link In Service - To` field (Example - `-1994`). Click the `Search` button. | An error is shown stating that the value must be a positive value. |
3 | Enter a valid year value (Example `2004`). Click the `Search` button. | The table showing the Data Link Implementations is updated. |
4 | Within the results table, click on the `Details` button for an entry. | A modal is shown, showing the details of the Data Link Implementation. |
5 | Examine the `Start Year` and `End year` values. | The `Data Link In service - To` value entered in step 3 is between these two values. |

#### 7.1.8 Search - Export

Ensures that a user can produce a .CSV export of the search results within the `NTDLIP` module.

The contents of the export shows the Data Link Implementations for each platform.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, create a search query within the `Query` section. Click the `Search` button. | The table showing the Data Link Implementations is updated. |
2 | With entries within the results table, click on the `Export` button within the `Query` section. | A .CSV file is downloaded. |
3 | Examine the .CSV file. | The CSV file contains all of the Data Link Implementations shown within the results table. |

### 7.2 Data Link Management

These tests ensure that the Data Link Management functionality within the NTDLIP module functions correctly.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group.

#### 7.2.1 Add Data Link

Ensures that a user can add a new Data Link to be used by the NTDLIP module.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, click on the `Manage Data Links` button. | The `Manage Data Links` page is shown. All of the Data Links registered within the CMS are shown in the list of Data Links. |
2 | Click on the `New` button at the top of the screen. | The `New Data Link` page is shown. |
3 | Click the `Save` button, without entering a `Name` value. | An error message is shown stating that a `Name` is required. |
4 | Click on the `Categories` field. | A drop-down list is shown, with all of the Categories registered within the CMS shown. |
5 | Enter a value into the `Name` field. Click the `Save` button. | The `Mange Data Links` page is shown. The Data Link created in step 4 is shown within the list of Data Links. |

#### 7.2.2 Edit Data Link

Ensures that a user can edit a Data Link that has been created.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, click on the `Manage Data Links` button. | The `Manage Data Links` page is shown. All of the Data Links registered within the CMS are shown in the list of Data Links. |
2 | Click on the `Manage` link for a Data Link that has been created previously. | The `Edit Data Link` page is shown. The details of the Data Link are shown. |
3 | Remove the text from the `Name` field and click the `Save` button. | An error message is shown stating that the `Name` field is required. |
4 | Change the `Name` and `Category` field. Click the `Save` button. | The `Manage Data Links` page is shown. The Data Link's properties have been updated and are shown within the results table. |

#### 7.2.3 Delete Data Link

Ensures that a user can delete a Data Link that has been created.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, click on the `Manage Data Links` button. | The `Manage Data Links` page is shown. All of the Data Links registered within the CMS are shown in the list of Data Links. |
2 | Click on the `Manage` link for a Data Link that has been created previously. | The `Edit Data Link` page is shown for the Data Link. The details of the Data Link are shown. |
3 | Click on the `Delete` button. | The `Delete Data Link` page is shown, requesting confirmation of the delete operation. |
4 | Click on the `Cancel` button. | The user is returned to the `Edit Data Link` page. |
5 | Click on the `Delete` button, and the `Delete` button for the confirmation screen. | The user is returned to the `Manage Data Links` page. The Data Link deleted is no longer included within the list of Data Links on the screen. |

### 7.3 Platform Management

These tests ensure that the management of Platforms functions as intended.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group.

#### 7.3.1 Add Platform

Ensures that a user can add a new Platform to the NTDLIP module.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, click on the `New Platform` button. | The `Add New Platform` page is shown. |
2 | Leave all fields blank, and click the `Save Platform` button. | Error messages are shown stating that the `Name` field is required, and that the `Retirement Year` and `Source Release Date` fields must be between `1900` and `9999`.
3 | Click on the `Service` field. | A drop-down list is shown. The drop-down list contains all of the Services for use within the NTDLIP. |
4 | Click on the `Role Name` field. | A drop-down list is shown. The drop-down list contains all of the Roles for use within the NTDLIP. |
5 | Within the `Link Details` section, click on the `Data Link` field. | A drop-down list is shown, containing all of the Data Links that are registered within the CMS. |
6 | Click on the `Priority` field. | A drop-down list is shown, containing all of the Priorities that can be associated to a Data Link. |
7 | Complete the `Platform Details` section, providing a `Name`, and a valid `Retirement Year` and `Source Release Date`. Within the `Link Details` section, select a `Data Link` and `Priority`, and click the `Add` button. | An error message is shown stating that the `Start Year` and `End Year` must be between `1900` and `9999`. |
8 | Change the `Start Year` and `End Year` to be between the values of `1900` and `9999`. Click the `Add` button. | The Data Link is added to the `Data Links` list box on the left of the section. |
9 | Click on the Data Link created in step 8. Click on the `Remove` button. | The Data Link highlighted is removed from the list of Data Links. |
10 | Re-add the Data Link, and click the `Save Platform` button. | The `NTDLIP` is shown. The Platform created is shown within the table of Data Link Implementations. |

#### 7.3.2 View Platform Details

Ensures that a user can view the details of a Platform that has already been created within the CMS.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, click on the `Details` button for a Platform that is of the Nation that the current user is logged in as. For example, if the `Nation` of the Platform is `NATO`, make sure that the user is a member of a Support Staff. | The `View Platform` modal is shown. |
2 | Examine the `View Platform` modal. | All of the fields are active and can be modified. |
3 | Return to the `NTDLIP` page, and click on the `Details` button for a Platform that is not of the Nation that the current user is logged in as. | The `View Platform` modal is shown. |
4 | Examine the `View Platform` modal. | All of the fields are inactive, except for the `Data Links` select list. |
5 | If applicable, select a Data Link within the `Data Links` select list. | The details of the Data Link are shown within the read-only `Data Link`, `Priority`, `Start Year` and `End Year`. |

#### 7.3.3 Edit Platform Details

Ensures that a user can edit the details of a Platform that has already been created within the CMS.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group. The user must also be of the same Nation as the Platform's Nation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, click on the `Details` button for a Platform that is of the Nation that the current user is logged in as. For example, if the `Nation` of the Platform is `NATO`, make sure that the user is a member of a Support Staff. | The `View Platform` modal is shown. |
2 | Remove the value within the `Name` field. Click the `Save Platform` button. | An error message is shown stating that the `Name` field is required. |
3 | Remove the `Retirement Year` and `Source Release Date` values. Click the `Save Platform` button. | An error message is shown stating that the `Retirement Year` and `Source Release Date` fields are required. |
4 | Re-enter the `Retirement Year` and `Source Release Date` values. Insert a `Name` value, and click the `Save Platform` button. | A message is shown stating that the Platform and Data Link Implementation was updated successfully. |
5 | Return to the `NTDLIP` page, and refresh the page. | The Data Link has been updated with the `Name` value specified in step 4. |
6 | Click on the `Details` button for a Data Link Implementation. | The `View Platform` modal is shown. |
7 | If applicable, click on the name of one of the Data Links within the `Data Links` select list. | The `Data Link`, `Priority`, `Start Year` and `End Year` values are updated with details of the Data Link selected. The `Remove Link` and `Save Link` buttons are shown. |
8 | With a Data Link selected, click the `Remove Link` button. | The Data Link is removed from the list of Data Links. A message is shown asking for the user to Save the platform to confirm the deletion. |
9 | Provide new `Data Link`, `Priority`, `Start Year` and `End Year` values, and click the `Add Link` button. | The Data Link is added to the `Data Links` select list. A message is shown asking the user to Save the platform to confirm. |
10 | Click on the `Save Platform` button. A message is shown stating that the `Platform` and corresponding `Data Link Implementations` have been saved successfully. |
11 | Return to the `NTDLIP` page and refresh the screen. | The Data Link saved in step 10 is shown to be updated within the results table. |
12 | Click on the `Details` button for the Data Link updated in step 10. | The details for the Data Link are shown. |
13 | Examine the Data Link details. | The details are as were saved in step 10. |

#### 7.3.4 Delete Platform Details

Ensures that a user can delete a Platform.

> Prerequisites: The user must be of the `TDL CAT` group, and have the `NTDLIP: View/Export NTDLIP` and the `NTDLIP: List Management` permissions. By default, this is the Group Manager of the group. The user must also be of the same Nation as the Platform's Nation.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Within the `NTDLIP` page, click on the `Details` button for a Platform that is of the Nation that the current user is logged in as. For example, if the `Nation` of the Platform is `NATO`, make sure that the user is a member of a Support Staff. | The `View Platform` modal is shown. |
2 | Click on the `Delete Platform` button. | A confirmation modal is shown requesting confirmation of deletion. |
3 | Click the `No` button. | The `View Platform` modal is shown again. |
4 | Click the `Delete Platform` button, and the `Yes` button within the confirmation modal. | The user is returned to the `NTDLIP` page. A message is shown stating that the Platform was deleted successfully. |
5 | Examine the results table. | The platform that was deleted in step 4 is not present within the results table. |

## 8 Notifications Module

These tests ensure that the notification modules of the CMS work correctly.

### 8.1 Manage Notifications

These tests ensure that notifications can be managed correctly.

#### 8.1.1 Create Action Notification

This test ensures that action notifications can be created.

> Prerequisites:
> - User must be logged in to the system as a non-NATO user (`User 5` from the `Users Created` table (see section 2.1)).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a new non-AC/322 document such as a Working Paper (see test 4.1.2). Discard any check outs on the created document (see test 4.1.4). | A new document is created and is ready for publishing. |
2 | Request publish for the document created in step 1 (see test 4.1.9). | An email notification is received by the Head of Delegation users for the documents entity (`User 4`). |
3 | Log out of the system and log in as the user that received the notification (`User 4`). Click the flag in the nav bar. | The notification for the publish request in step 2 is shown. |
4 | Click `View All Notifications`. | Notifications page is shown. The notification for the publish request in step 2 is shown. The icon shown next to it is a flag. |

#### 8.1.2 Create Information Notification

This test ensures that information notifications can be created.

> Prerequisites:
> - User must be logged in to the system as a non-NATO user (`User 5` from the `Users Created` table (see section 2.1)).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Create a new non-AC/322 document such as a Working Paper (see test 4.1.2). Discard any check outs on the created document (see test 4.1.4). | A new document is created and is ready for publishing. |
2 | Request publish for the document created in step 1 (see test 4.1.9). | An email notification is received by the Head of Delegation users for the documents entity (`User 4`). |
3 | Log out of the system and log in as the user that received the notification (`User 4`). Click the flag in the nav bar. | The notification for the publish request in step 2 is shown. |
4 | Click the notification for the publish request in step 2. | The document details page opens. |
5 | Publish the document (see test 4.1.11). | A notification is received by all group users stating the document has been published. |
6 | In the nav bar click the information icon. | The notification sent in step 5 is shown. |
7 | Click `View All Notifications`. | Notifications page is shown. The notification for the published document in step 5 is shown. The icon shown next to it is an information icon. |

#### 8.1.3 View All Notifications

This test ensures that all notifications can be viewed.

> Prerequisites:
> - User must be logged in to the system (see test 1.1.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click the action or information notification icon in the nav bar. | List of unread notifications for selected category are shown. |
2 | Click `View All Notifications`. | Notifications page is shown. All notifications for the user are shown (including read notifications). |

#### 8.1.4 Delete Notifications

This test ensures that notifications can be deleted.

> Prerequisites:
> - User must be logged in to the system (see test 1.1.1).
> - User must have at least one notification (see test 8.1.1 or 8.1.2).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Notifications page (see test 8.1.3). | Notification page is shown. All notifications for the current user are listed. |
2 | Click `Delete` next to a notification. | Notifications page reloads. The notification for the delete link is deleted. |

#### 8.1.5 Read Notifications

This test ensures that notifications are marked as read once they have been clicked.

> Prerequisites:
> - User must be logged in to the system (see test 1.1.1).
> - User must have at least one notification (see test 8.1.1 or 8.1.2).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Navigate to the Notifications page (see test 8.1.3). | Notification page is shown. All notifications for the current user are listed. |
2 | Click the text for one of the unread notifications (unread notifications have an asterisk `*` to the left of them). | Related page for the clicked notification is shown. |
3 | Navigate back to the Notifications page (see test 8.1.3). | The notification that was clicked in step 2 no longer has an asterisk next to it. |

#### 8.1.6 Change Email Notifications

This test ensures that email notifications can be toggled off and on.

> Prerequisites:
> - User must be logged in to the system (see test 1.1.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click the username in the nav bar. Click `My Account`. | User Details is shown. Authorised Groups are shown, along with the email notification status for the groups. |
2 | Turn `Email Notifications` off for all groups. | All groups have `Email Notifications` set to Off. |
3 | Create a notification (see test 8.1.1 or 8.1.2). | Notification is created and shown in the nav bar. Navigating to the `Notifications` page (see test 8.1.3) shows the notification. An email is not sent to the user for the notification. |
4 | Repeat steps 1 and 2, setting the `Email Notifications` setting to On for each group. | All groups have `Email Notifications` set to On. |
5 | Create a notification (see test 8.1.1 or 8.1.2). | Notification is created and shown in the nav bar. Navigating to the `Notifications` page (see test 8.1.3) shows the notification. An email is sent to the user for the notification. |

## 9 Permissions Module

These tests ensure that the permission modules of the CMS work correctly.

### 9.1 Permissions Matrix Management

These tests ensure that the Permissions Matrix can be managed correctly.

#### 9.1.1 View Permission Matrix

This test ensures that the user can navigate to the permissions matrix view.

> Prerequisites:
> - User must be logged in to the system (see test 1.1.1).
> - User must have the Super User role.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | In the nav bar click `Administration` > `Permissions Matrix`. | The Permissions Matrix Management screen is shown. Enabled permissions are shown with a green table cell and a checked check-box. |

#### 9.1.2 Update Permission Matrix

This test ensures that the permissions matrix can be updated correctly.

> Prerequisites:
> - User must be logged in to the system (see test 1.1.1).
> - User must have the Super User role.
> - User has navigated to the `Permission Matrix Management` view (see test 9.1.1).

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Check all permissions in the permission matrix. Click `Save`. | Changes are saved and screen reloads. All of the permissions are checked. |
2 | Un-check all permissions in the permission matrix. Click `Save`. | Changes are saved and screen reloads. None of the permissions are checked. |
3 | Check random permissions in the permission matrix. Click `Save`. | Changes are saved and screen reloads. The permissions that were checked remain checked. |
4 | Un-check the permissions that were checked in step 3. Click `Save`. | Changes are saved and screen reloads. None of the permissions are checked. |

### 9.2 Denied Global Permissions

This section ensures that permissions denied via the Permissions Matrix work correctly. Each test in this section must be repeated using different user accounts with the following roles:

* Group Manager
* Head of Delegation
* User
* Limited Head of Delegation
* Limited User

> Prerequisite: A new user account has been created for each of the following roles: Group Manager, Head of Delegation, User, Limited Head of Delegation, Limited User, Industry (see section 2.1).

#### 9.2.1 Change Proposal Comment Sheets: Check Out/In Draft - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.6.4](#464-comment-sheets-check-in). | A comment sheet is created and checked out to the current user. | | | | |
2 | Log in to the system as a super user. Ensure the `Change Proposal Comment Sheets: Check Out/In Draft` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the comment sheet created in step 1. | Document details are shown. `Discard Check Out` and `Check In` buttons do not exist. | | | | |
4 | Log in to the system as a super user. Ensure the `Change Proposal Comment Sheets: Check Out/In Draft` permission in the `Permission Matrix` is checked for the role currently being tested. Click `Save`. | Permission is enabled for the current role being tested. | | | | |
5 | Log in to the system using the same user used in step 1. Navigate to the document details for the comment sheet created in step 1. Click `Discard Check Out`. | Document details are shown. The status is Checked In. | | | | |
6 | Log in to the system as a super user. Ensure the `Change Proposal Comment Sheets: Check Out/In Draft` permission in the `Permission Matrix` is unchecked for the role currently being tested. Click `Save`. | Permission is disabled for the current role being tested. | | | | |
7 | Log in to the system using the same user used in step 1. Navigate to the document details for the comment sheet created in step 1. | Document details are shown. `Check Out` button does not exist. | | | | |

#### 9.2.2 Change Proposal Comment Sheets: Generate New Comment Sheets - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform steps 1 - 3 of [test 4.6.1](#461-comment-sheets-create-single-document-change-proposal). | A change proposal is created and published. The details for the published proposal are shown. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposal Comment Sheets: Generate New Comment Sheets` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. Click `New Comment`. | Permission Denied screen is shown. | | | | |

#### 9.2.3 Change Proposal Comment Sheets: Publish or Reject Change Proposal Comment Sheets - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform steps 1 - 4 of [test 4.6.7](#467-comment-sheets-approve-publish). | A change proposal is created and published. The details for the published proposal are shown. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposal Comment Sheets: Publish or Reject Change Proposal Comment Sheets` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Publish` and `Reject` buttons are not shown on the page. | | | | |

#### 9.2.4 Change Proposal Comment Sheets: Raise New Revision - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.6.7](#467-comment-sheets-approve-publish). | A change proposal and associated comment sheet are created and published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposal Comment Sheets: Raise New Revision` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the comment sheet published in step 1. | Document details are shown. `New Revision` button is shown. | | | | |
4 | Click `New Revision`. | Permission Denied screen is shown. | | | | |

#### 9.2.5 Change Proposal Comment Sheets: Request Publish - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform steps 1 - 3 of [test 4.6.6](#466-comment-sheets-request-publish). | A change proposal is created and published. A comment sheet is created and ready to be published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposal Comment Sheets: Request Publish` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the comment sheet created in step 1. | Document details are shown. There is no `Request Publish` button. | | | | |

#### 9.2.6 Change Proposal Comment Sheets: View Drafts - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.6.5](#465-comment-sheets-discard-check-out). | A change proposal is created and published. A comment sheet is created and is checked in. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposal Comment Sheets: View Drafts` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the comment sheet created in step 1. | Document details are shown. There is no `View` button. | | | | |

#### 9.2.7 Change Proposal Comment Sheets: View Metadata - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform steps 1 - 7 of [test 4.6.1](#461-comment-sheets-create-single-document-change-proposal). | A change proposal is created and published. A comment sheet is created and its details are shown. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposal Comment Sheets: View Metadata` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Attempt to navigate to the details for the comment sheet created in step 1. | Permission Denied screen is shown. | | | | |

#### 9.2.8 Change Proposal Comment Sheets: View Published Revisions - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.6.7](#467-comment-sheets-approve-publish). | A change proposal is created and published. A comment sheet is created and published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposal Comment Sheets: View Published Revisions` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the comment sheet published in step 1. Attempt to view the published document. | Permission Denied screen is shown. | | | | |

#### 9.2.9 Change Proposals: Change Proposal Search - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.9.1](#491-search-change-proposal-number). | Permission Denied screen is shown. | | | | |

#### 9.2.10 Change Proposals: Check Out/In Draft - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.5.4](#454-check-in-document-change-proposal). | A change proposal is created and checked out to the current user. | | | | |
2 | Log in to the system as a super user. Ensure the `Change Proposals: Check Out/In Draft` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. | Document details are shown. `Discard Check Out` and `Check In` buttons do not exist. | | | | |
4 | Log in to the system as a super user. Ensure the `Change Proposals: Check Out/In Draft` permission in the `Permission Matrix` is checked for the role currently being tested. Click `Save`. | Permission is enabled for the current role being tested. | | | | |
5 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. Click `Discard Check Out`. | Document details are shown. The status is Checked In. | | | | |
6 | Log in to the system as a super user. Ensure the `Change Proposals: Check Out/In Draft` permission in the `Permission Matrix` is unchecked for the role currently being tested. Click `Save`. | Permission is disabled for the current role being tested. | | | | |
7 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. | Document details are shown. `Check Out` button does not exist. | | | | |

#### 9.2.11 Change Proposals: Create Change Proposal - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: Create Change Proposal` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform steps 1 - 3 of [test 4.5.1](#451-create-document-change-proposal-upload-document). | Permission Denied message is shown. | | | | |

#### 9.2.12 Change Proposals: Manage Configuration Items - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: Manage Configuration Items` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform step 1 of [test 4.4.1](#441-add-configuration-item). | `New` link is not shown. | | | | |

#### 9.2.13 Change Proposals: Manage Movements - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 5.3.1](#531-adding-a-movement). | A change proposal is created. | | | | |
2 | Log in to the system as a super user. Ensure the `Change Proposals: Manage Movements` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. Click `New Movement`. | Permission Denied message is shown. | | | | |

#### 9.2.14 Change Proposals: New Revision - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 - 2 of [test 4.5.11](#4511-create-revision-change-proposal). | Change proposal is created and published. | | | | |
2 | Log in to the system as a super user. Ensure the `Change Proposals: New Revision` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. Click `New Revision`. | Permission Denied message is shown. | | | | |

#### 9.2.15 Change Proposals: Publish or Reject Change Proposals - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.5.9](#459-reject-publishing-of-a-document-change-proposal). | A change proposal is created and in a state where it can be published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposals: Publish or Reject Change Proposals` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Publish` and `Reject` buttons are not shown on the page. | | | | |

#### 9.2.16 Change Proposals: Request Publish - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.5.9](#459-reject-publishing-of-a-document-change-proposal). | A change proposal is created and in a state where it can be published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposals: Request Publish` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Request Publish` button is not shown on the page. | | | | |

#### 9.2.17 Change Proposals: View Draft Change Proposals - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.5.3](#453-discard-check-out-change-proposal). | A change proposal is created and has a checked in draft. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposals: View Draft Change Proposals` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. There is no `View` button. | | | | |

#### 9.2.18 Change Proposals: View Metadata - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.5.1](#451-create-document-change-proposal-upload-document). | A change proposal is created and its details are shown. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposals: View Metadata` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Attempt to navigate to the details for the document created in step 1. | Permission Denied screen is shown. | | | | |

#### 9.2.19 Change Proposals: View Published Change Proposals - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.5.10](#4510-approve-publishing-of-a-document-change-proposal). | A change proposal is created and published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Change Proposals: View Published Change Proposals` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document published in step 1. Attempt to view the published document. | Permission Denied screen is shown. | | | | |

#### 9.2.20 DGWM: Check out/in draft DGWM document - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform steps 1 - 4 of [test 6.1.2](#612-create-draft-ac322-agenda-document). | A document is created and checked out to the current user. | | | | |
2 | Log in to the system as a super user. Ensure the `DGWM: Check out/in draft DGWM document` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. | Document details are shown. `Discard Check Out` and `Check In` buttons do not exist. | | | | |
4 | Log in to the system as a super user. Ensure the `DGWM: Check out/in draft DGWM document` permission in the `Permission Matrix` is checked for the role currently being tested. Click `Save`. | Permission is enabled for the current role being tested. | | | | |
5 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. Click `Discard Check Out`. | Document details are shown. The status is Checked In. | | | | |
6 | Log in to the system as a super user. Ensure the `DGWM: Check out/in draft DGWM document` permission in the `Permission Matrix` is unchecked for the role currently being tested. Click `Save`. | Permission is disabled for the current role being tested. | | | | |
7 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. | Document details are shown. `Check Out` button does not exist. | | | | |

#### 9.2.21 DGWM: Create Document - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `DGWM: Create Document` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform steps 1 - 3 of [test 6.1.2](#612-create-draft-ac322-agenda-document). | Permission Denied message is shown. | | | | |

#### 9.2.22 DGWM: New DGWM Document Revision - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 - 4 of [test 6.1.4](#614-create-draft-ac322-document). | Document is created. | | | | |
2 | Publish the document by following [test 6.7.6](#676-publish-document-review)
2 | Log in to the system as a super user. Ensure the `DGWM: New DGWM Document Revision` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. Click `New Revision`. | Permission Denied message is shown. | | | | |

#### 9.2.23 DGWM: View Draft DGWM Document - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 - 4 of [test 6.1.4](#614-create-draft-ac322-document). | Document is created and has a checked in draft. | | | | |
2 | Log in to the system as a super user. Ensure that the `DGWM: View Draft DGWM Document` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. There is no `View` button. | | | | |

#### 9.2.24 DGWM: View Published DGWM Document Metadata - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 - 4 of [test 6.1.4](#614-create-draft-ac322-document). | A change proposal is created and its details are shown. | | | | |
2 | Log in to the system as a super user. Ensure that the `DGWM: View Published DGWM Document Metadata` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Attempt to navigate to the details for the document created in step 1. | Permission Denied screen is shown. | | | | |

#### 9.2.25 DGWM: View Published DGWM Document Revision - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 6.7.6](#676-publish-document-review). | A document is created and published. | | | | |
2 | Log in to the system as a super user. Ensure that the `DGWM: View Published DGWM Document Revision` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document published in step 1. Attempt to view the published document. | Permission Denied screen is shown. | | | | |

#### 9.2.26 Documents: Check Out/In Draft - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.1.2](#412-create-document-working-paper-template-document). | A document is created and checked out to the current user. | | | | |
2 | Log in to the system as a super user. Ensure the `Documents: Check Out/In Draft` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. | Document details are shown. `Discard Check Out` and `Check In` buttons do not exist. | | | | |
4 | Log in to the system as a super user. Ensure the `Documents: Check Out/In Draft` permission in the `Permission Matrix` is checked for the role currently being tested. Click `Save`. | Permission is enabled for the current role being tested. | | | | |
5 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. Click `Discard Check Out`. | Document details are shown. The status is Checked In. | | | | |
6 | Log in to the system as a super user. Ensure the `Documents: Check Out/In Draft` permission in the `Permission Matrix` is unchecked for the role currently being tested. Click `Save`. | Permission is disabled for the current role being tested. | | | | |
7 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. | Document details are shown. `Check Out` button does not exist. | | | | |

#### 9.2.27 Documents: Create/Edit Draft Documents - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: Create/Edit Draft Documents` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.1.2](#412-create-document-working-paper-template-document). | Permission Denied message is shown. | | | | |

#### 9.2.28 Documents: Document Search - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.9.1](#491-search-change-proposal-number). | Permission Denied screen is shown. | | | | |

#### 9.2.29 Documents: Publish or Reject Documents - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | A document is created and in a state where it can be published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Documents: Publish or Reject Documents` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Publish` and `Reject` buttons are not shown on the page. | | | | |

#### 9.2.30 Documents: Raise New Revision - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | Document is created and published. | | | | |
2 | Log in to the system as a super user. Ensure the `Documents: Raise New Revision` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. Click `New Revision`. | Permission Denied message is shown. | | | | |

#### 9.2.31 Documents: Request Publish - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | A document is created and in a state where it can be published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Documents: Request Publish` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Request Publish` button is not shown on the page. | | | | |

#### 9.2.32 Documents: View Action Item Status List - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform step 1 of [test 3.4.1](#341-action-item-status-list-view). | A document is created and in a state where it can be published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Documents: View Action Item Status List` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the `Action Item Status List` view. | Permission Denied screen is shown. | | | | |

#### 9.2.33 Documents: View Agenda - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: View Agenda` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Navigate to a group's home page. Click `Meeting Agenda`. | Permission Denied screen is shown. | | | | |

#### 9.2.34 Documents: View Change Proposal Movement Record - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: View Change Proposal Movement Record` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Navigate to a group's home page. Click `Change Proposal Status Record`. | Permission Denied screen is shown. | | | | |

#### 9.2.35 Documents: View Draft Documents - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.1.5](#415-check-in-document-working-paper). | Document is created and has a checked in draft. | | | | |
2 | Log in to the system as a super user. Ensure that the `Documents: View Draft Documents` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. There is no `View` button. | | | | |

#### 9.2.36 Documents: View Metadata - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.1.2](#412-create-document-working-paper-template-document). | A document is created and its details are shown. | | | | |
2 | Log in to the system as a super user. Ensure that the `Documents: View Metadata` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Attempt to navigate to the details for the document created in step 1. | Permission Denied screen is shown. | | | | |

#### 9.2.37 Documents: View Published Documents - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in as a user with the role being tested. Perform all steps of [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | A document is created and published. | | | | |
2 | Log in to the system as a super user. Ensure that the `Documents: View Published Documents` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document published in step 1. Attempt to view the published document. | Permission Denied screen is shown. | | | | |

#### 9.2.38 Groups: Manage Group - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Groups: Manage Group` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Navigate to the `Web Content Management` view for a group. | Permission Denied screen is shown. | | | | |

#### 9.2.39 Meetings: Meeting Management - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Meetings: Meeting Management` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform step 1 of [test 3.1.1](#311-meetings-view). | Permission Denied screen is shown. | | | | |

#### 9.2.40 Meetings: Respond to Action Items - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Meetings: Respond to Action Items` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform steps 1 - 2 of [test 3.4.2](#342-action-item-status-list-respond). | Action Item Status List is shown. There are no `Action` buttons shown. | | | | |

#### 9.2.41 NTDLIP: List Management - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `NTDLIP: List Management` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform step 1 of [test 7.1.1](#711-search-nation). | NTDLIP screen is shown. `New Platform` and `Manage Data Links` buttons are not shown. | | | | |

#### 9.2.42 NTDLIP: View/export NTDLIP - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `NTDLIP: View/export NTDLIP` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform step 1 of [test 7.1.1](#711-search-nation). | NTDLIP screen is shown. | | | | |
3 | Click `Export`. | Permission Denied screen is shown. | | | | |

#### 9.2.43 Submissions: View Submission Log - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Submissions: View Submission Log` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Navigate to the `Meeting Submission Log` view for a group. | Permission Denied screen is shown. | | | | |

#### 9.2.44 Voting: Manage Voting Periods - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Voting: Manage Voting Periods` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform step 1 of [test 5.1.1](#511-edit-document-association-end). | Permission Denied screen is shown. | | | | |

#### 9.2.45 Voting: View Voting Results - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Voting: View Voting Results` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform step 1 of [test 5.4.1](#541-view-voting-information). | Permission Denied screen is shown. | | | | |

#### 9.2.46 Voting: Vote on Change Proposals - Denied

This test ensures that the permission above works correctly when denied. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Voting: Vote on Change Proposals` permission in the `Permission Matrix` is unchecked for the role currently being tested. | Permission is disabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform steps 1 - 2 of [test 5.2.2](#522-cast-vote-nato-nation). | Permission Denied screen is shown. | | | | |

### 9.3 Granted Global Permissions

This section ensures that permissions granted via the Permissions Matrix work correctly. Each test in this section must be repeated using different user accounts with the following roles:

* Group Manager
* Head of Delegation
* User
* Limited Head of Delegation
* Limited User

> Prerequisite: A new user account has been created for each of the following roles: Group Manager, Head of Delegation, User, Limited Head of Delegation, Limited User, Industry (see section 2.1).

#### 9.3.1 Change Proposal Comment Sheets: Check Out/In Draft - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Comment Sheets: Check Out/In Draft` permission in the `Permission Matrix` is checked for the role currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.1.5](#415-check-in-document-working-paper). | Document is checked in successfully.   | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.1.8](#418-check-out-document-working-paper). | Document is checked out successfully. | | | | |

#### 9.3.2 Change Proposal Comment Sheets: Generate New Comment Sheets - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Comment Sheets: Generate New Comment Sheets` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.6.1](#461-comment-sheets-create-single-document-change-proposal). | Comments sheet is created successfully. | | | | |

#### 9.3.3 Change Proposal Comment Sheets: Publish or Reject Change Proposal Comment Sheets - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Comment Sheets: Publish or Reject Change Proposal Comment Sheets` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.6.7](#467-comment-sheets-approve-publish). | Comment Sheet is published successfully. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.6.8](#468-comment-sheets-reject-publish). | Comment Sheet is rejected successfully. | | | | |

#### 9.3.4 Change Proposal Comment Sheets: Raise New Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Comment Sheets: Raise New Revisions` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.6.2](#462-comment-sheets-create-multi-document-change-proposal). | Comment Sheet is created successfully. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.6.8](#468-comment-sheets-reject-publish). | Comment Sheet is published successfully. | | | | |
4 | From the `Comment Sheet Details` page, click on the `New Revision` button. | The `New Revision` page is shown. | | | | |
5 | Click on the `Create` button. | The Revision is created successfully. | | | | |

#### 9.3.5 Change Proposal Comment Sheets: Request Publish - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Comment Sheets: Request Publish` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | As the system user, ensure that the `Change Proposals Comment Sheets: Publish or Reject Change Proposal Comment Sheets` permission in the `Permissions Matrix` is unchecked for the role that is currently being tested. | Permission is disabled for the current role being tested. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.6.6](#466-comment-sheets-request-publish). | The request for publish is sent to the relevant users via email. | | | | |

#### 9.3.6 Change Proposal Comment Sheets: View Drafts - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Comment Sheets: View Drafts` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.6.3](#463-comment-sheets-edit). | The Comment Sheet is downloaded, allowing the user to view the contents of the file. | | | | |

#### 9.3.7 Change Proposal Comment Sheets: View Metadata - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Comment Sheets: View Metadata` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Create a draft Comment Sheet. Navigate to the `Change Proposal Details` page for the Change Proposal that the Comment Sheet was created for. | The Comment Sheet created is shown within the list of Comment Sheets. | | | | |
3 | Click on the `Details` button within the `Status` column. | The meta-data of the Comment Sheet is shown. | | | | |

#### 9.3.8 Change Proposal Comment Sheets: View Published Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Comment Sheets: View Published Revision` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.6.1](#461-comment-sheets-create-single-document-change-proposal). | Comment sheet is created successfully. | | | | |
3 | Publish the Comment Sheet. Navigate to the `Change Proposal Details` page for the Change Proposal. Click on the `Electronic Copy` link in the `Comment Sheets` section. | The Comment Sheet is downloaded.  |

#### 9.3.9 Change Proposals: Change Proposal Search - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: Change Proposal Search` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.9.1](#491-search-change-proposal-number). | Change Proposals can be searched for using the `Search Change Proposal` page. | | | | |

#### 9.3.10 Change Proposals: Check Out/In Draft - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: Check Out/In Draft` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.5.7](#457-check-out-document-change-proposal). | The Change Proposal Draft is checked out successfully. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.5.4](#454-check-in-document-change-proposal). | The Change Proposal Draft is checked in successfully. | | | | |

#### 9.3.11 Change Proposals: Create Change Proposal - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: Change Proposal` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.5.2](#452-create-document-change-proposal-template). | Change Proposal is created successfully. | | | | |

#### 9.3.12 Change Proposals: Manage Configuration Items - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals Manage Configuration Items` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.4.1](#441-add-configuration-item). | Configuration Item is added successfully. | | | | |

#### 9.3.13 Change Proposals: Manage Movements - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: Manage Movements` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 5.3.1](#531-adding-a-movement). | Movement is added successfully. | | | | |

#### 9.3.14 Change Proposals: New Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: New Revision` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.5.11](#4511-create-revision-change-proposal). | Change Proposal revision is created successfully. | | | | |

#### 9.3.15 Change Proposals: Publish or Reject Change Proposals - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: New Revision` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.5.11](#4511-create-revision-change-proposal). | Change Proposal revision is created successfully. | | | | |

#### 9.3.16 Change Proposals: Request Publish - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: Request Publish` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.5.8](#458-request-publish-to-a-document-change-proposal). | The request for publishing of the Change Proposal is sent to the Head of Delegation, or users with the `Change Proposals: Publish or Reject Documents` permission. | | | | |

#### 9.3.17 Change Proposals: View Draft Change Proposals - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: View Draft Change Proposals` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.5.5](#455-view-document-change-proposal). | The user can view the Draft Change Proposal successfully. | | | | |

#### 9.3.18 Change Proposals: View Metadata - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: View Metadata` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Attempt to view the `Document Details` page for the Change Proposal. | The user can view the details of the Change Proposal successfully. | | | | |

#### 9.3.19 Change Proposals: View Published Change Proposals - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Change Proposals: View Published Change Proposals` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Attempt to view the `Document Details` page for a Change Proposal that has been published. | The user can view the details of the Change Proposal successfully. | | | | |

#### 9.3.20 DGWM: Check out/in draft DGWM document - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `DGWM: Check Out/In Draft DGWM Document` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 6.1.12](#6112-check-out-draft-ac322-document). | The user can check out the AC322 document successfully. | | | | |
3 | Log in as a user with the role being tested. Perform [test 6.1.9](#619-check-in-draft-ac322-document). | The user can check in the AC322 document successfully. | | | | |
4 | Log in as a user with the role being tested. Perform [test 6.2.7](#627-check-out-draft-imstam-document). | The user can check out the IMSTAM document successfully. | | | | |
5 | Log in as a user with the role being tested. Perform [test 6.2.4](#624-check-in-draft-imstam-document). | The user can check in the IMSTAM document successfully. | | | | |
6 | Log in as a user with the role being tested. Perform [test 6.3.7](#637-check-out-draft-nhqc3s-document). | The user can check out the NHQC3S document successfully. | | | | |
7 | Log in as a user with the role being tested. Perform [test 6.3.4](#634-check-in-draft-nhqc3s-document). | The user can check in the NHQC3S document successfully. | | | | |
8 | Log in as a user with the role being tested. Perform [test 6.4.7](#647-check-out-draft-imswm-document). | The user can check out the IMSWM document successfully. | | | | |
9 | Log in as a user with the role being tested. Perform [test 6.4.4](#644-check-in-draft-imswm-document). | The user can check in the IMSWM document successfully. | | | | |
10 | Log in as a user with the role being tested. Perform [test 6.5.7](#657-check-out-draft-imsm-document). | The user can check out the IMSM document successfully. | | | | |
11 | Log in as a user with the role being tested. Perform [test 6.5.1](#654-check-in-draft-imsm-document). | The user can check in the IMSM document successfully. | | | | |
12 | Log in as a user with the role being tested. Perform [test 6.6.7](#667-check-out-draft-mcm-document). | The user can check out the MCM document successfully. | | | | |
13 | Log in as a user with the role being tested. Perform [test 6.6.4](#664-check-in-draft-mcm-document). | The user can check in the MCM document successfully. | | | | |

#### 9.3.21 DGWM: Create Document - Granted

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `DGWM: Create Document` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 6.1.2](#612-create-draft-ac322-agenda-document). | The user can create an AC322 Agenda Document successfully. | | | | |
3 | Log in as a user with the role being tested. Perform [test 6.1.3](#613-create-draft-ac322-decision-sheet-document). | The user can create an AC322 Decision Sheet Document successfully. | | | | |
4 | Log in as a user with the role being tested. Perform [test 6.1.4](#614-create-draft-ac322-document). | The user can create an AC322 Document successfully. | | | | |
5 | Log in as a user with the role being tested. Perform [test 6.1.5](#615-create-draft-ac322-notice-document). | The user can create an AC322 Notice Document successfully. | | | | |
6 | Log in as a user with the role being tested. Perform [test 6.1.6](#616-create-draft-ac322-record-document). | The user can create an AC322 Record Document successfully. | | | | |
7 | Log in as a user with the role being tested. Perform [test 6.1.7](#617-create-draft-ac322-working-paper-document). | The user can create an AC322 Working Paper Document successfully. | | | | |
8 | Log in as a user with the role being tested. Perform [test 6.2.2](#622-create-draft-imstam-document). | The user can create an a IMSTAM Document successfully. | | | | |
9 | Log in as a user with the role being tested. Perform [test 6.3.2](#632-create-draft-nhqc3s-document). | The user can create a NHQC3S Document successfully. | | | | |
10 | Log in as a user with the role being tested. Perform [test 6.4.2](#642-create-draft-imswm-document). | The user can create an IMSWM Document successfully. | | | | |
11 | Log in as a user with the role being tested. Perform [test 6.5.2](#652-create-draft-imsm-document). | The user can create an IMSM Document successfully. | | | | |
12 | Log in as a user with the role being tested. Perform [test 6.6.2](#662-create-draft-mcm-document). | The user can create an MCM Document successfully. | | | | |

#### 9.3.22 DGWM: New DGWM Document Revision - Granted

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `DGWM: Create Document` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 6.1.13](#6113-create-revision-of-draft-ac322-document). | The user can create a new revision of an AC322 Document. | | | | |
3 | Log in as a user with the role being tested. Perform [test 6.2.8](#628-create-revision-of-draft-imstam-document). | The user can create a new revision of an IMSTAM Document. | | | | |
4 | Log in as a user with the role being tested. Perform [test 6.3.8](#638-create-revision-of-draft-nhqc3s-document). | The user can create a new revision of an NHQC3S Document. | | | | |
5 | Log in as a user with the role being tested. Perform [test 6.3.8](#648-create-revision-of-draft-imswm-document). | The user can create a new revision of an IMSWM Document. | | | | |
6 | Log in as a user with the role being tested. Perform [test 6.4.8](#648-create-revision-of-draft-imswm-document). | The user can create a new revision of an IMSWM Document. | | | | |
7 | Log in as a user with the role being tested. Perform [test 6.5.8](#648-create-revision-of-draft-imswm-document). | The user can create a new revision of an IMSWM Document. | | | | |
8 | Log in as a user with the role being tested. Perform [test 6.6.8](#648-create-revision-of-draft-imswm-document). | The user can created a new revision of an MCM Document. | | | | |

#### 9.3.23 DGWM: View Draft DGWM Document - Granted

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `DGWM: Create Document` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 6.1.10](#6110-view-draft-ac322-document). | The user can view the draft AC322 Document. | | | | |
3 | Log in as a user with the role being tested. Perform [test 6.2.5](#625-view-draft-imstam-document). | The user can view the draft IMSTAM Document. | | | | |
4 | Log in as a user with the role being tested. Perform [test 6.3.5](#635-view-draft-nhqc3s-document). | The user can view the draft NHQC3S Document. | | | | |
5 | Log in as a user with the role being tested. Perform [test 6.4.5](#645-view-draft-imswm-document). | The user can view the draft IMSWM Document. | | | | |
6 | Log in as a user with the role being tested. Perform [test 6.5.5](#655-view-draft-imsm-document). | The user can view the draft IMSM Document. | | | | |
7 | Log in as a user with the role being tested. Perform [test 6.6.6](#666-edit-draft-mcm-document). | The user can view the draft MCM Document. | | | | |

#### 9.3.24 DGWM: View Published DGWM Document Metadata - Granted

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `DGWM: Create Document` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 6.7.6](#676-publish-document-review). View the details of the published document. | The user can view the published DGWM Document Metadata. | | | | |

#### 9.3.25 DGWM: View Published DGWM Document Revision - Granted

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `DGWM: Create Document` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 6.7.6](#676-publish-document-review). View the details of the published document. | The user can view the published DGWM Document Metadata. | | | | |
3 | Click on the `View` button for the document. | The document is downloaded successfully. | | | | |

#### 9.3.26 Documents: Check Out/In Draft - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: Check Out/In Draft` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.2.8](#428-check-out-document-information-paper). | The user can check out the draft Information Paper. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.2.5](#425-check-in-document-information-paper). | The user can check in the draft Information Paper. | | | | |
4 | Log in as a user with the role being tested. Perform [test 4.1.8](#418-check-out-document-working-paper). | The user can check out the draft Working Paper. | | | | |
5 | Log in as a user with the role being tested. Perform [test 4.1.5](#415-check-in-document-working-paper). | The user can check in the draft Working Paper. | | | | |
6 | Log in as a user with the role being tested. Perform [test 4.3.7](#437-check-out-document-presentation). | The user can check out the draft Presentation. | | | | |
7 | Log in as a user with the role being tested. Perform [test 4.3.4](#434-check-in-document-presentation). | The user can check in the draft Presentation. | | | | |

#### 9.3.27 Documents: Create/Edit Draft Documents - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: Create/Edit Draft Documents` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.1.2](#412-create-document-working-paper-template-document). | The user can create the draft Working Paper. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.1.7](#417-edit-document-working-paper). | The user can edit the draft Working Paper. | | | | |
4 | Log in as a user with the role being tested. Perform [test 4.2.2](#422-create-document-information-paper-template-document). | The user can create the draft Information Paper. | | | | |
5 | Log in as a user with the role being tested. Perform [test 4.2.7](#427-edit-document-information-paper). | The user can edit the draft Information Paper. | | | | |
6 | Log in as a user with the role being tested. Perform [test 4.3.2](#432-create-document-presentation-template). | The user can create the draft Presentation. | | | | |
7 | Log in as a user with the role being tested. Perform [test 4.3.6](#436-edit-document-presentation). | The user can edit the draft Presentation. | | | | |

#### 9.3.28 Documents: Document Search - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: Document Search` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.9.1](#491-search-change-proposal-number). | The user can search for Documents. | | | | |

#### 9.3.29 Documents: Publish or Reject Documents - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: Publish or Reject Documents` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.1.10](#4110-reject-publishing-of-a-document-working-paper). | The user can reject the publishing of a Working Paper. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | The user can publish a Working Paper. | | | | |
4 | Log in as a user with the role being tested. Perform [test 4.2.10](#4210-reject-publishing-of-a-document-information-paper). | The user can reject the publishing of an Information Paper. | | | | |
5 | Log in as a user with the role being tested. Perform [test 4.2.11](#4211-approve-publishing-of-a-document-information-paper). | The user can publish an Information Paper. | | | | |
6 | Log in as a user with the role being tested. Perform [test 4.3.9](#439-reject-publishing-of-a-document-presentation). | The user can reject the publishing of a Presentation. | | | | |
7 | Log in as a user with the role being tested. Perform [test 4.3.10](#4310-approve-publishing-of-a-document-presentation). | The user can approve the publishing of a Presentation. | | | | |

#### 9.3.30 Documents: Raise New Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: Raise New Revision` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.1.12](#4112-create-revision-working-paper). | The user can create a new revision for the Working Paper. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.2.12](#4212-create-revision-information-paper). | The user can create a new revision for the Information Paper. | | | | |
4 | Log in as a user with the role being tested. Perform [test 4.3.11](#4311-create-revision-presentation). | The user can create a new revision for the Presentation. | | | | |

#### 9.3.31 Documents: Request Publish - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: Request Publish` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.1.9](#419-request-publish-to-a-document-working-paper). | The user can request publishing of the Working Paper. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.2.9](#429-request-publish-to-a-document-information-paper). | The user can request publishing of the Information Paper. | | | | |
4 | Log in as a user with the role being tested. Perform [test 4.2.8](#438-request-publish-to-a-document-presentation). | The user can request publishing of the Presentation. | | | | |

#### 9.3.32 Documents: View Action Item Status List - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: View Action Item Status List` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 3.4.1](#341-action-item-status-list-view). | The user can view the `Action Item Status List` page. | | | | |

#### 9.3.33 Documents: View Agenda - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: View Agenda` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 3.2.14](#3214-meeting-agenda-view-agenda). | The user can view the Agenda that has been created for the Meeting. | | | | |

#### 9.3.34 Documents: View Change Proposal Movement Record - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: View Change Proposal Movement Record` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 5.3.3](#533-change-proposal-status-record-view). | The user can view the Change Proposal Movement Record page. | | | | |
3 | Log in as a user with the role being tested. Perform [test 5.3.4](#534-change-proposal-status-record-download-word-document). | The user can download the Word Document successfully. | | | | |

#### 9.3.35 Documents: View Draft Documents - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: View Draft Documents` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 4.2.6](#426-view-document-information-paper). | The user can view the draft Information Paper. | | | | |
3 | Log in as a user with the role being tested. Perform [test 4.1.6](#416-view-document-working-paper). | The user can view the draft Working Paper. | | | | |
4 | Log in as a user with the role being tested. Perform [test 4.3.5](#435-view-document-presentation). | The user can view the draft Presentation. | | | | |

#### 9.3.36 Documents: View Metadata - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: View Metadata` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Navigate to the `Document Details` page of a Working Paper. | The user can view the details of the Working Paper. | | | | |
3 | Log in as a user with the role being tested. Navigate to the `Document Details` page of an Information Paper. | The user can view the details of the Information Paper. | | | | |
4 | Log in as a user with the role being tested. Navigate to the `Document Details` page of a Presentation. | The user can view the details of the Presentation. | | | | |

#### 9.3.37 Documents: View Published Documents - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Documents: View Published Documents` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Attempt to view a published Information Paper. | The user can view the published Information Paper. | | | | |
3 | Log in as a user with the role being tested. Attempt to view a published Working Paper. | The user can view the published Working Paper. | | | | |
4 | Log in as a user with the role being tested. Attempt to view a published Presentation. | The user can view the published Presentation. | | | | |

#### 9.3.38 Groups: Manage Group - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Groups: Manage Group` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 1.12.2](#1122-group-management-new). | The user can create a new Group. | | | | |

#### 9.3.39 Meetings: Meeting Management - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Meetings: Meeting Management` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform all tests within [module 3.1](#31-meeting-management). | The user can perform Meeting Management tasks. |

#### 9.3.40 Meetings: Respond to Action Items - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Meetings: Respond to Action Items` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 3.4.2](#342-action-item-status-list-respond). | The user can respond to Action Items. | | | | |

#### 9.3.41 NTDLIP: List Management - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `NTDLIP: List Management` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform all tests within [module 7.2](#72-data-link-management). | The user can manage Data Links within the NTDLIP. | | | | |
3 | Log in as a user with the role being tested. Perform all tests within [module 7.3](#73-platform-management). | The user can manage Platforms within the NTDLIP. | | | | |

#### 9.3.42 NTDLIP: View/export NTDLIP - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `NTDLIP: View/Export NTDLIP` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 7.1.2](#712-search-data-link). | The user can view the NTDLIP page, and search for Data Links. | | | | |
3 | Log in as a user with the role being tested. Perform [test 7.1.8](#718-search-export). | The user can export the results of an NTDLIP search. | | | | |

#### 9.3.43 Submissions: View Submission Log - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Submissions: View Submission Log` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Navigate to the `Submissions Log` page. | The `Submissions Log` page is successfully shown. | | | | |

#### 9.3.44 Voting: Manage Voting Periods - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Voting: Manage Voting Periods` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform all tests within [module 5.1](#51-voting-periods). | The user can manage the Voting Periods for a Meeting. | | | | |

#### 9.3.45 Voting: View Voting Results - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Voting: View Voting Results` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 5.4.1](#541-view-voting-information). | The user can view the Voting Results for a Voting Period. | | | | |

#### 9.3.46 Voting: Vote on Change Proposals - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Group Manager Success (Y/N) | Head of Delegation Success (Y/N) | User Success (Y/N) | Limited Head of Delegation Success (Y/N) | Limited User Success (Y/N)
:--|:--|:--|:-:|:-:|:-:|:-:|:-:
1 | Log in to the system as a super user. Ensure that the `Voting: Vote on Change Proposals` permission in the `Permission Matrix` is checked for the role that is currently being tested. | Permission is enabled for the current role being tested. | | | | |
2 | Log in as a user with the role being tested. Perform [test 5.2.2](#522-cast-vote-nato-nation). | The user can view the Voting Results for a Voting Period. | | | | |

### 9.4 Denied Account Permissions

This section ensures that permissions denied via the Account Permission Matrix work correctly. The `Account Permissions` screen can be found by navigating to the home page for a group, selecting `Authorised Users` and then clicking the `Permissions` icon to the right of the user being used for these tests.

> Prerequisite: A new user account has been created for this section.

#### 9.4.1 Change Proposal Comment Sheets: Check Out/In Draft - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.6.4](#464-comment-sheets-check-in). | A comment sheet is created and checked out to the current user. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Change Proposal Comment Sheets: Check Out/In Draft` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the comment sheet created in step 1. | Document details are shown. `Discard Check Out` and `Check In` buttons do not exist. |
4 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Change Proposal Comment Sheets: Check Out/In Draft` permission in `Account Permissions` is checked for the user being used for the tests. Click `Save`. | Permission is enabled for the permission test user. |
5 | Log in to the system using the same user used in step 1. Navigate to the document details for the comment sheet created in step 1. Click `Discard Check Out`. | Document details are shown. The status is Checked In. |
6 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Change Proposal Comment Sheets: Check Out/In Draft` permission in `Account Permissions` is unchecked for the user being used for the tests. Click `Save`. | Permission is disabled for the permission test user. |
7 | Log in to the system using the same user used in step 1. Navigate to the document details for the comment sheet created in step 1. | Document details are shown. `Check Out` button does not exist. |

#### 9.4.2 Change Proposal Comment Sheets: Generate New Comment Sheets - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform steps 1 - 3 of [test 4.6.1](#461-comment-sheets-create-single-document-change-proposal). | A change proposal is created and published. The details for the published proposal are shown. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposal Comment Sheets: Generate New Comment Sheets` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. Click `New Comment`. | Permission Denied screen is shown. |

#### 9.4.3 Change Proposal Comment Sheets: Publish or Reject Change Proposal Comment Sheets - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform steps 1 - 4 of [test 4.6.7](#467-comment-sheets-approve-publish). | A change proposal is created and published. The details for the published proposal are shown. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposal Comment Sheets: Publish or Reject Change Proposal Comment Sheets` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Publish` and `Reject` buttons are not shown on the page. |

#### 9.4.4 Change Proposal Comment Sheets: Raise New Revision - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.6.7](#467-comment-sheets-approve-publish). | A change proposal and associated comment sheet are created and published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposal Comment Sheets: Raise New Revision` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the comment sheet published in step 1. | Document details are shown. `New Revision` button is shown. |
4 | Click `New Revision`. | Permission Denied screen is shown. |

#### 9.4.5 Change Proposal Comment Sheets: Request Publish - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform steps 1 - 3 of [test 4.6.6](#466-comment-sheets-request-publish). | A change proposal is created and published. A comment sheet is created and ready to be published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposal Comment Sheets: Request Publish` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the comment sheet created in step 1. | Document details are shown. There is no `Request Publish` button. |

#### 9.4.6 Change Proposal Comment Sheets: View Drafts - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.6.5](#465-comment-sheets-discard-check-out). | A change proposal is created and published. A comment sheet is created and is checked in. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposal Comment Sheets: View Drafts` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the comment sheet created in step 1. | Document details are shown. There is no `View` button. |

#### 9.4.7 Change Proposal Comment Sheets: View Metadata - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform steps 1 - 7 of [test 4.6.1](#461-comment-sheets-create-single-document-change-proposal). | A change proposal is created and published. A comment sheet is created and its details are shown. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposal Comment Sheets: View Metadata` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Attempt to navigate to the details for the comment sheet created in step 1. | Permission Denied screen is shown. |

#### 9.4.8 Change Proposal Comment Sheets: View Published Revisions - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.6.7](#467-comment-sheets-approve-publish). | A change proposal is created and published. A comment sheet is created and published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposal Comment Sheets: View Published Revisions` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the comment sheet published in step 1. Attempt to view the published document. | Permission Denied screen is shown. |

#### 9.4.9 Change Proposals: Change Proposal Search - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.9.1](#491-search-change-proposal-number). | Permission Denied screen is shown. |

#### 9.4.10 Change Proposals: Check Out/In Draft - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.5.4](#454-check-in-document-change-proposal). | A change proposal is created and checked out to the current user. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Change Proposals: Check Out/In Draft` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. | Document details are shown. `Discard Check Out` and `Check In` buttons do not exist. |
4 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Change Proposals: Check Out/In Draft` permission in `Account Permissions` is checked for the user being used for the tests. Click `Save`. | Permission is enabled for the permission test user. |
5 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. Click `Discard Check Out`. | Document details are shown. The status is Checked In. |
6 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Change Proposals: Check Out/In Draft` permission in `Account Permissions` is unchecked for the user being used for the tests. Click `Save`. | Permission is disabled for the permission test user. |
7 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. | Document details are shown. `Check Out` button does not exist. |

#### 9.4.11 Change Proposals: Create Change Proposal - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Create Change Proposal` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform steps 1 - 3 of [test 4.5.1](#451-create-document-change-proposal-upload-document). | Permission Denied message is shown. |

#### 9.4.12 Change Proposals: Manage Configuration Items - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Manage Configuration Items` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.4.1](#441-add-configuration-item). | `New` link is not shown. |

#### 9.4.13 Change Proposals: Manage Movements - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 5.3.1](#531-adding-a-movement). | A change proposal is created. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Change Proposals: Manage Movements` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. Click `New Movement`. | Permission Denied message is shown. |

#### 9.4.14 Change Proposals: New Revision - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 - 2 of [test 4.5.11](#4511-create-revision-change-proposal). | Change proposal is created and published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Change Proposals: New Revision` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the change proposal created in step 1. Click `New Revision`. | Permission Denied message is shown. |

#### 9.4.15 Change Proposals: Publish or Reject Change Proposals - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.5.9](#459-reject-publishing-of-a-document-change-proposal). | A change proposal is created and in a state where it can be published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Publish or Reject Change Proposals` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Publish` and `Reject` buttons are not shown on the page. |

#### 9.4.16 Change Proposals: Request Publish - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.5.9](#459-reject-publishing-of-a-document-change-proposal). | A change proposal is created and in a state where it can be published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Request Publish` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Request Publish` button is not shown on the page. |

#### 9.4.17 Change Proposals: View Draft Change Proposals - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.5.3](#453-discard-check-out-change-proposal). | A change proposal is created and has a checked in draft. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: View Draft Change Proposals` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. There is no `View` button. |

#### 9.4.18 Change Proposals: View Metadata - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.5.1](#451-create-document-change-proposal-upload-document). | A change proposal is created and its details are shown. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: View Metadata` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Attempt to navigate to the details for the document created in step 1. | Permission Denied screen is shown. |

#### 9.4.19 Change Proposals: View Published Change Proposals - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.5.10](#4510-approve-publishing-of-a-document-change-proposal). | A change proposal is created and published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: View Published Change Proposals` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document published in step 1. Attempt to view the published document. | Permission Denied screen is shown. |

#### 9.4.20 DGWM: Check out/in draft DGWM document - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform steps 1 - 4 of [test 6.1.2](#612-create-draft-ac322-agenda-document). | A document is created and checked out to the current user. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `DGWM: Check out/in draft DGWM document` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. | Document details are shown. `Discard Check Out` and `Check In` buttons do not exist. |
4 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `DGWM: Check out/in draft DGWM document` permission in `Account Permissions` is checked for the user being used for the tests. Click `Save`. | Permission is enabled for the permission test user. |
5 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. Click `Discard Check Out`. | Document details are shown. The status is Checked In. |
6 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `DGWM: Check out/in draft DGWM document` permission in `Account Permissions` is unchecked for the user being used for the tests. Click `Save`. | Permission is disabled for the permission test user. |
7 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. | Document details are shown. `Check Out` button does not exist. |

#### 9.4.21 DGWM: Create Document - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: Create Document` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform steps 1 - 3 of [test 6.1.2](#612-create-draft-ac322-agenda-document). | Permission Denied message is shown. |

#### 9.4.22 DGWM: New DGWM Document Revision - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 - 4 of [test 6.1.4](#614-create-draft-ac322-document). | Document is created. |
2 | Publish the document by following [test 6.7.6](#676-publish-document-review)
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `DGWM: New DGWM Document Revision` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. Click `New Revision`. | Permission Denied message is shown. |

#### 9.4.23 DGWM: View Draft DGWM Document - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 - 4 of [test 6.1.4](#614-create-draft-ac322-document). | Document is created and has a checked in draft. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: View Draft DGWM Document` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. There is no `View` button. |

#### 9.4.24 DGWM: View Published DGWM Document Metadata - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 - 4 of [test 6.1.4](#614-create-draft-ac322-document). | A change proposal is created and its details are shown. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: View Published DGWM Document Metadata` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Attempt to navigate to the details for the document created in step 1. | Permission Denied screen is shown. |

#### 9.4.25 DGWM: View Published DGWM Document Revision - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 6.7.6](#676-publish-document-review). | A document is created and published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: View Published DGWM Document Revision` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document published in step 1. Attempt to view the published document. | Permission Denied screen is shown. |

#### 9.4.26 Documents: Check Out/In Draft - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.1.2](#412-create-document-working-paper-template-document). | A document is created and checked out to the current user. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Documents: Check Out/In Draft` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. | Document details are shown. `Discard Check Out` and `Check In` buttons do not exist. |
4 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Documents: Check Out/In Draft` permission in `Account Permissions` is checked for the user being used for the tests. Click `Save`. | Permission is enabled for the permission test user. |
5 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. Click `Discard Check Out`. | Document details are shown. The status is Checked In. |
6 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Documents: Check Out/In Draft` permission in `Account Permissions` is unchecked for the user being used for the tests. Click `Save`. | Permission is disabled for the permission test user. |
7 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. | Document details are shown. `Check Out` button does not exist. |

#### 9.4.27 Documents: Create/Edit Draft Documents - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Create/Edit Draft Documents` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.1.2](#412-create-document-working-paper-template-document). | Permission Denied message is shown. |

#### 9.4.28 Documents: Document Search - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.9.1](#491-search-change-proposal-number). | Permission Denied screen is shown. |

#### 9.4.29 Documents: Publish or Reject Documents - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | A document is created and in a state where it can be published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Publish or Reject Documents` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Publish` and `Reject` buttons are not shown on the page. |

#### 9.4.30 Documents: Raise New Revision - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | Document is created and published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure the `Documents: Raise New Revision` permission in the `Permission Matrix` is unchecked for the role currently being tested. If checked, un-check it and click `Save`. | Permission is disabled for the current role being tested. |
3 | Log in to the system using the same user used in step 1. Navigate to the document details for the document created in step 1. Click `New Revision`. | Permission Denied message is shown. |

#### 9.4.31 Documents: Request Publish - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | A document is created and in a state where it can be published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Request Publish` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. `Request Publish` button is not shown on the page. |

#### 9.4.32 Documents: View Action Item Status List - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform step 1 of [test 3.4.1](#341-action-item-status-list-view). | A document is created and in a state where it can be published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Action Item Status List` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the `Action Item Status List` view. | Permission Denied screen is shown. |

#### 9.4.33 Documents: View Agenda - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Agenda` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Navigate to a group's home page. Click `Meeting Agenda`. | Permission Denied screen is shown. |

#### 9.4.34 Documents: View Change Proposal Movement Record - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Change Proposal Movement Record` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Navigate to a group's home page. Click `Change Proposal Status Record`. | Permission Denied screen is shown. |

#### 9.4.35 Documents: View Draft Documents - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.1.5](#415-check-in-document-working-paper). | Document is created and has a checked in draft. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Draft Documents` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document created in step 1. | Document details are shown. There is no `View` button. |

#### 9.4.36 Documents: View Metadata - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.1.2](#412-create-document-working-paper-template-document). | A document is created and its details are shown. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Metadata` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Attempt to navigate to the details for the document created in step 1. | Permission Denied screen is shown. |

#### 9.4.37 Documents: View Published Documents - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in as the user being used for the permission tests. Perform all steps of [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | A document is created and published. |
2 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Published Documents` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
3 | Log in to the system using the same user used in step 1. Navigate to the details for the document published in step 1. Attempt to view the published document. | Permission Denied screen is shown. |

#### 9.4.38 Groups: Manage Group - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Groups: Manage Group` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Navigate to the `Web Content Management` view for a group. | Permission Denied screen is shown. |

#### 9.4.39 Meetings: Meeting Management - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Meetings: Meeting Management` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform step 1 of [test 3.1.1](#311-meetings-view). | Permission Denied screen is shown. |

#### 9.4.40 Meetings: Respond to Action Items - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Meetings: Respond to Action Items` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform steps 1 - 2 of [test 3.4.2](#342-action-item-status-list-respond). | Action Item Status List is shown. There are no `Action` buttons shown. |

#### 9.4.41 NTDLIP: List Management - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `NTDLIP: List Management` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform step 1 of [test 7.1.1](#711-search-nation). | NTDLIP screen is shown. `New Platform` and `Manage Data Links` buttons are not shown. |

#### 9.4.42 NTDLIP: View/export NTDLIP - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `NTDLIP: View/export NTDLIP` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform step 1 of [test 7.1.1](#711-search-nation). | NTDLIP screen is shown. |
3 | Click `Export`. | Permission Denied screen is shown. |

#### 9.4.43 Submissions: View Submission Log - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Submissions: View Submission Log` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Navigate to the `Meeting Submission Log` view for a group. | Permission Denied screen is shown. |

#### 9.4.44 Voting: Manage Voting Periods - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Voting: Manage Voting Periods` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform step 1 of [test 5.1.1](#511-edit-document-association-end). | Permission Denied screen is shown. |

#### 9.4.45 Voting: View Voting Results - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Voting: View Voting Results` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform step 1 of [test 5.4.1](#541-view-voting-information). | Permission Denied screen is shown. |

#### 9.4.46 Voting: Vote on Change Proposals - Denied

This test ensures that the permission above works correctly when denied.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Voting: Vote on Change Proposals` permission in `Account Permissions` is unchecked for the user being used for the tests. If checked, un-check it and click `Save`. | Permission is disabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform steps 1 - 2 of [test 5.2.2](#522-cast-vote-nato-nation). | Permission Denied screen is shown. |

### 9.5 Granted Account Permissions

This section ensures that permissions granted via the Account Permission Matrix works correctly. The `Account Permission` screen can be found by navigating to the home page for a group, selecting `Authorised Users` and then clicking the `Permissions` icon to the right of the user being used for these tests.

> Prerequisite: A new user account has been created for this section.

#### 9.5.1 Change Proposal Comment Sheets: Check Out/In Draft - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals Comment Sheets: Check Out/In Draft` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.1.5](#415-check-in-document-working-paper). | Document is checked in successfully. |
3 | Log in as the user being used for the permission tests. Perform [test 4.1.8](#418-check-out-document-working-paper). | Document is checked out successfully.  |

#### 9.5.2 Change Proposal Comment Sheets: Generate New Comment Sheets - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals Comment Sheets: Generate New Comment Sheets` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.6.1](#461-comment-sheets-create-single-document-change-proposal). | Comments sheet is created successfully. |

#### 9.5.3 Change Proposal Comment Sheets: Publish or Reject Change Proposal Comment Sheets - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals Comment Sheets: Publish or Reject Change Proposal Comment Sheets` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.6.7](#467-comment-sheets-approve-publish). | Comment Sheet is published successfully. |
3 | Log in as the user being used for the permission tests. Perform [test 4.6.8](#468-comment-sheets-reject-publish). | Comment Sheet is rejected successfully. |

#### 9.5.4 Change Proposal Comment Sheets: Raise New Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals Comment Sheets: Raise New Revisions` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.6.2](#462-comment-sheets-create-multi-document-change-proposal). | Comment Sheet is created successfully. |
3 | Log in as the user being used for the permission tests. Perform [test 4.6.8](#468-comment-sheets-reject-publish). | Comment Sheet is published successfully. |
4 | From the `Comment Sheet Details` page, click on the `New Revision` button. | The `New Revision` page is shown. |
5 | Click on the `Create` button. | The Revision is created successfully. |

#### 9.5.5 Change Proposal Comment Sheets: Request Publish - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals Comment Sheets: Request Publish` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it. Also, make sure that the the `Change Proposals Comment Sheets: Publish or Reject Change Proposal Comment Sheets` is unchecked for the user. Click the `Save` button. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.6.6](#466-comment-sheets-request-publish). | the request for publish is sent to the relevant users via email.  |

#### 9.5.6 Change Proposal Comment Sheets: View Drafts - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals Comment Sheets: View Drafts` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.6.3](#463-comment-sheets-edit). | The Comment Sheet is downloaded, allowing the user to view the contents of the file. |

#### 9.5.7 Change Proposal Comment Sheets: View Metadata - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals Comment Sheets: View Metadata` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as a user with the role being tested. Create a draft Comment Sheet. Navigate to the `Change Proposal Details` page for the Change Proposal that the Comment Sheet was created for. | The Comment Sheet created is shown within the list of Comment Sheets. |
3 | Click on the `Details` button within the `Status` column. | The meta-data of the Comment Sheet is shown. |

#### 9.5.8 Change Proposal Comment Sheets: View Published Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Change Proposal Search` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.9.1](#491-search-change-proposal-number). | Change Proposals can be searched for using the `Search Change Proposal` page. |

#### 9.5.9 Change Proposals: Change Proposal Search - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Change Proposal Search` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.9.1](#491-search-change-proposal-number).| The Change Proposal Draft is checked out successfully. |

#### 9.5.10 Change Proposals: Check Out/In Draft  - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Check Out/In Draft` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.5.7](#457-check-out-document-change-proposal).| The Change Proposal Draft is checked out successfully. |
3 | Log in as the user being used for the permission tests. Perform [test 4.5.4](#454-check-in-document-change-proposal). | The Change Proposal Draft is checked in successfully. |

#### 9.5.11 Change Proposals: Create Change Proposal - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Change Proposal` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.5.2](#452-create-document-change-proposal-template). | Change Proposal is created successfully.  |

#### 9.5.12 Change Proposals: Manage Configuration Items - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals Manage Configuration Items` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.4.1](#441-add-configuration-item). | Configuration Item is added successfully.  |

#### 9.5.13 Change Proposals: Manage Movements - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Manage Movements` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 5.3.1](#531-adding-a-movement). | Movement is added successfully. |

#### 9.5.14 Change Proposals: New Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: New Revision` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.5.11](#4511-create-revision-change-proposal). | Change Proposal revision is created successfully.  |

#### 9.5.15 Change Proposals: Publish or Reject Change Proposals - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: New Revision` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.5.11](#4511-create-revision-change-proposal). | Change Proposal revision is created successfully.  |

#### 9.5.16 Change Proposals: Request Publish - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: Request Publish` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.5.8](#458-request-publish-to-a-document-change-proposal). | The request for publishing of the Change Proposal is sent to the Head of Delegation, or users with the `Change Proposals: Publish or Reject Documents` permission.   |

#### 9.5.17 Change Proposals: View Draft Change Proposals - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: View Draft Change Proposals` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.5.5](#455-view-document-change-proposal). | The user can view the Draft Change Proposal successfully. |

#### 9.5.18 Change Proposals: View Metadata - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: View Metadata` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Attempt to view the `Document Details` page for the Change Proposal. | The user can view the details of the Change Proposal successfully. |

#### 9.5.19 Change Proposals: View Published Change Proposals - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Change Proposals: View Published Change Proposals` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Attempt to view the `Document Details` page for a Change Proposal that has been published. | The user can view the details of the Change Proposal successfully. |

#### 9.5.20 DGWM: Check out/in draft DGWM document - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: Check Out/In Draft DGWM Document` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 6.1.12](#6112-check-out-draft-ac322-document). | The user can check out the AC322 document successfully. |
3 | Log in as the user being used for the permission tests. Perform [test 6.1.9](#619-check-in-draft-ac322-document). | The user can check in the AC322 document successfully. |
4 | Log in as the user being used for the permission tests. Perform [test 6.2.7](#627-check-out-draft-imstam-document). | The user can check out the IMSTAM document successfully. |
5 | Log in as the user being used for the permission tests. Perform [test 6.2.4](#624-check-in-draft-imstam-document). | The user can check in the IMSTAM document successfully. |
6 | Log in as the user being used for the permission tests. Perform [test 6.3.7](#637-check-out-draft-nhqc3s-document). | The user can check out the NHQC3S document successfully. |
7 | Log in as the user being used for the permission tests. Perform [test 6.3.4](#634-check-in-draft-nhqc3s-document). | The user can check in the NHQC3S document successfully. |
8 | Log in as the user being used for the permission tests. Perform [test 6.4.7](#647-check-out-draft-imswm-document). | The user can check out the IMSWM document successfully. |
9 | Log in as the user being used for the permission tests. Perform [test 6.4.4](#644-check-in-draft-imswm-document). | The user can check in the IMSWM document successfully. |
10 | Log in as the user being used for the permission tests. Perform [test 6.5.7](#657-check-out-draft-imsm-document). | The user can check out the IMSM document successfully. |
11 | Log in as the user being used for the permission tests. Perform [test 6.5.1](#654-check-in-draft-imsm-document). | The user can check in the IMSM document successfully. |
12 | Log in as the user being used for the permission tests. Perform [test 6.6.7](#667-check-out-draft-mcm-document). | The user can check out the MCM document successfully. |
13 | Log in as the user being used for the permission tests. Perform [test 6.6.4](#664-check-in-draft-mcm-document). | The user can check in the MCM document successfully. |

#### 9.5.21 DGWM: Create Document - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: Create Document` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 6.1.2](#612-create-draft-ac322-agenda-document). | The user can create an AC322 Agenda Document successfully. |
3 | Log in as the user being used for the permission tests. Perform [test 6.1.3](#613-create-draft-ac322-decision-sheet-document). | The user can create an AC322 Decision Sheet Document successfully. |
4 | Log in as the user being used for the permission tests. Perform [test 6.1.4](#614-create-draft-ac322-document). | The user can create an AC322 Document successfully. |
5 | Log in as the user being used for the permission tests.Perform [test 6.1.5](#615-create-draft-ac322-notice-document). | The user can create an AC322 Notice Document successfully. | (#616-create-draft-ac322-record-document). | The user can create an AC322 Record Document successfully. |
7 | Log in as the user being used for the permission tests. Perform [test 6.1.7](#617-create-draft-ac322-working-paper-document). | The user can create an AC322 Working Paper Document successfully. |
8 | Log in as the user being used for the permission tests. Perform [test 6.2.2](#622-create-draft-imstam-document). | The user can create an a IMSTAM Document successfully. |
9 | Log in as the user being used for the permission tests. Perform [test 6.3.2](#632-create-draft-nhqc3s-document). | The user can create a NHQC3S Document successfully. |
10 | Log in as the user being used for the permission tests. Perform [test 6.4.2](#642-create-draft-imswm-document). | The user can create an IMSWM Document successfully. |
11 | Log in as the user being used for the permission tests. Perform [test 6.5.2](#652-create-draft-imsm-document). | The user can create an IMSM Document successfully. |
12 | Log in as the user being used for the permission tests. Perform [test 6.6.2](#662-create-draft-mcm-document). | The user can create an MCM Document successfully. |

#### 9.5.22 DGWM: New DGWM Document Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: Create Document` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 6.1.13](#6113-create-revision-of-draft-ac322-document). | The user can create a new revision of an AC322 Document. |
3 | Log in as the user being used for the permission tests. Perform [test 6.2.8](#628-create-revision-of-draft-imstam-document). | The user can create a new revision of an IMSTAM Document.|
4 | Log in as the user being used for the permission tests. Perform [test 6.3.8](#638-create-revision-of-draft-nhqc3s-document). | The user can create a new revision of an NHQC3S Document.|
5 | Log in as the user being used for the permission tests. Perform [test 6.3.8](#648-create-revision-of-draft-imswm-document). | The user can create a new revision of an IMSWM Document. |
6 | Log in as the user being used for the permission tests. Perform [test 6.4.8](#648-create-revision-of-draft-imswm-document). | The user can create a new revision of an IMSWM Document. |
7 | Log in as the user being used for the permission tests. Perform [test 6.5.8](#648-create-revision-of-draft-imswm-document). | The user can create a new revision of an IMSWM Document. |
8 | Log in as the user being used for the permission tests. Perform [test 6.6.8](#648-create-revision-of-draft-imswm-document). | The user can created a new revision of an MCM Document. |

#### 9.5.23 DGWM: View Draft DGWM Document - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: Create Document` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests.Perform [test 6.1.10](#6110-view-draft-ac322-document). | The user can view the draft AC322 Document. |
3 | Log in as the user being used for the permission tests. Perform [test 6.2.5](#625-view-draft-imstam-document). | The user can view the draft IMSTAM Document. |
4 | Log in as the user being used for the permission tests. Perform [test 6.3.5](#635-view-draft-nhqc3s-document). | The user can view the draft NHQC3S Document. |
5 | Log in as the user being used for the permission tests. Perform [test 6.4.5](#645-view-draft-imswm-document). | The user can view the draft IMSWM Document. |
6 | Log in as the user being used for the permission tests. Perform [test 6.5.5](#655-view-draft-imsm-document). | The user can view the draft IMSM Document. |
7 | Log in as the user being used for the permission tests. Perform [test 6.6.6](#666-edit-draft-mcm-document). | The user can view the draft MCM Document. |

#### 9.5.24 DGWM: View Published DGWM Document Metadata - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: Create Document` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 6.7.6](#676-publish-document-review). View the details of the published document.  | The user can view the Draft Change Proposal successfully. |

#### 9.5.25 DGWM: View Published DGWM Document Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `DGWM: Create Document` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 6.7.6](#676-publish-document-review). View the details of the published document.  | The user can view the Draft Change Proposal successfully. |
3 | Click on the `View` button for the document. | The document is downloaded successfully. |

#### 9.5.26 Documents: Check Out/In Draft - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Check Out/In Draft` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.2.8](#428-check-out-document-information-paper). |  The user can check out the draft Information Paper. |
3 | Log in as the user being used for the permission tests. Perform [test 4.2.5](#425-check-in-document-information-paper). | The user can check in the draft Information Paper. |
4 | Log in as the user being used for the permission tests. Perform [test 4.1.8](#418-check-out-document-working-paper). | The user can check out the draft Working Paper. |
5 | Log in as the user being used for the permission tests. Perform [test 4.1.5](#415-check-in-document-working-paper). | The user can check in the draft Working Paper. |
6 | Log in as the user being used for the permission tests. Perform [test 4.3.7](#437-check-out-document-presentation). | The user can check out the draft Presentation. |
7 | Log in as the user being used for the permission tests. Perform [test 4.3.4](#434-check-in-document-presentation). | The user can check in the draft Presentation. |

#### 9.5.27 Documents: Create/Edit Draft Documents - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Create/Edit Draft Documents` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.1.2](#412-create-document-working-paper-template-document). | The user can create the draft Working Paper. |
3 | Log in as the user being used for the permission tests. Perform [test 4.1.7](#417-edit-document-working-paper). | The user can edit the draft Working Paper. |
4 | Log in as the user being used for the permission tests. Perform [test 4.2.2](#422-create-document-information-paper-template-document). | The user can create the draft Information Paper. |
5 | Log in as the user being used for the permission tests. Perform [test 4.2.7](#427-edit-document-information-paper). | The user can edit the draft Information Paper. |
6 | Log in as the user being used for the permission tests. Perform [test 4.3.2](#432-create-document-presentation-template). | The user can create the draft Presentation. |
7 | Log in as the user being used for the permission tests. Perform [test 4.3.6](#436-edit-document-presentation). | The user can edit the draft Presentation. |

#### 9.5.28 Documents: Document Search - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Document Search` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.9.1](#491-search-change-proposal-number). | The user can search for Documents. |

#### 9.5.29 Documents: Publish or Reject Documents - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Publish or Reject Documents` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.1.10](#4110-reject-publishing-of-a-document-working-paper). | The user can reject the publishing of a Working Paper. |
3 | Log in as the user being used for the permission tests. Perform [test 4.1.11](#4111-approve-publishing-of-a-document-working-paper). | The user can publish a Working Paper. |
4 | Log in as the user being used for the permission tests. Perform [test 4.2.10](#4210-reject-publishing-of-a-document-information-paper). | The user can reject the publishing of an Information Paper. |
5 | Log in as the user being used for the permission tests. Perform [test 4.2.11](#4211-approve-publishing-of-a-document-information-paper). | The user can publish an Information Paper. |
6 | Log in as the user being used for the permission tests. Perform [test 4.3.9](#439-reject-publishing-of-a-document-presentation). | The user can reject the publishing of a Presentation. |
7 | Log in as the user being used for the permission tests. Perform [test 4.3.10](#4310-approve-publishing-of-a-document-presentation). | The user can approve the publishing of a Presentation. |

#### 9.5.30 Documents: Raise New Revision - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Raise New Revision` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.1.12](#4112-create-revision-working-paper). | The user can create a new revision for the Working Paper. |
3 | Log in as the user being used for the permission tests. Perform [test 4.2.12](#4212-create-revision-information-paper). | The user can create a new revision for the Information Paper. |
4 | Log in as the user being used for the permission tests. Perform [test 4.3.11](#4311-create-revision-presentation). | The user can create a new revision for the Presentation. |

#### 9.5.31 Documents: Request Publish - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: Request Publish` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.1.9](#419-request-publish-to-a-document-working-paper). | The user can request publishing of the Working Paper. |
3 | Log in as the user being used for the permission tests. Perform [test 4.2.9](#429-request-publish-to-a-document-information-paper). | The user can request publishing of the Information Paper. |
4 | Log in as the user being used for the permission tests. Perform [test 4.2.8](#438-request-publish-to-a-document-presentation). | The user can request publishing of the Presentation. |

#### 9.5.32 Documents: View Action Item Status List - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Action Item Status List` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 3.4.1](#341-action-item-status-list-view). | The user can view the `Action Item Status List` page. |

#### 9.5.33 Documents: View Agenda - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Agenda` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 3.2.14](#3214-meeting-agenda-view-agenda). | The user can view the Agenda that has been created for the Meeting. |

#### 9.5.34 Documents: View Change Proposal Movement Record - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Change Proposal Movement Record` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 5.3.3](#533-change-proposal-status-record-view). | The user can view the Change Proposal Movement Record page. |
3 | Log in as the user being used for the permission tests. Perform [test 5.3.4](#534-change-proposal-status-record-download-word-document). | The user can download the Word Document successfully. |

#### 9.5.35 Documents: View Draft Documents - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Draft Documents` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 4.2.6](#426-view-document-information-paper). | The user can view the draft Information Paper. |
3 | Log in as the user being used for the permission tests. Perform [test 4.1.6](#416-view-document-working-paper). | The user can view the draft Working Paper. |
4 | Log in as the user being used for the permission tests. Perform [test 4.3.5](#435-view-document-presentation). | The user can view the draft Presentation. |

#### 9.5.36 Documents: View Metadata - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Metadata` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Navigate to the `Document Details` page of a Working Paper. | The user can view the details of the Working Paper. |
3 | Log in as the user being used for the permission tests. Navigate to the `Document Details` page of an Information Paper. | The user can view the details of the Information Paper. |
4 | Log in as the user being used for the permission tests. Navigate to the `Document Details` page of a Presentation. | The user can view the details of the Presentation. |

#### 9.5.37 Documents: View Published Documents - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Documents: View Published Documents` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Attempt to view a published Information Paper. | The user can view the published Information Paper. |
3 | Log in as the user being used for the permission tests. Attempt to view a published Working Paper. | The user can view the published Working Paper. |
4 | Log in as the user being used for the permission tests. Attempt to view a published Presentation. | The user can view the published Presentation. |

#### 9.5.38 Groups: Manage Group - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Groups: Manage Group` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 1.12.2](#1122-group-management-new). | The user can create a new Group. |

#### 9.5.39 Meetings: Meeting Management - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Meetings: Meeting Management` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform all tests within [module 3.1](#31-meeting-management). | The user can perform Meeting Management tasks. |

#### 9.5.40 Meetings: Respond to Action Items - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Meetings: Respond to Action Items` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 3.4.2](#342-action-item-status-list-respond). | The user can respond to Action Items. |

#### 9.5.41 NTDLIP: List Management - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `NTDLIP: List Management` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform all tests within [module 7.2](#72-data-link-management). | The user can manage Data Links within the NTDLIP. |
3 | Log in as the user being used for the permission tests. Perform all tests within [module 7.3](#73-platform-management). | The user can manage Platforms within the NTDLIP. |

#### 9.5.42 NTDLIP: View/export NTDLIP - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `NTDLIP: View/Export NTDLIP` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform [test 7.1.2](#712-search-data-link). | The user can view the NTDLIP page, and search for Data Links. |
3 | Log in as the user being used for the permission tests. Perform [test 7.1.8](#718-search-export). | The user can export the results of an NTDLIP search. |

#### 9.5.43 Submissions: View Submission Log - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Submissions: View Submission Log` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Navigate to the `Submissions Log` page. | The `Submissions Log` page is successfully shown. |

#### 9.5.44 Voting: Manage Voting Periods - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Voting: Manage Voting Periods` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as the user being used for the permission tests. Perform all tests within [module 5.1](#51-voting-periods). | The user can manage the Voting Periods for a Meeting. |

#### 9.5.45 Voting: View Voting Results - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Voting: View Voting Results` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as a user with the role being tested. Perform [test 5.4.1](#541-view-voting-information). | The user can view the Voting Results for a Voting Period. |

#### 9.5.46 Voting: Vote on Change Proposals - Granted

This test ensures that the permission above works correctly when granted. The whole test must be repeated for each of the roles listed in the table.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Log in to the system as a user with the `Groups: Manage Group` permission. Ensure that the `Voting: Vote on Change Proposals` permission in `Account Permissions` is checked for the user being used for the tests. If unchecked, check it and click `Save`. | Permission is enabled for the permission test user. |
2 | Log in as a user with the role being tested. Perform [test 5.2.2](#522-cast-vote-nato-nation). | The user can view the Voting Results for a Voting Period. |

## Results

### Test Failures

Step | Comment | Action
:----|:--------|:------
2.1 | ~~XYZ still appears~~ | Raised [ABC123-213](https://v-jira/issues/ABC123-213)

### Observations

Step | Comment | Action
:----|:--------|:------
1.1 | ~~Make text bigger to aid user~~ | Raised [ABC123-214](https://v-jira/issues/ABC123-214)
