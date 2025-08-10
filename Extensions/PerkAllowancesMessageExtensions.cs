using Turbo.Core.Game.Players.Constants;
using Turbo.Packets.Outgoing.Perk;

namespace Turbo.WIN63202506020918587581630.Extensions;

public static class PerkAllowancesMessageExtensions
{
    public static bool UseGuideTool(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.UseGuideTool) ?? false;
    
    public static bool CallOnHelpers(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.CallOnHelpers) ?? false;
    
    public static bool MouseZoom(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.MouseZoom) ?? false;
    
    public static bool NavigatorPhaseTwo2014(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.NavigatorPhaseTwo2014) ?? false;
    
    public static bool HabboClubOfferBeta(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.HabboClubOfferBeta) ?? false;
    
    public static bool VoteInCompetitions(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.VoteInCompetitions) ?? false;
    
    public static bool Trade(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.Trade) ?? false;
    
    public static bool BuilderAtWork(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.BuilderAtWork) ?? false;
    
    public static bool NavigatorRoomThumbnailCamera(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.NavigatorRoomThumbnailCamera) ?? false;
    
    public static bool Camera(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.Camera) ?? false;
    
    public static bool UnityTrade(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.UnityTrade) ?? false;
    
    public static bool Citizen(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.Citizen) ?? false;
    
    public static bool JudgeChatReviews(this PerkAllowancesMessage message) 
        => message.PlayerPerks?.Contains(PlayerPerkEnum.JudgeChatReviews) ?? false;
}
