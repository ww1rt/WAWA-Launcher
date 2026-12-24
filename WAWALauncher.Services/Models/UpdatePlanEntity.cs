using System;
using System.Collections.Generic;
using System.Text;
using WAWALauncher.Infrastructure;

namespace WAWALauncher.Services.Models
{
    /// <summary>
    /// Represents the entity of update plan which says to assets manager what should be updated and how.
    /// </summary>
    public class UpdatePlanEntity
    {
        private readonly List<UpdatePlanUnitEntity> _planUnits = new();

        /// <summary>
        /// Name of game assembly.
        /// </summary>
        //TODO: extract it to the specialized type of the update plan based on basic entity definition.
        public string AssemblyName { get; }

        /// <summary>
        /// Evaluatable property which describes that update plan is full, partial or deactivated.
        /// </summary>
        public UpdatePlanType PlanType => _planUnits.Any() && _planUnits.All(u => u.UpdateRequired) ? UpdatePlanType.Full :
                                          _planUnits.Any() && _planUnits.All(u => !u.UpdateRequired) ? UpdatePlanType.Deactivated : UpdatePlanType.Partial;

        /// <summary>
        /// Public read-only property for getting the plan units.
        /// </summary>
        public IReadOnlyList<UpdatePlanUnitEntity> Units => _planUnits;

        /// <summary>
        /// Evaluatable property which describes that plan is ready to the next processing.
        /// </summary>
        public bool IsReadyForProcess => _planUnits.Any(unit => unit.UpdateRequired);

        public UpdatePlanEntity (AssemblyModel assembly)
        {
            AssemblyName = assembly.Name;

            _planUnits.Add(
                new UpdatePlanUnitEntity(
                    AssetType.GameCore, 
                    true,
                    $"{assembly.CoreVersion}-{CommonConstants.CorePackFile}", 
                    assembly.CoreURL));

            _planUnits.Add(
               new UpdatePlanUnitEntity(
                   AssetType.ModLoader, 
                   true,
                   $"{assembly.ModpackVersion}-{CommonConstants.ModPackFile}", 
                   assembly.ModpackURL));

            _planUnits.Add(
               new UpdatePlanUnitEntity(
                   AssetType.Modpack, 
                   true,
                   $"{assembly.ResourcesVersion}-{CommonConstants.ResourcesFile}", 
                   assembly.ResourcesURL));
        }

        /// <summary>
        /// Changes the given unit with the setting the parameters provided from call site.
        /// </summary>
        /// <param name="unitType">Which unit should be changed.</param>
        /// <param name="isRequired">IsRequired parameter for unit. If true - sets unit as required. False otherwise.</param>
        /// <exception cref="InvalidOperationException">Thrown when update plan was deactivated.</exception>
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

        /// <summary>
        /// Deactivates the update plan and makes it invalid for processing.
        /// </summary>
        public void DeactivatePlan()
        {
            for (int i = 0; i < _planUnits.Count; i++)
            {
                _planUnits[i] = _planUnits[i].AsRequired(false);
            }
        }
    }
}
