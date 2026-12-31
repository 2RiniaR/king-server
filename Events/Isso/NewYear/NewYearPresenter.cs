using Approvers.King.Common;

namespace Approvers.King.Events.Isso;

/// <summary>
/// メインチャンネルに新年の挨拶を送る
/// </summary>
public class NewYearPresenter : SchedulerJobPresenterBase
{
    protected override async Task MainAsync()
    {
        const string emoji = "<:as_isso:1588126266538598480>";
        var border = emoji.Repeat(15);
        var spacer = $"{emoji}{new string(' ', 81)}{emoji} ";
        var message = $"{border}\n{spacer}\n" +
                      $"{emoji}    ***†　あ　け　お　め　だ　カ　ス　†***      {emoji} \n" +
                      $"{spacer}\n{border}";

        await DiscordManager.IssoBot.GetMainChannel().SendMessageAsync(message);
    }
}
