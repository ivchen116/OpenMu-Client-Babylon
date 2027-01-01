// <copyright file="AddChineseZhCnTranslationsUpdatePlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Custom.ConfigurationUpdates;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.Interfaces;
using MUnique.OpenMU.Persistence;
using MUnique.OpenMU.Persistence.Initialization.Updates;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// Adds Chinese (zh-CN) translations on top of the season6 seed: quest names, the quest monster
/// designations, the periodic event messages and the quest kill-count template, and lets character
/// names contain CJK characters.
/// Translations are stored in the same <c>English||zh-CN=中文</c> form the rest of OpenMU uses, so
/// they are served by <see cref="LocalizedString.GetTranslation(System.Globalization.CultureInfo)"/>
/// for accounts with <c>LanguageIsoCode = zh</c>. Requires full ICU data (icu-data-full) in the image.
/// </summary>
[PlugIn]
[Display(Name = "Add Chinese (zh-CN) translations", Description = "Adds zh-CN translations for quest names, quest monster names, event notices and the kill-count message; allows CJK character names.")]
[Guid("3f2c9a71-6b1e-4e0d-9a55-8c1a2d3b4e5f")]
public sealed class AddChineseZhCnTranslationsUpdatePlugIn : UpdatePlugInBase
{
    /// <summary>
    /// The character name regex which also allows the CJK Unified Ideographs block.
    /// </summary>
    private const string CjkNameRegex = @"^[A-Za-z0-9\u4e00-\u9fa5]{3,10}$";

    private static readonly Dictionary<string, string> QuestBaseNames = new(StringComparer.Ordinal)
    {
        ["Advancement of the Reconnaissance Party"] = "侦察队的推进",
        ["and asked the elders of the Elbe!"] = "并向艾尔贝的长老求援！",
        ["Attack on the Supply Corps!"] = "袭击补给部队！",
        ["Boss of predator treatment!"] = "讨伐恶魔BOSS！",
        ["Clearing a Path to Icarus"] = "通往伊卡洛斯的通道",
        ["Conquer the Dungeon!"] = "征服地下城！",
        ["Continuing Attacks on Barriers"] = "持续攻击屏障",
        ["Continuing Requests for Help"] = "持续请求支援",
        ["Dispose of the Town Plunderers!"] = "清理城镇掠夺者！",
        ["Dungeon Sweep!"] = "扫荡地下城！",
        ["Evidence of Strength"] = "力量的证据",
        ["Find the 'Scroll of Emperor'"] = "寻找“帝王之书”",
        ["Gain Hero Status"] = "获得“英雄”称号",
        ["Infiltrate The Barracks of Balgass"] = "潜入巴卡斯兵营",
        ["Inland Supply Route!"] = "内陆补给线！",
        ["Into the 'Darkness' Zone"] = "进入“黑暗”地带",
        ["Monster Supply Route in Devias!"] = "勇者大陆的怪物补给线！",
        ["Put the Lost Tower to Sleep!"] = "让失落之塔陷入沉睡！",
        ["Random Quest"] = "随机任务",
        ["Road to Floating Castle"] = "通往浮空城堡之路",
        ["Secret of the 'Dark Stone'"] = "“黑石”的秘密",
        ["Situation at the Dungeon"] = "地下城的局势",
        ["Spider Hunt!"] = "猎杀蜘蛛！",
        ["The Beginning of Requests"] = "委托的开始",
        ["The mission of reconnaissance troops"] = "侦察部队的任务",
        ["Treasures of MU"] = "奇迹三宝",
    };

    private static readonly Dictionary<string, string> ClassSuffixes = new(StringComparer.Ordinal)
    {
        ["Dark Knight"] = "暗黑骑士",
        ["Dark Wizard"] = "魔法师",
        ["Fairy Elf"] = "弓箭手",
        ["Magic Gladiator"] = "魔剑士",
        ["Dark Lord"] = "圣导师",
        ["Summoner"] = "召唤术师",
        ["Rage Fighter"] = "格斗家",
        ["Bloody Summoner"] = "血腥召唤术师",
        ["Soul Master"] = "魔导师",
        ["Muse Elf"] = "缪斯弓箭手",
        ["Blade Knight"] = "骑士",
    };

