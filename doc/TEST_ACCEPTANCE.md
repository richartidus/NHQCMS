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
Location | **~~borwell Ltd, Mavlern Office~~**
Started Date | **~~DD/MM/YYYY~~**
Finished Date | **~~DD/MM/YYYY~~**

## Acceptance Tests
Below are the acceptance tests that the tester should carry out during the FAT/SAT.

When a test step `Action` meets the `Expected Results`, mark the `Success` column with **`Y`**. 

When a test step `Action` fails to meet the `Expected Results`, mark the `Success` column with **`N`** and record the details on the failure in the [Test Failures](#TestFailures) table in the [Results](Results) section. 

Whilst performing the acceptance tests, the tester might discover an area of the system that could benefit from a user interface change, additional feature, etc... These observations should be recorded in the [Observations](#Observations) table in the [Results](Results) section.

### 1. Logging In/Out
> Prerequisite: Clean installation with seed data. Please ensure the following scripts have been run on the database, in the order specified:
1. InstallationAndMigrationScript.sql
2. NTDLIPMigrationScript.sql
3. DGWMUpdatedScript.sql
4. StagingUsers.sql

#### 1.1 Login
Ensure a user can log in to the system.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | While logged out navigate to the CMS home page. | The login form should load. |
2 | With the login form blank, click the `Log In` button. | Error messages should be displayed on the Username and Password fields showing that they are required. |
3 | Attempt to log in using a random username and password combination. | An error should be displayed saying the username or password is incorrect. |
4 | Attempt to log in using the username provided at the start of the test, but use an incorrect password. | An error should be displayed saying the username or password is incorrect. |
5 | Attempt to log in using the username and password provided at the start of the test. | The system should log in and redirect to the CMS home page. The username of the account should be shown on the top-right corner of the screen. |

#### 1.2 Logout
Ensure a user can log in to the system.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Ensure you have logged in to the system (If logged out, complete test 1.1).  Navigate to the CMS home page, using the URL provided. | The CMS home page should load. |
2 | Click on the username in the top-right corner of the screen and select `Log Out`. | The system will log out and redirect to the Log In page. |
3 | Attempt to navigate to the CMS home page. | The system should still be logged out and redirect back to the Log In page. |

#### 1.3 Login via URL
Ensure a user is redirected to the correct page when logging in via a URL.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | While logged out navigate to the Notifications URL (URL provided at start of test/Notification). | The system should redirect to the login page. |
2 | Enter the username and password provided at the start of the test and click Log In. | The system should redirect the user to the Notifications page. |

### 3. Users
### 4. IMS Header Logos

#### 4.1 IMS Header Logo Management View
Ensure a super user can navigate to the IMS Header Logo Management screen.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a super user, navigate to the IMS Header Logo Management page, by clicking on `Administration` > `IMS Header Logos` in the menu bar. | The IMS Header Logo Management page should load. The view will contain a list of IMS Header Logos already populated in the system. |

#### 4.2 New IMS Header Logo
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

#### 4.3 Delete IMS Header Logo
Ensure a super user can delete a IMS header logo from the application.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | As a super user, navigate to the IMS Header Logo Management page, by clicking on `Administration` > `IMS Header Logos` in the menu bar. | The IMS Header Logo Management page should load. |
2 | Click on the delete button (red X) to the right of the `Test IMS Header` logo creted in test 4.2. | A confirmation dialog is displayed. |
3 | Click `Cancel`. | The confirmation dialog closes, and the `Test IMS Header` logo remains in the list. |
4 | Repeat step 2. Click `Delete`. | The IMS Header Logo Management page reloads, and the `Test IMS Header` logo no longer appears in the list. |

### 5. Home Content Management
### 6. Classifications
### 7. NATO Bodies
### 8. NATO Agencies
> Prerequisite: Component 6 must be completed.

### 9. Communities
### 10. Nations
> Prerequisite: Component 9 must be completed.

### 11. Releasability
> Prerequisite: Componenet 10 must be completed.

### 12. Support Staffs
### 13. Groups
### 2. Logs

## Results
### Test Failures

Step | Comment | Action
:----|:--------|:------
2.1 | ~~XYZ still appears~~ | Raised [ABC123-213](https://v-jira/issues/ABC123-213)

### Observations

Step | Comment | Action
:----|:--------|:------
1.1 | ~~Make text bigger to aid user~~ | Raised [ABC123-214](https://v-jira/issues/ABC123-214)