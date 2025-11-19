# Container Farms Project - DNT
If you wish to view our stories and progress, here is [the link](https://jac-winter-2022.atlassian.net/jira/software/projects/FPD/boards/1/backlog). If this does not work, you can find the PDF [here](/Images/wireframe.pdf).

If you wish to see the video for the first iteration of the mobile app, [click here](https://web.microsoftstream.com/video/2eefa0c3-46fd-47b6-b217-ceacb17b6a0e).

To view the hardware documentation for milestone 4, [click here](https://docs.google.com/document/d/10fxfGvPhiab_x1NWrQiL-5dqJcEGfOdqYfoNnUmj3uw/edit?usp=sharing).

---

## Design Document
To get a better view of the wireframe diagram, please visit our [Lucidcharts diagram](https://lucid.app/lucidspark/2334d106-9242-4263-9417-a25f5ad36a7a/edit?invitationId=inv_4efc5353-36f9-499c-b7fd-aa244e3618bc). Log in may be required.

### Functional Overview
The app will be used for 2 different roles within the fleet overseeing the plants and containers. The first role being the farm technician will be overseeing all the data relating to the plant’s containers and controlling whether the plants need to be cooled via a fan. The fleet manager, which is the second role, will be overseeing the location of the containers and the security system within them to ensure they make it to their destination safely.

### Design Overview
Describe how the app will function in greater detail. Include the description of each screen, as well as screen design, and any information about the navigation between the screens. 

When a user first opens the app they are greeted with two options for roles that will dictate how they use the app: Farm Technician and Fleet Manager

Since a login screen (with roles) is not a primary feature to implement, this acts as a placeholder for selecting which role to view / edit the information as. A login screen may be implemented later. 

![Image of first page of app.](/Images/image-1.png "First Page of App")

Whether you select Farm Technician or Fleet Manager, you are navigated to a listview displaying all the containers.

It is always best to have a listview of all the active containers even if there is only one to be displayed. The app should have the functionality to add more than one container for expandability.

![Image of relation between list and edit / add page.](/Images/image-2.png "Relation of Two Pages")

If you choose to add a new item you will be navigated to a page to enter the name of this new container as well as the connection ID pertaining to it. If you choose to edit an element it will automatically fill the information as intended. Choosing delete will obviously delete the item from the list.

If you click on a container and you have selected the role of Farm Technician on the first screen you will be navigated to the page that monitors the plant container that you selected. Here you can read the temperature in the container, the humidity, the water levels and the soil moisture. As a farm technician you are also able to enable the fan for the plants through a toggle switch.

![Image of plant dashboard.](/Images/image-3.png "Plant Dashboard")

If you choose to be a Fleet Manager when first opening the app, when clicking on a container in the listview, you are navigated to a new page asking the user whether they would like to see the Security subsystem or the Geo-Location subsystem.

![Image of selecting between two pages.](/Images/image-4.png "Page Selection")

When selecting Security you are brought to a new page that reads different information pertaining to the security of the container. You can monitor the noise and luminosity levels and the motion within the container. You can also change whether the container is locked or not as well as being able to turn on a buzzer alarm in the container in the case of an emergency.

![Image of security dashboard.](/Images/image-5.png "Security Dashboard")

When selecting Geo-Location, the user will be presented with the location of the container displayed on a map, the map will also have a dropdown to select past dates to see the previous locations of the container. This page will also keep track and show the user the current vibration levels and banking angle of the container in order for them to keep track of the physical situation of the container. These monitors will turn red if their levels go above a predetermined threshold to show the fleet manager that the container might be in danger, they will then be able to toggle the buzzer on to alarm whoever is working on the container currently. Once the danger is gone, they will be able to turn the buzzer back off.

![Image of geo-location dashboard.](/Images/image-4.png "Geo-Location Dashboard")

### Prioritization
#### Must Develop
All core features and functionality is at the top in terms of priority. These features include:
-    Navigation
-    Implementing IoT devices
-    Communicating with IoT devices
-    Dashboard / page for farm technicians
-    Dashboard / page for fleet manager

#### Would Like to Develop / Could Develop if Time Permits
These are the features that would like to be implemented, but it is strictly dependant on if it can be done within our strict schedule:
-    User authentication / login
-    User roles
-    Map for geo-location
-    Location history

#### Not Likely to Develop
The following features are not likely to be developed due to time constraints and needing more research to implement:
-    IoT encapsulation (I.E. separate devices for separate subsystems)
-    Remote database with MySQL, MongoDB or PostgreSQL

### Schedule
| Feature(s)                    | Due Date |
| ----------------------------- | -------- |
| Plant Subsystem (Epic) *        | May 6th  |
| Security Subsystem (Epic) *     | May 6th  |
| Geo-Location Subsystem (Epic) * | May 6th  |
| App Navigation                | May 13th |      
| Adding / Removing Containers  | May 13th |
| All Page *Skeletons* Implemented | May 13th |
| Displaying IoT Info for Each Respective Page (Dashboards) | May 20th |
| Toggling IoT Features         | May 2oth |
| All Bugs and Regressions Fixed | May 23rd |

**Includes writing to the hub and telemetry*

### Potential Showstoppers and Open Questions
As of right now, there are no potential showstoppers. However, one question that is still present is how each of our subsystems are going to connect. Is it through one IoT hub? Or is the application using multiple IoT hubs to read data from?

---

## Team Contract

This is an informal contract to ensure that all team members have a common understanding of what is expected in terms of work standards, communication, division or work, and conflict resolution.

### Team Members

-   Member A: Thomas Fortier

-   Member B: Nicholas Vitsentzatos 

-   Member C: David Flores

### Strength & Weaknesses

Within the context of this project, what are the strengths and weaknesses that each member brings to the team?

-   Nicholas

    -   (+) Good with IoT devices and working with azure cloud services.

    -   (+) Great organization skills

    -   (-) Knowing when to take a break (burning myself out by working non-stop)

    -   (-) Researching to find the best way to do something, sometimes I simply try to just do it without properly researching.

-   Thomas:

    -   (+) Good communication skills.

    -   (+) Strong in Xamarin, IoT devices and Azure Cloud services.

    -   (-) Finding proper documentation for certain devices and concepts.

    -   (-) Limiting the scope of tasks

-   David:

    -   (+) Good communication skills

    -   (+) Understanding and applying the concepts of application development

    -   (-) Using stack overflow instead of going through the documentation sometimes.

    -   (-) Knowing when to ask for help when I'm stuck.

### Definition of "good enough" for this project

The term "good enough" will mean to have all core user stories completed, fully-implemented and bug-free. Additional features that do not pertain to the core functionality of the app are secondary.

### Division of work

The division of the work will be determined at every sprint meeting (weekly). In essence, everyone will be given stories for that particular sprint and the story points will be distributed evenly amongst each other. 

### Frequency of communication

In order for us to communicate effectively, our team must communicate frequently. However, every member of the team is expected to communicate at least once per week at each sprint meeting. Moreover, each team member is expected to attend every sprint meeting. We will be primarily using Discord as our means of communication.

### Response delays

A response is expected within 24 hours of a message if the message is directed at them specifically. There is no exception to weekends, unless a member has stated that they will not be available for a certain duration of time and will not be able to answer messages.

### Receiving feedback

Examples of receiving feedback:

-   Nicholas: Hey Nick, is there a reason that you did not do your work? Is everything ok? In the future don't hesitate to reach out for help if you feel like you might not be able to finish your work in time.

-   David: Hey David, I noticed your part of the work was not done within the given timeframe could you please prevent this from happening in the future because we are a team and we all depend on each other.

-   Thomas: Hey Thomas. I sent you a message two nights ago and have still not heard a response. I know that everyone has their own lives outside of school, but if you could find the time in the future to let us know that you will be unavailable, that would be greatly appreciated.

### In case of conflict

If a team member fails to communicate as described in this contract or does not respond to constructive feedback, the first approach is to talk to the person directly and ask why they could not meet these standards. Next, we should discuss what needs to be done better for the future and come to a consensus. If this occurs more than two times, a discussion should be conducted with a teacher.

---