    private static readonly Dictionary<string, string> MonsterNames = new(StringComparer.Ordinal)
    {
        ["Agon"] = "亚昆",
        ["Alpha Crust"] = "恶灵王",
        ["Alquamos"] = "阿卡摩斯",
        ["Assassin"] = "暗杀者",
        ["Balram (Trainee Soldier)"] = "恐惧天使",
        ["Balrog"] = "魔王巴洛克",
        ["Beam Knight"] = "黑炎魔",
        ["Blade Hunter"] = "刀刃猎手",
        ["Bloody Wolf"] = "血色战狼",
        ["Captain Grizzly"] = "残暴的灰熊",
        ["Cursed Lich"] = "诅咒巫师",
        ["Cursed Wizard"] = "诅咒巫师",
        ["Cyclops"] = "独眼巨人",
        ["Dark Elf (Trainee Soldier)"] = "暗黑指挥官(训练兵)",
        ["Dark Knight"] = "暗黑骑士",
        ["Death Cow"] = "牛魔王",
        ["Death Gorgon"] = "死神戈登",
        ["Death Knight"] = "死神骑士",
        ["Death Spirit (Trainee Soldier)"] = "暗黑咒术师(训练兵)",
        ["Devil"] = "恶魔",
        ["Drakan"] = "蓝魔龙",
        ["Elite Skeleton"] = "精英骷髅",
        ["Elite Yeti"] = "雪人王",
        ["Ghost"] = "幽灵",
        ["Giant"] = "巨人",
        ["Gorgon"] = "魔鬼戈登",
        ["Grizzly"] = "灰熊",
        ["Hell Hound"] = "地狱猎犬怪",
        ["Hell Spider"] = "地狱蜘蛛",
        ["Hommerd"] = "蓝魔怪",
        ["Ice Monster"] = "寒冰魔",
        ["Ice Queen"] = "冰后",
        ["Iron Rider"] = "金甲兽",
        ["Iron Wheel"] = "铁轮战士",
        ["Kentauros"] = "寒冰刺客",
        ["Larva"] = "幼虫",
        ["Lich"] = "巫妖",
        ["Mega Crust"] = "恶灵",
        ["Mutant"] = "铁脊怪",
        ["Poison Bull"] = "毒牛怪",
        ["Poison Shadow"] = "剧毒鬼魂",
        ["Polluted Butterfly"] = "污染之蝶",
        ["Queen Rainer"] = "风后",
        ["Satyros"] = "半兽人",
        ["Shadow"] = "鬼魂",
        ["Skeleton Archer"] = "骷髅弓箭手",
        ["Skeleton Warrior"] = "骷髅战士",
        ["Soram (Trainee Soldier)"] = "狂暴战士",
        ["Spider"] = "蜘蛛",
        ["Splinter Wolf"] = "裂角狼",
        ["Stone Golem"] = "石巨人",
        ["Tantallos"] = "坦塔罗斯",
        ["Thunder Lich"] = "死灵巫师",
        ["Totem Golem"] = "图腾树人",
        ["Worm"] = "雪虫",
        ["Yeti"] = "雪人",
    };

    private static readonly (string English, string Chinese)[] Messages =
    {
        ("Chaos Castle entrance is open and closes in {0} minute(s).", "赤色要塞入口已开启，将在 {0} 分钟后关闭。"),
        ("Chaos Castle entrance closed.", "赤色要塞入口已关闭。"),
        ("Devil Square entrance is open and closes in {0} minute(s).", "恶魔广场入口已开启，将在 {0} 分钟后关闭。"),
        ("Devil Square entrance closed.", "恶魔广场入口已关闭。"),
        ("Blood Castle entrance is open and closes in {0} minute(s).", "血色城堡入口已开启，将在 {0} 分钟后关闭。"),
        ("Blood Castle entrance closed.", "血色城堡入口已关闭。"),
        ("Kanturu Refinery Tower entrance is open and closes in {0} minute(s).", "提炼之塔入口已开启，将在 {0} 分钟后关闭。"),
        ("Kanturu Refinery Tower entrance closed.", "提炼之塔入口已关闭。"),
        ("[{0}] Defeat {1} - {2}/{3}", "[{0}] 击败 {1} - {2}/{3}"),
        ("[{mapName}] White Wizard corps invasion!", "[{mapName}] 白魔法师军团入侵！"),
        ("[{mapName}] White Wizard corps invasion has ended.", "[{mapName}] 白魔法师军团入侵已结束。"),
    };

