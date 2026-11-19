using System;
using System.Collections.Generic;
using System.Text;

namespace FixDesk.Application.Common.Abstractions
{
    public record AuthResult(
         string AccessToken,
         DateTime ExpiresAt
    );
}
