using System;
using System.Collections.Generic;
using System.Text;

namespace FixDesk.Application.Common.DTOs;

public record ShopSettings(
    string ShopName,
    string? PhoneNumber,
    string? Address,
    InspectionSettings Inspection);

public record InspectionSettings(
    bool IsEnabled,
    int DefaultFeeInCents);