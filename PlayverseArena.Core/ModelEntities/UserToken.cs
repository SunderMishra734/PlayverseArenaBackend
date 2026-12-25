using PlayverseArena.Core.Enums;

namespace PlayverseArena.Core.ModelEntities
{
    public class UserToken
    {
        public int UserId { get; set; }
        public PlayverseArenaEnum.UserRole UserRole { get; set; } = PlayverseArenaEnum.UserRole.Staff;
    }
}
