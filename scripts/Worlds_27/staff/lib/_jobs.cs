#include "../../lib/_eligible_scramblers.cs"

Define("EligibleRunner", true)

Define("Judges", Job("judge", 10,
                     assignStations=true,
                     eligibility=And(Not(HasProperty(STAGE_LEAD)),
                                     BooleanProperty(STAGE_STAFF))))
Define("Scramblers", Job("scrambler", {3, Number},
                         eligibility=And(CanScramble({2, Event}),
                                         (NumberProperty("percent-scrambler") > 0),
                                         Not(HasProperty(STAGE_LEAD)),
                                         BooleanProperty(STAGE_STAFF))))
Define("Runners", Job("runner", {3, Number},
                      eligibility=And(EligibleRunner({2, Event}),
                                      (NumberProperty("percent-runner") > 0),
                                      Not(HasProperty(STAGE_LEAD)),
                                      BooleanProperty(STAGE_STAFF))))
Define("Delegate", Job("Delegate", 2, eligibility=BooleanProperty(STAGE_LEAD)))