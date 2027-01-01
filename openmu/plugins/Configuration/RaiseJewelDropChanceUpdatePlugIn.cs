// <copyright file="RaiseJewelDropChanceUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Custom.ConfigurationUpdates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Raises the chance of the "jewels drop" item group from the seed value 0.001 to 0.05
/// (local server tweak; optional update, can be applied or skipped in the admin panel).
/// </summary>
[PlugIn]
[Display(Name = "Raise jewel drop chance (5%)", Description = "Sets the 'The jewels drop item group' chance from 0.001 to 0.05.")]
[Guid("5d4b8e62-7c9f-4a11-8b33-1e2f3a4b5c6d")]
public sealed class RaiseJewelDropChanceUpdatePlugIn : UpdatePlugInBase
{
    /// <inheritdoc />
    public override string DataInitializationKey => "season6";

    /// <inheritdoc />
    public override string Name => "Raise jewel drop chance (5%)";

    /// <inheritdoc />
    public override string Description => "Sets the 'The jewels drop item group' chance from 0.001 to 0.05.";

    /// <inheritdoc />
    public override bool IsMandatory => false;

    /// <inheritdoc />
    public override bool RunsOnNewDatabase => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2027, 1, 1, 12, 5, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        foreach (var group in gameConfiguration.DropItemGroups)
        {
            if (group.Description.ValueInNeutralLanguage.Contains("jewels drop", StringComparison.OrdinalIgnoreCase)
                && Math.Abs(group.Chance - 0.001) < 1e-9)
            {
                group.Chance = 0.05;
            }
        }

        return ValueTask.CompletedTask;
    }
}
