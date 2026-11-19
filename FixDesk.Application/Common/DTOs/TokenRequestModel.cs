using System;
using System.Collections.Generic;
using System.Text;

namespace FixDesk.Application.Common.DTOs;

/// <summary>
/// Minimal identity payload the token generator needs.
/// Kept transport-agnostic: this record crosses the module boundary.
/// </summary>
public record TokenRequestModel(
    Guid UserId,
    string UserRole
);
