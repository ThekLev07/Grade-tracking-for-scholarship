# MVP Goals

## User stories

Our user stories follow the scheme:
As a student I want to \<Capability\>, so that I can \<Result\>.

In the tables we determined the Impact a feature would make on the average user, and also the Implementation Complexity of that feature.
To expressly link our User Hypotheses to the User Stories we grouped the stories to our personas defined earlier, while also including a table containing the stories all of our personas would want.
Some user stories can form groups, because they have a similar backend and even though their complete implementation one-by-one would be highly complex, together they should not be all high complexity, since implementing one makes the rest trivial. We tried to account for this by lowering their complexity.

## Common User Stories

| ID  | Capability                                       | Result                                  | Priority/Impact | Implementation Complexity |
| :-: | ------------------------------------------------ | --------------------------------------- | :-------------: | ------------------------: |
|  1  | Add subject                                      | Track my progress in that subject       |      High       |                    Medium |
|  2  | Edit subject                                     | Modify class parameters to correct them |      High       |                       Low |
|  3  | Add an exam to a subject                         | Input my results later                  |      High       |                    Medium |
|  4  | Add result to an exam                            | Track my progress                       |      High       |                       Low |
|  5  | Edit result to an exam                           | Overwrite previous data                 |      High       |                       Low |
|  6  | Remove subject                                   | Delete accidentally added classes       |      High       |                       Low |
|  7  | View exam results                                | Track my performance                    |      High       |                       Low |
|  8  | Access information about my progress for a class | Plan for future exams                   |      High       |                    Medium |
|  9  | Look up statistics of my performance             | Estimate future results                 |      High       |                      High |
| 10  | View automatic estimates                         | See if I am on the right track          |      High       |                      High |
| 12  | Filter subjects based on semester                | Search up past results                  |     Medium      |                    Medium |
| 13  | Filter subjects based on completion              | Filter out unnecessary information      |     Medium      |                    Medium |
| 16  | Temporarily hide subject                         | I can better control my classes         |       Low       |                       Low |
| 27  | Add Location and Timing info to subjects	      |I can view subject info in the application|	Medium         |	Medium                   |
| 28  | Add Location and Timing info to exams	         |I can view exam info in the application  |	Medium         |	Medium                   |

### User Story for Alice

| ID  | Capability                             | Result                                       | Priority/Impact | Implementation Complexity |
| :-: | -------------------------------------- | -------------------------------------------- | :-------------: | ------------------------: |
| 11  | Mark a subject as completed            | Completion progress                          |      High       |                       Low |
| 18  | Look up previous semester results      | Have easy access to data if required         |       Low       |                       Low |
| 19  | Download data                          | Access my progress offline                   |       Low       |                    Medium |
| 23  | Add future subjects                    | Plan ahead                                   |       Low       |                    Medium |
| 26  | Give manual prediction to exam results | Get an estimate of my performance in a class |     Medium      |                    Medium |

### User Story for Ben

| ID  | Capability                                    | Result                                   | Priority/Impact | Implementation Complexity |
| :-: | --------------------------------------------- | ---------------------------------------- | :-------------: | ------------------------: |
| 14  | See a graph showing my progress for a subject | Have a more intuitive display of results |     Medium      |                      High |
| 20  | Share template for a class                    | Help my classmates                       |       Low       |                      High |
| 21  | Add my classmates as contacts                 | Compare our results                      |       Low       |                      High |
| 22  | Send messages to contacts in a given class    | Discuss information about subject        |       Low       |                      High |

### User Story for Chris

| ID  | Capability                                                     | Result                                               | Priority/Impact | Implementation Complexity |
| :-: | -------------------------------------------------------------- | ---------------------------------------------------- | :-------------: | ------------------------: |
| 15  | Use NEPTUN to import classes                                   | Automate class creation                              |     Medium      |                      High |
| 17  | See if I am failing in any classes                             | Avoid failing the classes                            |       Low       |                    Medium |
| 24  | Define prerequisite classes                                    | Track what classes require the completion of another |       Low       |                       Low |
| 25  | See if failing a class results in falling behind by a semester | Pay extra attention to that class                    |       Low       |                    Medium |
| 29  | Set reminder for an exam                                       | Get reminded of upcoming exams                       |     Medium      |                    Medium |

## MVP content

1,2,3,4,5,6,7,8,9,11,12,13,26,27,28 <br>
In our opinion this application's main goal was to give an easier access to study related data, and with our MVP goal we tried to reflect the core principles required for this kind of application. Additional features not included in our MVP are mainly ease-of-use and visualization of already existing data, thus not necessary.

## KPI (Key Performance Indicator)

Our KPIs are split into 2 user groups depending on payment methods.

1. Free users
   Usage of the app is free, but ads are present in the application, which we can measure. <br>
   The target for this KPI is 20 AD impressions per user per tracked subject (Over the semester)

2. Premium users
   Users can upgrade to remove ads forever, with a one-time payment. We can track the ratio of Premium users to free users. <br>
   The target for this KPI is 5%
