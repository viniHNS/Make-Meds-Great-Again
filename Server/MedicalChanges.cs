using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace MakeMedsGreatAgain;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public class MedicalChanges(
    ISptLogger<MedicalChanges> logger,
    TemplateTable templateTable,
    ModConfigLoader configLoader) : IOnLoad
{
    private bool _debug;

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var config = configLoader.Config;
        if (config == null)
        {
            logger.Error("[MakeMedsGreatAgain] No valid config, medical item changes skipped.");
            return Task.CompletedTask;
        }

        _debug = config.Debug;

        foreach (var (name, id, uses) in config.Uses.All())
        {
            if (uses > 0 && TryGetItem(name, id, out var item))
            {
                item.Properties!.MaxHpResource = uses;
                Debug($"{name}: uses set to {uses}");
            }
        }

        SetLimbMaxHp("CMS", MedIds.Cms, config.LimbMaxHp.Cms);
        SetLimbMaxHp("Surv12", MedIds.Surv12, config.LimbMaxHp.Surv12);

        var kitLimbMaxHp = config.LimbMaxHp.MedKits;
        if (!kitLimbMaxHp.IsValid)
        {
            kitLimbMaxHp = new LimbMaxHpConfig().MedKits;
            WarnInvalidRange("medKits", config.LimbMaxHp.MedKits);
        }

        foreach (var (name, id, kit) in config.MedKits.All())
        {
            if (kit.Enabled && TryGetItem(name, id, out var item))
            {
                ApplyKit(name, kit, kitLimbMaxHp, item);
            }
        }

        logger.Success("[MakeMedsGreatAgain] Medical items updated.");
        return Task.CompletedTask;
    }

    private void ApplyKit(string name, MedKit kit, PercentRange limbMaxHp, TemplateItem item)
    {
        var props = item.Properties!;
        if (kit.Hp > 0)
        {
            props.MaxHpResource = kit.Hp;
            Debug($"{name}: HP set to {kit.Hp}");
        }

        props.EffectsDamage ??= new Dictionary<DamageEffectType, EffectsDamageProperties>();

        SetEffect(name, props.EffectsDamage, DamageEffectType.HeavyBleeding, kit.HeavyBleeding);
        SetEffect(name, props.EffectsDamage, DamageEffectType.LightBleeding, kit.LightBleeding);
        SetEffect(name, props.EffectsDamage, DamageEffectType.Fracture, kit.Fracture);
        SetEffect(name, props.EffectsDamage, DamageEffectType.Contusion, new Treatment());
        SetEffect(name, props.EffectsDamage, DamageEffectType.RadExposure, new Treatment());

        if (kit.Surgery.Enabled)
        {
            props.EffectsDamage[DamageEffectType.DestroyedPart] = new EffectsDamageProperties
            {
                Cost = kit.Surgery.Cost,
                Delay = 0,
                Duration = props.MedUseTime ?? 0,
                FadeOut = 0,
                HealthPenaltyMin = limbMaxHp.Min,
                HealthPenaltyMax = limbMaxHp.Max,
            };
            Debug($"{name}: surgery enabled, cost {kit.Surgery.Cost}");
        }
        else if (props.EffectsDamage.Remove(DamageEffectType.DestroyedPart))
        {
            Debug($"{name}: surgery removed");
        }
    }

    /// <summary>
    /// The game's "health penalty" is the percentage of max HP the limb keeps, so higher is better.
    /// </summary>
    private void SetLimbMaxHp(string name, MongoId id, PercentRange range)
    {
        if (!range.IsValid)
        {
            WarnInvalidRange(name, range);
            return;
        }

        if (!TryGetItem(name, id, out var item))
        {
            return;
        }

        if (item.Properties!.EffectsDamage == null
            || !item.Properties.EffectsDamage.TryGetValue(DamageEffectType.DestroyedPart, out var surgery))
        {
            logger.Warning($"[MakeMedsGreatAgain] {name}: item cannot do surgery, limbMaxHp skipped.");
            return;
        }

        surgery.HealthPenaltyMin = range.Min;
        surgery.HealthPenaltyMax = range.Max;
        Debug($"{name}: limb max HP after surgery set to {range.Min}-{range.Max}%");
    }

    private void WarnInvalidRange(string name, PercentRange range)
    {
        logger.Warning($"[MakeMedsGreatAgain] limbMaxHp {name}: {range.Min}-{range.Max} is invalid (1 to 100, min <= max), default kept.");
    }

    private void SetEffect(
        string name,
        Dictionary<DamageEffectType, EffectsDamageProperties> effects,
        DamageEffectType type,
        Treatment treatment)
    {
        if (treatment.Enabled)
        {
            effects[type] = new EffectsDamageProperties { Cost = treatment.Cost, Delay = 0, Duration = 0, FadeOut = 0 };
            Debug($"{name}: {type} enabled, cost {treatment.Cost}");
        }
        else if (effects.Remove(type))
        {
            Debug($"{name}: {type} removed");
        }
    }

    private bool TryGetItem(string name, MongoId id, out TemplateItem item)
    {
        item = null!;
        if (!templateTable.Items.TryGetValue(id, out var found) || found.Properties == null)
        {
            logger.Warning($"[MakeMedsGreatAgain] {name}: item '{id}' not found, skipped.");
            return false;
        }

        item = found;
        return true;
    }

    private void Debug(string message)
    {
        if (_debug)
        {
            logger.Info($"[MakeMedsGreatAgain] {message}");
        }
    }
}
