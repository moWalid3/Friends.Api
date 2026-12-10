using Friends.Api.Entities.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Friends.Api.RequestParameters.Member;

public record MemberFilteringParameters(
     [property: FromQuery(Name = "gender")] Gender? Gender,
     [property: FromQuery(Name = "minAge")] int MinAge = 10,
     [property: FromQuery(Name = "maxAge")] int MaxAge = 100);
