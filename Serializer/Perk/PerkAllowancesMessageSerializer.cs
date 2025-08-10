using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Turbo.Core.Game.Players.Constants;
using Turbo.Core.Packets.Messages;
using Turbo.Packets.Outgoing.Perk;
using Turbo.Packets.Serializers;

namespace Turbo.WIN63202506020918587581630.Serializer.Perk;

public class PerkAllowancesMessageSerializer () : AbstractSerializer<PerkAllowancesMessage>(MessageComposer.PerkAllowancesMessageComposer)
{
    protected override void Serialize(IServerPacket packet, PerkAllowancesMessage message)
    {
        // Define the perk data with their requirement messages
        var perkData = new[]
        {
            (PlayerPerkEnum.UseGuideTool, ""),
            (PlayerPerkEnum.CallOnHelpers, ""),
            (PlayerPerkEnum.MouseZoom, ""),
            (PlayerPerkEnum.NavigatorPhaseTwo2014, ""),
            (PlayerPerkEnum.HabboClubOfferBeta, ""),
            (PlayerPerkEnum.VoteInCompetitions, ""),
            (PlayerPerkEnum.Trade, "requirement.unfulfilled.no_trade_lock"),
            (PlayerPerkEnum.BuilderAtWork, "requirement.unfulfilled.group_membership"),
            (PlayerPerkEnum.NavigatorRoomThumbnailCamera, ""),
            (PlayerPerkEnum.Camera, ""),
            (PlayerPerkEnum.UnityTrade, "requirement.unfulfilled.citizenship_level_3"),
            (PlayerPerkEnum.Citizen, ""),
            (PlayerPerkEnum.JudgeChatReviews, "requirement.unfulfilled.helper_level_6")
        };

        packet.WriteInteger(perkData.Length);

        foreach (var (perk, requirementMessage) in perkData)
        {
            packet.WriteString(PlayerPerkExtensions.ToLegacyString(perk));
            packet.WriteString(requirementMessage);
            packet.WriteBoolean(message.PlayerPerks?.Contains(perk) ?? false);
        }
    }
}
