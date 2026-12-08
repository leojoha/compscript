#include "_assignment_sets.cs"
#include "_group_scorers.cs"

Define("AssignRoundTwo",
       AssignGroups({1, Round},
                    RoundTwoAssignmentSets({1, Round}),
                    DefaultScorers(Date(RoundStartTime({1, Round})),
                                   EventForRound({1, Round})),
                     stationRules=[]))
                     
Define("AssignSemifinals",
       AssignGroups({1, Round},
                    SemifinalAssignmentSets({1, Round}),
                    DefaultScorers(Date(RoundStartTime({1, Round})),
                                   EventForRound({1, Round})),
                     stationRules=[]))

Define("FinalsStations",
       [StationAssignmentRule(true, "ascending", RoundPosition(PreviousRound({1, Round})))])

Define(
  "Assign333Semifinals",
  AssignGroups(
    {1, Round},
    [AssignmentSet(
        "Group 1",
        In(RoundPosition(PreviousRound({1, Round})),
           [60, 57, 54, 51, 48, 45, 42, 39, 36, 33,
            30, 27, 24, 21, 18, 15, 12, 9, 6, 3]),
        In(Stage(), HallA())),
      AssignmentSet(
        "Group 2",
        In(RoundPosition(PreviousRound({1, Round})),
           [59, 56, 53, 50, 47, 44, 41, 38, 35, 32,
            29, 26, 23, 20, 17, 14, 11, 8, 5, 2]),
        In(Stage(), HallA())),
      AssignmentSet(
        "Group 3",
        In(RoundPosition(PreviousRound({1, Round})),
           [58, 55, 52, 49, 46, 43, 40, 37, 34, 31,
            28, 25, 22, 19, 16, 13, 10, 7, 4, 1]),
        In(Stage(), HallA()))],
    DefaultScorers(Date(RoundStartTime({1, Round})),
      EventForRound({1, Round})),
    stationRules=[]))

Define("AssignFinals",
       AssignGroups({1, Round}, FinalsAssignmentSets({1, Round}),
                    stationRules=FinalsStations({1, Round})))