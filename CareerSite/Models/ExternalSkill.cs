namespace Hrm.CareerSite.Models;

/// <summary>Skills and rating levels available for an external application.</summary>
public sealed record ExternalSkill(Guid Id, string SkillId, string Name, bool IsJobSkill, List<ExternalSkillLevel> Levels);

/// <summary>A rating level available for a skill.</summary>
public sealed record ExternalSkillLevel(Guid Id, string Level, string Description);

/// <summary>A candidate's rating for a skill.</summary>
public sealed record ExternalSkillRating(Guid SkillId, Guid RatingLevelId);
