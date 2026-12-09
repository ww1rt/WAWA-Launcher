using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.Models
{
    /// <summary>
    /// Represents the status of manager during its working.
    /// </summary>
    /// <param name="Stage">Stage.</param>
    /// <param name="Percent">Precents of complition.</param>
    public record struct AssetManagerStatus(
        AssetManagerStage Stage,
        double Percent);
}
