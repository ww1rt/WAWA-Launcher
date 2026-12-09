using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Models
{
    /// <summary>
    /// Describes the update plan type.
    /// </summary>
    public enum UpdatePlanType
    {
        /// <summary>
        /// Given update plan require the all units to be executed.
        /// </summary>
        Full = 0,

        /// <summary>
        /// Given update plan require just one or more, but not all units to be executed.
        /// </summary>
        Partial = 1,

        /// <summary>
        /// Given update plan is deactivated and cannot be processed in future.
        /// </summary>
        Deactivated = 2,
    }
}
