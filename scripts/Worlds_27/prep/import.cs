#include "../lib/_constants.cs"

# Update board


ReadSpreadsheet("1hzt0qfEeZ5FPLdn5FPcVabWG1jo2iEWmUcbO6GWxQKA", offset=2, sheetTitle="For CompScript_1 (do not touch)")

# Set some derived properties.
DeleteRole(Persons(HasRole(DATAENTRY)), DATAENTRY)
AddRole(
    Persons(
        (StringProperty("staff-team-form") == "staff-dataentry")
    ), DATAENTRY)

DeleteProperty(Persons(HasProperty(STAGE_STAFF)), STAGE_STAFF)
SetProperty(
    Persons(
        (StringProperty("staff-team-form") == "stage-staff")
    ), STAGE_STAFF, true)

DeleteProperty(Persons(HasProperty(SIDE_ROOM_TEAM)), SIDE_ROOM_TEAM)
SetProperty(
    Persons(
        (StringProperty("staff-team-form") == "side-room")
    ), SIDE_ROOM_TEAM, 1)

DeleteProperty(Persons(HasProperty(LIVE_STREAM)), LIVE_STREAM)
SetProperty(
    Persons(
        (StringProperty("staff-team-form") == "live-stream")
    ), LIVE_STREAM, true)

DeleteProperty(Persons(HasProperty(BOOTHS)), BOOTHS)
SetProperty(
    Persons(
        (StringProperty("staff-team-form") == "booths")
    ), BOOTHS, true)

DeleteProperty(Persons(HasProperty(ORGANIZER)), ORGANIZER)
SetProperty(
    Persons(
        (StringProperty("staff-team-form") == "organizer")
    ), ORGANIZER, true)

DeleteProperty(Persons(HasProperty(STAGE_LEAD)), STAGE_LEAD)
SetProperty(
    Persons(
        (StringProperty("staff-team-form") == "stage-lead")
    ), STAGE_LEAD, true)
SetProperty(Persons(BooleanProperty(STAGE_LEAD)), "percent-judge", 5)
SetProperty(Persons(BooleanProperty(STAGE_LEAD)), "percent-scrambler", 5)
SetProperty(Persons(BooleanProperty(STAGE_LEAD)), "percent-runner", 5)
SetProperty(Persons(BooleanProperty(STAGE_LEAD)), "percent-Delegate", 100)

DeleteProperty(Persons(HasProperty(WCA_BOARD)), WCA_BOARD)
SetProperty(Filter([2014GULA02, 2013ARVI02, 2018SMIT42, 2016VEDM01, 2022HEXT01, 2016LOPE37], Not(IsNull(Arg<Person>()))), WCA_BOARD, true)