    /// <inheritdoc />
    public override string DataInitializationKey => "season6";

    /// <inheritdoc />
    public override string Name => "Add Chinese (zh-CN) translations";

    /// <inheritdoc />
    public override string Description => "Adds zh-CN translations for quest names, quest monster names, event notices and the kill-count message; allows CJK character names.";

    /// <inheritdoc />
    public override bool IsMandatory => false;

    /// <inheritdoc />
    public override bool RunsOnNewDatabase => true;

    /// <inheritdoc />
    public override DateTime CreatedAt => new(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    public override DateTime UpdatedAt => new(2027, 1, 1, 12, 15, 0, DateTimeKind.Utc);

    /// <inheritdoc />
    public override int Version => 2;

    /// <inheritdoc />
    protected override ValueTask ApplyAsync(IContext context, GameConfiguration gameConfiguration)
    {
        this.ApplyCharacterNameRegex(gameConfiguration);
        this.ApplyQuestNames(gameConfiguration);
        this.ApplyMonsterNames(gameConfiguration);
        this.ApplyMessages(gameConfiguration);
        return ValueTask.CompletedTask;
    }

    private void ApplyCharacterNameRegex(GameConfiguration gameConfiguration)
    {
        if (string.IsNullOrEmpty(gameConfiguration.CharacterNameRegex)
            || !gameConfiguration.CharacterNameRegex.Contains("\\u4e00", StringComparison.OrdinalIgnoreCase))
        {
            gameConfiguration.CharacterNameRegex = CjkNameRegex;
        }
    }

    private void ApplyQuestNames(GameConfiguration gameConfiguration)
    {
        var quests = gameConfiguration.Monsters
            .SelectMany(m => m.Quests)
            .Distinct()
            .ToList();
        foreach (var quest in quests)
        {
            var value = quest.Name.Value;
            if (!TryTranslateQuestName(quest.Name.ValueInNeutralLanguage, out var chinese) || value is null
                || value.Contains("||zh-CN=", StringComparison.Ordinal))
            {
                continue;
            }

            quest.Name = value + "||zh-CN=" + chinese;
        }
    }

    private void ApplyMonsterNames(GameConfiguration gameConfiguration)
    {
        foreach (var monster in gameConfiguration.Monsters)
        {
            var value = monster.Designation.Value;
            if (value is null || value.Contains("||zh-CN=", StringComparison.Ordinal)
                || !MonsterNames.TryGetValue(monster.Designation.ValueInNeutralLanguage, out var chinese))
            {
                continue;
            }

            monster.Designation = value + "||zh-CN=" + chinese;
        }
    }

    private void ApplyMessages(GameConfiguration gameConfiguration)
    {
        foreach (var configuration in gameConfiguration.PlugInConfigurations)
        {
            var custom = configuration.CustomConfiguration;
            if (string.IsNullOrEmpty(custom))
            {
                continue;
            }

            var updated = custom;
            foreach (var (english, chinese) in Messages)
            {
                if (updated.Contains(english, StringComparison.Ordinal)
                    && !updated.Contains(english + "||zh-CN=", StringComparison.Ordinal))
                {
                    updated = updated.Replace(english, english + "||zh-CN=" + chinese, StringComparison.Ordinal);
                }
            }

            if (!ReferenceEquals(updated, custom))
            {
                configuration.CustomConfiguration = updated;
            }
        }
    }

    private static bool TryTranslateQuestName(string english, out string chinese)
    {
        chinese = string.Empty;
        if (string.IsNullOrEmpty(english))
        {
            return false;
        }

        var suffixStart = english.LastIndexOf(" (", StringComparison.Ordinal);
        if (suffixStart > 0 && english.EndsWith(')'))
        {
            var baseName = english[..suffixStart];
            var suffix = english[(suffixStart + 2)..^1];
            if (QuestBaseNames.TryGetValue(baseName, out var baseChinese))
            {
                var suffixChinese = ClassSuffixes.TryGetValue(suffix, out var mapped) ? mapped : suffix;
                chinese = $"{baseChinese}（{suffixChinese}）";
                return true;
            }

            return false;
        }

        return QuestBaseNames.TryGetValue(english, out chinese!);
    }
}
