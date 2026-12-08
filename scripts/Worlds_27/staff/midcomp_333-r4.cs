# Add staff

#include "../lib/_constants.cs"

Map([1, 2, 3, 4],
    All(
      ManuallyAssign([WCAid], _333-r4, YELLOW, Arg<Number>(), "staff-runner"),
      ManuallyAssign([WCAid], _333-r4, DARK_BLUE, Arg<Number>(), "staff-runner"),
      ManuallyAssign([WCAid], _333-r4, YELLOW, Arg<Number>(), "staff-scrambler"),
      ManuallyAssign([WCAid], _333-r4, DARK_BLUE, Arg<Number>(), "staff-scrambler"),
      ManuallyAssign([WCAid], _333-r4, YELLOW, Arg<Number>(), "staff-judge"),
      ManuallyAssign([WCAid], _333-r4, DARK_BLUE, Arg<Number>(), "staff-judge")))

Map([5, 6, 7, 8],
    All(
      ManuallyAssign([WCAid], _333-r4, YELLOW, Arg<Number>(), "staff-judge"),
      ManuallyAssign([WCAid], _333-r4, DARK_BLUE, Arg<Number>(), "staff-judge"),
      ManuallyAssign([WCAid], _333-r4, YELLOW, Arg<Number>(), "staff-scrambler"),
      ManuallyAssign([WCAid], _333-r4, DARK_BLUE, Arg<Number>(), "staff-scrambler"),
      ManuallyAssign([WCAid], _333-r4, YELLOW, Arg<Number>(), "staff-runner"),
      ManuallyAssign([WCAid], _333-r4, DARK_BLUE, Arg<Number>(), "staff-runner")))