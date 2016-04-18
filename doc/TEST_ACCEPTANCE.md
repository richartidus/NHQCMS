# NATO - CMS: Acceptance Tests
[TOC]

## Introduction
This document contains the instructions required to perform formal testing of the overall system with respect to user needs, requirements, and business processes. These acceptance tests form part of the overall User Acceptance Test (UAT) and are used to peform:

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
1.1.1 | While logged out navigate to the CMS home page. | The login form should load. |
1.1.2 | With the login form blank, click the Log In button. | Error messages should be displayed on the Username and Password fields showing that they are required. |
1.1.3 | Attempt to log in using a random username and password combination. | An error should be displayed saying the username or password is incorrect. |
1.1.4 | Attempt to log in using the username provided at the start of the test, but use an incorrect password. | An error should be displayed saying the username or password is incorrect. |
1.1.5 | Attempt to log in using the username and password provided at the start of the test. | The system should log in and redirect to the CMS home page. The username of the account should be shown on the top-right corner of the screen. |

#### 1.2 Logout
Ensure a user can log in to the system.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1.2.1 | Ensure you have logged in to the system (If logged out, complete test 1.1).  Navigate to the CMS home page, using the URL provided. | The CMS home page should load. |
1.2.2 | Click on the username in the top-right corner of the screen and select Log Out. | The system will log out and redirect to the Log In page. |
1.2.3 | Attempt to navigate to the CMS home page. | The system should still be logged out and redirect back to the Log In page. |

#### 1.3 Login via URL
Ensure a user is redirected to the correct page when logging in via a URL.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1.3.1 | While logged out navigate to the Notifications URL (URL provided at start of test/Notification). | The system should redirect to the login page. |
1.3.2 | Enter the username and password provided at the start of the test and click Log In. | The system should redirect the user to the Notifications page. |

### 2. Users
### 3. IMS Header Logos
### 4. Web Content Management

The Landing Page for the CMS can be managed via an interface accessible to Administrator users. 

> Prerequisite: User must be an Administrator.

#### 4.1 Web Content Management - View
Ensure an Administrator user can view the Web Content Management page, and that the default values are shown.

> Make a note of the values included on the NHQC3S landing page, when first logging in.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the Web Content link within the Administration navigation menu. | The Web Content Management page is shown. |
2 | Examine the Message Header field. | The value is the same as the Welcome panel header on the landing page.  |
3 | Examine the Message Body field. | The value is the same as the content of the Welcome panel on the landing page. |

### 4.2 Web Content Management - Edit
Ensure an Administrator user can edit the landing page for the CMS, using the Home Content Management page.

Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Clear the Message Header value, and click the Save button. | The landing page is shown, with the placeholder 'Header' shown for the Welcome panel header. |
2 | Return to the Web Content Management p
### 5. Classifications
### 6. NATO Bodies
### 7. NATO Agencies
> Prerequisite: Component 6 must be completed.

### 8. Communities
### 9. Nations
> Prerequisite: Component 9 must be completed.

### 10. Releasability
> Prerequisite: Componenet 10 must be completed.

### 11. Support Staffs
### 12. Groups
### 13. Log Management

Log viewing is supported in the CMS, via a panel accessible to Administrator users. 

These tests will ensure that an Administrator user can view the logs and filter the results.

> Prerequisite: User must be an Administrator.

#### 13.1 Viewing Logs
Ensures that an Administrator user can access the Log Management screen, and that data is loaded.


Step | Action | Expected Results | Success (Y/N)
:----|:-------|:-----------------|:------------:
1 | Click on the Logs link within the Administration navigation menu.  | The Log Management page is shown. | 
2 | Examine the Date From field. | The value is exactly a day previous to the current date and time. |
3 | Examine the Date To field. | The value is the current date and time. |
4 | Examine the Error Type checkboxes. | The values selected are Fatal, Error, Warn and Info. |
5 | Examine the Error Reference Filter | The text box is empty. |

#### 13.2 Filtering Logs
Ensures that an Administrator user can filter logs based on a query or via a direct Error Reference.

> TO DO 

## Results
### Test Failures

Step | Comment | Action
:----|:--------|:------
2.1 | ~~XYZ still appears~~ | Raised [ABC123-213](https://v-jira/issues/ABC123-213)

### Observations

Step | Comment | Action
:----|:--------|:------
1.1 | ~~Make text bigger to aid user~~ | Raised [ABC123-214](https://v-jira/issues/ABC123-214)