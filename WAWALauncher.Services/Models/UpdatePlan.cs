using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;

namespace WAWALauncher.Services.Models
{
    public class UpdatePlan
    {
        private readonly List<UpdatePlanUnit> _planUnits = new();
        public string AssemblyName { get; }
        public UpdatePlanType PlanType => _planUnits.Any() && _planUnits.All(u => u.UpdateRequired) ? UpdatePlanType.Full :
                                          _planUnits.Any() && _planUnits.All(u => !u.UpdateRequired) ? UpdatePlanType.Deactivated : UpdatePlanType.Partial;

        public IReadOnlyList<UpdatePlanUnit> Units => _planUnits;

        public bool IsReadyForProcess => _planUnits.Any(unit => unit.UpdateRequired);

        public UpdatePlan (AssemblyModel assembly)
        {
            AssemblyName = assembly.Name;

            _planUnits.Add(
                new UpdatePlanUnit(
                    AssetType.Core, 
                    true,
                    $"{assembly.CoreVersion}-{CommonConstants.CorePackFile}", 
                    assembly.CoreURL));

            _planUnits.Add(
               new UpdatePlanUnit(
                   AssetType.Mods, 
                   true,
                   $"{assembly.ModpackVersion}-{CommonConstants.ModPackFile}", 
                   assembly.ModpackURL));

            _planUnits.Add(
               new UpdatePlanUnit(
                   AssetType.Resources, 
                   true,
                   $"{assembly.ResourcesVersion}-{CommonConstants.ResourcesFile}", 
                   assembly.ResourcesURL));
        }

        public void ChangeUnit (AssetType unitType, bool isRequired)
        {
            if (PlanType == UpdatePlanType.Deactivated)
            {
                throw new InvalidOperationException("Plan deactivated. Changes are restricted.");
            }
            var index = _planUnits.FindIndex(unit => unit.AssetType == unitType);
            if (index == -1) return;

            _planUnits[index] = _planUnits[index]
                .AsRequired(isRequired);
        }

        public void DeactivatePlan()
        {
            for (int i = 0; i < _planUnits.Count; i++)
            {
                _planUnits[i] = _planUnits[i].AsRequired(false);
            }
        }
    }
}
